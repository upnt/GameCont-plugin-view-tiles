using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using GameCont.Plugins;

namespace GameCont.Plugin.TilesView;

public partial class TilesControl : UserControl
{
    const string WidthSetting = "width";

    public static readonly DependencyProperty TileWidthProperty = DependencyProperty.Register(
        nameof(TileWidth), typeof(double), typeof(TilesControl),
        new PropertyMetadata(120.0, (d, _) => ((TilesControl)d).UpdateHeight()));

    public static readonly DependencyProperty TileHeightProperty = DependencyProperty.Register(
        nameof(TileHeight), typeof(double), typeof(TilesControl), new PropertyMetadata(68.0));

    public double TileWidth
    {
        get => (double)GetValue(TileWidthProperty);
        set => SetValue(TileWidthProperty, value);
    }

    public double TileHeight
    {
        get => (double)GetValue(TileHeightProperty);
        set => SetValue(TileHeightProperty, value);
    }

    public TilesControl(IGameViewHost host)
    {
        InitializeComponent();
        DataContext = host;
        if (double.TryParse(host.GetSetting(WidthSetting), CultureInfo.InvariantCulture, out var width))
            TileWidth = Math.Clamp(width, SizeSlider.Minimum, SizeSlider.Maximum);

        // ドラッグ中は何度も変わるので、ビューを離れるときと操作が終わったときだけ保存する
        void Save() => host.SetSetting(WidthSetting, Math.Round(TileWidth).ToString(CultureInfo.InvariantCulture));
        SizeSlider.LostMouseCapture += (_, _) => Save();
        SizeSlider.KeyUp += (_, _) => Save();
    }

    /// <summary>カバー画像に合わせて 16:9 にする</summary>
    void UpdateHeight() => TileHeight = Math.Round(TileWidth * 9 / 16);
}
