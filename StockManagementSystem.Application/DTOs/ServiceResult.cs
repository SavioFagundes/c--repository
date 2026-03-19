namespace StockManagementSystem.Application.DTOs;

public class ServiceResult
{
    protected readonly List<string> _errors = [];

    public bool Success => _errors.Count == 0;

    public IReadOnlyCollection<string> Errors => _errors;

    public static ServiceResult Ok() => new();

    public static ServiceResult Fail(params string[] errors)
    {
        var result = new ServiceResult();
        result._errors.AddRange(errors.Where(error => !string.IsNullOrWhiteSpace(error)));
        return result;
    }
}
