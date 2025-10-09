namespace Backend.Models;

public class ErrorResponse
{
    public string Message { get; set; }
    public string? Details { get; set; }
    public string? StackTrace { get; set; }

    public ErrorResponse(string message, string? details = null, string? stackTrace = null)
    {
        Message = message;
        Details = details;
        StackTrace = stackTrace;
    }
}