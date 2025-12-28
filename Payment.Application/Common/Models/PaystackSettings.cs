namespace Payment.Application.Common.Models;

public class PaystackSettings
{
    public required string SecretKey { get; set; }
    public required string BaseUrl { get; set; }
}