namespace ContratacaoService.Application.Common;

public enum ResultStatus
{
    Success,
    NotFound,
    Invalid
}

public class Result
{
    public bool IsSuccess { get; }
    public ResultStatus Status { get; }
    public string? Error { get; }

    protected Result(bool isSuccess, ResultStatus status, string? error)
    {
        IsSuccess = isSuccess;
        Status = status;
        Error = error;
    }

    public static Result Ok() => new(true, ResultStatus.Success, null);
    public static Result NotFound(string message) => new(false, ResultStatus.NotFound, message);
    public static Result Invalid(string message) => new(false, ResultStatus.Invalid, message);
}

public class Result<T> : Result
{
    private Result(bool isSuccess, ResultStatus status, T? value, string? error)
        : base(isSuccess, status, error)
    {
        Value = value;
    }

    public T? Value { get; }

    public static Result<T> Ok(T value) => new(true, ResultStatus.Success, value, null);
    public static new Result<T> NotFound(string message) => new(false, ResultStatus.NotFound, default, message);
    public static new Result<T> Invalid(string message) => new(false, ResultStatus.Invalid, default, message);
}
