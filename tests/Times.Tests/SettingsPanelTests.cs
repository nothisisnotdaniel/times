using Spectre.Console.Rendering;
using Spectre.Console.Testing;

namespace Times.Tests;

public sealed class SettingsPanelTests
{
    private const int Width = 80;

    private static string[] Render(IRenderable panel, int width = Width)
    {
        TestConsole console = new TestConsole();
        console.Profile.Width = width;
        console.Write(panel);
        return console.Output.TrimEnd('\n').Split('\n');
    }

    private static string RenderAnsi(IRenderable panel)
    {
        TestConsole console = new TestConsole().EmitAnsiSequences();
        console.Profile.Width = Width;
        console.Write(panel);
        return console.Output;
    }

    private static string Inner(string line)
    {
        Assert.StartsWith("│ ", line);
        Assert.EndsWith(" │", line);
        return line[2..^2].TrimEnd();
    }

    private static SettingValues Defaults() => SettingValues.Defaults(SettingsStoreTests.Registry());

    // AC-3
    [Fact]
    public void Panel_HasSettingsHeader_OneRowPerSetting_AndTheKeyLine()
    {
        string[] lines = Render(SettingsPanel.Render(SettingsStoreTests.Registry(), Defaults(), 0, null));

        Assert.StartsWith("╭─Settings─", lines[0]);
        Assert.StartsWith("╰", lines[^1]);
        Assert.All(lines, l => Assert.Equal(Width, l.Length));
        Assert.Equal(6, lines.Length);
        Assert.Equal("› round   off   Round times", Inner(lines[1]));
        Assert.Equal("  target  480   Daily target", Inner(lines[2]));
        Assert.Equal("  theme   dark  Theme", Inner(lines[3]));
        Assert.Equal("↑/↓ move · Enter/Space change · Esc close", Inner(lines[4]));
    }

    // AC-3, AC-6
    [Fact]
    public void Panel_ShowsCurrentValues_OnOffAsOnOff_AndMarksTheSelectedRow()
    {
        SettingValues values = Defaults().With("round", true).With("target", -10).With("theme", "light");

        string[] lines = Render(SettingsPanel.Render(SettingsStoreTests.Registry(), values, 2, null));

        Assert.Equal("  round   on     Round times", Inner(lines[1]));
        Assert.Equal("  target  -10    Daily target", Inner(lines[2]));
        Assert.Equal("› theme   light  Theme", Inner(lines[3]));
    }

    // AC-3
    [Fact]
    public void Panel_Colours_GreyBorder_BoldSteelblueHeader_SteelblueNames_GreyDescriptionsAndKeys()
    {
        string output = RenderAnsi(SettingsPanel.Render(SettingsStoreTests.Registry(), Defaults(), 0, null));

        Assert.Matches(@"\x1b\[(90|38;5;8)m╭─", output);
        Assert.Matches(@"\x1b\[1;38;5;75mSettings", output);
        Assert.Matches(@"\x1b\[38;5;75mround", output);
        Assert.Matches(@"\x1b\[(90|38;5;8)mRound times", output);
        Assert.Matches(@"\x1b\[(90|38;5;8)m↑/↓ move", output);
        Assert.Matches(@"\x1b\[1;38;5;75m›", output);
    }

    // AC-3
    [Fact]
    public void Panel_EscapesNamesValuesAndDescriptions()
    {
        SettingsRegistry registry = new SettingsRegistry();
        registry.RegisterChoice("theme", "Pick [bold]one[/] of [x]", "[red]x[/]", ["[red]x[/]", "[b]"]);

        string[] lines = Render(SettingsPanel.Render(registry, SettingValues.Defaults(registry), 0, null));

        Assert.Equal("› theme  [red]x[/]  Pick [bold]one[/] of [x]", Inner(lines[1]));
    }

    // AC-3
    [Fact]
    public void LongLines_AreCut_NeverWrapped()
    {
        SettingsRegistry registry = new SettingsRegistry();
        registry.RegisterOnOff("round", new string('d', 200), false);

        string[] lines = Render(SettingsPanel.Render(registry, SettingValues.Defaults(registry), 0, null));

        Assert.Equal(4, lines.Length);
        Assert.EndsWith("… │", lines[1]);
    }

    // AC-1 (091)
    [Fact]
    public void DefaultRegistry_ListsTheDailyTarget()
    {
        SettingsRegistry registry = SettingsRegistry.CreateDefault();
        string[] lines = Render(SettingsPanel.Render(registry, SettingValues.Defaults(registry), 0, null));

        Assert.Contains(lines, l => l.Contains("daily-target", StringComparison.Ordinal) && l.Contains("480", StringComparison.Ordinal));
        Assert.DoesNotContain(lines, l => l.Contains("No settings exist yet.", StringComparison.Ordinal));
    }

    // AC-4
    [Fact]
    public void NoSettings_ShowsTheGreyNote_AndOnlyEsc()
    {
        SettingsRegistry empty = new SettingsRegistry();
        string[] lines = Render(SettingsPanel.Render(empty, SettingValues.Defaults(empty), 0, null));
        string output = RenderAnsi(SettingsPanel.Render(empty, SettingValues.Defaults(empty), 0, null));

        Assert.Equal(4, lines.Length);
        Assert.Equal("No settings exist yet.", Inner(lines[1]));
        Assert.Equal("Esc close", Inner(lines[2]));
        Assert.Matches(@"\x1b\[(90|38;5;8)mNo settings exist yet\.", output);
        Assert.DoesNotContain("›", output);
    }

    // AC-10
    [Fact]
    public void Unreadable_ShowsRedReason_GreyNextStep_ThenTheDefaults()
    {
        string reason = "settings.json has a wrong value for \"[x]\".";
        string[] lines = Render(SettingsPanel.Render(SettingsStoreTests.Registry(), Defaults(), 0, reason));
        string output = RenderAnsi(SettingsPanel.Render(SettingsStoreTests.Registry(), Defaults(), 0, reason));

        Assert.Equal("The settings cannot be read: settings.json has a wrong value for \"[x]\".", Inner(lines[1]));
        Assert.Equal("Fix or delete settings.json in the data folder (help shows where).", Inner(lines[2]));
        Assert.Equal("› round   off   Round times", Inner(lines[3]));
        Assert.Matches(@"\x1b\[38;5;9mThe settings cannot be read:", output);
        Assert.Matches(@"\x1b\[(90|38;5;8)mFix or delete settings\.json", output);
        Assert.Equal(3, SettingsPanel.LineOf(0, unreadable: true, fallbacks: 0));
        Assert.Equal(2, SettingsPanel.LineOf(1, unreadable: false, fallbacks: 0));
        Assert.DoesNotContain("wrong value for \"round\"", output);
    }

    // 311 AC-6
    [Fact]
    public void Fallback_ShowsYellowLineAboveTheRows_TheDefault_AndNoRedLine()
    {
        SettingsRegistry registry = SettingsRegistry.CreateDefault();
        SettingValues values = SettingValues.FromJson(registry,
            "{\"settings\":{\"daily-target\":600,\"holiday-country\":\"Germany\",\"holiday-state\":\"XX\"}}");
        int row = registry.Settings.ToList().FindIndex(s => s.Name == "holiday-state");

        string[] lines = Render(SettingsPanel.Render(registry, values, row, null), 200);
        string output = RenderAnsi(SettingsPanel.Render(registry, values, row, null));

        Assert.Equal(
            "! settings.json has a wrong value for \"holiday-state\": its default none is used. "
            + "Valid: none, BB, BE, BW, BY, HB, HE, HH, MV, NI, NW, RP, SH, SL, SN, ST, TH.",
            Inner(lines[1]));
        Assert.StartsWith("  daily-target", Inner(lines[2]));
        Assert.Matches(@"^› holiday-state +none ", Inner(lines[SettingsPanel.LineOf(row, false, 1)]));
        Assert.Matches(@"\x1b\[(33|93|38;5;11)m! settings\.json has a wrong value", output);
        Assert.DoesNotContain("cannot be read", output);
        Assert.Equal(1 + 1 + row, SettingsPanel.LineOf(row, false, 1));
    }

    // 311 AC-6
    [Fact]
    public void TwoFallbacks_GiveTwoLines_InFileOrder_AndLineOfCountsThem()
    {
        SettingValues values = SettingValues.FromJson(SettingsStoreTests.Registry(), "{\"settings\":{\"theme\":\"blue\",\"round\":1}}");

        string[] lines = Render(SettingsPanel.Render(SettingsStoreTests.Registry(), values, 0, null), 120);

        Assert.Equal("! settings.json has a wrong value for \"theme\": its default dark is used. Valid: dark, light, [red]x[/].", Inner(lines[1]));
        Assert.Equal("! settings.json has a wrong value for \"round\": its default false is used. Valid: true, false.", Inner(lines[2]));
        Assert.Equal("› round   off   Round times", Inner(lines[SettingsPanel.LineOf(0, false, 2)]));
        Assert.Equal("  theme   dark  Theme", Inner(lines[SettingsPanel.LineOf(2, false, 2)]));
        Assert.Equal(3, SettingsPanel.LineOf(0, false, 2));
        Assert.Equal(5, SettingsPanel.LineOf(2, false, 2));
    }

    // 311 AC-6
    [Fact]
    public void FallbackLine_IsCutNeverWrapped()
    {
        SettingsRegistry registry = new SettingsRegistry();
        string name = new string('n', 40);
        registry.RegisterOnOff(name, "x", false);
        SettingValues values = SettingValues.FromJson(registry, $"{{\"settings\":{{\"{name}\":1}}}}");

        string[] lines = Render(SettingsPanel.Render(registry, values, 0, null));

        Assert.Equal(5, lines.Length);
        Assert.StartsWith("│ ! settings.json has a wrong value for \"nnn", lines[1]);
        Assert.EndsWith("… │", lines[1]);
        Assert.Equal(Width, lines[1].Length);
    }

    // 562 AC-1
    [Fact]
    public void FallbackLine_Choice_NamesTheDefault_AndEveryOption_InOrder_MarkupShownLiterally()
    {
        SettingsStoreTests.Registry().TryGet("theme", out Setting theme);
        SettingValues values = SettingValues.FromJson(SettingsStoreTests.Registry(), "{\"settings\":{\"theme\":\"blue\"}}");

        string[] lines = Render(SettingsPanel.Render(SettingsStoreTests.Registry(), values, 0, null), 120);

        string expected = "! settings.json has a wrong value for \"theme\": its default dark is used. Valid: dark, light, [red]x[/].";
        Assert.Equal(expected, SettingsPanel.FallbackLine(theme));
        Assert.Equal(expected, Inner(lines[1]));
        Assert.Equal("dark, light, [red]x[/]", SettingsPanel.ValidValues(theme));
    }

    // 562 AC-2
    [Fact]
    public void FallbackLine_Number_NamesTheDefault_AndTheRange_WithANegativeMinimum()
    {
        SettingsStoreTests.Registry().TryGet("target", out Setting target);
        SettingValues values = SettingValues.FromJson(SettingsStoreTests.Registry(), "{\"settings\":{\"target\":721}}");

        string[] lines = Render(SettingsPanel.Render(SettingsStoreTests.Registry(), values, 0, null), 120);

        string expected = "! settings.json has a wrong value for \"target\": its default 480 is used. Valid: a whole number from -10 to 720.";
        Assert.Equal(expected, SettingsPanel.FallbackLine(target));
        Assert.Equal(expected, Inner(lines[1]));
    }

    // 562 AC-2
    [Fact]
    public void FallbackLine_Number_UsesInvariantDigits()
    {
        SettingsRegistry registry = SettingsRegistry.CreateDefault();
        registry.TryGet("daily-target", out Setting target);

        Assert.Equal(
            "! settings.json has a wrong value for \"daily-target\": its default 480 is used. Valid: a whole number from 0 to 1440.",
            SettingsPanel.FallbackLine(target));
    }

    // 562 AC-3
    [Fact]
    public void FallbackLine_OnOff_UsesTheJsonSpellings_ForBothDefaults()
    {
        SettingsRegistry registry = new SettingsRegistry();
        registry.RegisterOnOff("a", "x", false);
        registry.RegisterOnOff("b", "y", true);
        SettingValues values = SettingValues.FromJson(registry, "{\"settings\":{\"a\":\"on\",\"b\":1}}");

        string[] lines = Render(SettingsPanel.Render(registry, values, 0, null), 120);

        Assert.Equal("! settings.json has a wrong value for \"a\": its default false is used. Valid: true, false.", Inner(lines[1]));
        Assert.Equal("! settings.json has a wrong value for \"b\": its default true is used. Valid: true, false.", Inner(lines[2]));
        Assert.Matches(@"^› a +off ", Inner(lines[3]));
        Assert.Matches(@"^  b +on ", Inner(lines[4]));
    }

    // 562 AC-4
    [Fact]
    public void FallbackLine_LongerThanThePanel_IsYellow_CutWithEllipsis_AndRowsStayInPlace()
    {
        SettingsRegistry registry = SettingsRegistry.CreateDefault();
        int row = registry.Settings.ToList().FindIndex(s => s.Name == "holiday-state");
        SettingValues values = SettingValues.FromJson(registry, "{\"settings\":{\"holiday-state\":\"XX\"}}");

        string[] lines = Render(SettingsPanel.Render(registry, values, row, null));
        string output = RenderAnsi(SettingsPanel.Render(registry, values, row, null));

        Assert.StartsWith("│ ! settings.json has a wrong value for \"holiday-state\": its default none", lines[1]);
        Assert.EndsWith("… │", lines[1]);
        Assert.Equal(Width, lines[1].Length);
        Assert.Matches(@"\x1b\[(33|93|38;5;11)m! settings\.json has a wrong value for ""holiday-state"": its default none", output);
        Assert.Matches(@"^› holiday-state +none ", Inner(lines[SettingsPanel.LineOf(row, false, 1)]));
        Assert.Equal(registry.Settings.Count + 4, lines.Length);
    }

    // 562 AC-4: a fallback whose name the rendering registry does not hold still gets its line, so LineOf stays right.
    [Fact]
    public void FallbackLine_NameMissingFromTheRegistry_KeepsTheNameOnlyLine_AndTheRowsInPlace()
    {
        SettingValues values = SettingValues.FromJson(SettingsStoreTests.Registry(), "{\"settings\":{\"theme\":\"blue\"}}");
        SettingsRegistry other = new SettingsRegistry();
        other.RegisterOnOff("round", "Round times", false);

        string[] lines = Render(SettingsPanel.Render(other, values, 0, null), 120);

        Assert.Equal("! settings.json has a wrong value for \"theme\": its default is used.", Inner(lines[1]));
        Assert.Equal("› round  off  Round times", Inner(lines[SettingsPanel.LineOf(0, false, 1)]));
        Assert.Equal(5, lines.Length);
    }

    // 562 AC-1..3: a kind with no valid values to name leaves out the Valid part instead of showing "Valid: .".
    [Fact]
    public void FallbackLine_UnknownKind_LeavesOutTheValidPart()
    {
        Setting odd = new Setting("odd", "x", (SettingKind)99, "a", 0, 0, []);

        Assert.Equal(string.Empty, SettingsPanel.ValidValues(odd));
        Assert.Equal("! settings.json has a wrong value for \"odd\": its default a is used.", SettingsPanel.FallbackLine(odd));
    }
}
