using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        string connectionString = "Server=DESKTOP-9II2MI0\\SQLEXPRESS01;Database=JsonPlaceHolder;Trusted_Connection=True;Encrypt=False";

        var apiService = new ApiService();
        var databaseService = new DatabaseService(connectionString);

        try
        {
            Console.WriteLine("Fetching users...");
            var users = await apiService.GetUsersAsync();

            Console.WriteLine("Fetching posts for all users...");
            var allPosts = new List<Post>();

            // Use Task.WhenAll to fetch posts for all users concurrently
            var tasks = users.Select(async user =>
            {
                var posts = await apiService.GetPostsByUserIdAsync(user.Id);
                return posts;
            });

            var results = await Task.WhenAll(tasks);
            allPosts = results.SelectMany(p => p).ToList();

            Console.WriteLine($"Fetched {allPosts.Count} posts. Inserting into database...");

            // Bulk insert into RawPosts table
            await databaseService.BulkInsertPostsAsync(allPosts);

            Console.WriteLine("Merging data into Posts table...");

            // Merge data from RawPosts to Posts
            await databaseService.MergePostsAsync();

            Console.WriteLine("Process completed successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}