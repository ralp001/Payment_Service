using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Payment.Application.Common.Interfaces;

namespace Payment.Infrastructure.ExternalServices;

public class PaystackSecurity(IConfiguration config) : IPaystackSecurity
{
    public bool VerifySignature(string body, string signature)
    {
        // Get your Secret Key from appsettings.json
        var secretKey = config["Paystack:SecretKey"];
        if (string.IsNullOrEmpty(secretKey)) return false;

        var keyBytes = Encoding.UTF8.GetBytes(secretKey);
        var bodyBytes = Encoding.UTF8.GetBytes(body);

        using var hmac = new HMACSHA512(keyBytes);
        var hashBytes = hmac.ComputeHash(bodyBytes);

        // Convert hash to hexadecimal string
        var hash = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();

        return hash == signature;
    }
}