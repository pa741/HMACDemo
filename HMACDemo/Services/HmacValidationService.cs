using System.Security.Cryptography;
using System.Text;

namespace HMACDemo.Services;

public interface IHmacValidationService
{
    bool ValidateSignature(string payload, string signature, string secretKey);
    string ComputeSignature(string payload, string secretKey);
}

public class HmacValidationService : IHmacValidationService
{
    public bool ValidateSignature(string payload, string signature, string secretKey)
    {
        if (string.IsNullOrEmpty(payload) || string.IsNullOrEmpty(signature) || string.IsNullOrEmpty(secretKey))
        {
            return false;
        }

        var computedSignature = ComputeSignature(payload, secretKey);
        
        return computedSignature == signature;
    }

    public string ComputeSignature(string payload, string secretKey)
    {
        var keyBytes = Encoding.UTF8.GetBytes(secretKey);
        var payloadBytes = Encoding.UTF8.GetBytes(payload);

        using var hmac = new HMACSHA256(keyBytes);
        var hashBytes = hmac.ComputeHash(payloadBytes);
        
        return Convert.ToBase64String(hashBytes);
    }
}
