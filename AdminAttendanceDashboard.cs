
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Printing;

namespace WorkSync
{
    public class AdminAttendanceDashboard : Form
    {
        private DataGridView attendanceGrid;
        private Button approveOTButton;
        private Button rejectOTButton;
        private ComboBox reportTypeComboBox;
        private DateTimePicker reportDatePicker;
        private Button printReportButton;
private PrintDocument attendancePrintDocument;
private PrintPreviewDialog attendancePreviewDialog;
private PrintDialog attendancePrintDialog;
private PageSetupDialog attendancePageSetupDialog;
private Button searchReportButton;
private Button pageSetupButton;
        public AdminAttendanceDashboard()
        {
            attendancePrintDocument = new PrintDocument();
            attendancePrintDocument.DefaultPageSettings.PaperSize =
    new PaperSize("A4", 827, 1169);

attendancePrintDocument.DefaultPageSettings.Landscape = true;

attendancePrintDocument.DefaultPageSettings.Margins =
    new Margins(40, 40, 40, 40);
attendancePreviewDialog = new PrintPreviewDialog();
attendancePrintDialog = new PrintDialog();

attendancePreviewDialog.Document = attendancePrintDocument;
attendancePreviewDialog.Width = 1000;
attendancePreviewDialog.Height = 700;

attendancePrintDialog.Document = attendancePrintDocument;
attendancePageSetupDialog = new PageSetupDialog();
attendancePageSetupDialog.Document = attendancePrintDocument;
attendancePrintDocument.PrintPage += AttendancePrintDocument_PrintPage;
            this.Text = "WorkSync - Admin Attendance Dashboard";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);

            // Title
            Label title = new Label();
            title.Text = "Employee Attendance Dashboard";
            title.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(35, 45, 65);
            title.Location = new Point(30, 25);
            title.Size = new Size(800, 45);
            this.Controls.Add(title);

            // Subtitle
            Label subtitle = new Label();
            subtitle.Text =
                "Monitor employee attendance and overtime records";
            subtitle.Location = new Point(33, 75);
            subtitle.Size = new Size(800, 25);
            subtitle.ForeColor = Color.Gray;
            this.Controls.Add(subtitle);

            // Report Type Label
            Label reportTypeLabel = new Label();
            reportTypeLabel.Text = "Report Type:";
            reportTypeLabel.Location = new Point(30, 110);
            reportTypeLabel.Size = new Size(100, 30);
            reportTypeLabel.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(reportTypeLabel);

            // Report Type Selector
            reportTypeComboBox = new ComboBox();
            reportTypeComboBox.Location = new Point(130, 110);
            reportTypeComboBox.Size = new Size(150, 30);
            reportTypeComboBox.DropDownStyle =
                ComboBoxStyle.DropDownList;

            reportTypeComboBox.Items.Add("Daily Report");
            reportTypeComboBox.Items.Add("Monthly Report");
            reportTypeComboBox.SelectedIndex = 0;

            this.Controls.Add(reportTypeComboBox);

            // Report Date Label
            Label reportDateLabel = new Label();
            reportDateLabel.Text = "Select Date:";
            reportDateLabel.Location = new Point(310, 110);
            reportDateLabel.Size = new Size(90, 30);
            reportDateLabel.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(reportDateLabel);

            // Date Picker
            reportDatePicker = new DateTimePicker();
            reportDatePicker.Location = new Point(400, 110);
            reportDatePicker.Size = new Size(180, 30);
            reportDatePicker.Format = DateTimePickerFormat.Custom;
            reportDatePicker.CustomFormat = "dd MMM yyyy";

            this.Controls.Add(reportDatePicker);
            searchReportButton = new Button();
searchReportButton.Text = "Search";
searchReportButton.Location = new Point(580, 108);
searchReportButton.Size = new Size(100, 28);
searchReportButton.BackColor = Color.FromArgb(35, 75, 120);
searchReportButton.ForeColor = Color.White;
searchReportButton.FlatStyle = FlatStyle.Flat;
searchReportButton.Font = new Font("Segoe UI", 9, FontStyle.Bold);

Controls.Add(searchReportButton);

            // Print Report Button
            printReportButton = new Button();
            printReportButton.Text = "Print Report";
            printReportButton.Size = new Size(150, 38);
            printReportButton.Location = new Point(30, 590);
            printReportButton.BackColor =
                Color.FromArgb(23, 43, 77);
            printReportButton.ForeColor = Color.White;
            printReportButton.FlatStyle = FlatStyle.Flat;
            printReportButton.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            this.Controls.Add(printReportButton);
            pageSetupButton = new Button();
pageSetupButton.Text = "Page Setup";
pageSetupButton.Location = new Point(190, 590);
pageSetupButton.Size = new Size(120, 38);
pageSetupButton.BackColor = Color.FromArgb(70, 80, 95);
pageSetupButton.ForeColor = Color.White;
pageSetupButton.FlatStyle = FlatStyle.Flat;

Controls.Add(pageSetupButton);

pageSetupButton.Click += (s, e) =>
{
    attendancePageSetupDialog.ShowDialog();
};
            printReportButton.Click += (s, e) =>
{
    attendancePreviewDialog.Document = attendancePrintDocument;
    attendancePreviewDialog.ShowDialog();
};

            // Attendance Grid
            attendanceGrid = new DataGridView();

            attendanceGrid.Location = new Point(30, 160);
            attendanceGrid.Size = new Size(1120, 410);

            attendanceGrid.AllowUserToAddRows = false;
            attendanceGrid.AllowUserToDeleteRows = false;
            attendanceGrid.ReadOnly = true;

            attendanceGrid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            attendanceGrid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            attendanceGrid.MultiSelect = false;

            attendanceGrid.Columns.Add("EmployeeID", "Employee ID");
            attendanceGrid.Columns.Add("PCName", "PC Name");
            attendanceGrid.Columns.Add("AttendanceDate", "Date");
            attendanceGrid.Columns.Add("CheckIn", "Check-in");
            attendanceGrid.Columns.Add("CheckOut", "Check-out");
            attendanceGrid.Columns.Add("RegularWork", "Regular Work");
            attendanceGrid.Columns.Add("Break", "Break Time");
            attendanceGrid.Columns.Add("BreakWork", "Break Work");
            attendanceGrid.Columns.Add("EarlyOT", "Early OT");
            attendanceGrid.Columns.Add("LateOT", "Late OT");
            attendanceGrid.Columns.Add("TotalOT", "Total OT");
            attendanceGrid.Columns.Add("AttendanceStatus", "Attendance");
            attendanceGrid.Columns.Add("OvertimeStatus", "OT Approval");

            // Header Design
            attendanceGrid.EnableHeadersVisualStyles = false;

            attendanceGrid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(23, 43, 77);

            attendanceGrid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            attendanceGrid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            attendanceGrid.ColumnHeadersHeight = 42;

            attendanceGrid.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            attendanceGrid.DefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Regular);

            attendanceGrid.RowTemplate.Height = 36;

            // Grid Design
            attendanceGrid.BackgroundColor = Color.White;
            attendanceGrid.BorderStyle = BorderStyle.None;

            attendanceGrid.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            attendanceGrid.GridColor =
                Color.FromArgb(230, 235, 242);

            attendanceGrid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(242, 246, 251);

            attendanceGrid.RowsDefaultCellStyle.BackColor =
                Color.White;

            attendanceGrid.DefaultCellStyle.ForeColor =
                Color.FromArgb(45, 55, 72);

            attendanceGrid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(214, 228, 248);

            attendanceGrid.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(23, 43, 77);

            attendanceGrid.RowHeadersVisible = false;
            attendanceGrid.AllowUserToResizeRows = false;

            // Column Formatting
            foreach (DataGridViewColumn column in attendanceGrid.Columns)
            {
                column.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                column.HeaderCell.Style.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                column.SortMode =
                    DataGridViewColumnSortMode.NotSortable;
            }

            attendanceGrid.Columns["EmployeeID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            attendanceGrid.Columns["EmployeeID"].FillWeight = 110;
            attendanceGrid.Columns["PCName"].FillWeight = 100;
            attendanceGrid.Columns["AttendanceDate"].FillWeight = 100;
            attendanceGrid.Columns["CheckIn"].FillWeight = 90;
            attendanceGrid.Columns["CheckOut"].FillWeight = 90;
            attendanceGrid.Columns["RegularWork"].FillWeight = 100;
            attendanceGrid.Columns["Break"].FillWeight = 80;
            attendanceGrid.Columns["BreakWork"].FillWeight = 100;
            attendanceGrid.Columns["EarlyOT"].FillWeight = 85;
            attendanceGrid.Columns["LateOT"].FillWeight = 85;
            attendanceGrid.Columns["TotalOT"].FillWeight = 85;
            attendanceGrid.Columns["AttendanceStatus"].FillWeight = 110;
            attendanceGrid.Columns["OvertimeStatus"].FillWeight = 110;

            // Status Colors
            attendanceGrid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;

                string columnName =
                    attendanceGrid.Columns[e.ColumnIndex].Name;

                string cellValue = Convert.ToString(e.Value);

                if (columnName == "AttendanceStatus")
                {
                    if (cellValue == "Present")
                    {
                        e.CellStyle.ForeColor = Color.Green;
                        e.CellStyle.Font =
                            new Font("Segoe UI", 9, FontStyle.Bold);
                    }
                    else if (cellValue == "Late")
                    {
                        e.CellStyle.ForeColor = Color.OrangeRed;
                        e.CellStyle.Font =
                            new Font("Segoe UI", 9, FontStyle.Bold);
                    }
                }

                if (columnName == "OvertimeStatus")
                {
                    if (cellValue == "Pending")
                    {
                        e.CellStyle.ForeColor = Color.DarkOrange;
                        e.CellStyle.Font =
                            new Font("Segoe UI", 9, FontStyle.Bold);
                    }
                    else if (cellValue == "Approved")
                    {
                        e.CellStyle.ForeColor = Color.Green;
                        e.CellStyle.Font =
                            new Font("Segoe UI", 9, FontStyle.Bold);
                    }
                    else if (cellValue == "Rejected")
                    {
                        e.CellStyle.ForeColor = Color.Red;
                        e.CellStyle.Font =
                            new Font("Segoe UI", 9, FontStyle.Bold);
                    }
                }
            };

            this.Controls.Add(attendanceGrid);

            // Approve OT Button
            approveOTButton = new Button();
            approveOTButton.Text = "Approve OT";
            approveOTButton.Size = new Size(150, 42);
            approveOTButton.Location = new Point(820, 590);
            approveOTButton.BackColor =
                Color.FromArgb(34, 139, 94);
            approveOTButton.ForeColor = Color.White;
            approveOTButton.FlatStyle = FlatStyle.Flat;
            approveOTButton.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            // Reject OT Button
            rejectOTButton = new Button();
            rejectOTButton.Text = "Reject OT";
            rejectOTButton.Size = new Size(150, 42);
            rejectOTButton.Location = new Point(985, 590);
            rejectOTButton.BackColor =
                Color.FromArgb(200, 65, 65);
            rejectOTButton.ForeColor = Color.White;
            rejectOTButton.FlatStyle = FlatStyle.Flat;
            rejectOTButton.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            this.Controls.Add(approveOTButton);
            this.Controls.Add(rejectOTButton);

            // Button Events
            approveOTButton.Click += (s, e) =>
            {
                ApproveSelectedOvertime();
            };

            rejectOTButton.Click += (s, e) =>
            {
                RejectSelectedOvertime();
            };

            // Report Filter Events
            SetupReportFilterEvents();

            // Initial Attendance Load
            FilterAttendanceRecords();
        }

        // Setup Report Filter Events
       private void SetupReportFilterEvents()
{
    searchReportButton.Click += (s, e) =>
    {
        FilterAttendanceRecords();
    };
}

        // Filter Attendance Records
        private void FilterAttendanceRecords()
        {
            AttendanceData data = AttendanceData.Load();

            attendanceGrid.Rows.Clear();

            DateTime selectedDate = reportDatePicker.Value.Date;

            foreach (AttendanceRecord record in data.Records)
            {
                bool matchesDate = false;

                if (reportTypeComboBox.SelectedIndex == 0)
                {
                    // Daily Report
                    matchesDate =
                        record.AttendanceDate.Date == selectedDate;
                }
                else
                {
                    // Monthly Report
                    matchesDate =
                        record.AttendanceDate.Year == selectedDate.Year &&
                        record.AttendanceDate.Month == selectedDate.Month;
                }

                if (!matchesDate)
                    continue;

                AddAttendanceRow(record);
            }
        }

        // Add Attendance Record to Grid
        private void AddAttendanceRow(AttendanceRecord record)
        {
            string checkIn = record.CheckInTime.HasValue
                ? record.CheckInTime.Value.ToString("hh:mm tt")
                : "--";

            string checkOut = record.CheckOutTime.HasValue
                ? record.CheckOutTime.Value.ToString("hh:mm tt")
                : "--";

            attendanceGrid.Rows.Add(
                record.EmployeeID,
                record.PCName,
                record.AttendanceDate.ToString("dd MMM yyyy"),
                checkIn,
                checkOut,
                FormatMinutes(record.RegularWorkMinutes),
                FormatMinutes(record.BreakMinutes),
                FormatMinutes(record.BreakWorkMinutes),
                FormatMinutes(record.EarlyOvertimeMinutes),
                FormatMinutes(record.LateOvertimeMinutes),
                FormatMinutes(record.OvertimeMinutes),
                record.AttendanceStatus,
                record.OvertimeStatus
            );
        }

        // Load All Attendance Records
        private void LoadAttendanceRecords()
        {
            AttendanceData data = AttendanceData.Load();

            attendanceGrid.Rows.Clear();

            foreach (AttendanceRecord record in data.Records)
            {
                AddAttendanceRow(record);
            }
        }

        // Convert Minutes to Hours and Minutes
        private string FormatMinutes(double minutes)
        {
            int totalMinutes = (int)Math.Round(minutes);

            int hours = totalMinutes / 60;
            int remainingMinutes = totalMinutes % 60;

            return hours + "h " + remainingMinutes + "m";
        }

        // Approve OT
        private void ApproveSelectedOvertime()
        {
            ReviewSelectedOvertime(true);
        }

        // Reject OT
        private void RejectSelectedOvertime()
        {
            ReviewSelectedOvertime(false);
        }

        // Review Selected Overtime
        private void ReviewSelectedOvertime(bool approved)
        {
            if (attendanceGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an employee attendance record first.");
                return;
            }

            DataGridViewRow row =
                attendanceGrid.SelectedRows[0];

            string employeeID =
                Convert.ToString(row.Cells["EmployeeID"].Value);

            DateTime attendanceDate;

            if (!DateTime.TryParse(
                Convert.ToString(row.Cells["AttendanceDate"].Value),
                out attendanceDate))
            {
                MessageBox.Show("Invalid attendance date.");
                return;
            }

            string status =
                Convert.ToString(
                    row.Cells["OvertimeStatus"].Value);

            if (status != "Pending")
            {
                MessageBox.Show(
                    "Only Pending Overtime can be reviewed.");
                return;
            }

            string action = approved ? "Approve" : "Reject";

            DialogResult result = MessageBox.Show(
                "Are you sure you want to " + action +
                " this employee's overtime?",
                "Confirm OT Review",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                AttendanceManager manager =
                    new AttendanceManager();

                manager.ReviewOvertime(
                    employeeID,
                    attendanceDate,
                    approved);

                row.Cells["OvertimeStatus"].Value =
                    approved ? "Approved" : "Rejected";

                MessageBox.Show(
                    "Overtime " + action +
                    "d successfully!",
                    "WorkSync");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "OT Review Error:\n" + ex.Message);
            }
     
        }
private void AttendancePrintDocument_PrintPage(
    object sender,
    PrintPageEventArgs e)
{
    Graphics g = e.Graphics;
    Font companyFont = new Font(
    "Georgia", 24, FontStyle.Bold);

Brush companyBrush = new SolidBrush(
    Color.FromArgb(25, 50, 85));

    Font titleFont = new Font(
        "Arial", 18, FontStyle.Bold);

    Font headerFont = new Font(
        "Arial", 9, FontStyle.Bold);

    Font bodyFont = new Font(
        "Arial", 12, FontStyle.Regular);

    float x = 40;
    float y = 40;

    using (StringFormat companyFormat = new StringFormat())
{
    companyFormat.Alignment = StringAlignment.Center;

    g.DrawString(
        "PROMEC",
        companyFont,
        companyBrush,
        new RectangleF(40, y, e.MarginBounds.Width, 40),
        companyFormat);
}

y += 45;

using (Font reportTitleFont = new Font(
    "Arial", 16, FontStyle.Bold))
using (StringFormat titleFormat = new StringFormat())
{
    titleFormat.Alignment = StringAlignment.Center;

    g.DrawString(
        "DAILY ATTENDANCE REPORT",
        reportTitleFont,
        Brushes.Black,
        new RectangleF(40, y, e.MarginBounds.Width, 30),
        titleFormat);
}

y += 40;

g.DrawString(
    "Report Date: " +
    reportDatePicker.Value.ToString("dd MMM yyyy"),
    bodyFont,
    Brushes.Black,
    x,
    y);

    y += 35;

    
float[] widths = {
    75, 65, 75, 75, 75, 75, 75,
    75, 75, 75, 75, 85, 85
};

float currentX = x;
float headerHeight = 45;
float rowHeight = 35;

using (SolidBrush headerBrush =
    new SolidBrush(Color.FromArgb(25, 50, 85)))
using (Pen borderPen = new Pen(Color.Gray, 0.7f))
using (StringFormat cellFormat = new StringFormat())
{
    cellFormat.Alignment = StringAlignment.Center;
    cellFormat.LineAlignment = StringAlignment.Center;
    cellFormat.Trimming = StringTrimming.EllipsisCharacter;

    // Table Header
    for (int i = 0; i < attendanceGrid.Columns.Count; i++)
    {
        RectangleF rect = new RectangleF(
            currentX, y, widths[i], headerHeight);

        g.FillRectangle(headerBrush, rect);
        g.DrawRectangle(borderPen,
            rect.X, rect.Y, rect.Width, rect.Height);

        g.DrawString(
            attendanceGrid.Columns[i].HeaderText,
            headerFont,
            Brushes.White,
            rect,
            cellFormat);

        currentX += widths[i];
    }

    y += headerHeight;

    // Attendance Data Rows
    foreach (DataGridViewRow row in attendanceGrid.Rows)
    {
        if (row.IsNewRow) continue;

        currentX = x;

        for (int i = 0; i < attendanceGrid.Columns.Count; i++)
        {
            RectangleF rect = new RectangleF(
                currentX, y, widths[i], rowHeight);

            g.FillRectangle(Brushes.White, rect);
            g.DrawRectangle(borderPen,
                rect.X, rect.Y, rect.Width, rect.Height);

            string value =
                Convert.ToString(row.Cells[i].Value);

            g.DrawString(
                value,
                bodyFont,
                Brushes.Black,
                rect,
                cellFormat);

            currentX += widths[i];
        }

        y += rowHeight;

        if (y > e.MarginBounds.Bottom - 40)
        {
            e.HasMorePages = true;
            return;
        }
    }
}

e.HasMorePages = false;

}

    }

}
