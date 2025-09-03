public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    // Add other properties as needed
}

public class Post
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; }
    public string Body { get; set; }
}