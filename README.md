# HMAC Webhook Demo

This solution demonstrates HMAC-SHA256 authentication for webhook endpoints in ASP.NET Core.

## Projects

### HMACDemo (API Server)
- **WebhookController**: Endpoint that receives webhooks with HMAC authentication
- **HmacAuthenticationAttribute**: Action filter that validates HMAC signatures
- **HmacValidationService**: Service for computing and validating HMAC signatures

### HMACDemo.Client (Console Client)
- **HmacSigningService**: Service for signing requests with HMAC
- **Program**: Demo client that sends authenticated webhook requests

## How It Works

### Authentication Flow

1. **Client creates a request**:
   - Generates a Unix timestamp
   - Creates payload: `timestamp + JSON body`
   - Computes HMAC-SHA256 signature using shared secret key
   - Adds headers: `X-HMAC-Signature` and `X-HMAC-Timestamp`

2. **Server validates the request**:
   - Reads signature and timestamp from headers
   - Validates timestamp (prevents replay attacks - 5 min window)
   - Reconstructs the same payload: `timestamp + request body`
   - Computes expected signature
   - Uses constant-time comparison to prevent timing attacks
   - Returns 401 if invalid, proceeds if valid

## Running the Demo

### Step 1: Start the API Server
```bash
cd HMACDemo
dotnet run
```

The API will start on `https://localhost:7147` (or similar).

### Step 2: Update Client Configuration (if needed)
In `HMACDemo.Client/Program.cs`, update the `webhookUrl` if your port is different:
```csharp
const string webhookUrl = "https://localhost:YOUR_PORT/webhook";
```

### Step 3: Run the Client
```bash
cd HMACDemo.Client
dotnet run
```

The client will send a signed webhook request and display the response.

## Configuration

The shared secret key is configured in `appsettings.json`:
```json
{
  "HmacSettings": {
    "SecretKey": "MySecretKey123!@#SuperSecure"
  }
}
```

?? **Important**: In production, use environment variables or Azure Key Vault for secrets!

## Endpoints

### POST /webhook
Protected endpoint that requires HMAC authentication.

**Required Headers:**
- `X-HMAC-Signature`: Base64-encoded HMAC-SHA256 signature
- `X-HMAC-Timestamp`: Unix timestamp (seconds)

**Request Body:**
```json
{
  "eventType": "user.created",
  "data": "John Doe signed up",
  "metadata": {
    "userId": 12345
  }
}
```

### GET /webhook
Unprotected endpoint that returns API information.

## Security Features

- ? HMAC-SHA256 for request authentication
- ? Timestamp validation (5-minute window)
- ? Replay attack prevention
- ? Constant-time signature comparison (timing attack prevention)
- ? Request body buffering for signature validation

## Testing with cURL

```bash
# Generate signature using the same logic
TIMESTAMP=$(date +%s)
BODY='{"eventType":"test","data":"test data"}'
PAYLOAD="${TIMESTAMP}${BODY}"

# Compute HMAC (example with OpenSSL)
SIGNATURE=$(echo -n "$PAYLOAD" | openssl dgst -sha256 -hmac "MySecretKey123!@#SuperSecure" -binary | base64)

# Send request
curl -X POST https://localhost:7147/webhook \
  -H "Content-Type: application/json" \
  -H "X-HMAC-Signature: $SIGNATURE" \
  -H "X-HMAC-Timestamp: $TIMESTAMP" \
  -d "$BODY" \
  --insecure
```
