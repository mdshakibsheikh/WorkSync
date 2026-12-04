
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Security.Cryptography;
using WorkSync;

public class EmployeeManagementForm : Form
{
    private EmployeeData employeeData;
    private EmployeeRecord editingEmployee = null;

    private void LoadEmployeeData()
    {
        employeeData = EmployeeData.Load();
    }

    private string GeneratePasswordHash(string password, out string salt)
    {
        byte[] saltBytes = new byte[16];

        using (RNGCryptoServiceProvider rng =
            new RNGCryptoServiceProvider())
        {
            rng.GetBytes(saltBytes);
        }

        salt = Convert.ToBase64String(saltBytes);

        using (Rfc2898DeriveBytes pbkdf2 =
            new Rfc2898DeriveBytes(password, saltBytes, 100000))
        {
            byte[] hashBytes = pbkdf2.GetBytes(32);
            return Convert.ToBase64String(hashBytes);
        }
    }

  private string GenerateEmployeeID(DateTime joiningDate, int serialNumber)
{
    string monthYear = joiningDate.ToString("MMyy");

    while (true)
    {
        string serial = serialNumber.ToString("D3");
        string newEmployeeID = monthYear + serial;

        bool alreadyExists = false;

        foreach (EmployeeRecord employee in employeeData.Employees)
        {
            if (employee.EmployeeID == newEmployeeID)
            {
                alreadyExists = true;
                break;
            }
        }

        if (!alreadyExists)
        {
            return newEmployeeID;
        }

        serialNumber++;
    }
}

    public EmployeeManagementForm()
    {
        LoadEmployeeData();

        this.Text = "WorkSync - Employee Management";
        this.Size = new Size(900, 700);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.White;

        // Heading
        Label heading = new Label();
        heading.Text = "Employee Management";
        heading.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        heading.ForeColor = Color.FromArgb(30, 60, 100);
        heading.Location = new Point(30, 25);
        heading.AutoSize = true;

        Label subtitle = new Label();
        subtitle.Text = "Manage Employee Accounts and Information";
        subtitle.Font = new Font("Segoe UI", 10);
        subtitle.ForeColor = Color.Gray;
        subtitle.Location = new Point(33, 70);
        subtitle.AutoSize = true;

        this.Controls.Add(heading);
        this.Controls.Add(subtitle);

        // Joining Date
        Label joiningDateLabel = new Label();
        joiningDateLabel.Text = "Joining Date:";
        joiningDateLabel.Location = new Point(650, 125);
        joiningDateLabel.AutoSize = true;

        DateTimePicker joiningDatePicker = new DateTimePicker();
        joiningDatePicker.Location = new Point(650, 150);
        joiningDatePicker.Size = new Size(180, 25);
        joiningDatePicker.Format = DateTimePickerFormat.Short;

        this.Controls.Add(joiningDateLabel);
        this.Controls.Add(joiningDatePicker);

        // Assign PC
        Label pcLabel = new Label();
        pcLabel.Text = "Assign PC:";
        pcLabel.Location = new Point(650, 190);
        pcLabel.AutoSize = true;

        ComboBox pcComboBox = new ComboBox();
        pcComboBox.Location = new Point(650, 215);
        pcComboBox.Size = new Size(180, 25);
        pcComboBox.DropDownStyle = ComboBoxStyle.DropDownList;

        pcComboBox.Items.Add("DESKTOP-PC-01");
        pcComboBox.Items.Add("DESKTOP-PC-02");
        pcComboBox.Items.Add("DESKTOP-PC-03");
        pcComboBox.Items.Add("DESKTOP-CVAMCS1");
        pcComboBox.SelectedIndex = 0;

        this.Controls.Add(pcLabel);
        this.Controls.Add(pcComboBox);

        // Employee Status
        Label statusLabel = new Label();
        statusLabel.Text = "Employee Status:";
        statusLabel.Location = new Point(650, 260);
        statusLabel.AutoSize = true;

        ComboBox statusComboBox = new ComboBox();
        statusComboBox.Location = new Point(650, 285);
        statusComboBox.Size = new Size(180, 25);
        statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;

        statusComboBox.Items.Add("Active");
        statusComboBox.Items.Add("Inactive");
        statusComboBox.SelectedIndex = 0;

        this.Controls.Add(statusLabel);
        this.Controls.Add(statusComboBox);

        // Buttons
        Button newEmployeeButton = new Button();
        newEmployeeButton.Text = "New Employee";
        newEmployeeButton.Size = new Size(160, 40);
        newEmployeeButton.Location = new Point(35, 120);

        Button editEmployeeButton = new Button();
        editEmployeeButton.Text = "Edit Employee";
        editEmployeeButton.Size = new Size(160, 40);
        editEmployeeButton.Location = new Point(215, 120);

        Button deactivateButton = new Button();
        deactivateButton.Text = "Deactivate Employee";
        deactivateButton.Size = new Size(180, 40);
        deactivateButton.Location = new Point(395, 120);

        this.Controls.Add(newEmployeeButton);
        this.Controls.Add(editEmployeeButton);
        this.Controls.Add(deactivateButton);

        // Employee Grid
        DataGridView employeeGrid = new DataGridView();
        employeeGrid.Location = new Point(35, 190);
        employeeGrid.Size = new Size(580, 320);
        employeeGrid.AllowUserToAddRows = false;
        employeeGrid.ReadOnly = true;
        employeeGrid.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;
        employeeGrid.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;
        employeeGrid.MultiSelect = false;

        employeeGrid.Columns.Add("EmployeeID", "Employee ID");
        employeeGrid.Columns.Add("EmployeeName", "Employee Name");
        employeeGrid.Columns.Add("Status", "Status");

        foreach (EmployeeRecord employee in employeeData.Employees)
        {
            employeeGrid.Rows.Add(
                employee.EmployeeID,
                employee.EmployeeName,
                employee.Status
            );
        }

        this.Controls.Add(employeeGrid);

        // Deactivate Employee Event
        deactivateButton.Click += (s, e) =>
        {
            if (employeeGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an employee first.");
                return;
            }

            DataGridViewRow selectedRow =
                employeeGrid.SelectedRows[0];

            string selectedID =
                Convert.ToString(selectedRow.Cells[0].Value);

            string selectedName =
                Convert.ToString(selectedRow.Cells[1].Value);

            EmployeeRecord selectedEmployee = null;

            foreach (EmployeeRecord employee in employeeData.Employees)
            {
                if (employee.EmployeeID == selectedID &&
                    employee.EmployeeName == selectedName &&
                    employee.Status != "Inactive")
                {
                    selectedEmployee = employee;
                    break;
                }
            }

            if (selectedEmployee == null)
            {
                MessageBox.Show(
                    "Employee not found or already inactive.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Deactivate " + selectedEmployee.EmployeeName +
                " (ID: " + selectedEmployee.EmployeeID + ")?",
                "Confirm Deactivation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            selectedEmployee.Status = "Inactive";
            selectedEmployee.SessionToken = null;

            EmployeeData.Save(employeeData);

            selectedRow.Cells[2].Value = "Inactive";

            if (editingEmployee == selectedEmployee)
            {
                editingEmployee = null;
                joiningDatePicker.Enabled = true;
            }

            MessageBox.Show("Employee Deactivated Successfully!");
        };

        // Employee ID
        Label employeeIDLabel = new Label();
        employeeIDLabel.Text = "Employee ID:";
        employeeIDLabel.Location = new Point(35, 525);
        employeeIDLabel.AutoSize = true;

        TextBox employeeIDTextBox = new TextBox();
        employeeIDTextBox.ReadOnly = true;
        employeeIDTextBox.Location = new Point(140, 522);
        employeeIDTextBox.Size = new Size(180, 25);

        // Employee Name
        Label employeeNameLabel = new Label();
        employeeNameLabel.Text = "Employee Name:";
        employeeNameLabel.Location = new Point(350, 525);
        employeeNameLabel.AutoSize = true;

        TextBox employeeNameTextBox = new TextBox();
        employeeNameTextBox.Location = new Point(465, 522);
        employeeNameTextBox.Size = new Size(180, 25);

        this.Controls.Add(employeeIDLabel);
        this.Controls.Add(employeeIDTextBox);
        this.Controls.Add(employeeNameLabel);
        this.Controls.Add(employeeNameTextBox);

        // Generate Employee ID
        joiningDatePicker.ValueChanged += (s, e) =>
        {
            if (editingEmployee == null)
            {
                employeeIDTextBox.Text =
                    GenerateEmployeeID(
                        joiningDatePicker.Value,
                        employeeData.LastEmployeeSerial + 1
                    );
            }
        };

        employeeIDTextBox.Text =
            GenerateEmployeeID(
                joiningDatePicker.Value,
                employeeData.LastEmployeeSerial + 1
            );

        // Password
        Label passwordLabel = new Label();
        passwordLabel.Text = "Password:";
        passwordLabel.Location = new Point(35, 575);
        passwordLabel.AutoSize = true;

        TextBox passwordTextBox = new TextBox();
        passwordTextBox.Location = new Point(140, 572);
        passwordTextBox.Size = new Size(180, 25);
        passwordTextBox.UseSystemPasswordChar = true;

        this.Controls.Add(passwordLabel);
        this.Controls.Add(passwordTextBox);

        // Save Button
        Button saveEmployeeButton = new Button();
        saveEmployeeButton.Text = "Save Employee";
        saveEmployeeButton.Size = new Size(150, 35);
        saveEmployeeButton.Location = new Point(350, 570);
        saveEmployeeButton.BackColor = Color.FromArgb(30, 90, 150);
        saveEmployeeButton.ForeColor = Color.White;
        saveEmployeeButton.FlatStyle = FlatStyle.Flat;

        this.Controls.Add(saveEmployeeButton);

        // New Employee Event
        newEmployeeButton.Click += (s, e) =>
        {
            editingEmployee = null;
            employeeIDTextBox.ReadOnly = true;

            employeeGrid.ClearSelection();

            joiningDatePicker.Enabled = true;

            employeeIDTextBox.Text =
                GenerateEmployeeID(
                    joiningDatePicker.Value,
                    employeeData.LastEmployeeSerial + 1
                );

            employeeNameTextBox.Clear();
            passwordTextBox.Clear();

            statusComboBox.SelectedItem = "Active";
            pcComboBox.SelectedIndex = 0;

            employeeNameTextBox.Focus();
        };

        // Edit Employee Event
        editEmployeeButton.Click += (s, e) =>
        {
            if (employeeGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an employee first.");
                return;
            }

            int selectedIndex =
                employeeGrid.SelectedRows[0].Index;

            if (selectedIndex < 0 ||
                selectedIndex >= employeeData.Employees.Count)
            {
                MessageBox.Show("Invalid employee selection.");
                return;
            }

            EmployeeRecord selectedEmployee =
                employeeData.Employees[selectedIndex];

            editingEmployee = selectedEmployee;

            employeeIDTextBox.Text =
                selectedEmployee.EmployeeID;
                employeeIDTextBox.ReadOnly = true;

            employeeNameTextBox.Text =
                selectedEmployee.EmployeeName;

            statusComboBox.SelectedItem =
                selectedEmployee.Status;

            pcComboBox.SelectedItem =
                selectedEmployee.AssignedPC;

            joiningDatePicker.Value =
                selectedEmployee.JoinDate;

            joiningDatePicker.Enabled = false;

            passwordTextBox.Clear();
            employeeNameTextBox.Focus();
        };

        // Save Employee Event
        saveEmployeeButton.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(employeeNameTextBox.Text))
            {
                MessageBox.Show("Please enter Employee Name.");
                return;
            }

            if (string.IsNullOrWhiteSpace(pcComboBox.Text))
            {
                MessageBox.Show("Please select a PC.");
                return;
            }

            if (editingEmployee == null)
            {
                // New Employee


                // Check Duplicate Employee ID
foreach (EmployeeRecord existingEmployee in employeeData.Employees)
{
    if (existingEmployee.EmployeeID == employeeIDTextBox.Text)
    {
        employeeIDTextBox.Text =
            GenerateEmployeeID(
                joiningDatePicker.Value,
                employeeData.LastEmployeeSerial + 1
            );

        MessageBox.Show(
            "Duplicate Employee ID detected. A new ID has been generated. Please save again."
        );

        return;
    }
}
                if (string.IsNullOrWhiteSpace(passwordTextBox.Text))
                {
                    MessageBox.Show("Please enter Password.");
                    return;
                }

                string passwordSalt;

                string passwordHash =
                    GeneratePasswordHash(
                        passwordTextBox.Text,
                        out passwordSalt
                    );

                EmployeeRecord newEmployee = new EmployeeRecord();

                newEmployee.EmployeeID = employeeIDTextBox.Text;
                newEmployee.EmployeeName = employeeNameTextBox.Text;
                newEmployee.PasswordHash = passwordHash;
                newEmployee.PasswordSalt = passwordSalt;
                newEmployee.Status = statusComboBox.Text;
                newEmployee.AssignedPC = pcComboBox.Text;
                newEmployee.JoinDate = joiningDatePicker.Value;
                newEmployee.SessionToken = null;

                employeeData.Employees.Add(newEmployee);
                employeeData.LastEmployeeSerial++;

                EmployeeData.Save(employeeData);

                employeeGrid.Rows.Add(
                    newEmployee.EmployeeID,
                    newEmployee.EmployeeName,
                    newEmployee.Status
                );

                MessageBox.Show("Employee Added Successfully!");
            }
            else
            {
                // Edit Existing Employee
                bool accessChanged =
                    editingEmployee.Status != statusComboBox.Text ||
                    editingEmployee.AssignedPC != pcComboBox.Text;

                editingEmployee.EmployeeName =
                    employeeNameTextBox.Text;

                editingEmployee.Status =
                    statusComboBox.Text;

                editingEmployee.AssignedPC =
                    pcComboBox.Text;

                if (accessChanged)
                {
                    editingEmployee.SessionToken = null;
                }

                // Reset Password only if a new password is entered
                if (!string.IsNullOrWhiteSpace(passwordTextBox.Text))
                {
                    string newSalt;

                    editingEmployee.PasswordHash =
                        GeneratePasswordHash(
                            passwordTextBox.Text,
                            out newSalt
                        );

                    editingEmployee.PasswordSalt = newSalt;
                    editingEmployee.SessionToken = null;
                }

                EmployeeData.Save(employeeData);

                // Update the selected employee's grid row
                int rowIndex = employeeGrid.SelectedRows.Count > 0
                    ? employeeGrid.SelectedRows[0].Index
                    : -1;

                if (rowIndex >= 0 &&
                    rowIndex < employeeGrid.Rows.Count)
                {
                    employeeGrid.Rows[rowIndex].Cells[0].Value =
                        editingEmployee.EmployeeID;

                    employeeGrid.Rows[rowIndex].Cells[1].Value =
                        editingEmployee.EmployeeName;

                    employeeGrid.Rows[rowIndex].Cells[2].Value =
                        editingEmployee.Status;
                }

                editingEmployee = null;

                joiningDatePicker.Enabled = true;

                MessageBox.Show("Employee Updated Successfully!");
            }

            passwordTextBox.Clear();
            passwordTextBox.Focus();
        };
    }
}
