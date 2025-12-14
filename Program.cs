using GitHub_Syncorizer.AppSettings;
using Microsoft.Extensions.Configuration;

class Program
{
    static GitHubConfig ConfigureGitHub()
    {
        var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json", optional: false, reloadOnChange: true).Build();
        return config.GetSection("GitHub").Get<GitHubConfig>();
    }

    static async Task Main()
    {
        var github = ConfigureGitHub();

        GitHub Syncorizer = new GitHub(github.Token, github.Owner, github.Email);

        await Syncorizer.SyncAsync(github.Repository, github.LocalPath, $"Update for {DateTime.Now}");

    }
}



