using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Playwright;

using ChoreoBrowser.Commands; 
using ChoreoBrowser.Commands.Providers; 

namespace ChoreoBrowser;

public class Program
{
    public static async Task Main(string[] args)
    {
        // A Windows console defaults to a legacy code page; pin UTF-8 so redirected or
        // piped output keeps em dashes, arrows and emoji intact.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        if (args.Length > 0 && args[0] == "version")
        {
            PrintVersion();
            return;
        }

        if (false)
        {
            await RunAsync();
        }
        else
        {
            // var lines = await File.ReadAllLinesAsync(args[0]);
            var l = new List<string>
            {
                "page.goto",
                "  http://localhost:3000",
                "page.click",
                "  role=link[name='Connections']",
                "page.fill",
                "  role=textbox[name='Search']",
                "  Hello World"
            };

            var l2 = new List<string>
            {
                "Grafana.Open",
                "Grafana.MainMenu.Open",
                "Grafana.MainMenu.Dock",
                "Grafana.MainMenu.SelectConnections",
                "Grafana.MainMenu.SelectDataSources",
                "Grafana.DataSources.Add",
                "Grafana.DataSources.Select Prometheus",
                "Grafana.DataSource.SetUrl http://localhost:9090",
                "Grafana.DataSource.SaveAndTest",
                "Grafana.MainMenu.SelectDataSources",
            };

            var l3 = new List<string>
            {
                "Grafana.Open",
//                "Grafana.MainMenu.SelectConnections",
//                "Grafana.MainMenu.SelectDataSources",
                "Grafana.MainMenu.SelectDashboards",
                "Grafana.Dashboards.Create",

                "Grafana.Dashboard.SetTimeRange",
                "  Last 1 hour",

                "Grafana.Dashboard.CreateVisualization ",
                "  HTTP Request Rate (Requests/Second)",

                "Grafana.Visualization.SelectDataSource prometheus",

                "Grafana.Visualization.Query.SwitchToCode",

                "Grafana.Visualization.Query.SetQueryText",
                "  http_server_request_duration_seconds_count",
            };

            var addLokiDatasourceScript = new List<string>
            {
                "Grafana.Open",
                "Grafana.MainMenu.SelectConnections",
                "Grafana.MainMenu.SelectDataSources",
                "Grafana.DataSources.Add",
                "Grafana.DataSources.Select Loki",
                "Grafana.DataSource.SetUrl http://localhost:3100",
                "Grafana.DataSource.SaveAndTest",
                "Grafana.MainMenu.SelectDataSources",
            };

            var addLokiVisualizationScript = new List<string>
            {
                "Grafana.Open",
                "Grafana.MainMenu.SelectDashboards",
                "Grafana.Dashboards.Create",
                "Grafana.Dashboard.SetTimeRange",
                "  Last 1 hour",
                "Grafana.Dashboard.CreateVisualization",
                "  Logs",
                "  WeatherApp Logs",
                "Grafana.Loki.Query.SwitchToCode",
                "Grafana.Loki.Query.SetQueryText",
                "  {service_name=\"weatherapp\"}",
                "Grafana.Visualization.ReturnToDashboard"
            };

            await RunFromScenario(addLokiVisualizationScript.ToArray());
            await Task.Delay(TimeSpan.FromSeconds(30));
        }        
    } 

    // Reads the ProductionVersion.json that ships beside the tool (generated at build time)
    // and prints the identity of the running build. See the grdev standard, "Production
    // version file".
    public static void PrintVersion()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "ProductionVersion.json");
        if (!File.Exists(path))
        {
            Console.WriteLine("version: unknown (ProductionVersion.json not found)");
            return;
        }

        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var root = doc.RootElement;
        var commit = root.GetProperty("commit");

        Console.WriteLine($"version: {root.GetProperty("version").GetString()}");
        Console.WriteLine($"commit-text: {commit.GetProperty("message").GetString()}");
        Console.WriteLine($"commit-sha: {commit.GetProperty("sha").GetString()}");
        Console.WriteLine($"build-time: {root.GetProperty("build").GetProperty("time").GetString()}");
        Console.WriteLine();
        Console.WriteLine("To update: dotnet tool update -g grdev.choreo-browser-cli");
    }

    public static async Task RunFromScenario(string[] scenario)
    {
        await Task.Delay(1);

        var commands = CommandParser.StringArrayToCommands(scenario);

        foreach (var cmd in commands)
        {
            Console.WriteLine($"Command: {cmd.Name} - {string.Join(", ", cmd.Parameters)}");
        }

        var browserContext = await CreateBrowserContext(@"D:\grdev\playwright\videos");
        var page = await browserContext.NewPageAsync();

        var CommandProcessor = new CommandProcessor(
        [
            new BrowserCommandProvider(page),
            new GrafanaCommandProvider(page)
        ]);  

        await CommandProcessor.ExecuteAsync(commands);
    }


    public static async Task<IBrowserContext> CreateBrowserContext(string videoStorageDirectory, int w = 1920, int h = 1080)
    {
        var pw = await Playwright.CreateAsync();
        var browser = await pw.Chromium.LaunchAsync(new() { Headless = false });

        // Record the run for your video
        var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = w, Height = h },

            RecordVideoSize = new() { Width = w, Height = h },

            RecordVideoDir = videoStorageDirectory
        });

        return context;
    }

    public static async Task RunAsync()
    {

        var horizontal = false;

        var context = horizontal
            ? await CreateBrowserContext(@"D:\grdev\playwright\videos", 1920, 1080)
            : await CreateBrowserContext(@"D:\grdev\playwright\videos", 1080, 1920);

        try
        {
            var page = await context.NewPageAsync();

            await page.GotoAsync("http://localhost:3000");
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            //await CreateDataSourcePlaylist.RunAsync(page);

            //await CreateDashboardPlaylist.RunAsync(page);

            // 30 seconds wait  
            await Task.Delay(1000 * 30);

            // finalizes video file
            await context.CloseAsync();

            if (page?.Video != null)
            {
                var currFilename = await page.Video.PathAsync();

                var newFilename = Path.Combine(
                    Path.GetDirectoryName(currFilename),
                    $"video-{DateTime.Now:yyyyMMdd-HHmmss}.webm");

                File.Move(
                    currFilename,
                    newFilename,
                    overwrite: true);
            }

            if (context.Browser != null)
            {
                await context.Browser.CloseAsync();
            }            

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

