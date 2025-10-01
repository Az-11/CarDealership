# Car Dealership API

## Overview

A comprehensive car dealership management system built with .NET 9 ASP.NET Core Web API. The system provides role-based access control with Admin and Customer roles, secure authentication using JWT tokens, and OTP verification for sensitive operations. The application manages vehicle inventory and implements a purchase request workflow that requires admin approval. The system comes pre-populated with sample data including an admin user and vehicle inventory.

## User Preferences

Preferred communication style: Simple, everyday language.

## System Architecture

### Backend Framework
- **Technology**: .NET 9 ASP.NET Core Web API
- **Rationale**: Modern, cross-platform framework with built-in dependency injection, middleware pipeline, and excellent performance
- **Design Pattern**: RESTful API architecture with controller-based routing

### Authentication & Authorization
- **JWT Bearer Authentication**: Stateless token-based authentication for API endpoints
  - Token configuration stored in `appsettings.json` with symmetric key signing
  - Tokens include user identity and role claims for authorization
- **Password Security**: BCrypt.Net-Next (v4.0.3) for password hashing with salt
  - Provides protection against rainbow table and brute force attacks
- **OTP Verification**: Two-factor authentication for critical operations (registration, login, purchase, vehicle updates)
  - Adds additional security layer for sensitive actions
  - OTPs are 6-digit codes valid for 5 minutes
  - Displayed in console logs (simulated delivery)
- **Role-Based Access Control**: Two-tier authorization system
  - Admin role: Full CRUD operations on vehicles, approval of purchase requests
  - Customer role: View vehicles, submit purchase requests
  - Implemented using ASP.NET Core authorization policies

### Data Storage
- **Database**: Entity Framework Core with In-Memory Database Provider (v9.0.9)
  - **Rationale**: Simplified development and testing without external database dependencies
  - **Trade-off**: Data is not persisted between application restarts; suitable for development/demo purposes
  - **Production Consideration**: Should be replaced with a persistent database (SQL Server, PostgreSQL) for production use
- **ORM**: Entity Framework Core for object-relational mapping
  - Provides abstraction over database operations
  - Enables easy migration to different database providers

### Data Models
The system manages four core entities:
- **User**: Authentication and authorization with username, email, hashed password, role
- **Vehicle**: Inventory management with make, model, year, price, color, VIN, mileage, and availability status
- **Sale**: Purchase transaction records linking users to vehicles with approval status and timestamps
- **OTP**: One-time password storage for verification with identifier, code, purpose, expiration, and usage tracking

### API Documentation
- **Swagger/OpenAPI**: Interactive API documentation and testing interface
  - Swashbuckle.AspNetCore (v9.0.5) for automatic API documentation generation
  - Swagger UI served at application root for easy endpoint testing
  - Provides request/response schemas and example payloads
  - JWT Bearer authentication support in Swagger UI

### Configuration Management
- **Application Settings**: Hierarchical configuration system
  - Base configuration in `appsettings.json`
  - Environment-specific overrides in `appsettings.Development.json`
  - JWT configuration (key, issuer, audience) stored in application settings
  - **Security Note**: JWT key should be moved to environment variables or secure key vault in production

### Deployment Configuration
- **Runtime**: .NET 9.0 runtime with ASP.NET Core App framework
- **Hosting**: Configured for HTTP on port 5000 (0.0.0.0 binding for container compatibility)
- **Environment**: Development environment with detailed logging enabled
- **Workflow**: API Server configured to run on port 5000 with webview output

## External Dependencies

### NuGet Packages
- **BCrypt.Net-Next** (4.0.3): Password hashing and verification with salt
- **Microsoft.AspNetCore.Authentication.JwtBearer** (9.0.9): JWT token authentication middleware
- **Microsoft.EntityFrameworkCore.InMemory** (9.0.9): In-memory database provider for EF Core
- **Swashbuckle.AspNetCore** (9.0.5): Swagger/OpenAPI documentation UI and generation
- **Microsoft.AspNetCore.OpenApi** (9.0.7): OpenAPI specification generation

### Transitive Dependencies
- **Microsoft.IdentityModel.*** packages: JWT token validation and OpenID Connect protocol support
- **Microsoft.Extensions.*** packages: Dependency injection, logging, caching, and configuration abstractions
- **Microsoft.OpenApi**: OpenAPI specification object model

### No External Services
The application currently runs completely self-contained with no external API integrations, email services (OTP is simulated), or third-party authentication providers. All data storage is in-memory.

## Project Structure

### Controllers
- **AuthController**: Handles user registration and login with OTP verification
- **AdminController**: Manages admin operations (add/update vehicles, view customers, process sales)
- **VehiclesController**: Provides vehicle browsing and details for authenticated users
- **SalesController**: Handles customer purchase requests and purchase history

### Services
- **OTPService**: Generates, validates, and manages OTP codes with expiration
- **JwtService**: Generates JWT tokens for authenticated users

### Data Transfer Objects (DTOs)
- **RegisterRequest**: User registration data
- **VerifyRegistrationRequest**: Registration OTP verification with credentials
- **LoginRequest**: User login credentials
- **VerifyOTPRequest**: Generic OTP verification
- **VerifyUpdateVehicleRequest**: Vehicle update with OTP verification
- **PurchaseRequest**: Vehicle purchase request
- **UpdateVehicleRequest**: Vehicle update data
- **AuthResponse**: Authentication response with JWT token

### Data Layer
- **AppDbContext**: Entity Framework Core database context with seed data
  - Pre-populated with 1 admin user and 12 sample vehicles
  - Configured for in-memory database

## API Workflow

### Registration Flow
1. POST `/api/auth/register` - Submit registration data
2. Receive OTP in console (simulated delivery)
3. POST `/api/auth/register/verify` - Verify OTP with credentials in request body
4. Receive JWT token for subsequent requests

### Login Flow
1. POST `/api/auth/login` - Submit credentials
2. Receive OTP in console (simulated delivery)
3. POST `/api/auth/login/verify` - Verify OTP
4. Receive JWT token for subsequent requests

### Purchase Flow (Customer)
1. GET `/api/vehicles` - Browse available vehicles
2. POST `/api/sales/purchase` - Initiate purchase request
3. Receive OTP in console (simulated delivery)
4. POST `/api/sales/purchase/verify` - Verify OTP
5. Purchase request created with "Pending" status
6. Vehicle status changes to "Reserved"

### Sale Approval Flow (Admin)
1. GET `/api/admin/sales/pending` - View pending purchase requests
2. POST `/api/admin/sales/process` - Approve sale by VehicleId
3. Sale status changes to "Completed"
4. Vehicle status changes to "Sold"

### Vehicle Update Flow (Admin)
1. PUT `/api/admin/vehicles/{id}` - Initiate update request
2. Receive OTP in console (simulated delivery)
3. PUT `/api/admin/vehicles/{id}/verify` - Verify OTP with update data
4. Vehicle updated successfully

## Security Features

### Implemented
- Password hashing with BCrypt (salt automatically generated)
- JWT token-based authentication with expiration (24 hours)
- Role-based authorization enforced at controller level
- OTP verification for critical operations (Register, Login, Purchase, Update Vehicle)
- All sensitive data transmitted in request body (no credentials in query strings or URLs)
- Input validation and error handling with appropriate HTTP status codes
- Secure error messages that don't expose sensitive information

### Best Practices Applied
- Credentials never exposed in URLs, query parameters, or logs
- DTOs used for API requests to separate concerns
- Dependency injection for service management
- Async/await pattern for database operations
- Try-catch blocks for error handling
- Logging for debugging and audit trails

## Pre-populated Data

### Admin Account
- Email: admin@dealership.com
- Password: Admin123!
- Role: Admin

### Sample Vehicles (12 total)
1. 2023 Toyota Camry - $28,500 (Silver, 5,000 miles)
2. 2024 Honda Civic - $25,000 (Blue, 1,000 miles)
3. 2023 Ford F-150 - $42,000 (Black, 8,000 miles)
4. 2023 Chevrolet Malibu - $27,000 (White, 6,500 miles)
5. 2024 Tesla Model 3 - $45,000 (Red, 500 miles)
6. 2023 BMW X5 - $62,000 (Gray, 12,000 miles)
7. 2024 Mercedes C-Class - $48,000 (Black, 2,000 miles)
8. 2023 Audi A4 - $43,000 (Silver, 7,500 miles)
9. 2023 Nissan Altima - $26,000 (Blue, 9,000 miles)
10. 2024 Hyundai Sonata - $29,000 (White, 3,000 miles)
11. 2023 Mazda CX-5 - $32,000 (Red, 4,500 miles)
12. 2023 Volkswagen Passat - $30,000 (Gray, 5,500 miles)

## Recent Changes (October 1, 2025)

### Initial Implementation
- Created complete .NET 9 Web API project structure
- Implemented all data models, controllers, services, and DTOs
- Configured JWT authentication and OTP verification
- Set up Swagger/OpenAPI documentation
- Created comprehensive README

### Critical Bug Fixes Applied
1. **Vehicle Update Endpoint**: Fixed to accept DTO in request body instead of query parameters (complex types cannot be bound from query string)
2. **Registration Verification**: Fixed security vulnerability where password was exposed in query string; now all credentials are sent securely in request body
3. **Sale Processing**: Fixed lookup to find pending sales by VehicleId instead of incorrectly using sale Id

### Security Enhancements
- Added null check guard for vehicle update data to prevent null reference errors
- Ensured all sensitive data (passwords, credentials) transmitted only in request body
- Verified no credentials exposed in URLs, query parameters, or server logs
