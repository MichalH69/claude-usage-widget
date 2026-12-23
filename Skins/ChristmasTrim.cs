using System.Windows;
using System.Windows.Media;

namespace ClaudeUsageWidget.Skins;

/// <summary>
/// What a dial wears in its Christmas dress: a candy cane bezel, snowflakes on the face, snow lying on the rim
/// and a sprig of holly. Nothing here moves, so the dress costs nothing between redraws.
/// </summary>
internal static class ChristmasTrim
{
    private const int Stripes = 18;

    // Places on the face that keep clear of the label, the reset display and the readout. Parts of the face radius.
    private static readonly (double X, double Y, double Size)[] Flakes =
    {
        (-0.40, -0.16, 0.085), (0.43, -0.13, 0.070), (0.02, -0.56, 0.060),
    };

    private static readonly (double X, double Y)[] Specks =
    {
        (-0.24, -0.50), (0.27, -0.48), (-0.52, 0.10), (0.53, 0.12), (-0.20, -0.17), (0.22, -0.18), (-0.36, 0.50), (0.37, 0.47),
    };

    /// <summary>Red and white stripes round the bezel, over a ring that has already been shaded as a tube.</summary>
    public static void DrawBezel(DrawingContext dc, Point c, double ro, double rf)
    {
        double rm = rf + (ro - rf) * 0.45;
        dc.DrawEllipse(Vertical(0xFFFFFF, 0xD3DADF), null, c, ro, ro);

        var stripes = new StreamGeometry();
        using (var g = stripes.Open())
        {
            const double step = 360.0 / Stripes;
            for (int i = 0; i < Stripes; i++)
            {
                // The outer end runs ahead of the inner one, which gives the slant of a candy cane.
                double a = i * step;
                g.BeginFigure(Polar(c, rm, a), true, true);
                g.LineTo(Polar(c, ro, a + step * 0.4), true, false);
                g.ArcTo(Polar(c, ro, a + step * 0.9), new Size(ro, ro), 0, false, SweepDirection.Clockwise, true, false);
                g.LineTo(Polar(c, rm, a + step * 0.5), true, false);
            }
        }
        stripes.Freeze();
        dc.DrawGeometry(Vertical(0xE8242F, 0x9C0A18), null, stripes);

        // Light along the top of the tube, shade along the bottom.
        double middle = (ro + rm) / 2;
        var tube = new LinearGradientBrush(Color.FromArgb(150, 255, 255, 255), Color.FromArgb(95, 0, 0, 0), 65);
        dc.DrawEllipse(null, new Pen(tube, (ro - rm) * 0.42), c, middle, middle);
        dc.DrawEllipse(null, new Pen(Solid(Color.FromArgb(220, 60, 6, 12)), 1), c, ro, ro);

        // A gold ring between the candy cane and the glass.
        var gold = new LinearGradientBrush { StartPoint = new Point(0.18, 0), EndPoint = new Point(0.82, 1) };
        gold.GradientStops.Add(new GradientStop(Rgb(0x7A5210), 0));
        gold.GradientStops.Add(new GradientStop(Rgb(0xD9A635), 0.45));
        gold.GradientStops.Add(new GradientStop(Rgb(0xFFF0B8), 1));
        dc.DrawEllipse(gold, new Pen(Solid(Color.FromArgb(120, 0, 0, 0)), 0.8), c, rm, rm);
    }

    public static void DrawSnowfall(DrawingContext dc, Point c, double rf)
    {
        var pen = new Pen(Solid(Color.FromArgb(105, 0xE8, 0xF6, 0xFF)), Math.Max(0.6, rf * 0.011))
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round,
        };
        foreach (var (x, y, size) in Flakes)
        {
            var at = new Point(c.X + rf * x, c.Y + rf * y);
            double r = rf * size;
            for (int arm = 0; arm < 6; arm++)
            {
                double a = 90 + arm * 60;
                dc.DrawLine(pen, at, Polar(at, r, a));
                Point fork = Polar(at, r * 0.55, a);
                dc.DrawLine(pen, fork, Polar(fork, r * 0.36, a - 55));
                dc.DrawLine(pen, fork, Polar(fork, r * 0.36, a + 55));
            }
        }

        var speck = Solid(Color.FromArgb(95, 255, 255, 255));
        foreach (var (x, y) in Specks) dc.DrawEllipse(speck, null, new Point(c.X + rf * x, c.Y + rf * y), rf * 0.012, rf * 0.012);
    }

    /// <summary>Snow lying on the top of the rim, thickest in the middle, with a few drips over the bezel.</summary>
    public static void DrawSnowCap(DrawingContext dc, Point c, double ro, double rf)
    {
        const double from = -146, to = -40;
        const int steps = 60;
        double ring = ro - rf;

        var outer = new List<Point>();
        var inner = new List<Point>();
        for (int i = 0; i <= steps; i++)
        {
            double t = i / (double)steps, a = from + (to - from) * t;
            double depth = Math.Pow(Math.Sin(Math.PI * t), 0.6);
            double drip = 0.55 + 0.30 * Math.Sin(t * 31) + 0.15 * Math.Sin(t * 53 + 1);
            outer.Add(Polar(c, ro - ring * 0.12 + ring * depth * (0.42 + 0.07 * Math.Sin(t * 19)), a));
            inner.Add(Polar(c, ro - ring * 0.12 - ring * depth * 0.75 * drip, a));
        }
        inner.Reverse();

        var snow = new StreamGeometry();
        using (var g = snow.Open())
        {
            g.BeginFigure(outer[0], true, true);
            g.PolyLineTo(outer.Skip(1).Concat(inner).ToList(), true, true);
        }
        snow.Freeze();

        dc.PushTransform(new TranslateTransform(0, ring * 0.14));
        dc.DrawGeometry(Solid(Color.FromArgb(80, 0, 10, 25)), null, snow);
        dc.Pop();
        dc.DrawGeometry(Vertical(0xFFFFFF, 0xC9DFF0), new Pen(Solid(Color.FromArgb(150, 0xA9, 0xC6, 0xDC)), 0.6), snow);
    }

    /// <summary>Two holly leaves and three berries on the lower left of the bezel.</summary>
    public static void DrawHolly(DrawingContext dc, Point c, double ro, double rf)
    {
        Point at = Polar(c, (ro + rf) / 2, 135);
        double length = ro * 0.23;
        DrawLeaf(dc, at, length, 222);
        DrawLeaf(dc, at, length, 48);

        double r = ro * 0.042;
        foreach (double a in new[] { 20.0, 140, 260 })
        {
            Point berry = Polar(at, r * 1.05, a);
            var red = new RadialGradientBrush(Rgb(0xFF6A62), Rgb(0xA80716)) { GradientOrigin = new Point(0.35, 0.3) };
            dc.DrawEllipse(red, new Pen(Solid(Rgb(0x5E0510)), 0.5), berry, r, r);
            dc.DrawEllipse(Solid(Color.FromArgb(210, 255, 255, 255)), null, new Point(berry.X - r * 0.3, berry.Y - r * 0.38), r * 0.22, r * 0.22);
        }
    }

    private static void DrawLeaf(DrawingContext dc, Point at, double length, double degrees)
    {
        // Points of the edge, along the leaf and away from its middle line. Between them the edge is scooped inwards.
        (double Along, double Out)[] spikes = { (0, 0), (0.24, 0.27), (0.50, 0.33), (0.76, 0.25), (1, 0) };
        Point P(double along, double away) => new(at.X + length * along, at.Y + length * away);

        var leaf = new StreamGeometry();
        using (var g = leaf.Open())
        {
            g.BeginFigure(P(0, 0), true, true);
            for (int side = 1; side >= -1; side -= 2)
            {
                IEnumerable<(double Along, double Out)> edge = side == 1 ? spikes : spikes.Reverse();
                (double Along, double Out) last = edge.First();
                foreach (var spike in edge.Skip(1))
                {
                    g.QuadraticBezierTo(P((last.Along + spike.Along) / 2, side * (last.Out + spike.Out) / 2 * 0.62),
                        P(spike.Along, side * spike.Out), true, true);
                    last = spike;
                }
            }
        }
        leaf.Freeze();

        dc.PushTransform(new RotateTransform(degrees, at.X, at.Y));
        dc.DrawGeometry(Vertical(0x46B45A, 0x0C5A2A), new Pen(Solid(Rgb(0x06331A)), 0.7) { LineJoin = PenLineJoin.Round }, leaf);
        dc.DrawLine(new Pen(Solid(Color.FromArgb(150, 0xB8, 0xF0, 0xB0)), Math.Max(0.5, length * 0.03)), P(0.08, 0), P(0.9, 0));
        dc.Pop();
    }

    private static Point Polar(Point c, double r, double degrees)
    {
        double rad = degrees * Math.PI / 180;
        return new Point(c.X + r * Math.Cos(rad), c.Y + r * Math.Sin(rad));
    }

    private static LinearGradientBrush Vertical(int top, int bottom) => new(Rgb(top), Rgb(bottom), 90);

    private static SolidColorBrush Solid(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    private static Color Rgb(int rgb) => Color.FromRgb((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);
}
