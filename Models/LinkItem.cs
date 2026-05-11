namespace BrowserLink.Models;

public class LinkItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;
}

public class AppSettings
{
    public bool AutoGenerate { get; set; } = true;
    public bool LockMode { get; set; } = false;
    public string LastStatus { get; set; } = "ok";
    public string LastStatusText { get; set; } = "Bereit";
}