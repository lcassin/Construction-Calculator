using System.Text;

namespace ConstructionCalculatorMAUI.Pages;

public partial class TrimAngleCalculatorPage : ContentPage
{
    public TrimAngleCalculatorPage()
    {
        InitializeComponent();
        TrimTypePicker.SelectedIndex = 0;
        SpringAnglePicker.SelectedIndex = 0;
        CornerTypePicker.SelectedIndex = 0;
    }

    private void TrimTypePicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (VaultAnglePanel == null || SpringAnglePanel == null) return;

        int idx = TrimTypePicker.SelectedIndex;
        bool isVaulted = idx == 1;
        bool isCrown = idx <= 1;

        VaultAnglePanel.IsVisible = isVaulted;
        SpringAnglePanel.IsEnabled = isCrown;
    }

    private double GetSpringAngle()
    {
        int idx = SpringAnglePicker.SelectedIndex;
        if (idx == 0) return 38.0;
        if (idx == 1) return 45.0;
        return 38.0;
    }

    private async void OnCalculateClicked(object sender, EventArgs e)
    {
        try
        {
            double cornerAngle = double.Parse(CornerAngleEntry.Text);
            if (cornerAngle <= 0 || cornerAngle >= 360)
                throw new ArgumentException("Corner angle must be between 0 and 360.");

            bool isOutside = CornerTypePicker.SelectedIndex == 1;
            double effectiveCorner = isOutside ? (360.0 - cornerAngle) : cornerAngle;

            StringBuilder result = new StringBuilder();
            int trimType = TrimTypePicker.SelectedIndex;

            if (trimType == 0)
            {
                double springAngle = GetSpringAngle();
                CalculateCrownFlat(result, springAngle, effectiveCorner, cornerAngle, isOutside);
            }
            else if (trimType == 1)
            {
                double springAngle = GetSpringAngle();
                double vaultAngle = double.Parse(VaultAngleEntry.Text);
                if (vaultAngle <= 0 || vaultAngle >= 90)
                    throw new ArgumentException("Vault angle must be between 0 and 90.");
                CalculateCrownVaulted(result, springAngle, effectiveCorner, cornerAngle, isOutside, vaultAngle);
            }
            else
            {
                CalculateBasicTrim(result, effectiveCorner, cornerAngle, isOutside, trimType);
            }

            ResultLabel.Text = result.ToString();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        CornerAngleEntry.Text = "90";
        VaultAngleEntry.Text = "33.7";
        SpringAnglePicker.SelectedIndex = 0;
        TrimTypePicker.SelectedIndex = 0;
        CornerTypePicker.SelectedIndex = 0;
        ResultLabel.Text = "";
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
        result.AppendLine(new string('=', 35));
        result.AppendLine($"  Spring Angle:  {springAngle:F1}");
        result.AppendLine($"  Wall Corner:   {wallAngle:F1} ({cornerDesc})");
        result.AppendLine();
        result.AppendLine("SAW SETTINGS (flat method):");
        result.AppendLine($"  Miter Angle:   {miterDeg:F2}");
        result.AppendLine($"  Bevel Angle:   {bevelDeg:F2}");
        result.AppendLine();

        if (Math.Abs(wallAngle - 90) < 0.01)
        {
            result.AppendLine("NESTED METHOD (against fence):");
            result.AppendLine($"  Miter Angle:   {wallAngle / 2.0:F2}");
            result.AppendLine($"  Bevel Angle:   0.00");
            result.AppendLine("  (Crown upside-down against fence)");
            result.AppendLine();
        }

        result.AppendLine("HOW TO CUT:");
        if (isOutside)
        {
            result.AppendLine("  Left:  Miter LEFT, long point on top");
            result.AppendLine("  Right: Miter RIGHT, long point on top");
        }
        else
        {
            result.AppendLine("  Left:  Miter RIGHT, long point bottom");
            result.AppendLine("  Right: Miter LEFT, long point bottom");
        }
        result.AppendLine();
        result.AppendLine("FORMULAS:");
        result.AppendLine("  Miter = arctan(sin(S) x tan(C/2))");
        result.AppendLine("  Bevel = arcsin(cos(S) x cos(C/2))");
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
        result.AppendLine(new string('=', 35));
        result.AppendLine($"  Spring Angle:      {springAngle:F1}");
        result.AppendLine($"  Wall Corner:       {wallAngle:F1} ({cornerDesc})");
        result.AppendLine($"  Vault Angle:       {vaultAngle:F1}");
        result.AppendLine($"  Effective Spring:  {adjustedSpringDeg:F2}");
        result.AppendLine();
        result.AppendLine("WALL CORNER CUTS:");
        result.AppendLine($"  Miter Angle:   {miterDeg:F2}");
        result.AppendLine($"  Bevel Angle:   {bevelDeg:F2}");
        result.AppendLine();
        result.AppendLine("PEAK/RIDGE CUTS:");
        result.AppendLine($"  Miter Angle:   {peakMiterDeg:F2}");
        result.AppendLine($"  Bevel Angle:   {peakBevelDeg:F2}");
        result.AppendLine();
        result.AppendLine("HOW TO CUT:");
        result.AppendLine("  Wall corners: Same as flat ceiling");
        result.AppendLine("  Peak/Ridge: Bevel both, miter to fit");
        result.AppendLine("  Always test-fit with scrap first!");
        result.AppendLine();
        result.AppendLine("TIP: Measure vault angle with a digital");
        result.AppendLine("  angle finder or from rise/run");
        result.AppendLine("  (e.g., 8/12 pitch = 33.7)");
    }

    private void CalculateBasicTrim(StringBuilder result, double effectiveCorner, double wallAngle, bool isOutside, int trimType)
    {
        double miterAngle = effectiveCorner / 2.0;
        string cornerDesc = isOutside ? "Outside" : "Inside";
        string trimName = trimType == 2 ? "BASEBOARD / CHAIR RAIL" : "CASING / DOOR TRIM";

        result.AppendLine(trimName);
        result.AppendLine(new string('=', 35));
        result.AppendLine($"  Wall Corner:   {wallAngle:F1} ({cornerDesc})");
        result.AppendLine();
        result.AppendLine("SAW SETTINGS:");
        result.AppendLine($"  Miter Angle:   {miterAngle:F2}");
        result.AppendLine($"  Bevel Angle:   0.00 (flat on table)");
        result.AppendLine();

        if (trimType == 3)
        {
            result.AppendLine("DOOR/WINDOW CASING:");
            result.AppendLine("  Standard miters are always 45");
            result.AppendLine("  for square (90) frames.");
            result.AppendLine("  If not square, measure actual angle");
            result.AppendLine("  and divide by 2.");
            result.AppendLine();
        }

        result.AppendLine("HOW TO CUT:");
        if (isOutside)
        {
            result.AppendLine("  Left:  Miter LEFT, long point on back");
            result.AppendLine("  Right: Miter RIGHT, long point on back");
        }
        else
        {
            result.AppendLine("  Left:  Miter RIGHT, long point front");
            result.AppendLine("  Right: Miter LEFT, long point front");
        }

        if (trimType == 2 && Math.Abs(wallAngle - 90) < 0.01)
        {
            result.AppendLine();
            result.AppendLine("TIP: For inside baseboard corners,");
            result.AppendLine("  consider a coped joint instead of");
            result.AppendLine("  a miter for a tighter fit.");
            result.AppendLine("  Cope: Cut one piece square, miter");
            result.AppendLine("  the other at 45, then cope along");
            result.AppendLine("  the profile with a coping saw.");
        }
    }
}
