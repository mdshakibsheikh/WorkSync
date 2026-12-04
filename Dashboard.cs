
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WorkSync
{
    public class DashboardForm : Form
    {
    public DashboardForm(int monitoring, int active, int idle,
    Dictionary<string, int> softwareUsage,
    int acadForeground, int acadActive, int acadIdle,
    Dictionary<string, int> activityStatus,
    DateTime reportDate)

        {
            this.Text = "WorkSync - Visual Dashboard";
            this.Size = new Size(1000, 950);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);

            Label title = new Label();
            title.Text = "Daily Activity Dashboard";
            title.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(35, 45, 65);
            title.Location = new Point(30, 25);
            title.Size = new Size(600, 45);

            this.Controls.Add(title);

            Label dateLabel = new Label();
dateLabel.Text = "Report Date: " +
    reportDate.ToString("dd MMMM yyyy");
dateLabel.Font = new Font("Segoe UI", 11);
dateLabel.ForeColor = Color.FromArgb(100, 110, 125);
dateLabel.Location = new Point(33, 72);
dateLabel.Size = new Size(900, 25);
this.Controls.Add(dateLabel);

Panel headerLine = new Panel();
headerLine.BackColor = Color.FromArgb(220, 225, 232);
headerLine.Location = new Point(30, 95);
headerLine.Size = new Size(920, 1);
this.Controls.Add(headerLine);

           CreateCard("Monitoring Time", FormatDuration(monitoring), 30, 100);
CreateCard("Active Time", FormatDuration(active), 340, 100);
CreateCard("Idle Time", FormatDuration(idle), 650, 100);

            CreateActivityChart(active, idle);
            CreateSoftwareChart(softwareUsage);
            CreateAutoCADChart(acadForeground, acadActive, acadIdle);
            CreateStatusChart(activityStatus);
        }

private void CreateActivityChart(int active, int idle)
{
    Panel chartPanel = new Panel();
    chartPanel.Location = new Point(30, 300);
    chartPanel.Size = new Size(500, 260);
    chartPanel.BackColor = Color.White;
    chartPanel.BorderStyle = BorderStyle.None;

    chartPanel.Paint += delegate(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int total = active + idle;

        if (total <= 0)
            return;

        Rectangle pie = new Rectangle(35, 35, 180, 180);

        float activeAngle = 360f * active / total;
        float idleAngle = 360f - activeAngle;

        using (SolidBrush activeBrush =
            new SolidBrush(Color.SeaGreen))
        using (SolidBrush idleBrush =
            new SolidBrush(Color.Orange))
        {
            g.FillPie(activeBrush, pie, -90, activeAngle);
            g.FillPie(idleBrush, pie,
                -90 + activeAngle, idleAngle);
        }

        using (Font font = new Font("Segoe UI", 12,
            FontStyle.Bold))
        using (SolidBrush textBrush =
            new SolidBrush(Color.FromArgb(35, 45, 65)))
        {
            g.DrawString("Active: " + FormatDuration(active),
    font, textBrush, 260, 80);

g.DrawString("Idle: " + FormatDuration(idle),
    font, textBrush, 260, 125);
        }
    };

    this.Controls.Add(chartPanel);
}

private void CreateSoftwareChart(
    Dictionary<string, int> softwareUsage)
{
    Panel chartPanel = new Panel();
    chartPanel.Location = new Point(550, 300);
    chartPanel.Size = new Size(400, 260);
    chartPanel.BackColor = Color.White;
    chartPanel.BorderStyle = BorderStyle.None;

    chartPanel.Paint += delegate(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (Font titleFont =
            new Font("Segoe UI", 13, FontStyle.Bold))
        using (Font textFont =
            new Font("Segoe UI", 9))
        using (SolidBrush textBrush =
            new SolidBrush(Color.FromArgb(35, 45, 65)))
        using (SolidBrush barBrush =
            new SolidBrush(Color.SteelBlue))
        {
            g.DrawString("Software Usage",
                titleFont, textBrush, 15, 12);

            int maxValue = 1;

            foreach (KeyValuePair<string, int> item
                in softwareUsage)
            {
                if (item.Value > maxValue)
                    maxValue = item.Value;
            }

            int y = 55;
            int count = 0;

            foreach (KeyValuePair<string, int> item
                in softwareUsage)
            {
                if (count >= 6)
                    break;

                g.DrawString(item.Key,
                    textFont, textBrush, 15, y);

                int barWidth =
                    (int)(200.0 * item.Value / maxValue);

                g.FillRectangle(barBrush,
                    130, y + 3, barWidth, 15);

                g.DrawString(FormatDuration(item.Value),
                    textFont, textBrush,
                    140 + barWidth, y);

                y += 32;
                count++;
            }
        }
    };

    this.Controls.Add(chartPanel);
}

private void CreateAutoCADChart(
    int foreground, int active, int idle)
{
    Panel chartPanel = new Panel();
    chartPanel.Location = new Point(30, 590);
    chartPanel.Size = new Size(500, 260);
    chartPanel.BackColor = Color.White;
    chartPanel.BorderStyle = BorderStyle.None;

    chartPanel.Paint += delegate(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (Font titleFont =
            new Font("Segoe UI", 14, FontStyle.Bold))
        using (Font textFont =
            new Font("Segoe UI", 10))
        using (SolidBrush textBrush =
            new SolidBrush(Color.FromArgb(35, 45, 65)))
        using (SolidBrush activeBrush =
            new SolidBrush(Color.SeaGreen))
        using (SolidBrush idleBrush =
            new SolidBrush(Color.Orange))
        {
            g.DrawString("AutoCAD Activity Summary",
                titleFont, textBrush, 20, 15);

            g.DrawString("Foreground Time: " +
    FormatDuration(foreground),
    textFont, textBrush, 25, 65);

            g.DrawString("Active Time: " +
    FormatDuration(active),
    textFont, textBrush, 25, 105);

         g.DrawString("Idle Time: " +
    FormatDuration(idle),
    textFont, textBrush, 25, 145);

            int total = active + idle;

            if (total > 0)
            {
                int activeWidth =
                    (int)(400.0 * active / total);

                int idleWidth = 400 - activeWidth;

                g.FillRectangle(activeBrush,
                    25, 195, activeWidth, 22);

                g.FillRectangle(idleBrush,
                    25 + activeWidth, 195, idleWidth, 22);
            }
        }
    };

    this.Controls.Add(chartPanel);
}

private void CreateStatusChart(Dictionary<string, int> activityStatus)
{
    Panel chartPanel = new Panel();
    chartPanel.Location = new Point(550, 590);
    chartPanel.Size = new Size(400, 260);
    chartPanel.BackColor = Color.White;
    chartPanel.BorderStyle = BorderStyle.None;

    chartPanel.Paint += delegate(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (Font titleFont = new Font("Segoe UI", 13, FontStyle.Bold))
        using (Font textFont = new Font("Segoe UI", 9))
        using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(35, 45, 65)))
        {
            g.DrawString("Activity Status", titleFont, textBrush, 15, 12);

            string[] names = {
                "AutoCAD Active",
                "AutoCAD Idle",
                "Other App Active",
                "No Recent Input"
            };

            Color[] colors = {
                Color.SeaGreen,
                Color.Orange,
                Color.SteelBlue,
                Color.Gray
            };

            int maxValue = 1;

            foreach (string name in names)
            {
                int value;
                if (activityStatus.TryGetValue(name, out value) && value > maxValue)
                    maxValue = value;
            }

            int y = 50;

            for (int i = 0; i < names.Length; i++)
            {
                int value;

                if (!activityStatus.TryGetValue(names[i], out value))
                    value = 0;

                using (SolidBrush barBrush = new SolidBrush(colors[i]))
                {
                    g.DrawString(names[i], textFont, textBrush, 12, y);

                    int barWidth = (int)(160.0 * value / maxValue);

                    g.FillRectangle(barBrush, 160, y + 3, barWidth, 14);

                    g.DrawString(value + " min", textFont, textBrush,
    170 + barWidth, y);
                }

                y += 45;
            }
        }
    };

    this.Controls.Add(chartPanel);
}
private string FormatDuration(int minutes)
{
    int hours = minutes / 60;
    int remainingMinutes = minutes % 60;

    return hours + "h " + remainingMinutes + "m";
}
        private void CreateCard(string heading, string value,
            int x, int y)
        {
            Panel card = new Panel();
            card.Location = new Point(x, y);
            card.Size = new Size(280, 160);
            card.BackColor = Color.White;
            Panel accent = new Panel();
accent.BackColor = Color.FromArgb(37, 99, 235);
accent.Location = new Point(0, 0);
accent.Size = new Size(5, 160);
card.Controls.Add(accent);
            card.BorderStyle = BorderStyle.None;

            Label headingLabel = new Label();
            headingLabel.Text = heading;
            headingLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            headingLabel.ForeColor = Color.FromArgb(100, 110, 125);
            headingLabel.Location = new Point(20, 20);
            headingLabel.Size = new Size(240, 30);

            Label valueLabel = new Label();
            valueLabel.Text = value;
            valueLabel.Font = new Font("Segoe UI", 28,
    FontStyle.Bold);
            valueLabel.ForeColor = Color.FromArgb(35, 45, 65);
            valueLabel.Location = new Point(20, 65);
            valueLabel.Size = new Size(240, 70);

            card.Controls.Add(headingLabel);
            card.Controls.Add(valueLabel);

            this.Controls.Add(card);
        }
    }
}
