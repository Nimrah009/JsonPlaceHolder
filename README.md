# JSON Placeholder Processor

This console application fetches data from JSONPlaceholder API, processes it concurrently, and stores it in a SQL Server database.

## Prerequisites

- .NET 8.0 SDK
- SQL Server (local or remote)
- Internet connection (to access the API)

## Setup Instructions

1. Clone or download the project files
2. Update the connection string in Program.cs to point to your SQL Server instance
3. Run the SQL script (CreateTables.sql) to create the required tables in your database
4. Build the project: `dotnet build`
5. Run the application: `dotnet run`

## Project Structure

- Program.cs: Main application logic
- ApiService.cs: Handles API calls to JSONPlaceholder
- DatabaseService.cs: Handles database operations
- Models.cs: Data models for Users and Posts
- g.sql: SQL script to create database tables

## Features

- Concurrent data fetching for multiple users using Task.WhenAll
- Bulk insert into SQL Server using SqlBulkCopy
- MERGE operation to sync data between RawPosts and Posts tables
