
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;

namespace BPCalculator.E2ETests;

public class BloodPressureE2ETests : PageTest
{
    [Theory]
    [InlineData(145, 85, "High Blood Pressure")]
    [InlineData(125, 75, "Pre-High Blood Pressure")]
    [InlineData(100, 70, "Ideal Blood Pressure")]
    [InlineData(80, 50, "Low Blood Pressure")]
    [InlineData(80, 100, "Systolic must be greater than Diastolic")]
    public async Task Should_Display_Correct_BP_Category(
        int systolic, int diastolic, string expectedCategory)
    {
        await Page.GotoAsync("http://localhost:5000");

        await Page.Locator("#BP_Systolic").FillAsync(systolic.ToString());
        await Page.Locator("#BP_Diastolic").FillAsync(diastolic.ToString());

        await Page.Locator("input[type='submit']").ClickAsync();

        await Expect(Page.Locator("body"))
            .ToContainTextAsync(expectedCategory);
    }
    [Fact]
    public async Task Should_Display_Pulse_Pressure()
    {
        await Page.GotoAsync("http://localhost:5000");

        await Page.Locator("#BP_Systolic").FillAsync("120");
        await Page.Locator("#BP_Diastolic").FillAsync("80");

        await Page.Locator("input[type='submit']").ClickAsync();

        await Expect(Page.Locator("#pulse-pressure"))
            .ToContainTextAsync("40 mmHg");
    }
}
