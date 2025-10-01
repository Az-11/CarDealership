# Car Dealership API

A comprehensive car dealership management system built with .NET 9 API, featuring role-based access control and OTP authentication.

## Features

- User registration and authentication with JWT tokens
- OTP verification for secure operations (Register, Login, Purchase, Update Vehicle)
- Role-based authorization (Admin/Customer)
- Vehicle inventory management
- Purchase request workflow with admin approval
- Complete CRUD operations for vehicles and sales

## Tech Stack

- .NET 9 ASP.NET Core Web API
- Entity Framework Core (In-Memory Database)
- JWT Bearer Authentication
- BCrypt for password hashing
- Swagger/OpenAPI documentation

## Quick Start

### Prerequisites

- .NET 9 SDK

### Running the API

1. The API is already configured and running
2. Access the Swagger UI at the root URL (default: http://localhost:5000)
3. Use the interactive Swagger documentation to test all endpoints

The database is pre-populated with:
- 1 Admin user (email: admin@dealership.com, password: Admin123!)
- 12 sample vehicles

## API Endpoints

### Authentication

#### 1. Register User
- **POST** `/api/auth/register`
- Creates a new user account and sends OTP
- Request body:
```json
{
  "username": "john_doe",
  "email": "john@example.com",
  "password": "Password123!",
  "role": "Customer"
}
```

#### 2. Verify Registration
- **POST** `/api/auth/register/verify`
- Completes registration with OTP verification
- Request body:
```json
{
  "email": "john@example.com",
  "otpCode": "123456",
  "username": "john_doe",
  "password": "Password123!",
  "role": "Customer"
}
```

#### 3. Login
- **POST** `/api/auth/login`
- Authenticates user and sends OTP
- Request body:
```json
{
  "email": "admin@dealership.com",
  "password": "Admin123!"
}
```

#### 4. Verify Login
- **POST** `/api/auth/login/verify`
- Completes login with OTP verification
- Request body:
```json
{
  "identifier": "admin@dealership.com",
  "otpCode": "123456",
  "purpose": "Login"
}
```
- Response includes JWT token for subsequent requests

### Vehicles (Authenticated Users)

#### 5. Browse Vehicles
- **GET** `/api/vehicles`
- Lists all vehicles with optional filtering
- Query parameters: `make`, `model`, `minYear`, `maxYear`, `minPrice`, `maxPrice`, `status`
- Requires: JWT token

#### 6. Get Vehicle Details
- **GET** `/api/vehicles/{id}`
- Retrieves detailed information about a specific vehicle
- Requires: JWT token

### Admin Operations (Admin Role Required)

#### 7. Add Vehicle
- **POST** `/api/admin/vehicles`
- Adds a new vehicle to inventory
- Request body:
```json
{
  "make": "Toyota",
  "model": "Corolla",
  "year": 2024,
  "price": 25000,
  "color": "Blue",
  "vin": "UNIQUE_VIN_12345",
  "mileage": 0,
  "status": "Available"
}
```

#### 8. Update Vehicle (OTP Protected)
- **PUT** `/api/admin/vehicles/{id}`
- Initiates vehicle update and sends OTP
- **PUT** `/api/admin/vehicles/{id}/verify`
- Completes vehicle update with OTP verification
- Request body:
```json
{
  "identifier": "admin@dealership.com",
  "otpCode": "123456",
  "vehicleData": {
    "make": "Toyota",
    "model": "Camry Updated",
    "year": 2024,
    "price": 30000,
    "color": "Red",
    "mileage": 5000,
    "status": "Available"
  }
}
```

#### 9. View All Customers
- **GET** `/api/admin/customers`
- Lists all registered customers with purchase statistics

#### 10. View Pending Sales
- **GET** `/api/admin/sales/pending`
- Lists all pending purchase requests

#### 11. Process Sale
- **POST** `/api/admin/sales/process`
- Approves a pending purchase request
- Request body:
```json
{
  "vehicleId": 1
}
```

### Customer Operations (Customer Role Required)

#### 12. Purchase Request (OTP Protected)
- **POST** `/api/sales/purchase`
- Initiates a vehicle purchase and sends OTP
- Request body:
```json
{
  "vehicleId": 1
}
```

#### 13. Verify Purchase
- **POST** `/api/sales/purchase/verify?vehicleId=1`
- Completes purchase with OTP verification
- Request body:
```json
{
  "identifier": "customer@example.com",
  "otpCode": "123456",
  "purpose": "Purchase_1"
}
```

#### 14. View Purchase History
- **GET** `/api/sales/history`
- Retrieves customer's purchase history

## OTP Flow

The following operations require OTP verification:
1. **Register** - OTP sent to email during registration
2. **Login** - OTP sent to email during login
3. **Purchase Request** - OTP sent to customer's email
4. **Update Vehicle** - OTP sent to admin's email

### OTP Details
- OTPs are 6-digit codes
- Valid for 5 minutes
- Displayed in console logs (simulated delivery)
- Single-use only

## Authentication & Authorization

1. **JWT Tokens**: After successful login (with OTP verification), you receive a JWT token
2. **Using Tokens**: Include in request headers: `Authorization: Bearer {your-token}`
3. **Roles**: 
   - Admin: Full access to all operations
   - Customer: Can browse vehicles, make purchases, view purchase history

## Using Swagger UI

1. Navigate to the root URL to access Swagger UI
2. Test the login flow:
   - Call `/api/auth/login` with admin credentials
   - Check console for OTP code
   - Call `/api/auth/login/verify` with the OTP
   - Copy the JWT token from the response
3. Click "Authorize" button in Swagger UI
4. Enter: `Bearer {your-token}` (replace {your-token} with actual token)
5. Now you can test all protected endpoints

## Design Decisions

1. **In-Memory Database**: Used for simplicity and demo purposes. In production, would use SQL Server or PostgreSQL.

2. **OTP Console Output**: OTPs are printed to console to simulate SMS/email delivery. In production, would integrate with Twilio/SendGrid.

3. **Password Hashing**: BCrypt is used for secure password storage with automatic salt generation.

4. **JWT Configuration**: Tokens valid for 24 hours. Configured in appsettings.json.

5. **Two-Step Authentication**: Critical operations (Register, Login, Purchase, Update Vehicle) require OTP verification for enhanced security.

6. **Purchase Workflow**: 
   - Customer initiates purchase (with OTP)
   - Vehicle status changes to "Reserved"
   - Admin reviews and approves
   - Vehicle status changes to "Sold"

7. **Error Handling**: All endpoints include try-catch blocks with appropriate HTTP status codes and error messages.

8. **Validation**: Basic input validation is performed. Email uniqueness is enforced at database level.

## Pre-populated Data

### Admin Account
- Email: admin@dealership.com
- Password: Admin123!
- Role: Admin

### Sample Vehicles (12 total)
1. 2023 Toyota Camry - $28,500
2. 2024 Honda Civic - $25,000
3. 2023 Ford F-150 - $42,000
4. 2023 Chevrolet Malibu - $27,000
5. 2024 Tesla Model 3 - $45,000
6. 2023 BMW X5 - $62,000
7. 2024 Mercedes C-Class - $48,000
8. 2023 Audi A4 - $43,000
9. 2023 Nissan Altima - $26,000
10. 2024 Hyundai Sonata - $29,000
11. 2023 Mazda CX-5 - $32,000
12. 2023 Volkswagen Passat - $30,000

## Testing Workflow Example

### As Admin:
1. Login as admin → Get OTP from console → Verify login → Get JWT token
2. Add a new vehicle
3. View all customers
4. View pending sales
5. Process/approve a sale

### As Customer:
1. Register new account → Get OTP → Verify registration → Get JWT token
2. Browse available vehicles
3. View vehicle details
4. Initiate purchase → Get OTP → Verify purchase
5. View purchase history

## Security Features

- Password hashing with BCrypt
- JWT token-based authentication
- Role-based authorization
- OTP verification for critical operations
- Input validation and sanitization
- Secure error messages (no sensitive data exposure)

## Configuration

Key settings in `appsettings.json`:
```json
{
  "Jwt": {
    "Key": "SuperSecretKeyForCarDealershipAPI12345!@#$%",
    "Issuer": "CarDealershipAPI",
    "Audience": "CarDealershipAPIUsers"
  }
}
```

## API Response Format

### Success Response
```json
{
  "message": "Operation successful",
  "data": { ... }
}
```

### Error Response
```json
{
  "message": "Error description"
}
```

## Notes

- All timestamps are in UTC
- OTP codes are logged to console for demo purposes
- Vehicle VINs must be unique
- Email addresses must be unique
- Prices are stored as decimal values
