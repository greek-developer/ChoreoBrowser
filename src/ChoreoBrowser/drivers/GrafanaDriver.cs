using System.Net;
using Microsoft.Playwright;
using PlaywrightExtensions;

namespace PlaywrightRecorder.Drivers;

public static class GrafanaDriver
{
    private static async Task<ILocator> SelectNthAsync(this ILocator locator, int index)
    {
        var c = await locator.CountAsync();

        return c > 0 ? locator.Nth(index) : locator;
    }

    public static async Task DashboardAddVisualizationPanel(this IPage page, string title)
    {
        // Add visualization for Http Request Duration
        await page
            .Locator("[data-testid='data-testid Add button']")
            .HighlightAndClickAsync();

        await page
            .Locator("[data-testid='data-testid Add new visualization menu item']")
            .HighlightAndClickAsync();

        await page
            .VisualizationPanelSetTitle(title);

        await page
            .Locator("div[aria-label='Axis Soft min field property editor']")
            .Locator("input")
            .Nth(0)
            .HighlightAndFillAsync("0");
    }

    public static async Task DashboardSetTimeRange(this IPage page, string timeRange)
    {
        await page
            .Locator("[data-testid='data-testid TimePicker Open Button']")
            .HighlightAndClickAsync();

        await page
            .GetByText(timeRange)
            .HighlightAndClickAsync();
    }

    public static async Task VisualizationSelectPromtheusAsDatasource(this IPage page)
    {
        await page
            .Locator("role=button[name='prometheus Tags Prometheus']")
            .HighlightAndClickAsync();

    }

    public static async Task VisualizationPanelSetTitle(this IPage page, string title)
    {
        await page
            .Locator("[data-testid='data-testid Panel editor option pane field input Title']")
            .HighlightAndFillAsync(title);
    }

    public static async Task VisualizationPanelReturnToDashboard(this IPage page)
    {
        await page
            .GetByTestId("data-testid Back to dashboard button")
            .HighlightAndClickAsync();
    }

    public static async Task QueryEditorSwitchModeToCode(this IPage page)
    {
        await page
            .Locator("role=radio[name='Code']")
            .HighlightAndCheckAsync();
    }

    public static async Task QueryEditorRunQuery(this IPage page, int queryIndex = 0)
    {
        await page
            .Locator("role=button[name='Run queries']").Nth(queryIndex)
            .HighlightAndClickAsync();
    }

    public static async Task QueryEditorSetQueryText(this IPage page, string query, int queryIndex = 0)
    {
        var highlight = page.Locator("section[data-testid='data-testid ReactMonacoEditor editorLazy']").Nth(queryIndex);

        await page
            .Locator("role=textbox[name^='Editor content']").Nth(queryIndex)
            .HighlightAndFillAsync(query, highlight);

        await page.QueryEditorRunQuery(queryIndex);
    }

    public static async Task QueryEditorSetLegend(this IPage page, string legend, int queryIndex = 0)
    {
        await page
            .Locator("[data-testid='data-testid prometheus options']")
            .Nth(queryIndex)
            .HighlightAndClickAsync();

        await page
            .GetByTestId("data-testid prometheus legend wrapper")
            .GetByText("Auto")
            .HighlightAndClickAsync();

        await page
            .GetByText("Custom")
            .HighlightAndClickAsync();

        await page
            .GetByTestId("autosize-input")
            .Nth(queryIndex)
            .HighlightAndFillAsync(legend);

        await page.QueryEditorRunQuery(queryIndex);
    }

    public static async Task QueryEditorApplySuggestion(this IPage page, int queryIndex = 0)
    {
        await page
            .GetByRole(AriaRole.Button, new() { Name = "Consider calculating" }).Nth(queryIndex)
            .HighlightAndClickAsync();
    }

    public static async Task QueryEditorDuplicateQuery(this IPage page, int queryIndex = 0)
    {
        await page
           .Locator("[data-testid='data-testid Duplicate query']").Nth(queryIndex)
           .HighlightAndClickAsync();
    }
    public static async Task QueryEditorAddQuery(this IPage page, int queryIndex = 0)
    {
        await page
           .Locator("[data-testid='data-testid query-tab-add-query']").Nth(queryIndex)
           .HighlightAndClickAsync();
    }

}