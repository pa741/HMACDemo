using System.Text;
using System.Text.Json;
using HMACDemo.Client.Services;

Console.WriteLine("=== HMAC Webhook Client ===\n");
Thread.Sleep(TimeSpan.FromSeconds(10));
const string webhookUrl = "http://localhost:5233/webhook";
const string secretKey = "secretkey434343";



var payload = new
{
    EventType = "user.created",
    Data = "Test user signed up",
    Metadata = new Dictionary<string, object>
    {
        { "userId", 12345 },
        { "timestamp", DateTime.UtcNow }
    }
};
#region Serialize Payload
var jsonOptions = new JsonSerializerOptions
{
    PropertyNamingPolicy = null
};
var jsonBody = JsonSerializer.Serialize(payload, jsonOptions);
#endregion

Console.WriteLine($"Payload: {jsonBody}\n");

// Create HMAC signing service
var hmacService = new HmacSigningService();
var signature = hmacService.ComputeSignature(jsonBody, secretKey);

Console.WriteLine("=== Client-Side HMAC Calculation ===");
Console.WriteLine($"JSON Body: {jsonBody}");
Console.WriteLine($"Secret Key: {secretKey}");
Console.WriteLine($"Computed Signature: {signature}\n");


#region disable self-signed certificate validation
var handler = new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
};
#endregion


using var client = new HttpClient(handler);

var request = new HttpRequestMessage(HttpMethod.Post, webhookUrl)
{
    Content = new StringContent(jsonBody, Encoding.UTF8, "application/json")
};

// Add HMAC signature header
request.Headers.Add("X-HMAC-Signature", signature);

Console.WriteLine("Sending webhook request...\n");

try
{
    var response = await client.SendAsync(request);
    var responseContent = await response.Content.ReadAsStringAsync();

    Console.WriteLine($"Status Code: {(int)response.StatusCode} {response.StatusCode}");
    Console.WriteLine($"Response: {responseContent}\n");

    if (response.IsSuccessStatusCode)
    {
        Console.WriteLine("Webhook sent successfully!");
    }
    else
    {
        Console.WriteLine("Webhook failed!");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
