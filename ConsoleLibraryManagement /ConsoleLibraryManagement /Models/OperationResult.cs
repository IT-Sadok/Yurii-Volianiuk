namespace ConsoleLibraryManagement.Models;


public sealed class OperationResult
{
    public bool IsSuccess { get; }
    public string Message { get; }

    private OperationResult(bool isSuccess, string message)
    {
        IsSuccess = isSuccess;
        Message = message;
    }
    
    public static OperationResult Ok(string message)
    {
        return new OperationResult(true, message);
    }

    public static OperationResult Fail(string message)
    {
        return new OperationResult(false, message);
    }
}