using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace CursorSparkles;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private List<Sparkle> sparkles = new List<Sparkle>();
    private Random random = new Random();
    private DispatcherTimer timer;
    public MainWindow()
    {
        InitializeComponent();

    }
    private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == System.Windows.Input.Key.Escape)
        {
            Console.WriteLine("closing");
            this.Close();
        }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        this.Focus();
        this.Activate();

        timer = new DispatcherTimer();
        timer.Interval = TimeSpan.FromMilliseconds(16);
        timer.Tick += Timer_Tick;
        timer.Start();
    }

    private void Timer_Tick(object sender, EventArgs e)
    {
        var toRemove = new List<Sparkle>();

        foreach (var sparkle in sparkles)
        {
            sparkle.VelocityY += 0.2;

            sparkle.X += sparkle.VelocityX;
            sparkle.Y += sparkle.VelocityY;

            sparkle.Life -= 0.02;

            Canvas.SetLeft(sparkle.Visual, sparkle.X);
            Canvas.SetTop(sparkle.Visual, sparkle.Y);
            sparkle.Visual.Opacity = sparkle.Life;

            if (sparkle.Life <= 0)
            {
                toRemove.Add(sparkle);
            }
        }

        foreach (var sparkle in toRemove)
        {
            SparkleCanvas.Children.Remove(sparkle.Visual);
            sparkles.Remove(sparkle);
        }
    }

    private void Window_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
    {
        Point mousePos = e.GetPosition(this);
        // Console.WriteLine($"Mouse at: {mousePos.X}, {mousePos.Y}");
        // System.Diagnostics.Debug.WriteLine($"Mouse at: {mousePos.X}, {mousePos.Y}");
        for (int i = 0; i < 3; i++)
        {
            CreateSparkle(mousePos.X, mousePos.Y);
        }
    }

    private void CreateSparkle(double x, double y)
    {
        var sparkle = new Sparkle
        {
            X = x,
            Y = y,
            VelocityX = (random.NextDouble() - 0.5) * 2,
            VelocityY = random.NextDouble() * 2,
            Life = 1.0
        };

        var ellipse = new Ellipse
        {
            Width = 5,
            Height = 5,
            Fill = Brushes.Gold
        };

        sparkle.Visual = ellipse;
        sparkles.Add(sparkle);

        Canvas.SetLeft(ellipse, x);
        Canvas.SetTop(ellipse, y);
        SparkleCanvas.Children.Add(ellipse);
    }

}

public class Sparkle
{
    public double X { get; set; }
    public double Y { get; set; }
    public double VelocityX { get; set; }
    public double VelocityY { get; set; }
    public double Life { get; set; }
    public Ellipse Visual { get; set; }
}