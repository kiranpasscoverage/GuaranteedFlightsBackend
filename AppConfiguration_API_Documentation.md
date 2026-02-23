# AppConfiguration API Documentation

## Overview
The AppConfiguration API provides endpoints to manage application settings stored in the database. This allows for dynamic configuration management without requiring application restarts.

## Base URL
```
/api/AppConfiguration
```

## Authentication
All endpoints require JWT Bearer token authentication with appropriate roles:
- **Admin**: Full access to all operations
- **Supervisor**: Read-only access to configuration data

## Endpoints

### 1. Get All App Configurations
**GET** `/api/AppConfiguration/GetAllAppConfigurations`

**Authorization:** Admin, Supervisor

**Response:**
```json
{
  "data": [
    {
      "id": "guid",
      "section": "Email",
      "key": "SmtpServer",
      "value": "smtp.gmail.com",
      "isActive": true
    }
  ],
  "status": "Success",
  "statusCode": 200,
  "message": "App configurations fetched successfully"
}
```

### 2. Get App Configuration by ID
**GET** `/api/AppConfiguration/GetAppConfigurationById/{id}`

**Authorization:** Admin, Supervisor

**Parameters:**
- `id` (Guid): Configuration ID

**Response:**
```json
{
  "data": {
    "id": "guid",
    "section": "Email",
    "key": "SmtpServer",
    "value": "smtp.gmail.com",
    "isActive": true
  },
  "status": "Success",
  "statusCode": 200,
  "message": "App configuration fetched successfully by given Id"
}
```

### 3. Get App Configurations by Section
**GET** `/api/AppConfiguration/GetAppConfigurationsBySection/{section}`

**Authorization:** Admin, Supervisor

**Parameters:**
- `section` (string): Configuration section name

**Response:**
```json
{
  "data": [
    {
      "id": "guid",
      "section": "Email",
      "key": "SmtpServer",
      "value": "smtp.gmail.com",
      "isActive": true
    }
  ],
  "status": "Success",
  "statusCode": 200,
  "message": "App configurations fetched successfully for the given section"
}
```

### 4. Get App Configuration by Key
**GET** `/api/AppConfiguration/GetAppConfigurationByKey/{key}`

**Authorization:** Admin, Supervisor

**Parameters:**
- `key` (string): Configuration key name

**Response:**
```json
{
  "data": {
    "id": "guid",
    "section": "Email",
    "key": "SmtpServer",
    "value": "smtp.gmail.com",
    "isActive": true
  },
  "status": "Success",
  "statusCode": 200,
  "message": "App configuration fetched successfully for the given key"
}
```

### 5. Create App Configuration
**POST** `/api/AppConfiguration/CreateAppConfiguration`

**Authorization:** Admin

**Request Body:**
```json
{
  "section": "Email",
  "key": "SmtpServer",
  "value": "smtp.gmail.com",
  "isActive": true
}
```

**Response:**
```json
{
  "data": {
    "id": "guid",
    "section": "Email",
    "key": "SmtpServer",
    "value": "smtp.gmail.com",
    "isActive": true
  },
  "status": "Success",
  "statusCode": 201,
  "message": "App configuration created successfully"
}
```

### 6. Update App Configuration
**PUT** `/api/AppConfiguration/UpdateAppConfiguration/{id}`

**Authorization:** Admin

**Parameters:**
- `id` (Guid): Configuration ID

**Request Body:**
```json
{
  "section": "Email",
  "key": "SmtpServer",
  "value": "smtp.outlook.com",
  "isActive": true
}
```

**Response:**
```json
{
  "data": {
    "id": "guid",
    "section": "Email",
    "key": "SmtpServer",
    "value": "smtp.outlook.com",
    "isActive": true
  },
  "status": "Success",
  "statusCode": 200,
  "message": "App configuration updated successfully"
}
```

### 7. Delete App Configuration
**DELETE** `/api/AppConfiguration/DeleteAppConfiguration/{id}`

**Authorization:** Admin

**Parameters:**
- `id` (Guid): Configuration ID

**Response:**
```json
{
  "status": "Success",
  "statusCode": 200,
  "message": "App configuration deleted successfully"
}
```

## Data Model

### AppConfigurationDTO
```csharp
public class AppConfigurationDTO
{
    public Guid Id { get; set; }
    public string Section { get; set; }
    public string Key { get; set; }
    public string Value { get; set; }
    public bool IsActive { get; set; }
}
```

## Usage Examples

### Example 1: Email Configuration
```json
{
  "section": "Email",
  "key": "SmtpServer",
  "value": "smtp.gmail.com",
  "isActive": true
}
```

### Example 2: Database Configuration
```json
{
  "section": "Database",
  "key": "ConnectionTimeout",
  "value": "30",
  "isActive": true
}
```

### Example 3: API Configuration
```json
{
  "section": "API",
  "key": "MaxRetryAttempts",
  "value": "3",
  "isActive": true
}
```

## Error Responses

### 400 Bad Request
```json
{
  "status": "Error",
  "statusCode": 400,
  "message": "Invalid model state",
  "data": ["Validation errors"]
}
```

### 404 Not Found
```json
{
  "status": "Error",
  "statusCode": 404,
  "message": "No app configuration found with the given id"
}
```

### 500 Internal Server Error
```json
{
  "status": "Error",
  "statusCode": 500,
  "message": "Internal server error."
}
```

## Notes
- All timestamps are in UTC
- The `Id` field is auto-generated when creating new configurations
- Only active configurations (`IsActive = true`) are returned by section and key queries
- The API follows RESTful conventions and returns consistent response formats 