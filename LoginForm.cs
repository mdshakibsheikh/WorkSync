
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Security.Cryptography;
using WorkSync;

public class LoginForm : Form
{
    private EmployeeData employeeData;

    public EmployeeRecord AuthenticatedEmployee
    {
        get;
        private set;
    }

    private bool VerifyPassword(
        string password,
        string storedHash,
        string storedSalt)
    {
        try
        {
            byte[] saltBytes =
                Convert.FromBase64String(storedSalt);

            using (Rfc2898DeriveBytes pbkdf2 =
                new Rfc2898DeriveBytes(
                    password,
                    saltBytes,
                    100000))
            {
                byte[] hashBytes = pbkdf2.GetBytes(32);

                string enteredHash =
                    Convert.ToBase64String(hashBytes);

                return enteredHash == storedHash;
            }
        }
        catch
        {
            return false;
        }
    }

    private EmployeeRecord FindEmployee(string employeeID)
    {
        foreach (EmployeeRecord employee in employeeData.Employees)
        {
            if (string.Equals(
                employee.EmployeeID,
                employeeID,
                StringComparison.OrdinalIgnoreCase))
            {
                return employee;
            }
        }

        return null;
    }

    private string GenerateSessionToken()
    {
        byte[] tokenBytes = new byte[32];

        using (RNGCryptoServiceProvider rng =
            new RNGCryptoServiceProvider())
        {
            rng.GetBytes(tokenBytes);
        }

        return Convert.ToBase64String(tokenBytes);
    }

    public LoginForm()
    {
        employeeData = EmployeeData.Load();

        if (employeeData == null)
        {
            MessageBox.Show("Employee data could not be loaded.");
            this.DialogResult = DialogResult.Cancel;
            this.Close();
            return;
        }

        this.Text = "WorkSync - Employee Login";
        this.Size = new Size(500, 420);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.White;
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;

        Label heading = new Label();
        heading.Text = "WorkSync";
        heading.Font = new Font("Segoe UI", 24, FontStyle.Bold);
        heading.ForeColor = Color.FromArgb(30, 60, 100);
        heading.Location = new Point(155, 35);
        heading.AutoSize = true;

        Label subtitle = new Label();
        subtitle.Text = "Employee Login";
        subtitle.Font = new Font("Segoe UI", 11);
        subtitle.ForeColor = Color.Gray;
        subtitle.Location = new Point(190, 85);
        subtitle.AutoSize = true;

        Label employeeIDLabel = new Label();
        employeeIDLabel.Text = "Employee ID:";
        employeeIDLabel.Location = new Point(75, 145);
        employeeIDLabel.AutoSize = true;

        TextBox employeeIDTextBox = new TextBox();
        employeeIDTextBox.Location = new Point(75, 170);
        employeeIDTextBox.Size = new Size(330, 30);
        employeeIDTextBox.Font = new Font("Segoe UI", 11);

        Label passwordLabel = new Label();
        passwordLabel.Text = "Password:";
        passwordLabel.Location = new Point(75, 220);
        passwordLabel.AutoSize = true;

        TextBox passwordTextBox = new TextBox();
        passwordTextBox.Location = new Point(75, 245);
        passwordTextBox.Size = new Size(330, 30);
        passwordTextBox.Font = new Font("Segoe UI", 11);
        passwordTextBox.UseSystemPasswordChar = true;

        Button loginButton = new Button();
        loginButton.Text = "Login";
        loginButton.Location = new Point(75, 305);
        loginButton.Size = new Size(330, 40);
        loginButton.BackColor = Color.FromArgb(30, 90, 150);
        loginButton.ForeColor = Color.White;
        loginButton.FlatStyle = FlatStyle.Flat;
        loginButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);

        this.Controls.Add(heading);
        this.Controls.Add(subtitle);
        this.Controls.Add(employeeIDLabel);
        this.Controls.Add(employeeIDTextBox);
        this.Controls.Add(passwordLabel);
        this.Controls.Add(passwordTextBox);
        this.Controls.Add(loginButton);

        loginButton.Click += (s, e) =>
        {
            string employeeID =
                employeeIDTextBox.Text.Trim();

            string password =
                passwordTextBox.Text;

            if (employeeID == "")
            {
                MessageBox.Show("Please enter Employee ID!");
                employeeIDTextBox.Focus();
                return;
            }

            if (password == "")
            {
                MessageBox.Show("Please enter Password!");
                passwordTextBox.Focus();
                return;
            }

            EmployeeRecord employee =
                FindEmployee(employeeID);

            if (employee == null)
            {
                MessageBox.Show("Employee ID not found!");
                return;
            }

            if (employee.Status != "Active")
            {
                MessageBox.Show(
                    "Your account is inactive. Please contact Admin.");
                return;
            }

            if (!VerifyPassword(
                password,
                employee.PasswordHash,
                employee.PasswordSalt))
            {
                MessageBox.Show("Incorrect Password!");
                passwordTextBox.Clear();
                passwordTextBox.Focus();
                return;
            }

            string currentPC = Environment.MachineName;

            if (!string.Equals(
                employee.AssignedPC,
                currentPC,
                StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "This account is not assigned to this PC!");
                return;
            }

            employee.SessionToken = GenerateSessionToken();

            EmployeeData.Save(employeeData);

            AuthenticatedEmployee = employee;

            MessageBox.Show(
                "Login Successful!",
                "WorkSync",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        };
    }
}
