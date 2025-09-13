# Exchange Hybrid API Sample

A .NET 8 Web API demonstrating Exchange hybrid automation capabilities, designed for Exchange 2019 and Exchange Online environments.

## Overview

This API showcases two key hybrid-relevant capabilities:

1. **Graph-first operation (EXO side)**: Set user's Out of Office (automatic replies) using Microsoft Graph with app-only authentication
2. **Runbook orchestration (hybrid/on-prem side)**: Enqueue signed PowerShell runbooks for Exchange Management Shell operations

Both demonstrate secure patterns, idempotence, and clear separation of concerns.

## Features

- **Microsoft Graph Integration**: Secure app-only authentication for Exchange Online operations
- **PowerShell Runbook Queue**: Background processing of Exchange Management Shell scripts
- **Health Check Endpoint**: Simple monitoring and status verification
- **Swagger/OpenAPI Documentation**: Interactive API documentation for testing
- **Configuration-Based**: Externalized settings for different environments

## API Endpoints

### GET /api/hybrid/health
Returns API health status and current time.

```json
{
  "status": "healthy",
  "timeUtc": "2025-09-13T16:39:04.5088946Z"
}
```

### POST /api/hybrid/oof
Sets Out of Office automatic replies for a user via Microsoft Graph.

**Request:**
```json
{
  "userPrincipalName": "john.doe@company.com",
  "message": "I am currently out of office.",
  "startUtc": "2025-09-15T00:00:00Z",
  "endUtc": "2025-09-20T00:00:00Z"
}
```

**Response:**
```json
{
  "status": "ok",
  "user": "john.doe@company.com"
}
```

### POST /api/hybrid/remote-mailbox/baseline
Enqueues a PowerShell runbook to configure remote mailbox settings.

**Request:**
```json
{
  "identity": "john.doe@company.com",
  "primarySmtpAddress": "john.doe@company.com",
  "remoteRoutingAddress": "john.doe@company.onmicrosoft.com",
  "enableEmailAddressPolicy": true,
  "retentionPolicy": "Default MRM Policy"
}
```

**Response:**
```json
{
  "status": "queued",
  "job": "EnableRemoteMailbox"
}
```

## Configuration

### Microsoft Graph Settings
Update `appsettings.json` with your Azure AD application details:

```json
{
  "Graph": {
    "TenantId": "your-tenant-id-here",
    "ClientId": "your-client-id-here",
    "ClientSecret": "your-client-secret-here",
    "Scopes": [ "https://graph.microsoft.com/.default" ]
  }
}
```

### Runbook Settings
Configure PowerShell execution parameters:

```json
{
  "Runbooks": {
    "PwshPath": "powershell.exe",
    "ExecutionPolicy": "Bypass",
    "ScriptPath_EnableRemoteMailbox": "C:\\Scripts\\Set-RemoteMailboxBaseline.ps1",
    "Proxy": "",
    "SqlConnectionString": ""
  }
}
```

## Prerequisites

- .NET 8 SDK
- Azure AD application registration with Microsoft Graph permissions
- PowerShell with Exchange Management Shell (for on-premises operations)
- Exchange hybrid environment (Exchange 2019 + Exchange Online)

## Required Azure AD Permissions

The registered application needs the following Microsoft Graph permissions:
- `MailboxSettings.ReadWrite` (Application permission)
- `User.ReadWrite.All` (Application permission)

## Running the Application

1. **Clone and build:**
   ```bash
   git clone <repository-url>
   cd ExchangeHybridApiSample
   dotnet build
   ```

2. **Update configuration:**
   - Edit `appsettings.json` with your Azure AD app details
   - Ensure PowerShell script paths are correct

3. **Run the API:**
   ```bash
   dotnet run
   ```

4. **Access Swagger UI:**
   - Navigate to `https://localhost:7001/swagger` (or your configured port)
   - Test endpoints interactively

## Architecture

### Services
- **GraphMailboxService**: Handles Microsoft Graph API calls for Exchange Online
- **IRunbookQueue**: In-memory queue for PowerShell script execution
- **RunbookWorker**: Background service that processes queued scripts

### Security
- App-only authentication using Azure AD client credentials
- Proper parameter sanitization for PowerShell execution
- Configuration externalization to prevent secrets in code

### Design Patterns
- Dependency injection for service registration
- Options pattern for configuration binding
- Background services for asynchronous processing
- Record types for immutable request/response models

## Sample PowerShell Script

The included `Set-RemoteMailboxBaseline.ps1` demonstrates:
- Parameter validation and binding
- Simulated Exchange Management Shell commands
- Proper logging and error handling
- Exit code management

In production, this would:
1. Import Exchange Management Shell
2. Connect to Exchange Server
3. Execute actual Exchange cmdlets
4. Update SQL database if needed

## Interview Readiness

This sample demonstrates proficiency in:

- **Exchange Hybrid Architecture**: Understanding of on-premises and cloud integration
- **Microsoft Graph API**: Modern approach to Office 365 automation
- **PowerShell Automation**: Traditional Exchange Management Shell operations
- **.NET 8 Web API**: Modern API development patterns
- **Security Best Practices**: App-only authentication and secure credential handling
- **Background Processing**: Asynchronous task execution with proper error handling
- **Configuration Management**: Environment-specific settings externalization

## Testing

Use the included test commands or Swagger UI to verify functionality:

```powershell
# Health check
Invoke-RestMethod -Uri 'http://localhost:5001/api/hybrid/health' -Method GET

# Remote mailbox baseline
$body = @{
    Identity="john.doe@company.com"
    PrimarySmtpAddress="john.doe@company.com"
    RemoteRoutingAddress="john.doe@company.onmicrosoft.com"
    EnableEmailAddressPolicy=$true
    RetentionPolicy="Default MRM Policy"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5001/api/hybrid/remote-mailbox/baseline" -Method POST -Body $body -ContentType "application/json"
```

## Next Steps for Production

1. **Add authentication middleware** (JWT, OAuth 2.0)
2. **Implement proper logging** (Serilog, Application Insights)
3. **Add persistent queue** (Azure Service Bus, SQL Server)
4. **Include unit tests** (xUnit, Moq)
5. **Add health checks** (ASP.NET Core Health Checks)
6. **Implement retry policies** (Polly)
7. **Add monitoring and telemetry** (OpenTelemetry)

## License

This is a sample project for demonstration purposes.