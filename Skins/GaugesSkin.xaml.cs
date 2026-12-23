using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace ClaudeUsageWidget.Skins;

public partial class GaugesSkin : UserControl, IWidgetSkin
{
    private bool compact, hovered;

    // The widget runs for weeks, so it has to notice by itself that the season has begun or ended.
    private readonly DispatcherTimer calendar = new() { Interval = TimeSpan.FromMinutes(1) };

    // Only the Christmas dress moves by itself: the snow and the glinting tree.
    private readonly SkinClock clock;
    private bool skipTick;

    public GaugesSkin()
    {
        InitializeComponent();
        Compact = false;
        clock = new SkinClock(this, () => hovered, Tick);
        DressFor(DateTime.Today);
        calendar.Tick += (_, _) => DressFor(DateTime.Today);
        Loaded += (_, _) => calendar.Start();
        Unloaded += (_, _) => calendar.Stop();
    }

    private void Tick(double now, double step)
    {
        // Snow falls slowly, so half the clock's pace is enough and costs half as much.
        skipTick = !skipTick;
        if (skipTick) return;
        foreach (GaugeDial dial in Dials) dial.Snow(now);
        Tree.Animate(now);
    }

    // The empty corner beside the large dial.
    public Point GearCenter => compact ? new(11, 11) : new(13, 13);

    public double GearScale => 1;

    public bool Compact
    {
        get => compact;
        set
        {
            compact = value;

            // The small version is not the large one scaled down: the two side dials give up less of their
            // size than the main one, or nobody could read them.
            (Width, Height) = value ? (208, 174) : (306, 244);
            Place(SessionDial, value ? new Rect(2, 15, 142, 142) : new Rect(0, 10, 222, 222));
            Place(WeeklyDial, value ? new Rect(120, 2, 86, 86) : new Rect(184, 2, 122, 122));
            Place(FableDial, value ? new Rect(120, 84, 86, 86) : new Rect(184, 118, 122, 122));
            Place(Tree, value ? new Rect(94, 130, 41, 45) : new Rect(150, 179, 61, 67));
            foreach (GaugeDial dial in Dials) dial.Compact = value;
        }
    }

    public bool Hovered
    {
        get => hovered;
        set
        {
            hovered = value;
            foreach (GaugeDial dial in Dials) dial.Hovered = value;
        }
    }

    /// <summary>Every year from 1 December to 1 January, both days included, the dials wear their Christmas dress
    /// and a tree stands by them. The presents under it are wrapped until 24 December, when they are opened.</summary>
    internal void DressFor(DateTime day)
    {
        bool christmas = day.Month == 12 || day is { Month: 1, Day: 1 };
        foreach (GaugeDial dial in Dials) dial.Christmas = christmas;
        Tree.Visibility = christmas ? Visibility.Visible : Visibility.Collapsed;
        Tree.Opened = day is { Month: 12, Day: >= 24 } or { Month: 1 };
        clock.Running = christmas;
    }

    private GaugeDial[] Dials => new[] { SessionDial, WeeklyDial, FableDial };

    private static void Place(FrameworkElement piece, Rect at)
    {
        Canvas.SetLeft(piece, at.X);
        Canvas.SetTop(piece, at.Y);
        piece.Width = at.Width;
        piece.Height = at.Height;
    }
}
