namespace DbClient.ViewModels;

public sealed record EditorScheme(string Name, string Background, string Text, string Gutter,
    string Keyword, string String, string Number, string Comment,
    string Selection, string Function, string Table, string Column);

public static class EditorThemes
{
    public const string Default = "Default";

    public static readonly EditorScheme[] Schemes =
    [
        new("Qorra Carbon",     "#131313", "#EEEEEE", "#5C5C5C", "#FACC15", "#5BD48A", "#FF9F43", "#7A7A7A", "#3A3416", "#7CAEFF", "#4FD1D9", "#F28CC6"),
        new("Qorra Paper",      "#FFFFFF", "#141414", "#A6A6A6", "#A16207", "#18794E", "#C2410C", "#8A8A8A", "#FEF08A", "#2563EB", "#7240D6", "#0B7A85"),
        new("One Dark",         "#282C34", "#ABB2BF", "#636D83", "#C678DD", "#98C379", "#D19A66", "#7F848E", "#3E4451", "#61AFEF", "#E5C07B", "#E06C75"),
        new("Dracula",          "#282A36", "#F8F8F2", "#6272A4", "#FF79C6", "#F1FA8C", "#BD93F9", "#6272A4", "#44475A", "#50FA7B", "#BD93F9", "#FFB86C"),
        new("Monokai",          "#272822", "#F8F8F2", "#90908A", "#F92672", "#E6DB74", "#AE81FF", "#88846F", "#49483E", "#A6E22E", "#66D9EF", "#FD971F"),
        new("Nord",             "#2E3440", "#D8DEE9", "#616E88", "#81A1C1", "#A3BE8C", "#B48EAD", "#7B88A1", "#434C5E", "#88C0D0", "#8FBCBB", "#D08770"),
        new("GitHub Dark",      "#0D1117", "#E6EDF3", "#6E7681", "#FF7B72", "#A5D6FF", "#79C0FF", "#8B949E", "#264F78", "#D2A8FF", "#FFA657", "#7EE787"),
        new("Tokyo Night",      "#1A1B26", "#C0CAF5", "#565F89", "#BB9AF7", "#9ECE6A", "#FF9E64", "#565F89", "#33467C", "#7AA2F7", "#2AC3DE", "#73DACA"),
        new("Catppuccin Mocha", "#1E1E2E", "#CDD6F4", "#7F849C", "#CBA6F7", "#A6E3A1", "#FAB387", "#9399B2", "#45475A", "#89B4FA", "#F9E2AF", "#94E2D5"),
        new("Gruvbox Dark",     "#282828", "#EBDBB2", "#7C6F64", "#FB4934", "#B8BB26", "#D3869B", "#928374", "#504945", "#8EC07C", "#FABD2F", "#83A598"),
        new("Night Owl",        "#011627", "#D6DEEB", "#4B6479", "#C792EA", "#ECC48D", "#F78C6C", "#637777", "#1D3B53", "#82AAFF", "#FFCB8B", "#7FDBCA"),
        new("Rosé Pine",        "#191724", "#E0DEF4", "#6E6A86", "#C4A7E7", "#F6C177", "#EB6F92", "#6E6A86", "#403D52", "#9CCFD8", "#EBBCBA", "#E0DEF4"),
        new("Ayu Mirage",       "#1F2430", "#CCCAC2", "#707A8C", "#FFAD66", "#D5FF80", "#DFBFFF", "#6E7C8F", "#33415E", "#FFD173", "#73D0FF", "#F28779"),
        new("Everforest Dark",  "#2D353B", "#D3C6AA", "#7A8478", "#E67E80", "#A7C080", "#D699B6", "#859289", "#475258", "#83C092", "#DBBC7F", "#7FBBB3"),
        new("Kanagawa",         "#1F1F28", "#DCD7BA", "#54546D", "#957FB8", "#98BB6C", "#D27E99", "#727169", "#2D4F67", "#7E9CD8", "#7AA89F", "#E6C384"),
        new("Solarized Dark",   "#002B36", "#839496", "#586E75", "#859900", "#2AA198", "#D33682", "#6C7F86", "#073642", "#268BD2", "#B58900", "#CB4B16"),
        new("GitHub Light",     "#FFFFFF", "#24292F", "#8C959F", "#CF222E", "#0A3069", "#0550AE", "#6E7781", "#ADD6FF", "#8250DF", "#953800", "#116329"),
        new("One Light",        "#FAFAFA", "#383A42", "#9D9D9F", "#A626A4", "#50A14F", "#986801", "#A0A1A7", "#E5E5E6", "#4078F2", "#C18401", "#E45649"),
        new("Catppuccin Latte", "#EFF1F5", "#4C4F69", "#8C8FA1", "#8839EF", "#40A02B", "#FE640B", "#7C7F93", "#CCD0DA", "#1E66F5", "#DF8E1D", "#179299"),
        new("Gruvbox Light",    "#FBF1C7", "#3C3836", "#A89984", "#9D0006", "#79740E", "#8F3F71", "#928374", "#EBDBB2", "#427B58", "#B57614", "#076678"),
        new("Ayu Light",        "#FCFCFC", "#5C6166", "#8A9199", "#FA8D3E", "#86B300", "#A37ACC", "#898D94", "#D3E1F5", "#F2AE49", "#399EE6", "#F07171"),
        new("Rosé Pine Dawn",   "#FAF4ED", "#575279", "#9893A5", "#907AA9", "#EA9D34", "#B4637A", "#9893A5", "#DFDAD9", "#56949F", "#D7827E", "#286983"),
        new("Tokyo Night Day",  "#E1E2E7", "#3760BF", "#848CB5", "#9854F1", "#587539", "#B15C00", "#848CB5", "#B7C1E3", "#2E7DE9", "#007197", "#F52A65"),
        new("Solarized Light",  "#FDF6E3", "#586E75", "#93A1A1", "#859900", "#2AA198", "#D33682", "#839496", "#EEE8D5", "#268BD2", "#B58900", "#CB4B16"),
    ];

    public static string[] Names { get; } = [Default, .. Schemes.Select(s => s.Name)];

    public static EditorScheme? Current { get; private set; }

    public static event EventHandler? Changed;

    public static void Select(string? name)
    {
        var scheme = Schemes.FirstOrDefault(s => s.Name == name);
        if (scheme == Current) return;
        Current = scheme;
        Changed?.Invoke(null, EventArgs.Empty);
    }

    public static bool IsLight(string hex)
    {
        var rgb = Convert.ToInt32(hex.TrimStart('#')[..6], 16);
        return (rgb >> 16 & 0xFF) * 0.299 + (rgb >> 8 & 0xFF) * 0.587 + (rgb & 0xFF) * 0.114 > 150;
    }
}
