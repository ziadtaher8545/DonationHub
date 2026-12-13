using AutoMapper;
using DonationHub.Application.Dtos.Donations;
using DonationHub.Application.Features.Donations.GetDonationById;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Interfaces.Services.Authoirzation;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Entities;
using DonationHub.Domain.ValueObjects;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Tests.Features.Donations.Handlers
{
    public class GetDonationByIdHandlerTests
    {
        private readonly Mock<IDonationDbContext> _context = new();
        private readonly Mock<IMapper> _mapper = new();
        private readonly Mock<ICurrentUserService> _currentUserService = new();
        private readonly Mock<IDonationAuthorizationService> _donationAuthorizationService = new();
        private readonly GetDonationByIdHandler _handler;
        public GetDonationByIdHandlerTests()
        {
            _handler = new(_context.Object, _mapper.Object, _currentUserService.Object, _donationAuthorizationService.Object);

        }
        [Fact]
        public async Task GetById_WhenSuccess_ReturnsIt()
        {
            // Arrange
            _currentUserService.Setup(x => x.isAuthinticated).Returns(true);
            _context.Setup(x => x.Donations).Returns(CreateMockDbSet(new[] { new Donation() }).Object);
            _donationAuthorizationService.Setup(x => x.CanManageAsync(It.IsAny<Donation>())).ReturnsAsync(true);
            _mapper.Setup(x => x.Map<DonationDto>(It.IsAny<Donation>())).Returns(new DonationDto { Id = Guid.NewGuid(), Amount = 100m, Currency = "EGP", Status = Domain.Enums.DonationStatus.Pending });

            // Act
            var actual = await _handler.Handle(new GetDonationByIdQuery(Guid.Empty), CancellationToken.None);
            // Assert
            actual.IsSuccess.Should().BeTrue();

        }
        [Fact]
        public async Task GetById_WhenItIsNotOwn_ReturnsNotFound()
        {
            // Arrange
            _currentUserService.Setup(x => x.isAuthinticated).Returns(true);
            _context.Setup(x => x.Donations).Returns(CreateMockDbSet(new[] { new Donation() }).Object);
            _donationAuthorizationService.Setup(x => x.CanManageAsync(It.IsAny<Donation>())).ReturnsAsync(false);
            _mapper.Setup(x => x.Map<DonationDto>(It.IsAny<Donation>())).Returns(new DonationDto { Id = Guid.NewGuid(), Amount = 100m, Currency = "EGP", Status = Domain.Enums.DonationStatus.Pending });

            // Act
            var actual = await _handler.Handle(new GetDonationByIdQuery(Guid.Empty), CancellationToken.None);
            // Assert
            actual.IsFailure.Should().BeTrue();
            actual.Error.Should().Be(DonationErrors.NotFound);

        }




        private static Mock<DbSet<T>> CreateMockDbSet<T>(IEnumerable<T> items) where T : class
        {
            var query = new TestAsyncEnumerable<T>(items);
            var mockSet = new Mock<DbSet<T>>();
            mockSet.As<IAsyncEnumerable<T>>()
                .Setup(set => set.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns((CancellationToken _) => query.GetAsyncEnumerator());
            mockSet.As<IQueryable<T>>().Setup(set => set.Provider).Returns(((IQueryable<T>)query).Provider);
            mockSet.As<IQueryable<T>>().Setup(set => set.Expression).Returns(((IQueryable<T>)query).Expression);
            mockSet.As<IQueryable<T>>().Setup(set => set.ElementType).Returns(((IQueryable<T>)query).ElementType);
            mockSet.As<IQueryable<T>>().Setup(set => set.GetEnumerator()).Returns(() => ((IEnumerable<T>)query).GetEnumerator());
            return mockSet;
        }

        private sealed class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
        {
            public TestAsyncEnumerable(IEnumerable<T> items) : base(items) { }
            public TestAsyncEnumerable(Expression expression) : base(expression) { }

            IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<T>(this);

            public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
                => new TestAsyncEnumerator<T>(((IEnumerable<T>)this).GetEnumerator());
        }

        private sealed class TestAsyncQueryProvider<T> : IAsyncQueryProvider
        {
            private readonly IQueryProvider _inner;

            public TestAsyncQueryProvider(IQueryProvider inner) => _inner = inner;

            public IQueryable CreateQuery(Expression expression)
            {
                var elementType = expression.Type.GetGenericArguments()[0];
                return (IQueryable)Activator.CreateInstance(typeof(TestAsyncEnumerable<>).MakeGenericType(elementType), expression)!;
            }

            public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
                => new TestAsyncEnumerable<TElement>(expression);

            public object? Execute(Expression expression) => _inner.Execute(expression);

            public TResult Execute<TResult>(Expression expression) => _inner.Execute<TResult>(expression);

            public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
            {
                var resultType = typeof(TResult).GetGenericArguments()[0];
                var result = _inner.Execute(expression);
                var task = typeof(Task).GetMethod(nameof(Task.FromResult))!
                    .MakeGenericMethod(resultType)
                    .Invoke(null, new[] { result });
                return (TResult)task!;
            }
        }

        private sealed class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
        {
            private readonly IEnumerator<T> _inner;

            public TestAsyncEnumerator(IEnumerator<T> inner) => _inner = inner;

            public T Current => _inner.Current;

            public ValueTask<bool> MoveNextAsync() => new(_inner.MoveNext());

            public ValueTask DisposeAsync()
            {
                _inner.Dispose();
                return ValueTask.CompletedTask;
            }
        }
    }
}
