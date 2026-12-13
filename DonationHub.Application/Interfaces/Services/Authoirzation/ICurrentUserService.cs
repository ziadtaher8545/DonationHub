using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace DonationHub.Application.Interfaces.Services.Authoirzation
{
    public interface ICurrentUserService
    {
        public ClaimsPrincipal User { get; }
        public Guid? UserId { get; }
        public bool isAuthinticated { get; }
    }
}
