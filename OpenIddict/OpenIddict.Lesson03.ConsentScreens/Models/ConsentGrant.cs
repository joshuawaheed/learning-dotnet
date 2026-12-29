namespace OpenIddict.Lesson03.ConsentScreens.Models;

public class ConsentGrant
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public string ClientId { get; set; }
    public string Scopes { get; set; } // space-separated scopes
}
