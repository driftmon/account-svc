# Account Service (account-svc)

A .NET 10 REST API for managing user accounts, featuring Passkey/SSO authentication and Role-Based Access Control (RBAC).

## Solution Architecture

The following diagram illustrates the request flow and architecture of the solution:

```mermaid
graph TD
    Client([Client App / Browser])
    
    subgraph "account-svc (.NET 10)"
        direction TB
        AuthN[Authentication Middleware<br/>(Passkey / SSO)]
        AuthZ[Authorization Middleware<br/>(RBAC / Privileges)]
        API[Minimal API Endpoints<br/>/accounts/{id}]
        Service[Account Service Logic]
        
    end
    
    Db[(Database)]
    IdP(Identity Provider<br/>Auth0 / Azure AD)

    Client -->|HTTPS Request| AuthN
    AuthN <-->|Validate Token/Key| IdP
    AuthN -->|Authenticated Principal| AuthZ
    AuthZ -->|Authorized| API
    AuthZ --x|403 Forbidden| Client
    AuthN --x|401 Unauthorized| Client
    
    API -->|DTO| Service
    Service -->|CRUD Operations| Db
    Db -->|Data| Service
    Service -->|Domain Model| API
    API -->|JSON Response| Client
```

## Features

- **.NET 10 Framework**: Utilizing the latest performance improvements and features.
- **Minimal APIs**: Lightweight and fast HTTP endpoints.
- **Security**:
  - **Authentication**: Supports Passkeys and Single Sign-On (SSO).
  - **Authorization**: Granular control using User Privileges and Roles.
- **Data Access**: (Planned) Entity Framework Core with modern database support.
