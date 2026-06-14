using Microsoft.Playwright;
using PlaywrightRecorder;
using PlaywrightExtensions;

namespace PlaywrightRecorder;

public static class CreateDataSourcePlaylist
{
    public static async Task RunAsync(IPage page)
    {
        await page.GotoAsync("http://localhost:3000");

        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);    

        await page
            .Locator("role=link[name='Connections']")
            .HighlightAndClickAsync();

        await page
            .Locator("role=link[name='Data sources']")            
            .HighlightAndClickAsync();

        await page
            .WaitForLoadStateAsync(LoadState.NetworkIdle);

        await page
            .Locator("role=link[name='Add data source']")
            .HighlightAndClickAsync();

        await page
            .Locator("role=button[name='Add new data source Prometheus']")
            .HighlightAndClickAsync();

        await page
            .Locator("role=textbox[name='Data source connection URL']")
            .HighlightAndFillAsync("http://localhost:9090");

        await page
            .Locator("role=button[name='Save & test']")
            .HighlightAndClickAsync();

        await page
            .Locator("[data-testid='data-testid navigation mega-menu']")
            .Locator("role=link[name='Data sources']")
            .HighlightAndClickAsync();
    }
}
