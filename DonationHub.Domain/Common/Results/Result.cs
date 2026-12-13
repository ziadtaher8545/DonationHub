using DonationHub.Domain.Common.Errors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace DonationHub.Domain.Common.Results;


public class Result
{
    public bool IsSuccess { get; }
    public Error? Error { get; }
    public bool IsFailure { get => !IsSuccess; }
    //public Result() { }
    [JsonConstructor]
    protected Result(bool isSuccess, Error error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }
    public static Result Success() => new(true, null);

    public static Result Failure(Error error) => new(false, error);
    public static implicit operator Result(Error error) => Failure(error);

}
public class Result<TValue> : Result
{
    private readonly TValue _value;

    public TValue? Data => IsSuccess ? _value : throw new ArgumentException("Can't Access Data with errors", nameof(Data));
    [JsonConstructor]
    private Result(TValue value) : base(true, null)
    {
        _value = value;
    }

    private Result(Error error) : base(false, error)
    {
        _value = default!;
    }
    public static Result<TValue> Success(TValue value) => new(value);
    public static new Result<TValue> Failure(Error error) => new(error);

    public static implicit operator Result<TValue>(TValue value) => Success(value);
    public static implicit operator Result<TValue>(Error error) => Failure(error);
}
