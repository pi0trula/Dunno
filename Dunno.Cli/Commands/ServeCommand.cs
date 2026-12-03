using Dunno.Cli.Models;
using Dunno.Cli.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

namespace Dunno.Cli.Commands;

public record CommandResponse(
    int Id,
    string Executable,
    string Arguments,
    string FullCommand,
    string Description,
    DateTime CreatedAt,
    string[] Tags)
{
    public static CommandResponse From(Command command) =>
        new(command.Id, command.Executable, command.Arguments, command.FullCommand,
            command.Description, command.CreatedAt, command.Tags.Select(t => t.Name).ToArray());
}

public class ServeCommand(CommandService service)
{
    private const string DefaultUrls = "http://localhost:5080";

    public async Task<int> ExecuteAsync(string[] args)
    {
        var urls = DefaultUrls;

        switch (args.Skip(1).ToArray())
        {
            case []:
                break;
            case ["--urls", var value] when !string.IsNullOrWhiteSpace(value):
                urls = value;
                break;
            default:
                Console.WriteLine($"Invalid arguments: serve {string.Join(" ", args.Skip(1))}");
                Console.WriteLine("Usage: serve [--urls <url>]");
                return 2;
        }

        var app = BuildApp(service);
        app.Urls.Add(urls);

        await app.RunAsync();
        return 0;
    }

    public static WebApplication BuildApp(CommandService service)
    {
        var builder = WebApplication.CreateSlimBuilder();
        var app = builder.Build();

        app.MapGet("/api/commands", async (string? tag) =>
        {
            var commands = string.IsNullOrWhiteSpace(tag)
                ? await service.GetAllAsync()
                : await service.GetByTagAsync(tag);

            return Results.Ok(commands.Select(CommandResponse.From));
        });

        return app;
    }
}