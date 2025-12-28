namespace Payment.Application.Common.Interfaces;

public interface IPaystackSecurity
{
    bool VerifySignature(string body, string signature);
}