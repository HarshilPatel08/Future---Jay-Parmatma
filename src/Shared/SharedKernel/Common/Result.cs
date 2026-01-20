namespace SharedKernel.Common;

/// <summary>
/// Result pattern implementation for operation outcomes
/// </summary>
public class Result
{
    public bool IsSuccess { get; private set; }
    public bool IsFailure => !IsSuccess;
    public string? Error { get; private set; }
    public string[]? Errors { get; private set; }

    protected Result(bool isSuccess, string? error = null, string[]? errors = null)
    {
        IsSuccess = isSuccess;
        Error = error;
        Errors = errors;
    }

    public static Result Success() => new(true);
    public static Result Failure(string error) => new(false, error);
    public static Result Failure(string[] errors) => new(false, null, errors);
    
    public static Result<T> Success<T>(T value) => new(value, true);
    public static Result<T> Failure<T>(string error) => new(default, false, error);
    public static Result<T> Failure<T>(string[] errors) => new(default, false, null, errors);
}

public class Result<T> : Result
{
    public T? Value { get; private set; }

    protected internal Result(T? value, bool isSuccess, string? error = null, string[]? errors = null)
        : base(isSuccess, error, errors)
    {
        Value = value;
    }
}

