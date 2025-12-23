using GitHub_Syncorizer.AppSettings;
using Microsoft.Extensions.Configuration;
using Utils.Validate;

class Program
{
    static GitHubConfig ConfigureGitHub()
    {
        var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json", optional: false, reloadOnChange: true).Build();
        return config.GetSection("GitHub").Get<GitHubConfig>();
    }

    static async Task Main()
    {
        if (!await ValidationHelper.HasInternetConnectionAsync())
        {
            Console.Error.WriteLine("No internet connection. Aborting synchronization.");

            Console.ReadKey();
            return;
        }

        Console.WriteLine("Starting GitHub repository synchronization...");

        var github = ConfigureGitHub();

        GitHub Syncorizer = new GitHub(
            github.Token,
            github.Owner,
            github.Email);

        foreach (var repo in github.Repos)
        {
            await Syncorizer.SyncAsync(
                repo.RepoUrl,
                repo.LocalPath,
                $"Update for {DateTime.UtcNow:O}");

            string repoName = repo.RepoUrl.Substring(repo.RepoUrl.LastIndexOf('/') + 1);

            Console.WriteLine(
                $"\nSynchronized {repoName} repository \nat {repo.LocalPath} \nto {repo.RepoUrl}\n");
        }

        Console.WriteLine("All repositories synchronized successfully.");
        Console.ReadKey();
    }

}



