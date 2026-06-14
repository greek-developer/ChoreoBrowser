using System.Diagnostics.Contracts;
using Microsoft.Playwright;
using PlaywrightExtensions;

namespace ChoreoBrowser.Commands.Providers;

public class GrafanaCommandProvider : BaseCommandProvider
{
    private IPage _page;

    public GrafanaCommandProvider(IPage page)
    {
        _page = page;
        RegisterCommand("Grafana.Open", Open);

        RegisterCommand("Grafana.MainMenu.Open", MainMenuOpen);
        RegisterCommand("Grafana.MainMenu.Close", MainMenuClose);
        RegisterCommand("Grafana.MainMenu.Dock", MainMenuDock);
        RegisterCommand("Grafana.MainMenu.SelectConnections", MainMenuSelectConnections);
        RegisterCommand("Grafana.MainMenu.SelectDataSources", MainMenuSelectDataSources);
        RegisterCommand("Grafana.MainMenu.SelectDashboards", MainMenuSelectDashboards);

        RegisterCommand("Grafana.DataSources.Add", DataSourcesAdd);
        RegisterCommand("Grafana.DataSources.Select", DataSourcesSelect);

        RegisterCommand("Grafana.DataSource.SetUrl", DataSourceSetUrl);
        RegisterCommand("Grafana.DataSource.SaveAndTest", DataSourceSaveAndTest);

        RegisterCommand("Grafana.Dashboards.Create", DashboardsCreate);

        RegisterCommand("Grafana.Dashboard.SetTimeRange", DashboardSetTimeRange);
        RegisterCommand("Grafana.Dashboard.CreateTimeSeriesVisualization", DashboardCreateTimeSeriesVisualization);        
        RegisterCommand("Grafana.Dashboard.CreateVisualization", DashboardCreateVisualization);

        RegisterCommand("Grafana.Visualization.SelectDataSource", VisualizationSelectDatasource);
        RegisterCommand("Grafana.Visualization.ReturnToDashboard", VisualizationReturnToDashboard);

        RegisterCommand("Grafana.Prometheus.Query.SwitchToCode", PrometheusQuerySwitchToCode);
        RegisterCommand("Grafana.Prometheus.Query.SetQueryText", PrometheusQuerySetQueryText);

        RegisterCommand("Grafana.Loki.Query.SwitchToCode", LokiQuerySwitchToCode);
        RegisterCommand("Grafana.Loki.Query.SetQueryText", LokiQuerySetQueryText);
        
    }
     
    private async Task Open(CommandProcessor processor, string[] parameters) =>
        await processor.ExecuteAsync(NewCommand(
            "Page.GoTo",
            parameters.Length > 0 ? parameters[0] : "localhost:3000"));
           
    private Task MainMenuOpen(CommandProcessor processor, string[] _) =>
        processor.ExecuteAsync(
            NewCommand("Page.ClickIfExists", "role=button[name='Open menu']"));
    
    private Task MainMenuClose(CommandProcessor processor, string[] _) =>
        processor.ExecuteAsync(
            NewCommand("Page.ClickIfExists", "role=button[name='Close menu']"));

    private Task MainMenuDock(CommandProcessor processor, string[] _) =>
        processor.ExecuteAsync(
            NewCommand("Page.ClickIfExists", "role=button[name='Dock menu']"));
    
    private Task MainMenuSelectConnections(CommandProcessor processor, string[] _) =>
        processor.ExecuteAsync(
            NewCommand("Page.Click", "[data-testid='data-testid navigation mega-menu'] >> role=link[name='Connections']"));

    private Task MainMenuSelectDataSources(CommandProcessor processor, string[] _) =>
        processor.ExecuteAsync(            
            NewCommand("Page.Click", "[data-testid='data-testid navigation mega-menu'] >> role=link[name='Data sources']"));

    private Task MainMenuSelectDashboards(CommandProcessor processor, string[] _) =>
        processor.ExecuteAsync(            
            NewCommand("Page.Click", "[data-testid='data-testid navigation mega-menu'] >> role=link[name='Dashboards']"));

    private async Task DataSourcesAdd(CommandProcessor processor, string[] _)
    {
        // When no datasources are configured a big button with "Add data source" is shown
        // When there are already datasources configured a smaller link with "Add new data source" is shown

        var addDataSourceButtonExists = await _page.ExistsAsync("role=link[name='Add data source']");
        var selector = addDataSourceButtonExists
            ? "role=link[name='Add data source']"
            : "role=link[name='Add new data source']";        

        await processor.ExecuteAsync(
            NewCommand("Page.Click", selector));
    }

    private Task DataSourcesSelect(CommandProcessor processor, string[] parameters) =>
        processor.ExecuteAsync(
            NewCommand("Page.Click", $"role=button[name='Add new data source {parameters[0]}']"));

    private Task DataSourceSetUrl(CommandProcessor processor, string[] parameters) =>
        processor.ExecuteAsync(
            NewCommand("Page.Fill", "role=textbox[name='Data source connection URL']", parameters[0]));

    private Task DataSourceSaveAndTest(CommandProcessor processor, string[] _) =>
        processor.ExecuteAsync(
            NewCommand("Page.Click", "role=button[name='Save & test']"));

    private async Task DashboardsCreate(CommandProcessor processor, string[] _)
    {
        await processor.ExecuteAsync(
            NewCommand("Page.Click", "#pageContent >> role=button[name='New']"));

        await processor.ExecuteAsync(
            NewCommand("Page.Click", "role=link[name='New dashboard']"));
    }

    
    private async Task DashboardSetTimeRange(CommandProcessor processor, string[] parameters)
    {
        await processor.ExecuteAsync(
            NewCommand("Page.Click", "[data-testid='data-testid TimePicker Open Button']"));

        await processor.ExecuteAsync(
            NewCommand("Page.Click", $"text={parameters[0]}"));
    
    }
    
    private async Task DashboardCreateTimeSeriesVisualization(CommandProcessor processor, string[] parameters)
    {
        await processor.ExecuteAsync(
            NewCommand("Page.Click", "[data-testid='data-testid Add button']"));

        await processor.ExecuteAsync(
            NewCommand("Page.Click", "[data-testid='data-testid Add new visualization menu item']"));

        await processor.ExecuteAsync(
            NewCommand("Page.Fill", "[data-testid='data-testid Panel editor option pane field input Title']", parameters[0]));
        
        await processor.ExecuteAsync(
            NewCommand("Page.Fill", "div[aria-label='Axis Soft min field property editor'] >> input", "0"));        
    }

    private async Task DashboardCreateVisualization(CommandProcessor processor, string[] parameters)
    {
        await processor.ExecuteAsync(
            NewCommand("Page.Click", "[data-testid='data-testid Add button']"));

        await processor.ExecuteAsync(
            NewCommand("Page.Click", "[data-testid='data-testid Add new visualization menu item']"));

        // Open visualization picker
        await processor.ExecuteAsync(
            NewCommand("Page.Click", "[data-testid='data-testid toggle-viz-picker']"));

        // Select Table visualization
        await processor.ExecuteAsync(
            NewCommand("Page.Click", $"[data-testid='Plugin visualization item {parameters[0]}']"));

        await processor.ExecuteAsync(
            NewCommand("Page.Fill", "[data-testid='data-testid Panel editor option pane field input Title']", parameters[1]));
    }

    private async Task VisualizationSelectDatasource(CommandProcessor processor, string[] parameters)
    {
        await processor.ExecuteAsync(
            NewCommand("Page.Click", "[data-testid='data-testid Select a data source']"));

        await processor.ExecuteAsync(
            NewCommand(
                "Page.Click",
                $"[data-testid='data-testid Data source list dropdown'] >> role=button[name*='{parameters[0]}']"));
    }
    
    private async Task VisualizationReturnToDashboard(CommandProcessor processor, string[] parameters) =>
        await processor.ExecuteAsync(
            NewCommand("Page.Click", "[data-testid='data-testid Back to dashboard button']"));

    private async Task PrometheusQuerySwitchToCode(CommandProcessor processor, string[] parameters) =>
        await processor.ExecuteAsync(
            NewCommand("Page.Check", "role=radio[name='Code']"));

    private async Task PrometheusQuerySetQueryText(CommandProcessor processor, string[] parameters)
    {
        var index = parameters.Length > 1 ? int.Parse(parameters[0]) : 0;
        var containerLocatorQuery = "section[data-testid='data-testid ReactMonacoEditor editorLazy']";

        await processor.ExecuteAsync(
            NewCommand(
                "Page.Fill",
                $"{containerLocatorQuery} >> role=textbox[name^='Editor content'] >> nth={index}",
                parameters.Last(),
                $"{containerLocatorQuery} >> nth={index}"));       

        await processor.ExecuteAsync(            
            NewCommand("Page.Click", $"role=button[name='Run queries'] >> nth={index}"));    
    }  

    private async Task LokiQuerySwitchToCode(CommandProcessor processor, string[] parameters) =>
        await processor.ExecuteAsync(
            NewCommand("Page.Check", "role=radio[name='Code']")); 

    private async Task LokiQuerySetQueryText(CommandProcessor processor, string[] parameters)
    {
        var index = parameters.Length > 1 ? int.Parse(parameters[0]) : 0;
        var containerLocatorQuery = "section[data-testid='data-testid ReactMonacoEditor editorLazy']";

        await processor.ExecuteAsync(
            NewCommand(
                "Page.Fill",
                $"{containerLocatorQuery} >> role=textbox[name^='Editor content'] >> nth={index}",
                parameters.Last(),
                $"{containerLocatorQuery} >> nth={index}"));

        await processor.ExecuteAsync(
            NewCommand("Page.Click", $"role=button[name='Run query'] >> nth={index}"));
    }


    private Command NewCommand(string name, params string[] parameters) =>
        new Command
        {
            Name = name,
            Parameters = parameters.ToList()
        };
}
    