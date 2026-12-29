namespace OpenIddict.Lesson03.AuthorizationCodeFlow.Models;

public class User
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string Username { get; set; }
    public required string Password { get; set; } // Store hashed passwords in production!
}
