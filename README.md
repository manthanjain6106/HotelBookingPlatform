# Hotel Booking Platform

A full-stack hotel booking platform built with **ASP.NET Core Web API, C#, Entity Framework Core, SQL Server, and Next.js**.

The project aims to provide a complete hotel reservation experience, including hotel and room management, room availability, online bookings, payments, and event hall reservations.

## Tech Stack

### Backend
- C#
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- SQL Server
- LINQ
- RESTful APIs
- Dependency Injection
- Data Transfer Objects (DTOs)

### Frontend (Planned)
- Next.js
- React
- TypeScript
- Tailwind CSS

### Integrations (Planned)
- Razorpay Payment Gateway
- Cloudinary for Image Storage

## Current Features

### Hotel Management
- Create new hotels
- Retrieve all hotels
- Retrieve hotel by ID
- Update hotel details
- Delete hotels
- Search hotels by city
- Filter active hotels

### Room Management
- Create rooms under hotels
- Retrieve all rooms
- Retrieve room by ID
- Update room details
- Delete rooms
- Retrieve rooms by hotel ID

### Room Search and Filtering
- Search available rooms by maximum price
- Filter rooms by guest capacity
- Combine price and capacity filters
- Optional search parameters

### Validation and Error Handling
- DTO-based request validation
- Duplicate room number prevention within the same hotel
- Hotel existence validation when creating rooms
- HTTP status code handling
- 404 Not Found responses
- 400 Bad Request responses
- 409 Conflict responses for duplicate room numbers

### Database
- SQL Server integration
- Entity Framework Core migrations
- Hotel and Room entities
- Hotel-Room relationships
- Asynchronous database operations

## Project Structure

```text
HotelBookingPlatform/
├── backend/
│   └── HotelBooking.API/
│       └── HotelBooking.API/
│           ├── Controllers/
│           ├── DTOs/
│           ├── Data/
│           ├── Interfaces/
│           ├── Migrations/
│           ├── Models/
│           ├── Services/
│           ├── Program.cs
│           └── appsettings.json
├── frontend/
└── README.md
```

## Getting Started

### Prerequisites
- .NET 10 SDK
- Visual Studio 2022 or later
- SQL Server
- SQL Server Management Studio (SSMS)

### Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/manthanjain6106/HotelBookingPlatform.git
   ```

2. Navigate to the backend project directory.

3. Configure your SQL Server connection string in `appsettings.json`.

4. Apply Entity Framework Core migrations:

   ```bash
   dotnet ef database update
   ```

5. Run the application:

   ```bash
   dotnet run
   ```

6. Test the REST APIs using Postman.

## Upcoming Features

- Date-wise room availability
- Booking management
- User registration and login
- JWT authentication and role-based authorization
- Hotel owner dashboard
- Event hall management and reservations
- Razorpay payment integration
- Booking history and cancellation
- Admin dashboard
- Next.js frontend
- Unit and integration testing

## Project Status

**Backend Development in Progress**

Hotel and Room CRUD operations, hotel search, room filtering, and duplicate room validation have been implemented and tested.

The next development phase focuses on booking management and date-wise room availability.

## Author

**Manthan Jain**

GitHub: [@manthanjain6106](https://github.com/manthanjain6106)
