using Microsoft.Playwright;

namespace ChoreoBrowser.Commands.Providers;

public class BrowserCommandProvider : BaseCommandProvider
{
    private IPage _page;

    public BrowserCommandProvider(IPage page)
    {
        _page = page;
        RegisterCommand("Page.GoTo", GoToAsync);
        RegisterCommand("Page.Click", ClickAsync);
        RegisterCommand("Page.ClickIfExists", ClickIfExistsAsync);
        RegisterCommand("Page.Check", CheckAsync);
        RegisterCommand("Page.Uncheck", UncheckAsync);
        RegisterCommand("Page.Fill", FillAsync);        
    }

    private async Task GoToAsync(CommandProcessor _, string[] parameters)
    {
        await _page.GotoAsync(parameters[0]);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(5000);
    }

    private async Task ClickAsync(CommandProcessor _, string[] parameters) =>
        await HighlightAndClickAsync(
            _page.Locator(parameters[0])
        );
    private async Task ClickIfExistsAsync(CommandProcessor _, string[] parameters) 
    {
        var locator = _page.Locator(parameters[0]);
        
        if (await locator.IsVisibleAsync())
        {
            await HighlightAndClickAsync(locator);
        }
    }
    
    private async Task CheckAsync(CommandProcessor _, string[] parameters) =>
        await HighlightAndCheckAsync(
            _page.Locator(parameters[0])
        );

    private async Task UncheckAsync(CommandProcessor _, string[] parameters) =>
        await HighlightAndUncheckAsync(
            _page.Locator(parameters[0])
        );                

    private async Task FillAsync(CommandProcessor _, string[] parameters) =>
        await HighlightAndFillAsync(
            _page.Locator(parameters[0]),
            parameters[1],
            parameters.Length > 2
                ? _page.Locator(parameters[2]) 
                : null
        );

    private static async Task HighlightAndClickAsync(ILocator input)
    {
        await HighlightAsync(input);
        await input.FocusAsync();
        await input.ClickAsync();
        await Task.Delay(1000);
    }

    public static async Task HighlightAndCheckAsync(ILocator input)
    {
        await HighlightAsync(input);
        await input.CheckAsync();
        await Task.Delay(1000);
    }

    public static async Task HighlightAndUncheckAsync(ILocator input)
    {
        await HighlightAsync(input);
        await input.UncheckAsync();
        await Task.Delay(1000);
    }

    public static async Task HighlightAndFillAsync(ILocator input, string value, ILocator? highlight = null)
    {
        await HighlightAsync(highlight ?? input);
        await input.ClearAsync();
        await input.ClearAsync();
        await input.FillAsync(value);
        await Task.Delay(100);
        await Task.Delay(1000);
    }

    static async Task HighlightAsync(ILocator locator)
    {
        await HighlightOverlayAsync(locator, 700);
        await Task.Delay(100);
        await HighlightOverlayAsync(locator, 100);
    }

    static async Task HighlightOverlayAsync(
        ILocator locator,
        int ms,
        string color = "rgba(255, 235, 0, 0.35)", // semi-transparent yellow
        int padding = 6,
        bool dimOutside = false                     // optional: darken everything else
    )
    {
        await locator.ScrollIntoViewIfNeededAsync();

        await locator.EvaluateAsync(@"(el, args) => {
            const rect = el.getBoundingClientRect();

            // Create the highlight overlay box
            const overlay = document.createElement('div');
            overlay.className = 'pw-highlight-overlay';
            overlay.style.position = 'fixed';
            overlay.style.left = Math.max(0, rect.left - args.padding) + 'px';
            overlay.style.top = Math.max(0, rect.top - args.padding) + 'px';
            overlay.style.width = (rect.width + args.padding * 2) + 'px';
            overlay.style.height = (rect.height + args.padding * 2) + 'px';
            overlay.style.background = args.color;                 // <- transparent fill
            overlay.style.borderRadius = '8px';
            overlay.style.pointerEvents = 'none';
            overlay.style.zIndex = '2147483647';
            overlay.style.transition = 'opacity 120ms ease-out';

            // Optional: dim everything outside the box (nice for videos)
            if (args.dimOutside) {
                overlay.style.boxShadow = '0 0 0 9999px rgba(0,0,0,0.45)';
            } else {
                overlay.style.boxShadow = '0 0 0 2px rgba(0,0,0,0.25)'; // subtle edge
            }

            document.body.appendChild(overlay);

            // auto-remove after args.ms with a quick fade
            setTimeout(() => {
            overlay.style.opacity = '0';
            overlay.addEventListener('transitionend', () => overlay.remove(), { once: true });
            }, args.ms);
        }", new { ms, color, padding, dimOutside });

        await Task.Delay(ms + 10);
    }
}