using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using HMACDemo.Services;
using System.Text;

namespace HMACDemo.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class HmacAuthenticationAttribute : Attribute, IAsyncAuthorizationFilter
{
    private const string SignatureHeaderName = "X-HMAC-Signature";

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var request = context.HttpContext.Request;
        var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<HmacAuthenticationAttribute>>();
        
        Console.WriteLine("\n=== SERVER: HMAC Validation Started ===");
        
        // Get signature from header
        if (!request.Headers.TryGetValue(SignatureHeaderName, out var signatureHeader))
        {
            Console.WriteLine("ERROR: Missing HMAC signature header");
            context.Result = new UnauthorizedObjectResult(new { error = "Missing HMAC signature header" });
            return;
        }

        // Enable buffering so the body can be read multiple times
        request.EnableBuffering();
        
        // Read request body
        string body;
        using (var reader = new StreamReader(
            request.Body,
            encoding: Encoding.UTF8,
            detectEncodingFromByteOrderMarks: false,
            bufferSize: 1024,
            leaveOpen: true))
        {
            body = await reader.ReadToEndAsync();
            // Reset the stream position so it can be read again by model binding
            request.Body.Position = 0;
        }

        Console.WriteLine($"  Body: {body}");
        Console.WriteLine($"  Received Signature: {signatureHeader}");

        // Get secret key from configuration
        var configuration = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
        string secretKey = configuration["HmacSettings:SecretKey"]!;

       
        Console.WriteLine($"  Secret Key: {secretKey}");

        // Validate signature
        var hmacService = context.HttpContext.RequestServices.GetRequiredService<IHmacValidationService>();
        var signature = signatureHeader.ToString();
        var computedSignature = hmacService.ComputeSignature(body, secretKey);

        Console.WriteLine($"  Computed Signature: {computedSignature}");
        Console.WriteLine($"  Signatures Match: {signature == computedSignature}");

        if (!hmacService.ValidateSignature(body, signature, secretKey))
        {
            Console.WriteLine("ERROR: Invalid HMAC signature\n");
            context.Result = new UnauthorizedObjectResult(new { error = "Invalid HMAC signature" });
            return;
        }

        Console.WriteLine("SUCCESS: HMAC signature validated\n");
        // Signature is valid, continue processing
    }
}
