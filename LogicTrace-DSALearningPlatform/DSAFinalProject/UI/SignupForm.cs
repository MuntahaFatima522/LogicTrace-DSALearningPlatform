using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace DSAFinalProject.UI
{
    public partial class SignupForm : Form
    {
        private DL.UserCRUD userCRUD;

        private bool passwordVisible = false;

        private const string USERNAME_PLACEHOLDER = "Enter Username";
        private const string PASSWORD_PLACEHOLDER = "Set Password";
        private const string EMAIL_PLACEHOLDER = "Enter Email";

        public SignupForm()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            userCRUD = new DL.UserCRUD();

            InitializePlaceholders();

            SetupEventHandlers();

        }

        private void InitializePlaceholders()
        {
            Placeholder1.Text = USERNAME_PLACEHOLDER;
            Placeholder2.Text = PASSWORD_PLACEHOLDER;
            Placeholder3.Text = EMAIL_PLACEHOLDER;

            Placeholder1.BringToFront();
            Placeholder2.BringToFront();
            Placeholder3.BringToFront();

            usernameTextbox.Text = "";
            passwordTextbox.Text = "";
            emailTextbox.Text = "";

            Placeholder1.ForeColor = Color.Gray;
            Placeholder2.ForeColor = Color.Gray;
            Placeholder3.ForeColor = Color.Gray;

            PositionPlaceholders();
        }

        private void SetupEventHandlers()
        {
            usernameTextbox.Enter += TextBox_Enter;
            passwordTextbox.Enter += TextBox_Enter;
            emailTextbox.Enter += TextBox_Enter;

            usernameTextbox.Leave += TextBox_Leave;
            passwordTextbox.Leave += TextBox_Leave;
            emailTextbox.Leave += TextBox_Leave;

            usernameTextbox.TextChanged += TextBox_TextChanged;
            passwordTextbox.TextChanged += TextBox_TextChanged;
            emailTextbox.TextChanged += TextBox_TextChanged;

            Placeholder1.Click += Placeholder_Click;
            Placeholder2.Click += Placeholder_Click;
            Placeholder3.Click += Placeholder_Click;

            this.Click += Form_Click;
            panel1.Click += Form_Click;
            panel2.Click += Form_Click;
        }

        private void PositionPlaceholders()
        {
            Placeholder1.Location = new Point(
                usernameTextbox.Left + 3,
                usernameTextbox.Top + 5
            );
            Placeholder2.Location = new Point(
                passwordTextbox.Left + 3,
                passwordTextbox.Top + 5
            );
            Placeholder3.Location = new Point(
                emailTextbox.Left + 3,
                emailTextbox.Top + 5
            );

            Placeholder1.BringToFront();
            Placeholder2.BringToFront();
            Placeholder3.BringToFront();
        }

        private void TextBox_Enter(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null)
            {
                HidePlaceholder(textBox);

                if (textBox == passwordTextbox && string.IsNullOrEmpty(passwordTextbox.Text))
                {
                    passwordTextbox.PasswordChar = '•';
                }
            }
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null)
            {
                if (string.IsNullOrEmpty(textBox.Text))
                {
                    ShowPlaceholder(textBox);

                    if (textBox == passwordTextbox)
                    {
                        passwordTextbox.PasswordChar = '\0';
                    }
                }
            }
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null)
            {
                if (textBox == passwordTextbox)
                {
                    if (string.IsNullOrEmpty(passwordTextbox.Text))
                    {
                        passwordTextbox.PasswordChar = '\0';
                        Placeholder2.BringToFront();
                    }
                    else
                    {
                        passwordTextbox.PasswordChar = passwordVisible ? '\0' : '•';
                        Placeholder2.SendToBack();
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(textBox.Text))
                    {
                        ShowPlaceholder(textBox);
                    }
                    else
                    {
                        HidePlaceholder(textBox);
                    }
                }
            }
        }

        private void Placeholder_Click(object sender, EventArgs e)
        {
            Label placeholder = sender as Label;
            TextBox textBox = null;

            if (placeholder == Placeholder1)
                textBox = usernameTextbox;
            else if (placeholder == Placeholder2)
                textBox = passwordTextbox;
            else if (placeholder == Placeholder3)
                textBox = emailTextbox;

            if (textBox != null)
            {
                placeholder.SendToBack();
                textBox.Focus();

                if (textBox == passwordTextbox && string.IsNullOrEmpty(passwordTextbox.Text))
                {
                    passwordTextbox.PasswordChar = '•';
                }
            }
        }

        private void Form_Click(object sender, EventArgs e)
        {
            Control clickedControl = GetChildAtPoint(PointToClient(MousePosition));

            bool isBackground = false;

            Control[] backgroundControls = { this, panel1, panel2, pictureBox2 };

            foreach (var control in backgroundControls)
            {
                if (clickedControl == control || IsChildOf(clickedControl, control))
                {
                    isBackground = true;
                    break;
                }
            }

            if (isBackground)
            {
                if (string.IsNullOrEmpty(usernameTextbox.Text))
                    Placeholder1.BringToFront();

                if (string.IsNullOrEmpty(passwordTextbox.Text))
                {
                    Placeholder2.BringToFront();
                    passwordTextbox.PasswordChar = '\0'; 
                }

                if (string.IsNullOrEmpty(emailTextbox.Text))
                    Placeholder3.BringToFront();

                this.ActiveControl = null;
            }
        }

        private bool IsChildOf(Control child, Control parent)
        {
            if (child == null) return false;

            Control current = child;
            while (current != null)
            {
                if (current == parent) return true;
                current = current.Parent;
            }
            return false;
        }

        private void HidePlaceholder(TextBox textBox)
        {
            if (textBox == usernameTextbox)
                Placeholder1.SendToBack();
            else if (textBox == passwordTextbox)
                Placeholder2.SendToBack();
            else if (textBox == emailTextbox)
                Placeholder3.SendToBack();
        }

        private void ShowPlaceholder(TextBox textBox)
        {
            if (textBox == usernameTextbox)
                Placeholder1.BringToFront();
            else if (textBox == passwordTextbox)
                Placeholder2.BringToFront();
            else if (textBox == emailTextbox)
                Placeholder3.BringToFront();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoginForm l = new LoginForm();
            l.StartPosition = FormStartPosition.Manual;
            l.Location = this.Location;

            this.Hide();
            l.Show();
        }

        private void signupBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput())
                    return;

                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(passwordTextbox.Text.Trim());

                BL.User newUser = new BL.User
                {
                    Username = usernameTextbox.Text.Trim(),
                    Password = hashedPassword,
                    Email = emailTextbox.Text.Trim(),
                    UserType = "student",
                    CreatedAt = DateTime.Now 
                };

                if (userCRUD.FindUserByUsername(newUser.Username) != null)
                {
                    MessageBox.Show("Username already exists. Please choose a different username.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (userCRUD.FindUserByEmail(newUser.Email) != null)
                {
                    MessageBox.Show("Email already registered. Please use a different email.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool success = userCRUD.AddUser(newUser);

                if (success)
                {
                    MessageBox.Show("Account created successfully! You can now login.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearForm();

                    LoginForm loginForm = new LoginForm();
                    loginForm.StartPosition = FormStartPosition.Manual;
                    loginForm.Location = this.Location;
                    this.Hide();
                    loginForm.Show();
                }
                else
                {
                    MessageBox.Show("Failed to create account. Please try again.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(usernameTextbox.Text))
            {
                MessageBox.Show("Please enter a username.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                usernameTextbox.Focus();
                return false;
            }

            if (usernameTextbox.Text.Trim().Length < 3)
            {
                MessageBox.Show("Username must be at least 3 characters long.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                usernameTextbox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(passwordTextbox.Text))
            {
                MessageBox.Show("Please enter a password.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passwordTextbox.Focus();
                return false;
            }

            if (passwordTextbox.Text.Trim().Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters long.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passwordTextbox.Focus();
                return false;
            }

            string password = passwordTextbox.Text.Trim();
            bool hasAlphabet = false;
            bool hasDigit = false;
            bool hasSpecialChar = false;

            foreach (char c in password)
            {
                if (char.IsLetter(c))
                    hasAlphabet = true;
                else if (char.IsDigit(c))
                    hasDigit = true;
                else if (!char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c))
                    hasSpecialChar = true;
            }

            if (!hasAlphabet || !hasDigit || !hasSpecialChar)
            {
                MessageBox.Show("Password must contain at least:\n• One alphabet (a-z, A-Z)\n• One digit (0-9)\n• One special character (!@#$%^&* etc.)",
                    "Password Requirements", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passwordTextbox.Focus();
                return false;
            }

            // Check email
            if (string.IsNullOrWhiteSpace(emailTextbox.Text))
            {
                MessageBox.Show("Please enter an email address.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                emailTextbox.Focus();
                return false;
            }

            if (!IsValidEmail(emailTextbox.Text.Trim()))
            {
                MessageBox.Show("Please enter a valid email address.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                emailTextbox.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void ClearForm()
        {
            usernameTextbox.Text = "";
            passwordTextbox.Text = "";
            emailTextbox.Text = "";

            Placeholder1.BringToFront();
            Placeholder2.BringToFront();
            Placeholder3.BringToFront();

            passwordVisible = false;
            passwordTextbox.PasswordChar = '\0'; 

            if (HideShow != null)
                HideShow.Image = Properties.Resources.hide;

            this.ActiveControl = null;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                signupBtn.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void SignupForm_Load(object sender, EventArgs e)
        {
            PositionPlaceholders();
        }

        private void HideShow_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(passwordTextbox.Text))
                return;

            passwordVisible = !passwordVisible;

            passwordTextbox.PasswordChar = passwordVisible ? '\0' : '•';

            HideShow.BackgroundImage = passwordVisible
                ? Properties.Resources.view
                : Properties.Resources.hide;

            HideShow.BackgroundImageLayout = ImageLayout.Stretch;
        }


    }
}
