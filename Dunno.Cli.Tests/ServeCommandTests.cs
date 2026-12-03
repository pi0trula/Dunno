using System.Net.Http.Json;
using Dunno.Cli.Commands;
using Dunno.Cli.Models;
using Dunno.Cli.Repositories;
using Dunno.Cli.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Data.Sqlite;

namespace Dunno.Cli.Tests;

public class ServeCommandTests : IAsyncLifetime
{
    private readonly string _dbPath =
        Path.Combine(Path.GetTempPath(), $"dunno-test-{Guid.NewGuid():N}.db");

    private WebApplication _app = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        var connectionString = $"Data Source={_dbPath}";
        await new DatabaseInitializer(connectionString).InitializeAsync();

        var repository = new CommandRepository(connectionString);
        await repository.AddAsync(
            new Command { Executable = "docker", Arguments = "ps -a", Description = "all containers" },
            ["docker", "containers"]);
        await repository.AddAsync(
            new Command { Executable = "git", Arguments = "status" },
            ["git"]);

        _app = ServeCommand.BuildApp(new CommandService(repository));
        _app.Urls.Add("http://127.0.0.1:0");
        await _app.StartAsync();

        _client = new HttpClient { BaseAddress = new Uri(_app.Urls.First()) };
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _app.DisposeAsync();
        SqliteConnection.ClearAllPools();
        File.Delete(_dbPath);
    }

    [Fact]
    public async Task Get_WithoutFilter_ReturnsAllCommands()
    {
        var result = await _client.GetFromJsonAsync<CommandResponse[]>("/api/commands");

        Assert.Equal(2, result!.Length);
        Assert.Equivalent(new[] { "docker ps -a", "git status" }, result.Select(c => c.FullCommand));

        var docker = result.Single(c => c.Executable == "docker");
        Assert.Equal("all containers", docker.Description);
        Assert.Equal(["docker", "containers"], docker.Tags);

        var git = result.Single(c => c.Executable == "git");
        Assert.Equal(["git"], git.Tags);
    }

    [Fact]
    public async Task Get_WithMatchingTag_ReturnsOnlyTaggedCommands()
    {
        var result = await _client.GetFromJsonAsync<CommandResponse[]>("/api/commands?tag=Docker");

        var command = Assert.Single(result!);
        Assert.Equal("docker ps -a", command.FullCommand);
        Assert.Equal(["docker", "containers"], command.Tags);
    }

    [Fact]
    public async Task Get_WithUnknownTag_ReturnsEmptyArray()
    {
        var response = await _client.GetAsync("/api/commands?tag=ef");

        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<CommandResponse[]>();
        Assert.Empty(result!);
    }
}