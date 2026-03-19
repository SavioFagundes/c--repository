namespace StockManagementSystem.Application.DTOs;

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; init; }

    public static ServiceResult<T> Ok(T data) => new() { Data = data };

    public static new ServiceResult<T> Fail(params string[] errors)
    {
        var result = new ServiceResult<T>();
        result._errors.AddRange(errors.Where(error => !string.IsNullOrWhiteSpace(error)));
        return result;
    }
}
