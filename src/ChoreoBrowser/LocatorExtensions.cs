using System.Net.NetworkInformation;
using Microsoft.Playwright;

namespace PlaywrightExtensions;

public static class LocatorExtensions
{

    public static async Task<bool> ExistsAsync(this IPage page, string selector) =>
        await page.Locator(selector).IsVisibleAsync();    

    public static async Task HighlightAndClickAsync(this ILocator input)
    {
        await HighlightAsync(input);
        await input.FocusAsync();
        await input.ClickAsync();
        await Task.Delay(1000);
    }

    public static async Task HighlightAndCheckAsync(this ILocator input)
    {
        await HighlightAsync(input);
        await input.CheckAsync();
        await Task.Delay(1000);
    }

    public static async Task HighlightAndUncheckAsync(this ILocator input)
    {
        await HighlightAsync(input);
        await input.UncheckAsync();
        await Task.Delay(1000);
    }

    public static async Task HighlightAndFillAsync(this ILocator input, string value, ILocator? highlight = null)
    {
        await HighlightAsync(highlight ?? input);
        await input.ClearAsync();
        await input.ClearAsync();
        await input.FillAsync(value);
        //await input.PressAsync("Enter");
        //await input.PressAsync("Enter");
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