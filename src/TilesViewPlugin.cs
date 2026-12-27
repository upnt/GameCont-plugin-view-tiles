using System.Windows;
using GameCont.Plugins;

namespace GameCont.Plugin.TilesView;

public sealed class TilesViewPlugin : IGameView
{
    public string Id => "tiles";
    public string Name => "タイル（一度にたくさん表示）";
    public string Glyph => "▦";
    public FrameworkElement Create(IGameViewHost host) => new TilesControl(host);
}
