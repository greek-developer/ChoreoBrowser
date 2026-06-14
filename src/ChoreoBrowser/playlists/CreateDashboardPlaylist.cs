using Microsoft.Playwright;
using PlaywrightRecorder;
using PlaywrightRecorder.Drivers;
using PlaywrightExtensions;

namespace PlaywrightRecorder;

public static class CreateDashboardPlaylist
{
    public static async Task RunAsync(IPage page)
    {
        await page
            .Locator("[data-testid='data-testid navigation mega-menu'] >> role=link[name='Dashboards']")
            .HighlightAndClickAsync();

        await page
            .WaitForLoadStateAsync(LoadState.NetworkIdle);

        await page
            .Locator("role=link[name='Create dashboard']")
            .HighlightAndClickAsync();

        // Add visualization for Http Request Rate       

        await page.DashboardSetTimeRange("Last 1 hour");

        await page.DashboardAddVisualizationPanel("HTTP Request Rate (Requests/Second)");

        await page.QueryEditorSwitchModeToCode();

        await page.QueryEditorSetQueryText("http_server_request_duration_seconds_count");

        await page.QueryEditorSetQueryText("rate(http_server_request_duration_seconds_count[1m])");

        await page.QueryEditorSetLegend("{{http_route}}");


        // Back to dashboard
        await Task.Delay(3000);
        await page.VisualizationPanelReturnToDashboard();


        // Add visualization for Http Request Duration

        await page.DashboardAddVisualizationPanel("HTTP Request Duration (Seconds)");

        await page.QueryEditorSwitchModeToCode();

        await page.QueryEditorSetQueryText("http_server_request_duration_seconds_bucket");

        await page.QueryEditorApplySuggestion();

        await page.QueryEditorSetLegend("95th Percentile");

        await page.QueryEditorAddQuery();

        await page.QueryEditorSetQueryText(
            "histogram_quantile(0.50, sum(rate(http_server_request_duration_seconds_bucket[$__rate_interval])) by (le))",
            1);

        await page.QueryEditorSetLegend("50th Percentile", 1);


        // Back to dashboard
        await Task.Delay(3000);
        await page.VisualizationPanelReturnToDashboard();


        // Add visualization for Http Request Duration Per Endpoint
        await page.DashboardAddVisualizationPanel("HTTP Request Duration Per Endpoint (Seconds)");

        await page.QueryEditorSetQueryText("http_server_request_duration_seconds_bucket");

        await page.QueryEditorApplySuggestion();

        await page.QueryEditorSetQueryText(
            "histogram_quantile(0.95, sum(rate(http_server_request_duration_seconds_bucket[$__rate_interval])) by (le, http_route))"
            );

        await page.QueryEditorSetLegend("{{http_route}} - 95p");


        // Back to dashboard
        await Task.Delay(3000);
        await page.VisualizationPanelReturnToDashboard();


        // Add visualization for Active Requests
        await page.DashboardAddVisualizationPanel("HTTP Active Requests");

        await page.QueryEditorSetQueryText("http_server_active_requests");        

        await page.QueryEditorSetLegend("Active Requests");


        // Back to dashboard
        await Task.Delay(3000);
        await page.VisualizationPanelReturnToDashboard();
    }
}