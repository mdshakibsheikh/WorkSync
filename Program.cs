
using System;
using System.Drawing;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Collections.Generic;
using System.IO;

namespace WorkSync
{
    public class Program : Form
    {
        [StructLayout(LayoutKind.Sequential)]
        struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        [DllImport("user32.dll")]
        static extern bool GetLastInputInfo(ref LASTINPUTINFO info);

        [DllImport("kernel32.dll")]
        static extern uint GetTickCount();

        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        static extern uint GetWindowThreadProcessId(
            IntPtr hWnd, out uint processId);

        class UsageStats
        {
            public double ForegroundSeconds;
            public double ActiveSeconds;
        }

        Dictionary<string, UsageStats> usage =
            new Dictionary<string, UsageStats>(
                StringComparer.OrdinalIgnoreCase);

        Label appLabel;
        Label idleLabel;
        Label statusLabel;
        Label totalLabel;
        Label autoCADVersionLabel;
        Label employeeInfoLabel;
        Button startButton;
        Button stopButton;
        Button reportButton;
        Button employeeManagementButton;
        Button attendanceDashboardButton;
        ListBox activityLog;
        DataGridView usageGrid;
        Timer monitorTimer;
        Timer logTimer;
        Timer heartbeatTimer;

        string currentApp = "Unknown";
        string currentEmployeeID = "Not Assigned";
        string currentEmployeeName = "Not Assigned";
        string currentSessionToken = null;
        bool isResumeSession = false;
        string autoCADVersion = "Not Detected";
        string currentStatus = "Stopped";
        AttendanceManager attendanceManager =
    new AttendanceManager();
        string logFilePath = Path.Combine(
    AppDomain.CurrentDomain.BaseDirectory,
    "ActivityLog.csv");
        
        DateTime lastSample;
        double totalForegroundSeconds = 0;
        double totalActiveSeconds = 0;
// Smart Lunch Tracking
double lunchWorkSeconds = 0;
       public Program() : this(null)
{
}

public Program(EmployeeRecord employee)
{
    if (employee != null)
    {
        currentEmployeeID = employee.EmployeeID;
        currentEmployeeName = employee.EmployeeName;
        currentSessionToken = employee.SessionToken;
    }
            Text = "WorkSync - Monitoring Agent";
            Size = new Size(1000, 850);
            StartPosition = FormStartPosition.CenterScreen;

            Label heading = new Label();
            heading.Text = "WorkSync";
            heading.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            heading.Location = new Point(30, 15);
            heading.AutoSize = true;

            Label subtitle = new Label();
            subtitle.Text = "Engineering Office Monitoring Agent";
            subtitle.Location = new Point(35, 65);
            subtitle.AutoSize = true;

            appLabel = new Label();
            appLabel.Text = "Application: Not Monitoring";
            appLabel.Location = new Point(40, 105);
            appLabel.AutoSize = true;

            idleLabel = new Label();
            idleLabel.Text = "Idle Time: --";
            idleLabel.Location = new Point(40, 135);
            idleLabel.AutoSize = true;

            statusLabel = new Label();
            statusLabel.Text = "Status: Stopped";
            statusLabel.ForeColor = Color.Red;
            statusLabel.Location = new Point(40, 165);
            statusLabel.AutoSize = true;

            totalLabel = new Label();
            totalLabel.Text = "Total Active Usage: 0h 0m";
            totalLabel.Location = new Point(40, 195);
            totalLabel.AutoSize = true;
            autoCADVersionLabel = new Label();
            employeeInfoLabel = new Label();
           employeeInfoLabel.Text =
    "Employee: " + currentEmployeeName +
    " | Employee ID: " + currentEmployeeID +
    " | PC ID: " + Environment.MachineName;
            employeeInfoLabel.ForeColor = Color.DarkGreen;
            employeeInfoLabel.Location = new Point(40, 240);
            employeeInfoLabel.AutoSize = true;
            autoCADVersionLabel.Text = "AutoCAD Version: Not Detected";
            autoCADVersionLabel.ForeColor = Color.DarkBlue;
            autoCADVersionLabel.Location = new Point(40, 220);
            autoCADVersionLabel.AutoSize = true;

            startButton = new Button();
            startButton.Text = "Start Monitoring";
            startButton.Location = new Point(40, 260);
            startButton.Size = new Size(150, 40);
            startButton.Click += StartMonitoring;

            stopButton = new Button();
            stopButton.Text = "Stop Monitoring";
            stopButton.Location = new Point(210, 260);
            stopButton.Size = new Size(150, 40);
            stopButton.Enabled = false;
            stopButton.Click += StopMonitoring;

            reportButton = new Button();
            employeeManagementButton = new Button();
            attendanceDashboardButton = new Button();
attendanceDashboardButton.Text = "Attendance Dashboard";
attendanceDashboardButton.Size = new Size(190, 38);
attendanceDashboardButton.Location = new Point(770, 260);
attendanceDashboardButton.Visible = (employee == null);

attendanceDashboardButton.Click += (s, e) =>
{
    using (AdminAttendanceDashboard dashboard =
        new AdminAttendanceDashboard())
    {
        dashboard.ShowDialog();
    }
};
employeeManagementButton.Text = "Employee Management";
employeeManagementButton.Size = new Size(170, 38);
employeeManagementButton.Location = new Point(580, 260);
employeeManagementButton.Visible = (employee == null);
employeeManagementButton.Click += (s, e) =>
{
    new EmployeeManagementForm().ShowDialog();
};
Controls.Add(employeeManagementButton);
            reportButton.Text = "Daily Activity Report";
            reportButton.Location = new Point(380, 260);
            reportButton.Size = new Size(180, 40);
            reportButton.Click += ShowDailyReport;

            Label usageTitle = new Label();
            usageTitle.Text = "Software Usage Summary";
            usageTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            usageTitle.Location = new Point(40, 310);
            usageTitle.AutoSize = true;

            usageGrid = new DataGridView();
            usageGrid.Location = new Point(40, 345);
            usageGrid.Size = new Size(900, 200);
            usageGrid.ReadOnly = true;
            usageGrid.AllowUserToAddRows = false;
            usageGrid.AllowUserToDeleteRows = false;
            usageGrid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            usageGrid.RowHeadersVisible = false;

            usageGrid.Columns.Add("Software", "Software");
            usageGrid.Columns.Add("Foreground", "Foreground Time");
            usageGrid.Columns.Add("Active", "Active Usage Time");

            Label logTitle = new Label();
            logTitle.Text = "Live Activity Log (Every 1 Minute)";
            logTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            logTitle.Location = new Point(40, 575);
            logTitle.AutoSize = true;

            activityLog = new ListBox();
            activityLog.Location = new Point(40, 610);
            activityLog.Size = new Size(900, 190);
            activityLog.Font = new Font("Consolas", 10);

            monitorTimer = new Timer();
            monitorTimer.Interval = 1000;
            monitorTimer.Tick += UpdateMonitoring;

            logTimer = new Timer();
            logTimer.Interval = 60000;
            logTimer.Tick += RecordActivity;

            heartbeatTimer = new Timer();
heartbeatTimer.Interval = 10000;
heartbeatTimer.Tick += UpdateHeartbeat;

            Controls.AddRange(new Control[] {
    heading, subtitle, appLabel, idleLabel,
    statusLabel, totalLabel, autoCADVersionLabel, employeeInfoLabel,
    startButton, stopButton, reportButton, employeeManagementButton, attendanceDashboardButton, usageTitle, usageGrid,
    logTitle, activityLog
});

CheckForRecoverySession();

        }

        private void CheckForRecoverySession()
{
    if (currentEmployeeID == "Not Assigned")
        return;

    AttendanceRecord record =
        attendanceManager.GetOpenSession(currentEmployeeID);

    if (record == null)
        return;

    if (attendanceManager.IsSessionInterrupted(record))
    {
        attendanceManager.MarkSessionInterrupted(record);

        isResumeSession = true;
        startButton.Text = "Resume Monitoring";

        MessageBox.Show(
            "An interrupted session was found.\n" +
            "Click Resume Monitoring to continue.",
            "WorkSync - Session Recovery",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
    else
    {
        startButton.Enabled = false;

        MessageBox.Show(
            "An existing session appears to be active.\n" +
            "Please wait for its status to be resolved.",
            "WorkSync - Active Session",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }
}
private bool ValidateEmployeeSession()
{
    EmployeeData data = EmployeeData.Load();

    EmployeeRecord employee = null;

    foreach (EmployeeRecord item in data.Employees)
    {
        if (item.EmployeeID == currentEmployeeID)
        {
            employee = item;
            break;
        }
    }

    if (employee == null ||
        employee.Status != "Active" ||
        string.IsNullOrEmpty(currentSessionToken) ||
        employee.SessionToken != currentSessionToken)
    {
        MessageBox.Show(
            "Your session is invalid or inactive. Please login again.",
            "WorkSync Security",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);

        return false;
    }

    return true;
}
        void StartMonitoring(object sender, EventArgs e)
        {
            if (currentEmployeeID != "Not Assigned")
{
    if (!ValidateEmployeeSession())
    {
        return;
    }
}
        
            if (currentEmployeeID != "Not Assigned")
{
    try
    {
        attendanceManager.CheckIn(
            currentEmployeeID,
            Environment.MachineName,
            DateTime.Now);
            MessageBox.Show(
    "Your attendance has been recorded successfully!",
    "WorkSync - Attendance",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information);
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            "Attendance Check-in Error:\n" + ex.Message,
            "WorkSync Attendance Error");
        return;
    }
}
         
            // Reset Smart Lunch Tracking
lunchWorkSeconds = 0;

lastSample = DateTime.Now;

monitorTimer.Start();
logTimer.Start();
heartbeatTimer.Start();

            startButton.Enabled = false;
            stopButton.Enabled = true;

            statusLabel.Text = "Status: Monitoring";
            statusLabel.ForeColor = Color.Green;
        }
private void UpdateHeartbeat(object sender, EventArgs e)
{
    if (currentEmployeeID == "Not Assigned")
        return;

    try
    {
        attendanceManager.UpdateHeartbeat(
    currentEmployeeID,
    DateTime.Now,
    lunchWorkSeconds);
    }
    catch 
    {
        // Heartbeat failure will be handled during recovery.
    }
}
        void StopMonitoring(object sender, EventArgs e)
        {
            if (currentEmployeeID != "Not Assigned")
{
    try
    {
        attendanceManager.CheckOut(
    currentEmployeeID,
    DateTime.Now,
    lunchWorkSeconds);
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            "Attendance Check-out Error:\n" + ex.Message,
            "WorkSync Attendance Error");
        return;
    }
}
            monitorTimer.Stop();
            logTimer.Stop();
            heartbeatTimer.Stop();
            startButton.Enabled = true;
            stopButton.Enabled = false;

            appLabel.Text = "Application: Not Monitoring";
            idleLabel.Text = "Idle Time: --";
            statusLabel.Text = "Status: Stopped";
            statusLabel.ForeColor = Color.Red;
        }

        void UpdateMonitoring(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;

            double elapsed =
                (now - lastSample).TotalSeconds;

            if (elapsed < 0 || elapsed > 5)
                elapsed = 1;

            lastSample = now;

            IntPtr window = GetForegroundWindow();

            uint processId;
            GetWindowThreadProcessId(window, out processId);

            currentApp = "Unknown";

         try
{
    Process activeProcess =
        Process.GetProcessById((int)processId);

    currentApp = activeProcess.ProcessName;

    if (currentApp.Equals(
        "acad",
        StringComparison.OrdinalIgnoreCase))
    {
        autoCADVersion =
            activeProcess.MainModule.FileVersionInfo.ProductVersion;
            string autoCADYear = GetAutoCADYear(autoCADVersion);

autoCADVersionLabel.Text =
    "PC Name: " + Environment.MachineName +
    " | AutoCAD Version: " + autoCADYear +
    " (" + autoCADVersion + ")";
}
}
catch { }

            LASTINPUTINFO info = new LASTINPUTINFO();
            info.cbSize = (uint)Marshal.SizeOf(info);

            double idleSeconds = 0;

            if (GetLastInputInfo(ref info))
            {
                uint currentTick = GetTickCount();
                uint idleMs = unchecked(
                    currentTick - info.dwTime);

                idleSeconds = idleMs / 1000.0;
            }

            if (currentApp == "acad" && idleSeconds < 60)
                currentStatus = "AutoCAD Active";
            else if (currentApp == "acad")
                currentStatus = "AutoCAD Idle";
            else if (idleSeconds >= 60)
                currentStatus = "No Recent Input";
            else
                currentStatus = "Other App Active";

            appLabel.Text = "Application: " + currentApp;

            idleLabel.Text = "Idle Time: " +
                idleSeconds.ToString("0.0") + " seconds";

            statusLabel.Text = "Status: " + currentStatus;

            bool isActive = idleSeconds < 60;
// Smart Lunch Tracking
if (now.TimeOfDay >= new TimeSpan(13, 0, 0) &&
    now.TimeOfDay < new TimeSpan(14, 0, 0))
{
    if (isActive)
    {
        lunchWorkSeconds += elapsed;
    }
}
            if (currentApp != "WorkSync" &&
                currentApp != "Unknown")
            {
                if (!usage.ContainsKey(currentApp))
                    usage[currentApp] = new UsageStats();

                usage[currentApp].ForegroundSeconds += elapsed;

                totalForegroundSeconds += elapsed;

                if (isActive)
                {
                    usage[currentApp].ActiveSeconds += elapsed;
                    totalActiveSeconds += elapsed;
                }
            }

            totalLabel.Text = "Total Active Usage: " +
                FormatTime(totalActiveSeconds);

            UpdateUsageGrid();
        }

        void UpdateUsageGrid()
        {
            usageGrid.Rows.Clear();

            foreach (KeyValuePair<string, UsageStats> item in usage)
            {
                usageGrid.Rows.Add(
                    item.Key,
                    FormatTime(item.Value.ForegroundSeconds),
                    FormatTime(item.Value.ActiveSeconds)
                );
            }
        }

        
void RecordActivity(object sender, EventArgs e)
{

    DateTime now = DateTime.Now;

    string time = now.ToString("HH:mm:ss");

    string record = time + " | " +
        currentApp + " | " + currentStatus;

    activityLog.Items.Add(record);

    activityLog.TopIndex =
        activityLog.Items.Count - 1;

    
try
{
    bool fileExists = File.Exists(logFilePath);

    using (StreamWriter writer = new StreamWriter(
        logFilePath, true))
    {
        if (!fileExists)
        {
            writer.WriteLine(
                "Date,Time,Application,Status");
        }

        writer.WriteLine(
            now.ToString("yyyy-MM-dd") + "," +
            time + "," +
            "\"" + currentApp.Replace("\"", "\"\"") + "\"," +
            "\"" + currentStatus.Replace("\"", "\"\"") + "\"");
    }
}
catch (Exception ex)
{
    MessageBox.Show(
        "CSV Error:\n" + ex.Message,
        "WorkSync Error");
}
}


void ShowDailyReport(object sender, EventArgs e)
{
    if (!File.Exists(logFilePath))
    {
        MessageBox.Show("ActivityLog.csv file not found!");
        return;
    }

    // Date Selection Window
    Form dateDialog = new Form();
    dateDialog.Text = "Select Report Date";
    dateDialog.Size = new Size(350, 220);
    dateDialog.BackColor = Color.FromArgb(248, 250, 252);
    dateDialog.Font = new Font("Segoe UI", 9);
    dateDialog.StartPosition = FormStartPosition.CenterScreen;
    dateDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
    dateDialog.MaximizeBox = false;
    dateDialog.MinimizeBox = false;

    Label dateLabel = new Label();
    dateLabel.Text = "Select Activity Report Date:";
    dateLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
    dateLabel.ForeColor = Color.FromArgb(45, 55, 72);
    dateLabel.Location = new Point(20, 20);
    dateLabel.Size = new Size(280, 25);
    dateDialog.Controls.Add(dateLabel);

    DateTimePicker datePicker = new DateTimePicker();
    datePicker.Location = new Point(20, 50);
    datePicker.Size = new Size(280, 25);
    datePicker.Format = DateTimePickerFormat.Short;
    datePicker.Font = new Font("Segoe UI", 10);
    datePicker.CalendarFont = new Font("Segoe UI", 10);
    datePicker.Value = DateTime.Now;
    datePicker.MaxDate = DateTime.Now;
    dateDialog.Controls.Add(datePicker);

    Button previousButton = new Button();
previousButton.Text = "Previous Day";
previousButton.Location = new Point(20, 95);
previousButton.Size = new Size(130, 30);
previousButton.Font = new Font("Segoe UI", 9, FontStyle.Bold);
previousButton.BackColor = Color.FromArgb(37, 99, 235);
previousButton.ForeColor = Color.White;
previousButton.FlatStyle = FlatStyle.Flat;

previousButton.Click += delegate
{
    if (datePicker.Value.Date > datePicker.MinDate.Date)
    {
        datePicker.Value = datePicker.Value.AddDays(-1);
    }
};

dateDialog.Controls.Add(previousButton);

Button nextButton = new Button();
nextButton.Text = "Next Day";
nextButton.Location = new Point(170, 95);
nextButton.Size = new Size(130, 30);
nextButton.Font = new Font("Segoe UI", 9, FontStyle.Bold);
nextButton.BackColor = Color.FromArgb(37, 99, 235);
nextButton.ForeColor = Color.White;
nextButton.FlatStyle = FlatStyle.Flat;

nextButton.Click += delegate
{
    if (datePicker.Value.Date < DateTime.Today)
    {
        datePicker.Value = datePicker.Value.AddDays(1);
    }
};

datePicker.ValueChanged += delegate
{
    nextButton.Enabled =
        datePicker.Value.Date < DateTime.Today;
};

nextButton.Enabled =
    datePicker.Value.Date < DateTime.Today;

dateDialog.Controls.Add(nextButton);

    Button okButton = new Button();
    okButton.Text = "OK";
    okButton.Location = new Point(65, 140);
    okButton.Size = new Size(85, 30);
    okButton.Font = new Font("Segoe UI", 9, FontStyle.Bold);
    okButton.BackColor = Color.FromArgb(37, 99, 235);
okButton.ForeColor = Color.White;
okButton.FlatStyle = FlatStyle.Flat;
    okButton.DialogResult = DialogResult.OK;
    dateDialog.Controls.Add(okButton);

    Button cancelButton = new Button();
    cancelButton.Text = "Cancel";
    cancelButton.Location = new Point(170, 140);
    cancelButton.Size = new Size(85, 30);
    cancelButton.Font = new Font("Segoe UI", 9, FontStyle.Bold);
    cancelButton.BackColor = Color.FromArgb(226, 232, 240);
cancelButton.ForeColor = Color.FromArgb(51, 65, 85);
cancelButton.FlatStyle = FlatStyle.Flat;
    cancelButton.DialogResult = DialogResult.Cancel;
    dateDialog.Controls.Add(cancelButton);

    dateDialog.AcceptButton = okButton;
    dateDialog.CancelButton = cancelButton;

    if (dateDialog.ShowDialog() != DialogResult.OK)
    {
        dateDialog.Dispose();
        return;
    }

    DateTime selectedDate = datePicker.Value.Date;
    dateDialog.Dispose();

    string today = selectedDate.ToString("yyyy-MM-dd");

    string[] lines = File.ReadAllLines(logFilePath);

    Dictionary<string, int> appCounts =
        new Dictionary<string, int>();

    Dictionary<string, int> statusCounts =
        new Dictionary<string, int>();

    int acadForegroundMinutes = 0;
    int acadActiveMinutes = 0;
    int acadIdleMinutes = 0;
    int totalMonitoringMinutes = 0;
    int totalActiveMinutes = 0;
    int totalIdleMinutes = 0;

    foreach (string line in lines)
    {
        string[] parts = line.Split(',');

        if (parts.Length < 4)
            continue;

        if (parts[0] != today)
            continue;

        string app = parts[2].Trim('"');
        string status = parts[3].Trim('"');

        // Exclude system apps from Software Usage
        if (!app.Equals("WorkSync", StringComparison.OrdinalIgnoreCase) &&
            !app.Equals("SearchApp", StringComparison.OrdinalIgnoreCase))
        {
            if (!appCounts.ContainsKey(app))
                appCounts[app] = 0;

            appCounts[app]++;
        }

        // Activity Status
        if (!statusCounts.ContainsKey(status))
            statusCounts[status] = 0;

        statusCounts[status]++;

        // Daily Work Summary
        totalMonitoringMinutes++;

        if (status == "Other App Active" ||
            status == "AutoCAD Active")
        {
            totalActiveMinutes++;
        }
        else if (status == "No Recent Input" ||
                 status == "AutoCAD Idle")
        {
            totalIdleMinutes++;
        }

        // AutoCAD Activity Summary
        if (app.Equals("acad", StringComparison.OrdinalIgnoreCase))
        {
            if (status == "AutoCAD Active")
                acadActiveMinutes++;
            else if (status == "AutoCAD Idle")
                acadIdleMinutes++;

            acadForegroundMinutes++;
        }
    }
// Check if selected date has any activity records
if (totalMonitoringMinutes == 0)
{
    MessageBox.Show(
        "No activity records found for the selected date.\n\n" +
        "Please select another date.",
        "WorkSync - No Activity Data",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);

    return;
}

    string report = "DAILY ACTIVITY REPORT\n";
    report += "Date: " + today + "\n\n";

    report += "DAILY WORK SUMMARY\n";

    report += "Total Monitoring Time: " +
        totalMonitoringMinutes + " minutes (approx.)\n";

    report += "Total Active Time: " +
        totalActiveMinutes + " minutes (approx.)\n";

    report += "Total Idle Time: " +
        totalIdleMinutes + " minutes (approx.)\n\n";

    report += "SOFTWARE USAGE\n";

    foreach (KeyValuePair<string, int> item in appCounts)
    {
        report += item.Key + " : " +
            item.Value + " minutes (approx.)\n";
    }

    report += "\nAUTOCAD ACTIVITY SUMMARY\n";

    report += "AutoCAD Foreground Time: " +
        acadForegroundMinutes + " minutes (approx.)\n";

    report += "AutoCAD Active Time: " +
        acadActiveMinutes + " minutes (approx.)\n";

    report += "AutoCAD Idle Time: " +
        acadIdleMinutes + " minutes (approx.)\n";

    report += "\nACTIVITY STATUS\n";

    foreach (KeyValuePair<string, int> item in statusCounts)
    {
        report += item.Key + " : " +
            item.Value + " records\n";
    }

    DashboardForm dashboard = new DashboardForm(
        totalMonitoringMinutes,
        totalActiveMinutes,
        totalIdleMinutes,
        appCounts,
        acadForegroundMinutes,
        acadActiveMinutes,
         acadIdleMinutes,
    statusCounts,
    selectedDate);

    dashboard.ShowDialog();
}
     
     string GetAutoCADYear(string productVersion)
{
    if (productVersion.StartsWith("R24.1"))
        return "2022";

    if (productVersion.StartsWith("R24.2"))
        return "2023";

    if (productVersion.StartsWith("R24.3"))
        return "2024";

    if (productVersion.StartsWith("R25.0"))
        return "2025";

    if (productVersion.StartsWith("R25.1"))
        return "2026";

    return "Unknown Version";
}
string FormatTime(double seconds)
{
    TimeSpan time = TimeSpan.FromSeconds(seconds);

    return ((int)time.TotalHours).ToString() +
        "h " + time.Minutes.ToString() + "m " +
        time.Seconds.ToString() + "s";
}


[STAThread]
static void Main()
{
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);

    DialogResult role = MessageBox.Show(
        "Choose Login Type:\n\nYes = Admin Login\nNo = Employee Login\nCancel = Exit",
        "WorkSync Login",
        MessageBoxButtons.YesNoCancel,
        MessageBoxIcon.Question
    );

    if (role == DialogResult.Cancel)
        return;

    if (role == DialogResult.Yes)
    {
        AdminRecord admin = AdminData.Load();

        // First-Time Admin Setup
        if (admin == null)
        {
            using (AdminSetupForm setup = new AdminSetupForm())
            {
                if (setup.ShowDialog() != DialogResult.OK)
                    return;
            }
        }

        // Admin Login
        using (AdminLoginForm login = new AdminLoginForm())
        {
            if (login.ShowDialog() != DialogResult.OK)
                return;
        }

        Application.Run(new Program());
    }
    else if (role == DialogResult.No)
    {
        // Employee Login
        using (LoginForm login = new LoginForm())
        {
            if (login.ShowDialog() != DialogResult.OK)
                return;

            EmployeeRecord employee = login.AuthenticatedEmployee;

            if (employee == null)
                return;

            Application.Run(new Program(employee));
        }
    }
}
    }
}