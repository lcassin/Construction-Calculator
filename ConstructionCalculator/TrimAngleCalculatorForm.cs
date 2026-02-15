using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace ConstructionCalculator
{
    public class TrimAngleCalculatorForm : MaterialForm
    {
        private ComboBox trimTypeCombo;
        private ComboBox springAngleCombo;
        private TextBox cornerAngleTextBox;
        private ComboBox cornerTypeCombo;
        private TextBox vaultAngleTextBox;
        private Label vaultAngleLabel;
        private TextBox resultTextBox;
        private Panel diagramPanel;

        public TrimAngleCalculatorForm()
        {
            InitializeComponent();

            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);

            try
            {
                this.Icon = new Icon("Assets/SmallTile.scale-100.ico");
            }
            catch
            {
            }

            ApplyMauiStyling();
            this.Activated += (s, e) => BeginInvoke(new Action(ApplyMauiStyling));
        }

        private void ApplyMauiStyling()
        {
            bool isDark = MaterialSkinManager.Instance.Theme == MaterialSkinManager.Themes.DARK;

            foreach (Control control in this.Controls)
            {
                if (control is Button btn)
                {
                    ButtonType buttonType = ThemeHelper.ClassifyButton(btn.Text);
                    ThemeHelper.ApplyMauiButtonStyle(btn, buttonType, isDark);
                }
                else if (control is TextBox textBox)
                {
                    ThemeHelper.ApplyMauiTextBoxStyle(textBox, isDark, isDisplay: textBox.ReadOnly);
                }
                else if (control is Label label)
                {
                    ThemeHelper.ApplyMauiLabelStyle(label, isDark, isSecondary: false);
                }
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Trim Angle Calculator";
            this.ClientSize = new Size(480, 850);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            int y = 80;

            Label titleLabel = new Label
            {
                Location = new Point(20, y),
                Size = new Size(440, 30),
                Text = "Compound Miter Saw Angle Calculator",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(titleLabel);
            y += 40;

            Label trimTypeLabel = new Label
            {
                Location = new Point(20, y),
                Size = new Size(120, 25),
                Text = "Trim Type:",
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(trimTypeLabel);

            trimTypeCombo = new ComboBox
            {
                Location = new Point(150, y),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            trimTypeCombo.Items.AddRange(new object[]
            {
                "Crown Molding (flat ceiling)",
                "Crown Molding (vaulted ceiling)",
                "Baseboard / Chair Rail",
                "Casing / Door Trim"
            });
            trimTypeCombo.SelectedIndex = 0;
            trimTypeCombo.SelectedIndexChanged += TrimTypeChanged;
            this.Controls.Add(trimTypeCombo);
            y += 40;

            Label springAngleLabel = new Label
            {
                Location = new Point(20, y),
                Size = new Size(120, 25),
                Text = "Spring Angle:",
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(springAngleLabel);

            springAngleCombo = new ComboBox
            {
                Location = new Point(150, y),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            springAngleCombo.Items.AddRange(new object[]
            {
                "38° (standard / 52/38)",
                "45° (45/45)",
                "Custom..."
            });
            springAngleCombo.SelectedIndex = 0;
            this.Controls.Add(springAngleCombo);
            y += 40;

            Label cornerAngleLabel = new Label
            {
                Location = new Point(20, y),
                Size = new Size(120, 25),
                Text = "Corner Angle:",
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(cornerAngleLabel);

            cornerAngleTextBox = new TextBox
            {
                Location = new Point(150, y),
                Size = new Size(100, 25),
                Font = new Font("Segoe UI", 10),
                Text = "90"
            };
            this.Controls.Add(cornerAngleTextBox);

            Label cornerDegLabel = new Label
            {
                Location = new Point(255, y),
                Size = new Size(30, 25),
                Text = "°",
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(cornerDegLabel);

            cornerTypeCombo = new ComboBox
            {
                Location = new Point(290, y),
                Size = new Size(160, 25),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cornerTypeCombo.Items.AddRange(new object[] { "Inside Corner", "Outside Corner" });
            cornerTypeCombo.SelectedIndex = 0;
            this.Controls.Add(cornerTypeCombo);
            y += 40;

            vaultAngleLabel = new Label
            {
                Location = new Point(20, y),
                Size = new Size(120, 25),
                Text = "Vault Angle:",
                Font = new Font("Segoe UI", 10),
                Visible = false
            };
            this.Controls.Add(vaultAngleLabel);

            vaultAngleTextBox = new TextBox
            {
                Location = new Point(150, y),
                Size = new Size(100, 25),
                Font = new Font("Segoe UI", 10),
                Text = "33.7",
                Visible = false
            };
            this.Controls.Add(vaultAngleTextBox);

            Label vaultDegLabel = new Label
            {
                Location = new Point(255, y),
                Size = new Size(200, 25),
                Text = "° (from horizontal)",
                Font = new Font("Segoe UI", 10),
                Visible = false,
                Tag = "vaultDeg"
            };
            this.Controls.Add(vaultDegLabel);
            y += 45;

            Button calcButton = new Button
            {
                Location = new Point(150, y),
                Size = new Size(180, 40),
                Text = "Calculate",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(255, 200, 100),
                UseVisualStyleBackColor = false
            };
            calcButton.Click += CalculateAngles;
            this.Controls.Add(calcButton);

            Button clearButton = new Button
            {
                Location = new Point(340, y),
                Size = new Size(110, 40),
                Text = "Clear",
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(200, 200, 200),
                UseVisualStyleBackColor = false
            };
            clearButton.Click += (s, e) =>
            {
                cornerAngleTextBox.Text = "90";
                vaultAngleTextBox.Text = "33.7";
                springAngleCombo.SelectedIndex = 0;
                trimTypeCombo.SelectedIndex = 0;
                cornerTypeCombo.SelectedIndex = 0;
                resultTextBox.Clear();
                diagramPanel.Invalidate();
            };
            this.Controls.Add(clearButton);
            y += 55;

            resultTextBox = new TextBox
            {
                Location = new Point(20, y),
                Size = new Size(440, 180),
                Font = new Font("Consolas", 9.5f),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                TabStop = false
            };
            this.Controls.Add(resultTextBox);
            y += 195;

            Label diagramLabel = new Label
            {
                Location = new Point(20, y),
                Size = new Size(440, 25),
                Text = "Saw Setup Diagram:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            this.Controls.Add(diagramLabel);
            y += 28;

            diagramPanel = new Panel
            {
                Location = new Point(20, y),
                Size = new Size(440, 210),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            diagramPanel.Paint += DiagramPanel_Paint;
            this.Controls.Add(diagramPanel);
        }

        private void TrimTypeChanged(object? sender, EventArgs e)
        {
            bool isVaulted = trimTypeCombo.SelectedIndex == 1;
            bool isCrown = trimTypeCombo.SelectedIndex <= 1;

            vaultAngleLabel.Visible = isVaulted;
            vaultAngleTextBox.Visible = isVaulted;
            foreach (Control c in this.Controls)
            {
                if (c.Tag?.ToString() == "vaultDeg")
                    c.Visible = isVaulted;
            }

            springAngleCombo.Enabled = isCrown;
            if (!isCrown)
            {
                springAngleCombo.SelectedIndex = -1;
            }
            else if (springAngleCombo.SelectedIndex < 0)
            {
                springAngleCombo.SelectedIndex = 0;
            }
        }

        private double GetSpringAngle()
        {
            if (springAngleCombo.SelectedIndex == 0)
                return 38.0;
            if (springAngleCombo.SelectedIndex == 1)
                return 45.0;

            string text = springAngleCombo.Text.Replace("°", "").Trim();
            if (double.TryParse(text, out double val) && val > 0 && val < 90)
                return val;
            throw new ArgumentException("Enter a valid spring angle between 0° and 90°.");
        }

        private void CalculateAngles(object? sender, EventArgs e)
        {
            try
            {
                double cornerAngle = double.Parse(cornerAngleTextBox.Text);
                if (cornerAngle <= 0 || cornerAngle >= 360)
                    throw new ArgumentException("Corner angle must be between 0° and 360°.");

                bool isOutside = cornerTypeCombo.SelectedIndex == 1;
                double effectiveCorner = isOutside ? (360.0 - cornerAngle) : cornerAngle;

                StringBuilder result = new StringBuilder();
                int trimType = trimTypeCombo.SelectedIndex;

                if (trimType == 0)
                {
                    double springAngle = GetSpringAngle();
                    CalculateCrownFlat(result, springAngle, effectiveCorner, cornerAngle, isOutside);
                }
                else if (trimType == 1)
                {
                    double springAngle = GetSpringAngle();
                    double vaultAngle = double.Parse(vaultAngleTextBox.Text);
                    if (vaultAngle <= 0 || vaultAngle >= 90)
                        throw new ArgumentException("Vault angle must be between 0° and 90°.");
                    CalculateCrownVaulted(result, springAngle, effectiveCorner, cornerAngle, isOutside, vaultAngle);
                }
                else
                {
                    CalculateBasicTrim(result, effectiveCorner, cornerAngle, isOutside);
                }

                resultTextBox.Text = result.ToString();
                diagramPanel.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Calculation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            result.AppendLine("═══════════════════════════════════");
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
            result.AppendLine("═══════════════════════════════════");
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

        private void CalculateBasicTrim(StringBuilder result, double effectiveCorner, double wallAngle, bool isOutside)
        {
            double miterAngle = effectiveCorner / 2.0;
            string cornerDesc = isOutside ? "Outside" : "Inside";
            string trimName = trimTypeCombo.SelectedIndex == 2 ? "BASEBOARD / CHAIR RAIL" : "CASING / DOOR TRIM";

            result.AppendLine($"{trimName}");
            result.AppendLine("═══════════════════════════════════");
            result.AppendLine($"  Wall Corner:     {wallAngle:F1}° ({cornerDesc})");
            result.AppendLine();
            result.AppendLine("SAW SETTINGS:");
            result.AppendLine($"  Miter Angle:     {miterAngle:F2}°");
            result.AppendLine($"  Bevel Angle:     0.00° (flat on table)");
            result.AppendLine();

            if (trimTypeCombo.SelectedIndex == 3)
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

            if (trimTypeCombo.SelectedIndex == 2 && Math.Abs(wallAngle - 90) < 0.01)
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

        private void DiagramPanel_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int w = diagramPanel.Width;
            int h = diagramPanel.Height;
            int cx = w / 2;

            bool isDark = MaterialSkinManager.Instance.Theme == MaterialSkinManager.Themes.DARK;
            if (isDark)
                g.Clear(Color.FromArgb(30, 30, 30));

            Color textColor = isDark ? Color.White : Color.Black;
            Color sawColor = isDark ? Color.FromArgb(100, 100, 100) : Color.FromArgb(180, 180, 180);
            Color bladeColor = isDark ? Color.FromArgb(200, 50, 50) : Color.Red;
            Color trimColor = isDark ? Color.FromArgb(180, 140, 60) : Color.FromArgb(139, 90, 43);
            Color angleColor = isDark ? Color.FromArgb(100, 180, 255) : Color.Blue;

            using Pen sawPen = new Pen(sawColor, 3);
            using Pen bladePen = new Pen(bladeColor, 2);
            using Pen trimPen = new Pen(trimColor, 8);
            using Pen anglePen = new Pen(angleColor, 1) { DashStyle = DashStyle.Dash };
            using SolidBrush textBrush = new SolidBrush(textColor);
            using SolidBrush angleBrush = new SolidBrush(angleColor);
            using Font labelFont = new Font("Segoe UI", 8);
            using Font titleFont = new Font("Segoe UI", 9, FontStyle.Bold);

            int trimType = trimTypeCombo.SelectedIndex;
            bool isCrown = trimType <= 1;

            string title = isCrown ? "Crown Molding on Saw (Flat Method)" : "Trim on Miter Saw";
            SizeF titleSize = g.MeasureString(title, titleFont);
            g.DrawString(title, titleFont, textBrush, (w - titleSize.Width) / 2, 5);

            int tableY = h - 70;
            g.DrawLine(sawPen, 20, tableY, w - 20, tableY);
            g.DrawString("Saw Table", labelFont, textBrush, 30, tableY + 5);

            int fenceY = 50;
            int fenceX = w - 60;
            g.DrawLine(sawPen, fenceX, fenceY, fenceX, tableY);
            g.DrawString("Fence", labelFont, textBrush, fenceX + 5, fenceY + 20);

            if (isCrown)
            {
                double springAngle;
                try { springAngle = GetSpringAngle(); }
                catch { springAngle = 38; }

                double springRad = springAngle * Math.PI / 180.0;
                int trimStartX = fenceX;
                int trimStartY = tableY;
                int trimLen = 120;
                int trimEndX = trimStartX - (int)(trimLen * Math.Cos(springRad));
                int trimEndY = trimStartY - (int)(trimLen * Math.Sin(springRad));

                g.DrawLine(trimPen, trimStartX, trimStartY, trimEndX, trimEndY);

                int topX = trimEndX - 15;
                int topY = trimEndY - 10;
                int topEndX = topX - 50;
                g.DrawLine(new Pen(trimColor, 3), topX, topY, topEndX, topY);
                g.DrawString("ceiling side", labelFont, textBrush, topEndX - 60, topY - 15);

                int botX = trimStartX + 5;
                int botY = trimStartY + 5;
                g.DrawString("wall side", labelFont, textBrush, botX - 80, botY - 18);

                int arcRadius = 40;
                float startAngle = -180;
                float sweepAngle = -(float)springAngle;
                g.DrawArc(anglePen, trimStartX - arcRadius, trimStartY - arcRadius, arcRadius * 2, arcRadius * 2, startAngle, sweepAngle);
                g.DrawString($"{springAngle:F0}°", labelFont, angleBrush, trimStartX - arcRadius - 30, trimStartY - 25);

                int bladeCenterX = cx - 30;
                g.DrawLine(bladePen, bladeCenterX, fenceY + 30, bladeCenterX, tableY);
                g.DrawString("Blade", labelFont, new SolidBrush(bladeColor), bladeCenterX - 25, fenceY + 10);

                double miterAngle = 0;
                try
                {
                    double cornerAngle = double.Parse(cornerAngleTextBox.Text);
                    double S = springAngle * Math.PI / 180.0;
                    double halfC = (cornerAngle / 2.0) * Math.PI / 180.0;
                    miterAngle = Math.Abs(Math.Atan(Math.Sin(S) * Math.Tan(halfC)) * 180.0 / Math.PI);
                }
                catch { miterAngle = 31.62; }

                g.DrawString($"Set miter: {miterAngle:F1}°", labelFont, angleBrush, 20, tableY + 25);
                g.DrawString("Place crown upside-down & backwards", labelFont, textBrush, 20, tableY + 42);
            }
            else
            {
                int trimStartX = 60;
                int trimEndX = fenceX - 10;
                int trimMidY = tableY - 12;
                g.FillRectangle(new SolidBrush(trimColor), trimStartX, trimMidY - 6, trimEndX - trimStartX, 12);

                int bladeCenterX = cx;
                g.DrawLine(bladePen, bladeCenterX, fenceY + 30, bladeCenterX, tableY);
                g.DrawString("Blade", labelFont, new SolidBrush(bladeColor), bladeCenterX - 25, fenceY + 10);

                double miterAngle = 45;
                try
                {
                    double cornerAngle = double.Parse(cornerAngleTextBox.Text);
                    bool isOutside = cornerTypeCombo.SelectedIndex == 1;
                    double effective = isOutside ? (360.0 - cornerAngle) : cornerAngle;
                    miterAngle = effective / 2.0;
                }
                catch { }

                g.DrawString($"Set miter: {miterAngle:F1}°", labelFont, angleBrush, 20, tableY + 25);
                g.DrawString("Flat on table, back against fence", labelFont, textBrush, 20, tableY + 42);
                g.DrawString("Trim", labelFont, textBrush, cx - 10, trimMidY - 22);
            }
        }
    }
}
