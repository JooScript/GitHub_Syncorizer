namespace GitHub_Syncorizer.AppSettings;

public sealed class GitHubConfig
{
    public string Owner { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Token { get; set; } = null!;
    public List<GitHubRepositoryConfig> Repos { get; set; } = new();
}

public sealed class GitHubRepositoryConfig
{
    public string LocalPath { get; set; } = null!;
    public string RepoUrl { get; set; } = null!;
}
