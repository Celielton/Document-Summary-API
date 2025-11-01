# Document Assistant

## Overview
Document Assistant is an API-based application designed to assist with document processing and summarization.

## Prerequisites
- Docker
- .NET SDK
- Entity Framework Core CLI

## How to Run

### 1. Run Docker
Ensure Docker is installed and running on your system. Then, navigate to the `docker` directory and run:
```bash
docker-compose up
```

### 2. Update Database via Migrations
To apply the latest migrations to the database, use the following command:
```bash
dotnet ef database update --project src/document-assistant.API/document-assistant.API.csproj
```

### 3. Run the Application
Start the application by navigating to the `src/document-assistant.API` directory and running:
```bash
dotnet run
```

The application will be available at `http://localhost:5215` (or the port specified in your configuration).