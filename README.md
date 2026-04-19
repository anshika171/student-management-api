# Student Management API

A RESTful Web API built with ASP.NET Core for managing student records.

## Features

- Create student records
- Get all students
- Get student by ID
- Update student details
- Delete student records

## Tech Stack

- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- SQL Server
- AutoMapper
- Swagger
- Docker

## Architecture

Project follows layered architecture:

- Controllers
- Services
- Repository
- DTOs
- Models
- Data (DbContext)

## API Endpoints

### Get All Students
GET /api/students

### Get Student By Id
GET /api/students/{id}

### Create Student
POST /api/students

Sample request body:

```json
{
  "name": "Anshika",
  "age": 22,
  "email": "test@example.com",
  "course": "Computer Science"
}
```

### Update Student
PUT /api/students/{id}

### Delete Student
DELETE /api/students/{id}

## Validation

Includes validation using Data Annotations:

- Required fields
- Email validation
- Age range validation

## Running Locally

Clone repository:

```bash
git clone https://github.com/anshika171/student-management-api.git
```

Go to project:

```bash
cd student-management-api
```

Run project:

```bash
dotnet run
```

## Run with Docker

Build image:

```bash
docker build -t student-api .
```

Run container:

```bash
docker run -p 8080:8080 student-api
```

## API Testing

Swagger available when running project.

## Future Improvements

- JWT Authentication
- Global Exception Middleware
- Unit Testing

## Author

Anshika Singh
