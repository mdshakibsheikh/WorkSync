
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace WorkSync
{
    public class AdminSetupForm : Form
    {
        private TextBox usernameBox;
        private TextBox passwordBox;
        private TextBox confirmPasswordBox;
private string GeneratePasswordHash(
    string password,
    out string salt)
{
    byte[] saltBytes = new byte[16];

    using (RNGCryptoServiceProvider rng =
        new RNGCryptoServiceProvider())
    {
        rng.GetBytes(saltBytes);
    }

    salt = Convert.ToBase64String(saltBytes);

    Rfc2898DeriveBytes pbkdf2 =
        new Rfc2898DeriveBytes(
            password,
            saltBytes,
            100000);

    byte[] hashBytes = pbkdf2.GetBytes(32);

    return Convert.ToBase64String(hashBytes);
}
        public AdminSetupForm()
        {
            this.Text = "WorkSync - First Admin Setup";
            this.Size = new Size(450, 430);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label heading = new Label();
            heading.Text = "Create Administrator Account";
            heading.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            heading.Location = new Point(35, 30);
            heading.Size = new Size(370, 35);

            Label usernameLabel = new Label();
            usernameLabel.Text = "Admin Username";
            usernameLabel.Location = new Point(40, 95);
            usernameLabel.Size = new Size(350, 25);

            usernameBox = new TextBox();
            usernameBox.Location = new Point(40, 122);
            usernameBox.Size = new Size(350, 30);

            Label passwordLabel = new Label();
            passwordLabel.Text = "Password";
            passwordLabel.Location = new Point(40, 165);
            passwordLabel.Size = new Size(350, 25);

            passwordBox = new TextBox();
            passwordBox.Location = new Point(40, 192);
            passwordBox.Size = new Size(350, 30);
            passwordBox.UseSystemPasswordChar = true;

            Label confirmLabel = new Label();
            confirmLabel.Text = "Confirm Password";
            confirmLabel.Location = new Point(40, 235);
            confirmLabel.Size = new Size(350, 25);

            confirmPasswordBox = new TextBox();
            confirmPasswordBox.Location = new Point(40, 262);
            confirmPasswordBox.Size = new Size(350, 30);
            confirmPasswordBox.UseSystemPasswordChar = true;

            Button saveButton = new Button();
            saveButton.Text = "Create Admin Account";
            saveButton.Location = new Point(40, 320);
            saveButton.Size = new Size(350, 40);
            saveButton.BackColor = Color.FromArgb(30, 90, 150);
            saveButton.ForeColor = Color.White;
            saveButton.FlatStyle = FlatStyle.Flat;

          saveButton.Click += (s, e) =>
{
    if (AdminData.Load() != null)
    {
        MessageBox.Show("Admin account already exists!");
        return;
    }

    string username = usernameBox.Text.Trim();
    string password = passwordBox.Text;
    string confirmPassword = confirmPasswordBox.Text;

    if (username == "" || password == "")
    {
        MessageBox.Show("Please fill in all fields!");
        return;
    }

    if (password.Length < 8)
    {
        MessageBox.Show("Password must be at least 8 characters!");
        return;
    }

    if (password != confirmPassword)
    {
        MessageBox.Show("Passwords do not match!");
        return;
    }

    string salt;

    string hash = GeneratePasswordHash(password, out salt);

    AdminRecord admin = new AdminRecord();

    admin.AdminUsername = username;
    admin.PasswordHash = hash;
    admin.PasswordSalt = salt;

    AdminData.Save(admin);

    MessageBox.Show("Admin Account Created Successfully!");

this.DialogResult = DialogResult.OK;
this.Close();
};

            this.Controls.Add(heading);
            this.Controls.Add(usernameLabel);
            this.Controls.Add(usernameBox);
            this.Controls.Add(passwordLabel);
            this.Controls.Add(passwordBox);
            this.Controls.Add(confirmLabel);
            this.Controls.Add(confirmPasswordBox);
            this.Controls.Add(saveButton);
        }
    }
}
