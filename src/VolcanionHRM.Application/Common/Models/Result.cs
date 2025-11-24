namespace VolcanionHRM.Application.Common.Models;

/// <summary>
/// Generic result wrapper for operations
/// </summary>
public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Data { get; }
    public string? Error { get; }
    public Dictionary<string, string[]>? Errors { get; }

    private Result(bool isSuccess, T? data, string? error, Dictionary<string, string[]>? errors = null)
    {
        IsSuccess = isSuccess;
        Data = data;
        Error = error;
        Errors = errors;
    }

    public static Result<T> Success(T data) => new(true, data, null);
    public static Result<T> Failure(string error) => new(false, default, error);
    public static Result<T> Failure(Dictionary<string, string[]> errors) => new(false, default, null, errors);
}

public class Result
{
    public bool IsSuccess { get; }
    public string? Error { get; }
    public Dictionary<string, string[]>? Errors { get; }

    private Result(bool isSuccess, string? error, Dictionary<string, string[]>? errors = null)
    {
        IsSuccess = isSuccess;
        Error = error;
        Errors = errors;
    }

    public static Result Success() => new(true, null);
    public static Result Failure(string error) => new(false, error);
    public static Result Failure(Dictionary<string, string[]> errors) => new(false, null, errors);
}
