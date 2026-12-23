using System.Windows;
using System.Windows.Media;

namespace ClaudeUsageWidget.Skins;

/// <summary>
/// Snow falling behind the glass of one dial. The dial draws the flakes once, and after that only the transforms
/// they hang on change, so the dial's lettering is not laid out again with every step.
/// </summary>
internal sealed class Snowfall
{
    /// <summary>A flake: where it falls, how large it is, how far it falls in a second and where it starts. In parts of the face radius.</summary>
    private readonly record struct Flake(double X, double Size, double Speed, double Start);

    // The large ones fall faster, as if they were nearer.
    private static readonly Flake[] Flakes =
    {
        new(-0.44, 0.085, 0.125, 0.98), new(0.45, 0.072, 0.110, 1.00), new(0.06, 0.062, 0.095, 0.55), new(-0.68, 0.055, 0.085, 1.45),
        new(0.70, 0.060, 0.090, 0.40), new(-0.20, 0.050, 0.080, 2.05), new(0.28, 0.080, 0.120, 1.95),
        new(-0.56, 0.016, 0.060, 0.60), new(0.56, 0.016, 0.055, 1.55), new(-0.30, 0.014, 0.050, 0.35), new(0.24, 0.016, 0.060, 0.70),
        new(-0.06, 0.014, 0.050, 1.70), new(0.38, 0.014, 0.055, 0.20), new(-0.40, 0.016, 0.060, 1.85),
    };

    /// <summary>Flakes smaller than this are too small for arms and are drawn as dots.</summary>
    private const double Dot = 0.03;

    // Just above the face to just below it.
    private const double Fall = 2.24;

    private static readonly Geometry Crystal = MakeCrystal();
    private static readonly Pen Arm = MakePen();
    private static readonly Brush Speck = MakeBrush(95);

    private readonly MatrixTransform[] places = Flakes.Select(_ => new MatrixTransform()).ToArray();

    /// <summary>Sets the dials apart, so they do not snow in step.</summary>
    private readonly double phase;
    private Point center;
    private double radius, time;

    public Snowfall(double phase) => this.phase = phase;

    public void Draw(DrawingContext dc, Point c, double rf)
    {
        (center, radius) = (c, rf);
        MoveTo(time);
        for (int i = 0; i < Flakes.Length; i++)
        {
            dc.PushTransform(places[i]);
            if (Flakes[i].Size < Dot) dc.DrawEllipse(Speck, null, default, 1, 1);
            else dc.DrawGeometry(null, Arm, Crystal);
            dc.Pop();
        }
    }

    public void MoveTo(double now)
    {
        time = now;
        for (int i = 0; i < Flakes.Length; i++)
        {
            Flake flake = Flakes[i];
            double y = (flake.Start + phase + now * flake.Speed) % Fall - Fall / 2;
            double x = flake.X + 0.05 * Math.Sin(now * 0.7 + i * 1.9 + phase);

            var place = Matrix.Identity;
            place.Scale(flake.Size * radius, flake.Size * radius);
            place.Rotate(now * (i % 2 == 0 ? 14 : -11));
            place.Translate(center.X + x * radius, center.Y + y * radius);
            places[i].Matrix = place;
        }
    }

    /// <summary>A six-armed flake of radius 1 round the origin.</summary>
    private static Geometry MakeCrystal()
    {
        static Point Out(Point from, double r, double degrees) =>
            new(from.X + r * Math.Cos(degrees * Math.PI / 180), from.Y + r * Math.Sin(degrees * Math.PI / 180));

        var crystal = new StreamGeometry();
        using (var g = crystal.Open())
        {
            for (int arm = 0; arm < 6; arm++)
            {
                double a = 90 + arm * 60;
                Point fork = Out(default, 0.55, a);
                g.BeginFigure(default, false, false);
                g.LineTo(Out(default, 1, a), true, false);
                g.BeginFigure(Out(fork, 0.36, a - 55), false, false);
                g.LineTo(fork, true, false);
                g.LineTo(Out(fork, 0.36, a + 55), true, false);
            }
        }
        crystal.Freeze();
        return crystal;
    }

    private static Pen MakePen()
    {
        var pen = new Pen(MakeBrush(120), 0.15) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        pen.Freeze();
        return pen;
    }

    private static Brush MakeBrush(byte alpha)
    {
        var brush = new SolidColorBrush(Color.FromArgb(alpha, 0xE8, 0xF6, 0xFF));
        brush.Freeze();
        return brush;
    }
}
