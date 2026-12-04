using System;
using System.Drawing;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace WorkSync
{
    public class AdminLoginForm : Form
    {
        private TextBox usernameBox;
        private TextBox passwordBox;
private bool VerifyPassword(
    string password,
    string storedHash,
    string storedSalt)
{
    byte[] saltBytes =
        Convert.FromBase64String(storedSalt);

    Rfc2898DeriveBytes pbkdf2 =
        new Rfc2898DeriveBytes(
            password,
            saltBytes,
            100000);

    byte[] hashBytes = pbkdf2.GetBytes(32);

    string enteredHash =
        Convert.ToBase64String(hashBytes);

    return enteredHash == storedHash;
}
        public AdminLoginForm()
        {
            this.Text = "WorkSync - Admin Login";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label heading = new Label();
            heading.Text = "Administrator Login";
            heading.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            heading.Location = new Point(40, 35);
            heading.Size = new Size(350, 40);

            Label usernameLabel = new Label();
            usernameLabel.Text = "Admin Username";
            usernameLabel.Location = new Point(40, 105);
            usernameLabel.Size = new Size(350, 25);

            usernameBox = new TextBox();
            usernameBox.Location = new Point(40, 132);
            usernameBox.Size = new Size(350, 30);

            Label passwordLabel = new Label();
            passwordLabel.Text = "Password";
            passwordLabel.Location = new Point(40, 180);
            passwordLabel.Size = new Size(350, 25);

            passwordBox = new TextBox();
            passwordBox.Location = new Point(40, 207);
            passwordBox.Size = new Size(350, 30);
            passwordBox.UseSystemPasswordChar = true;

            Button loginButton = new Button();
            loginButton.Text = "Admin Login";
            loginButton.Location = new Point(40, 260);
            loginButton.Size = new Size(350, 40);
            loginButton.BackColor = Color.FromArgb(30, 90, 150);
            loginButton.ForeColor = Color.White;
            loginButton.FlatStyle = FlatStyle.Flat;

            this.Controls.Add(heading);
            this.Controls.Add(usernameLabel);
            this.Controls.Add(usernameBox);
            this.Controls.Add(passwordLabel);
            this.Controls.Add(passwordBox);
loginButton.Click += (s, e) =>
{
    AdminRecord admin = AdminData.Load();

    if (admin == null)
    {
        MessageBox.Show("No Admin Account Found! Please complete Admin Setup first.");
        return;
    }

    string username = usernameBox.Text.Trim();
    string password = passwordBox.Text;

    if (username == "" || password == "")
    {
        MessageBox.Show("Please enter Username and Password!");
        return;
    }

    if (username != admin.AdminUsername)
    {
        MessageBox.Show("Incorrect Admin Username!");
        return;
    }

    if (!VerifyPassword(
        password,
        admin.PasswordHash,
        admin.PasswordSalt))
    {
        MessageBox.Show("Incorrect Admin Password!");
        return;
    }

    MessageBox.Show("Admin Login Successful!");

this.DialogResult = DialogResult.OK;
this.Close();
};
            this.Controls.Add(loginButton);
        }
    }
}
