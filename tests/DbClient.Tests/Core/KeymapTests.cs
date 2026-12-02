using DbClient.Core.Services;
using DbClient.ViewModels;

namespace DbClient.Tests.Core;

public sealed class KeymapTests
{
    private static readonly string[] ModifierOrder = ["Ctrl", "Shift", "Alt", "Win"];

    public static TheoryData<string> AllKeys()
    {
        var data = new TheoryData<string>();
        foreach (var keys in Keymap.Actions.Select(a => a.Default).Concat(Keymap.Presets.Values.SelectMany(p => p.Values)).Distinct())
            data.Add(keys);
        return data;
    }

    [Theory]
    [MemberData(nameof(AllKeys))]
    public void Keys_UseRecordedModifierOrder(string keys)
    {
        var mods = keys.Split('+')[..^1];
        Assert.Equal(mods.OrderBy(m => Array.IndexOf(ModifierOrder, m)), mods);
        Assert.All(mods, m => Assert.Contains(m, ModifierOrder));
    }

    [Fact]
    public void ResetShortcut_ReturnsToPresetValue()
    {
        var vm = new SettingsViewModel(new AppSettings()) { KeymapPreset = "SSMS" };
        var run = vm.Shortcuts.Single(s => s.Action.Id == "editor.run");
        Assert.Equal("Ctrl+E", run.Keys);
        Assert.False(run.IsChanged);

        vm.SetShortcut(run, "Ctrl+R");
        Assert.True(run.IsChanged);

        vm.ResetShortcutCommand.Execute(run);
        Assert.Equal("Ctrl+E", run.Keys);
        Assert.False(run.IsChanged);
    }
}
