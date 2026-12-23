using System.Windows;
using System.Windows.Media;

namespace ClaudeUsageWidget.Skins;

/// <summary>
/// A small Christmas tree that stands in front of the gauges, with presents under it. The baubles glint in turn.
/// The tree itself is drawn once; only the glints are drawn again as time goes by.
/// </summary>
public sealed class ChristmasTree : FrameworkElement
{
    /// <summary>The tree is drawn on a sheet of this size and scaled to the size of the element.</summary>
    public const double SheetWidth = 60, SheetHeight = 66;

    public static readonly DependencyProperty OpenedProperty = DependencyProperty.Register(nameof(Opened), typeof(bool), typeof(ChristmasTree),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>The presents have been opened.</summary>
    public bool Opened { get => (bool)GetValue(OpenedProperty); set => SetValue(OpenedProperty, value); }

    private static readonly Point Star = new(30, 6);

    private static readonly (double X, double Y, int Colour)[] Baubles =
    {
        (30.5, 15, 0xE3202C), (25.8, 21, 0xF2B72E), (34.6, 22.5, 0x3E8BE8), (21.6, 32, 0x3E8BE8), (29.4, 29, 0xE8EDF2),
        (37.6, 32.6, 0xE3202C), (15.8, 45, 0xE3202C), (24.6, 41.5, 0xF2B72E), (34.4, 40.5, 0xD24BC0), (43.6, 45, 0xF2B72E),
    };

    /// <summary>A present: its left edge, the floor it stands on, its size, its paper and its ribbon.</summary>
    private readonly record struct Gift(double X, double Floor, double Width, double Height, int Paper, int Ribbon);

    private static readonly Gift[] Gifts =
    {
        new(5, 62, 14, 11, 0xD0212F, 0xFFD873), new(41, 62, 14, 10, 0x2F6FCB, 0xF4F7FA), new(23, 64, 14, 9, 0xF0B93A, 0xC01828),
    };

    private readonly DrawingVisual glints = new();

    public ChristmasTree()
    {
        AddVisualChild(glints);
        Animate(0.6);
    }

    protected override int VisualChildrenCount => 1;

    protected override Visual GetVisualChild(int index) => glints;

    protected override void OnRenderSizeChanged(SizeChangedInfo info)
    {
        base.OnRenderSizeChanged(info);
        glints.Transform = Sheet;
    }

    private Transform Sheet => new ScaleTransform(ActualWidth / SheetWidth, ActualHeight / SheetHeight);

    /// <summary>Each bauble flashes once in its own few seconds, and the star on the top glows slowly.</summary>
    public void Animate(double now)
    {
        using DrawingContext dc = glints.RenderOpen();

        double glow = 0.5 + 0.5 * Math.Sin(now * 1.9);
        DrawHalo(dc, Star, 7.5 + glow * 1.5, Rgb(0xFFE08A), 0.35 + 0.35 * glow);

        for (int i = 0; i < Baubles.Length; i++)
        {
            var (x, y, colour) = Baubles[i];
            double wave = Math.Max(0, Math.Sin(now * (1.25 + i % 3 * 0.22) + i * 2.4));
            double flash = Math.Pow(wave, 5);
            if (flash < 0.02) continue;
            DrawHalo(dc, new Point(x, y), 4.2, Mix(Rgb(colour), Colors.White, 0.35), 0.75 * flash);
            DrawSparkle(dc, new Point(x - 0.6, y - 0.7), 1.2 + 2.6 * flash, flash);
        }
    }

    protected override void OnRender(DrawingContext dc)
    {
        if (ActualWidth <= 0 || ActualHeight <= 0) return;
        dc.PushTransform(Sheet);

        var shade = new RadialGradientBrush(Color.FromArgb(150, 0, 0, 0), Color.FromArgb(0, 0, 0, 0));
        dc.DrawEllipse(shade, null, new Point(30, 62.5), 30, 4.5);

        dc.DrawRectangle(Across(0x8A5A30, 0x4A2C14), null, new Rect(27.4, 46, 5.2, 13));
        DrawBoughs(dc, 24, 49, 19.5);
        DrawBoughs(dc, 14.5, 36.5, 14.5);
        DrawBoughs(dc, 6.5, 24.5, 9.5);

        DrawGarland(dc, new Point(23.4, 18.4), new Point(36.4, 23.6), 3.2);
        DrawGarland(dc, new Point(18.8, 28.6), new Point(41.2, 34.4), 4.4);
        DrawGarland(dc, new Point(14.4, 40.4), new Point(46.2, 45.4), 5);

        foreach (var (x, y, colour) in Baubles) DrawBall(dc, new Point(x, y), 2, colour);
        DrawStar(dc, Star, 5);

        foreach (Gift gift in Gifts)
        {
            if (Opened) DrawOpened(dc, gift);
            else DrawWrapped(dc, gift);
        }
        if (Opened) DrawScraps(dc);
        dc.Pop();
    }

    // ---- the tree ----

    /// <summary>One tier of branches: a cone whose lower edge hangs in five tips, each with a little snow.</summary>
    private static void DrawBoughs(DrawingContext dc, double top, double bottom, double half)
    {
        const int tips = 5;
        const double middle = 30;
        double height = bottom - top;
        // The edge curves down towards the middle, as the rim of a cone seen from the front does.
        Point Rim(double t) => new(middle - half + 2 * half * t, bottom - height * 0.16 * Math.Pow(2 * t - 1, 2));

        var tier = new StreamGeometry();
        var snow = new StreamGeometry();
        using (var g = tier.Open())
        using (var s = snow.Open())
        {
            g.BeginFigure(new Point(middle, top), true, true);
            g.QuadraticBezierTo(new Point(middle - half * 0.35, top + height * 0.6), Rim(0), true, true);
            for (int i = 0; i < tips; i++)
            {
                Point a = Rim(i / (double)tips), b = Rim((i + 1.0) / tips);
                var notch = new Point((a.X + b.X) / 2, Math.Min(a.Y, b.Y) - height * 0.13);
                g.QuadraticBezierTo(new Point((a.X + notch.X) / 2, notch.Y + height * 0.05), notch, true, true);
                g.QuadraticBezierTo(new Point((b.X + notch.X) / 2, notch.Y + height * 0.05), b, true, true);
            }
            g.QuadraticBezierTo(new Point(middle + half * 0.35, top + height * 0.6), new Point(middle, top), true, true);

            for (int i = 0; i <= tips; i++)
            {
                Point p = Rim(i / (double)tips);
                double inward = (middle - p.X) * 0.07;
                s.BeginFigure(new Point(p.X, p.Y + 0.1), true, true);
                s.QuadraticBezierTo(new Point(p.X - 1.9 + inward, p.Y - 1.4), new Point(p.X + inward, p.Y - 2.3), true, true);
                s.QuadraticBezierTo(new Point(p.X + 1.9 + inward, p.Y - 1.4), new Point(p.X, p.Y + 0.1), true, true);
            }
        }
        tier.Freeze();
        snow.Freeze();

        var green = new LinearGradientBrush { StartPoint = new Point(0.25, 0), EndPoint = new Point(0.75, 1) };
        green.GradientStops.Add(new GradientStop(Rgb(0x58C46A), 0));
        green.GradientStops.Add(new GradientStop(Rgb(0x1F8A41), 0.5));
        green.GradientStops.Add(new GradientStop(Rgb(0x0A4A22), 1));
        dc.DrawGeometry(green, new Pen(Solid(Rgb(0x052C14)), 0.6) { LineJoin = PenLineJoin.Round }, tier);
        dc.DrawGeometry(Solid(Color.FromArgb(235, 0xF4, 0xFA, 0xFF)), null, snow);
    }

    private static void DrawGarland(DrawingContext dc, Point from, Point to, double sag)
    {
        var line = new StreamGeometry();
        using (var g = line.Open())
        {
            g.BeginFigure(from, false, false);
            g.QuadraticBezierTo(new Point((from.X + to.X) / 2, (from.Y + to.Y) / 2 + sag), to, true, true);
        }
        line.Freeze();
        dc.DrawGeometry(null, new Pen(Solid(Color.FromArgb(120, 0x3A, 0x26, 0x00)), 1.3), line);
        dc.DrawGeometry(null, new Pen(Solid(Rgb(0xFFD766)), 0.8), line);
    }

    private static void DrawBall(DrawingContext dc, Point at, double r, int colour)
    {
        Color paint = Rgb(colour);
        var body = new RadialGradientBrush { GradientOrigin = new Point(0.34, 0.28) };
        body.GradientStops.Add(new GradientStop(Mix(paint, Colors.White, 0.7), 0));
        body.GradientStops.Add(new GradientStop(paint, 0.45));
        body.GradientStops.Add(new GradientStop(Mix(paint, Colors.Black, 0.55), 1));
        dc.DrawEllipse(body, new Pen(Solid(Color.FromArgb(150, 0, 0, 0)), 0.35), at, r, r);
    }

    private static void DrawStar(DrawingContext dc, Point at, double r)
    {
        var star = new StreamGeometry();
        using (var g = star.Open())
        {
            g.BeginFigure(Polar(at, r, -90), true, true);
            for (int i = 1; i < 10; i++) g.LineTo(Polar(at, i % 2 == 0 ? r : r * 0.45, -90 + i * 36), true, true);
        }
        star.Freeze();
        dc.DrawGeometry(Down(0xFFF6C4, 0xF0A418), new Pen(Solid(Rgb(0x8A5600)), 0.5) { LineJoin = PenLineJoin.Round }, star);
    }

    // ---- the presents ----

    private static void DrawWrapped(DrawingContext dc, Gift gift)
    {
        double top = gift.Floor - gift.Height, middle = gift.X + gift.Width / 2;
        DrawBox(dc, gift, top);

        // The lid, a little wider than the box, and the bow on it.
        dc.DrawRectangle(Down(Light(gift.Paper), gift.Paper), Outline, new Rect(gift.X - 0.7, top - 0.6, gift.Width + 1.4, 2.8));
        dc.DrawRectangle(Solid(Rgb(gift.Ribbon)), null, new Rect(middle - 1.1, top - 0.6, 2.2, 2.8));
        DrawBow(dc, new Point(middle, top - 0.7), gift.Ribbon);
    }

    /// <summary>The box stands open with a toy looking out, and its lid leans against its side.</summary>
    private static void DrawOpened(DrawingContext dc, Gift gift)
    {
        int which = Array.IndexOf(Gifts, gift);
        double height = gift.Height * 0.72, top = gift.Floor - height, middle = gift.X + gift.Width / 2;

        // The far wall and the dark inside.
        var inside = new StreamGeometry();
        using (var g = inside.Open())
        {
            g.BeginFigure(new Point(gift.X, top + 0.2), true, true);
            g.LineTo(new Point(gift.X + 1.4, top - 2.4), true, false);
            g.LineTo(new Point(gift.X + gift.Width - 1.4, top - 2.4), true, false);
            g.LineTo(new Point(gift.X + gift.Width, top + 0.2), true, false);
        }
        inside.Freeze();
        dc.DrawGeometry(Solid(Mix(Rgb(gift.Paper), Colors.Black, 0.65)), Outline, inside);

        switch (which)
        {
            case 0: DrawTeddy(dc, new Point(middle, top - 2.6)); break;
            case 1: DrawToyBall(dc, new Point(middle, top - 1.6)); break;
            default: DrawCane(dc, new Point(middle, top)); break;
        }
        DrawBox(dc, gift, top);

        // Outer lids lean outwards, the middle one lies tilted on the floor in front of its box.
        double side = which == 0 ? gift.X + gift.Width + 0.6 : which == 1 ? gift.X - 0.6 : middle + 7.5;
        double tilt = which == 0 ? 68 : which == 1 ? -68 : 16;
        var at = new Point(side, which == 2 ? gift.Floor - 0.6 : gift.Floor - 4.6);
        double length = gift.Width * 0.72;
        dc.PushTransform(new RotateTransform(tilt, at.X, at.Y));
        dc.DrawRectangle(Down(Light(gift.Paper), gift.Paper), Outline, new Rect(at.X - length / 2, at.Y - 1, length, 2));
        dc.DrawRectangle(Solid(Rgb(gift.Ribbon)), null, new Rect(at.X - 0.9, at.Y - 1, 1.8, 2));
        dc.Pop();
    }

    private static void DrawBox(DrawingContext dc, Gift gift, double top)
    {
        var box = new Rect(gift.X, top, gift.Width, gift.Floor - top);
        dc.DrawRectangle(Across(Light(gift.Paper), Dark(gift.Paper)), Outline, box);
        dc.DrawRectangle(Across(gift.Ribbon, Dark(gift.Ribbon)), null, new Rect(gift.X + gift.Width / 2 - 1.1, top, 2.2, box.Height));
    }

    private static void DrawBow(DrawingContext dc, Point at, int colour)
    {
        var bow = new StreamGeometry();
        using (var g = bow.Open())
        {
            foreach (int side in new[] { -1, 1 })
            {
                g.BeginFigure(at, true, true);
                g.BezierTo(new Point(at.X + side * 1.5, at.Y - 4.6), new Point(at.X + side * 6, at.Y - 3.4), at, true, true);
            }
        }
        bow.Freeze();
        dc.DrawGeometry(Down(Light(colour), Dark(colour)), Outline, bow);
        dc.DrawEllipse(Solid(Rgb(colour)), Outline, new Point(at.X, at.Y - 0.5), 0.9, 0.9);
    }

    private static void DrawTeddy(DrawingContext dc, Point at)
    {
        Brush fur = Down(0xC98A4B, 0x8A5526), snout = Solid(Rgb(0xF0D0A0)), black = Solid(Rgb(0x20120A));
        foreach (int side in new[] { -1, 1 }) dc.DrawEllipse(fur, Outline, new Point(at.X + side * 2.7, at.Y - 2.6), 1.4, 1.4);
        dc.DrawEllipse(fur, Outline, at, 3.7, 3.5);
        dc.DrawEllipse(snout, null, new Point(at.X, at.Y + 1), 1.6, 1.2);
        dc.DrawEllipse(black, null, new Point(at.X, at.Y + 0.5), 0.6, 0.45);
        foreach (int side in new[] { -1, 1 }) dc.DrawEllipse(black, null, new Point(at.X + side * 1.4, at.Y - 0.8), 0.45, 0.5);
    }

    private static void DrawToyBall(DrawingContext dc, Point at)
    {
        DrawBall(dc, at, 3.9, 0xF0483A);
        dc.PushClip(new EllipseGeometry(at, 3.7, 3.7));
        dc.DrawEllipse(null, new Pen(Solid(Color.FromArgb(225, 255, 255, 255)), 1.3), new Point(at.X - 3.6, at.Y + 0.6), 4.2, 5);
        dc.Pop();
    }

    private static void DrawCane(DrawingContext dc, Point foot)
    {
        var cane = new StreamGeometry();
        using (var g = cane.Open())
        {
            g.BeginFigure(new Point(foot.X - 1.6, foot.Y + 1), false, false);
            g.LineTo(new Point(foot.X - 1.6, foot.Y - 5), true, false);
            g.ArcTo(new Point(foot.X + 2.8, foot.Y - 5), new Size(2.2, 2.2), 0, true, SweepDirection.Clockwise, true, false);
        }
        cane.Freeze();
        dc.DrawGeometry(null, new Pen(Solid(Rgb(0x5E0510)), 2.4), cane);
        dc.DrawGeometry(null, new Pen(Brushes.White, 1.8), cane);
        dc.DrawGeometry(null, new Pen(Solid(Rgb(0xDD1F2D)), 1.8) { DashStyle = new DashStyle(new[] { 0.7, 0.7 }, 0), DashCap = PenLineCap.Flat }, cane);
    }

    /// <summary>Ribbon and torn paper left on the floor.</summary>
    private static void DrawScraps(DrawingContext dc)
    {
        foreach (var (x, y, colour) in new[] { (1.5, 63.0, 0xFFD873), (50.0, 63.6, 0xF4F7FA), (17.0, 64.0, 0xE3202C) })
        {
            var curl = new StreamGeometry();
            using (var g = curl.Open())
            {
                g.BeginFigure(new Point(x, y), false, false);
                g.BezierTo(new Point(x + 1.5, y - 3.4), new Point(x + 3, y + 2.6), new Point(x + 4.2, y - 0.8), true, true);
                g.BezierTo(new Point(x + 5, y - 2.6), new Point(x + 6.4, y + 1), new Point(x + 7, y - 0.6), true, true);
            }
            curl.Freeze();
            dc.DrawGeometry(null, new Pen(Solid(Rgb(colour)), 0.9) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, curl);
        }
    }

    // ---- light ----

    private static void DrawHalo(DrawingContext dc, Point at, double r, Color colour, double strength)
    {
        Color full = Color.FromArgb((byte)(255 * strength), colour.R, colour.G, colour.B);
        dc.DrawEllipse(new RadialGradientBrush(full, Color.FromArgb(0, colour.R, colour.G, colour.B)), null, at, r, r);
    }

    private static void DrawSparkle(DrawingContext dc, Point at, double r, double strength)
    {
        var rays = new StreamGeometry();
        using (var g = rays.Open())
        {
            g.BeginFigure(Polar(at, r, -90), true, true);
            for (int i = 1; i < 8; i++) g.LineTo(Polar(at, i % 2 == 0 ? r : r * 0.18, -90 + i * 45), true, false);
        }
        rays.Freeze();
        dc.DrawGeometry(Solid(Color.FromArgb((byte)(255 * strength), 255, 255, 255)), null, rays);
    }

    // ---- helpers ----

    private static readonly Pen Outline = Frozen(new Pen(Solid(Color.FromArgb(170, 0x14, 0x0A, 0x0A)), 0.45));

    private static Pen Frozen(Pen pen)
    {
        pen.Freeze();
        return pen;
    }

    private static Point Polar(Point c, double r, double degrees)
    {
        double rad = degrees * Math.PI / 180;
        return new Point(c.X + r * Math.Cos(rad), c.Y + r * Math.Sin(rad));
    }

    private static LinearGradientBrush Down(int top, int bottom) => new(Rgb(top), Rgb(bottom), 90);

    private static LinearGradientBrush Down(Color top, int bottom) => new(top, Rgb(bottom), 90);

    private static LinearGradientBrush Down(Color top, Color bottom) => new(top, bottom, 90);

    private static LinearGradientBrush Across(int left, int right) => new(Rgb(left), Rgb(right), 0);

    private static LinearGradientBrush Across(int left, Color right) => new(Rgb(left), right, 0);

    private static LinearGradientBrush Across(Color left, Color right) => new(left, right, 0);

    private static Color Light(int rgb) => Mix(Rgb(rgb), Colors.White, 0.3);

    private static Color Dark(int rgb) => Mix(Rgb(rgb), Colors.Black, 0.35);

    private static SolidColorBrush Solid(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    private static Color Rgb(int rgb) => Color.FromRgb((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);

    private static Color Mix(Color a, Color b, double t) => Color.FromRgb(
        (byte)(a.R + (b.R - a.R) * t),
        (byte)(a.G + (b.G - a.G) * t),
        (byte)(a.B + (b.B - a.B) * t));
}
