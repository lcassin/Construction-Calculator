using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ConstructionCalculator.WPF.Calculators.Geometry.TrimAngle;

public partial class TrimAngleCalculatorWindow : Window
{
    public TrimAngleCalculatorWindow()
    {
        InitializeComponent();
    }

    private void TrimTypeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (VaultAnglePanel == null || SpringAnglePanel == null) return;

        int idx = TrimTypeCombo.SelectedIndex;
        bool isVaulted = idx == 1;
        bool isCrown = idx <= 1;

        VaultAnglePanel.Visibility = isVaulted ? Visibility.Visible : Visibility.Collapsed;
        SpringAnglePanel.IsEnabled = isCrown;
    }

    private double GetSpringAngle()
    {
        int idx = SpringAngleCombo.SelectedIndex;
        if (idx == 0) return 38.0;
        if (idx == 1) return 45.0;

        string text = ((ComboBoxItem)SpringAngleCombo.SelectedItem)?.Content?.ToString()?.Replace("°", "").Trim() ?? "";
        if (double.TryParse(text, out double val) && val > 0 && val < 90)
            return val;
        throw new ArgumentException("Enter a valid spring angle between 0° and 90°.");
    }

    private void CalculateButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            double cornerAngle = double.Parse(CornerAngleTextBox.Text);
            if (cornerAngle <= 0 || cornerAngle >= 360)
                throw new ArgumentException("Corner angle must be between 0° and 360°.");

            bool isOutside = CornerTypeCombo.SelectedIndex == 1;
            double effectiveCorner = isOutside ? (360.0 - cornerAngle) : cornerAngle;

            StringBuilder result = new StringBuilder();
            int trimType = TrimTypeCombo.SelectedIndex;

            if (trimType == 0)
            {
                double springAngle = GetSpringAngle();
                CalculateCrownFlat(result, springAngle, effectiveCorner, cornerAngle, isOutside);
            }
            else if (trimType == 1)
            {
                double springAngle = GetSpringAngle();
                double vaultAngle = double.Parse(VaultAngleTextBox.Text);
                if (vaultAngle <= 0 || vaultAngle >= 90)
                    throw new ArgumentException("Vault angle must be between 0° and 90°.");
                CalculateCrownVaulted(result, springAngle, effectiveCorner, cornerAngle, isOutside, vaultAngle);
            }
            else
            {
                CalculateBasicTrim(result, effectiveCorner, cornerAngle, isOutside, trimType);
            }

            ResultTextBox.Text = result.ToString();
            DrawDiagram(trimType);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Calculation Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        CornerAngleTextBox.Text = "90";
        VaultAngleTextBox.Text = "33.7";
        SpringAngleCombo.SelectedIndex = 0;
        TrimTypeCombo.SelectedIndex = 0;
        CornerTypeCombo.SelectedIndex = 0;
        ResultTextBox.Clear();
        DiagramCanvas.Children.Clear();
    }

    private void CalculateCrownFlat(StringBuilder result, double springAngle, double effectiveCorner, double wallAngle, bool isOutside)
    {
        double S = springAngle * Math.PI / 180.0;
        double halfCorner = (effectiveCorner / 2.0) * Math.PI / 180.0;

        double miterRad = Math.Atan(Math.Sin(S) * Math.Tan(halfCorner));
        double bevelRad = Math.Asin(Math.Cos(S) * Math.Cos(halfCorner));

        double miterDeg = Math.Abs(miterRad * 180.0 / Math.PI);
        double bevelDeg = Math.Abs(bevelRad * 180.0 / Math.PI);

        string cornerDesc = isOutside ? "Outside" : "Inside";

        result.AppendLine("CROWN MOLDING - FLAT CEILING");
        result.AppendLine(new string('═', 40));
        result.AppendLine($"  Spring Angle:    {springAngle:F1}°");
        result.AppendLine($"  Wall Corner:     {wallAngle:F1}° ({cornerDesc})");
        result.AppendLine();
        result.AppendLine("SAW SETTINGS (crown lying flat on saw):");
        result.AppendLine($"  Miter Angle:     {miterDeg:F2}°");
        result.AppendLine($"  Bevel Angle:     {bevelDeg:F2}°");
        result.AppendLine();

        if (Math.Abs(wallAngle - 90) < 0.01)
        {
            result.AppendLine("NESTED METHOD (crown against fence):");
            result.AppendLine($"  Miter Angle:     {wallAngle / 2.0:F2}°");
            result.AppendLine($"  Bevel Angle:     0.00°");
            result.AppendLine("  (Place crown upside-down against fence)");
            result.AppendLine();
        }

        result.AppendLine("HOW TO CUT:");
        if (isOutside)
        {
            result.AppendLine("  Left piece:  Miter LEFT,  long point on top");
            result.AppendLine("  Right piece: Miter RIGHT, long point on top");
        }
        else
        {
            result.AppendLine("  Left piece:  Miter RIGHT, long point at bottom");
            result.AppendLine("  Right piece: Miter LEFT,  long point at bottom");
        }
        result.AppendLine();
        result.AppendLine("FORMULAS:");
        result.AppendLine("  Miter = arctan(sin(S) x tan(C/2))");
        result.AppendLine("  Bevel = arcsin(cos(S) x cos(C/2))");
        result.AppendLine($"  S={springAngle}°, C={effectiveCorner}°");
    }

    private void CalculateCrownVaulted(StringBuilder result, double springAngle, double effectiveCorner, double wallAngle, bool isOutside, double vaultAngle)
    {
        double S = springAngle * Math.PI / 180.0;
        double halfCorner = (effectiveCorner / 2.0) * Math.PI / 180.0;
        double V = vaultAngle * Math.PI / 180.0;

        double adjustedSpring = Math.Atan(Math.Tan(S) * Math.Cos(V));
        double miterRad = Math.Atan(Math.Sin(adjustedSpring) * Math.Tan(halfCorner));
        double bevelRad = Math.Asin(Math.Cos(adjustedSpring) * Math.Cos(halfCorner));

        double miterDeg = Math.Abs(miterRad * 180.0 / Math.PI);
        double bevelDeg = Math.Abs(bevelRad * 180.0 / Math.PI);
        double adjustedSpringDeg = adjustedSpring * 180.0 / Math.PI;

        double peakMiterRad = Math.Atan(Math.Cos(S) / Math.Tan(V));
        double peakBevelRad = Math.Atan(Math.Sin(S) * Math.Cos(peakMiterRad));

        double peakMiterDeg = Math.Abs(peakMiterRad * 180.0 / Math.PI);
        double peakBevelDeg = Math.Abs(peakBevelRad * 180.0 / Math.PI);

        string cornerDesc = isOutside ? "Outside" : "Inside";

        result.AppendLine("CROWN MOLDING - VAULTED CEILING");
        result.AppendLine(new string('═', 40));
        result.AppendLine($"  Spring Angle:    {springAngle:F1}°");
        result.AppendLine($"  Wall Corner:     {wallAngle:F1}° ({cornerDesc})");
        result.AppendLine($"  Vault Angle:     {vaultAngle:F1}° from horizontal");
        result.AppendLine($"  Effective Spring: {adjustedSpringDeg:F2}°");
        result.AppendLine();
        result.AppendLine("WALL CORNER CUTS (where walls meet):");
        result.AppendLine($"  Miter Angle:     {miterDeg:F2}°");
        result.AppendLine($"  Bevel Angle:     {bevelDeg:F2}°");
        result.AppendLine();
        result.AppendLine("PEAK/RIDGE CUTS (where vault meets):");
        result.AppendLine($"  Miter Angle:     {peakMiterDeg:F2}°");
        result.AppendLine($"  Bevel Angle:     {peakBevelDeg:F2}°");
        result.AppendLine();
        result.AppendLine("HOW TO CUT:");
        result.AppendLine("  Wall corners: Same as flat ceiling method");
        result.AppendLine("  Peak/Ridge:   Bevel both pieces, miter to fit");
        result.AppendLine("  Always test-fit with scrap first!");
        result.AppendLine();
        result.AppendLine("TIP: Measure vault angle with a digital");
        result.AppendLine("  angle finder or by measuring rise/run");
        result.AppendLine("  (e.g., 8/12 pitch = 33.7°)");
    }

    private void CalculateBasicTrim(StringBuilder result, double effectiveCorner, double wallAngle, bool isOutside, int trimType)
    {
        double miterAngle = effectiveCorner / 2.0;
        string cornerDesc = isOutside ? "Outside" : "Inside";
        string trimName = trimType == 2 ? "BASEBOARD / CHAIR RAIL" : "CASING / DOOR TRIM";

        result.AppendLine(trimName);
        result.AppendLine(new string('═', 40));
        result.AppendLine($"  Wall Corner:     {wallAngle:F1}° ({cornerDesc})");
        result.AppendLine();
        result.AppendLine("SAW SETTINGS:");
        result.AppendLine($"  Miter Angle:     {miterAngle:F2}°");
        result.AppendLine($"  Bevel Angle:     0.00° (flat on table)");
        result.AppendLine();

        if (trimType == 3)
        {
            result.AppendLine("DOOR/WINDOW CASING:");
            result.AppendLine("  Standard casing miters are always 45°");
            result.AppendLine("  for square (90°) door/window frames.");
            result.AppendLine();
            result.AppendLine("  If frame is not square, measure the");
            result.AppendLine("  actual angle and divide by 2.");
            result.AppendLine();
        }

        result.AppendLine("HOW TO CUT:");
        if (isOutside)
        {
            result.AppendLine("  Left piece:  Miter LEFT,  long point on back");
            result.AppendLine("  Right piece: Miter RIGHT, long point on back");
        }
        else
        {
            result.AppendLine("  Left piece:  Miter RIGHT, long point on front");
            result.AppendLine("  Right piece: Miter LEFT,  long point on front");
        }

        if (trimType == 2 && Math.Abs(wallAngle - 90) < 0.01)
        {
            result.AppendLine();
            result.AppendLine("TIP: For inside baseboard corners, consider");
            result.AppendLine("  a coped joint instead of a miter for a");
            result.AppendLine("  tighter fit that handles wall irregularities.");
            result.AppendLine("  Cope: Cut one piece square, miter the other");
            result.AppendLine("  at 45°, then cope along the profile with a");
            result.AppendLine("  coping saw.");
        }
    }

    private void DrawDiagram(int trimType)
    {
        DiagramCanvas.Children.Clear();
        double w = DiagramCanvas.ActualWidth > 0 ? DiagramCanvas.ActualWidth : 460;
        double h = DiagramCanvas.ActualHeight > 0 ? DiagramCanvas.ActualHeight : 220;

        bool isCrown = trimType <= 1;

        var sawTableColor = new SolidColorBrush(Color.FromRgb(180, 180, 180));
        var bladeColor = new SolidColorBrush(Colors.Red);
        var trimColor = new SolidColorBrush(Color.FromRgb(139, 90, 43));
        var angleColor = new SolidColorBrush(Colors.Blue);

        double tableY = h - 60;
        var tableLine = new Line { X1 = 20, Y1 = tableY, X2 = w - 20, Y2 = tableY, Stroke = sawTableColor, StrokeThickness = 3 };
        DiagramCanvas.Children.Add(tableLine);

        AddText("Saw Table", 30, tableY + 8, 10, Brushes.Gray);

        double fenceX = w - 60;
        var fenceLine = new Line { X1 = fenceX, Y1 = 40, X2 = fenceX, Y2 = tableY, Stroke = sawTableColor, StrokeThickness = 3 };
        DiagramCanvas.Children.Add(fenceLine);
        AddText("Fence", fenceX + 5, 50, 10, Brushes.Gray);

        AddText(isCrown ? "Crown Molding on Saw (Flat Method)" : "Trim on Miter Saw",
                (w - 240) / 2, 5, 11, Brushes.Black, true);

        if (isCrown)
        {
            double springAngle;
            try { springAngle = GetSpringAngle(); } catch { springAngle = 38; }

            double springRad = springAngle * Math.PI / 180.0;
            double trimLen = 120;
            double trimEndX = fenceX - trimLen * Math.Cos(springRad);
            double trimEndY = tableY - trimLen * Math.Sin(springRad);

            var trimLine = new Line
            {
                X1 = fenceX, Y1 = tableY, X2 = trimEndX, Y2 = trimEndY,
                Stroke = trimColor, StrokeThickness = 8, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round
            };
            DiagramCanvas.Children.Add(trimLine);

            AddText("ceiling side", trimEndX - 80, trimEndY - 20, 9, Brushes.Gray);
            AddText("wall side", fenceX - 80, tableY - 18, 9, Brushes.Gray);

            double bladeCenterX = w / 2 - 30;
            var bladeLine = new Line { X1 = bladeCenterX, Y1 = 40, X2 = bladeCenterX, Y2 = tableY, Stroke = bladeColor, StrokeThickness = 2 };
            DiagramCanvas.Children.Add(bladeLine);
            AddText("Blade", bladeCenterX - 25, 22, 10, bladeColor);

            double miterAngle = 31.62;
            try
            {
                double cornerAngle = double.Parse(CornerAngleTextBox.Text);
                double S = springAngle * Math.PI / 180.0;
                double halfC = (cornerAngle / 2.0) * Math.PI / 180.0;
                miterAngle = Math.Abs(Math.Atan(Math.Sin(S) * Math.Tan(halfC)) * 180.0 / Math.PI);
            }
            catch { }

            AddText($"Set miter: {miterAngle:F1}°", 20, tableY + 25, 10, angleColor);
            AddText("Place crown upside-down & backwards", 20, tableY + 42, 9, Brushes.Gray);
        }
        else
        {
            double trimStartX = 60;
            double trimEndX = fenceX - 10;
            double trimMidY = tableY - 15;
            var trimRect = new Rectangle
            {
                Width = trimEndX - trimStartX, Height = 12,
                Fill = trimColor, RadiusX = 2, RadiusY = 2
            };
            Canvas.SetLeft(trimRect, trimStartX);
            Canvas.SetTop(trimRect, trimMidY - 6);
            DiagramCanvas.Children.Add(trimRect);
            AddText("Trim", w / 2 - 15, trimMidY - 25, 10, Brushes.Gray);

            double bladeCenterX = w / 2;
            var bladeLine = new Line { X1 = bladeCenterX, Y1 = 40, X2 = bladeCenterX, Y2 = tableY, Stroke = bladeColor, StrokeThickness = 2 };
            DiagramCanvas.Children.Add(bladeLine);
            AddText("Blade", bladeCenterX - 25, 22, 10, bladeColor);

            double miterAngle = 45;
            try
            {
                double cornerAngle = double.Parse(CornerAngleTextBox.Text);
                bool isOutside = CornerTypeCombo.SelectedIndex == 1;
                double effective = isOutside ? (360.0 - cornerAngle) : cornerAngle;
                miterAngle = effective / 2.0;
            }
            catch { }

            AddText($"Set miter: {miterAngle:F1}°", 20, tableY + 25, 10, angleColor);
            AddText("Flat on table, back against fence", 20, tableY + 42, 9, Brushes.Gray);
        }
    }

    private void AddText(string text, double x, double y, double fontSize, Brush foreground, bool bold = false)
    {
        var tb = new TextBlock
        {
            Text = text,
            FontSize = fontSize,
            Foreground = foreground,
            FontWeight = bold ? FontWeights.Bold : FontWeights.Normal
        };
        Canvas.SetLeft(tb, x);
        Canvas.SetTop(tb, y);
        DiagramCanvas.Children.Add(tb);
    }
}
