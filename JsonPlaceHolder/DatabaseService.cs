using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task BulkInsertPostsAsync(IEnumerable<Post> posts)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Create a DataTable
            var table = new DataTable();
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("UserId", typeof(int));
            table.Columns.Add("Title", typeof(string));
            table.Columns.Add("Body", typeof(string));

            // Add posts to the DataTable
            foreach (var post in posts)
            {
                table.Rows.Add(post.Id, post.UserId, post.Title, post.Body);
            }

            // Perform the bulk copy
            using (var bulkCopy = new SqlBulkCopy(connection))
            {
                bulkCopy.DestinationTableName = "RawPosts";
                await bulkCopy.WriteToServerAsync(table);
            }
        }
    }

    public async Task MergePostsAsync()
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            var command = new SqlCommand(@"
                MERGE Posts AS target
                USING (SELECT Id, UserId, Title, Body FROM RawPosts) AS source
                ON target.Id = source.Id
                WHEN MATCHED AND (target.Title <> source.Title OR target.Body <> source.Body) THEN
                    UPDATE SET 
                        target.UserId = source.UserId,
                        target.Title = source.Title,
                        target.Body = source.Body,
                        target.LastUpdated = GETDATE()
                WHEN NOT MATCHED THEN
                    INSERT (Id, UserId, Title, Body)
                    VALUES (source.Id, source.UserId, source.Title, source.Body);
            ", connection);

            await command.ExecuteNonQueryAsync();
        }
    }
}
