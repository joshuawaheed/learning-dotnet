namespace OpenIddict.Lesson03.ConsentScreens.Models;

public class ConsentViewModel
{
    public string ApplicationName { get; set; }
    public string Scope { get; set; }

    public string ClientId { get; set; }
    public string RedirectUri { get; set; }
    public string ResponseType { get; set; }
    public string State { get; set; }
    public string CodeChallenge { get; set; }
    public string CodeChallengeMethod { get; set; }
}
