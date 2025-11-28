using System.Security.Cryptography;
using System.Text;

namespace HMACDemo.Client.Services;

public class HmacSigningService
{
    public string ComputeSignature(string payload, string secretKey)
    {
        var keyBytes = Encoding.UTF8.GetBytes(secretKey);
        var payloadBytes = Encoding.UTF8.GetBytes(payload);

        using var hmac = new HMACSHA256(keyBytes);
        var hashBytes = hmac.ComputeHash(payloadBytes);
        
        return Convert.ToBase64String(hashBytes);
    }
}
