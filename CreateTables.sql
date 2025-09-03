use JsonPlaceHolder

-- Create RawPosts table
CREATE TABLE RawPosts (
    Id INT,
    UserId INT,
    Title NVARCHAR(200),
    Body NVARCHAR(MAX),
    InsertedAt DATETIME DEFAULT GETDATE()
);

-- Create Posts table
CREATE TABLE Posts (
    Id INT PRIMARY KEY,
    UserId INT,
    Title NVARCHAR(200),
    Body NVARCHAR(MAX),
    LastUpdated DATETIME DEFAULT GETDATE()
);
