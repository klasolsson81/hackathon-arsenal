namespace StudyBuddy.Application.Common;

public sealed class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? ErrorCode { get; }
    public string? ErrorMessage { get; }

    private Result(bool ok, T? value, string? code, string? msg)
        => (IsSuccess, Value, ErrorCode, ErrorMessage) = (ok, value, code, msg);

    public static Result<T> Success(T value) => new(true, value, null, null);
    public static Result<T> Failure(string code, string msg) => new(false, default, code, msg);
}

public static class Result
{
    public static Result<T> Success<T>(T value) => Result<T>.Success(value);
    public static Result<T> Failure<T>(string code, string msg) => Result<T>.Failure(code, msg);
}
