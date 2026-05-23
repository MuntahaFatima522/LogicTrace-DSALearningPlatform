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
    public partial class ForgetPasswordForm : Form
    {
        private DL.UserCRUD userCRUD;
        private DL.AuthCRUD authCRUD;
        private bool passwordVisible = false;
        private bool confirmPasswordVisible = false;

        private const string EMAIL_PLACEHOLDER = "Enter Your Email";
        private const string PASSWORD_PLACEHOLDER = "Enter New Password";
        private const string CONFIRM_PASSWORD_PLACEHOLDER = "Confirm New Password";

        public ForgetPasswordForm()
        {
            InitializeComponent();
            InitializeForm();
            this.Shown += ForgetPasswordForm_Shown;

        }
        private void ForgetPasswordForm_Shown(object sender, EventArgs e)
        {
            this.BeginInvoke((Action)(() =>
            {
                this.ActiveControl = null;

                // Force placeholders to show
                lblEmailPlaceholder.BringToFront();
                lblPasswordPlaceholder.BringToFront();
                lblConfirmPasswordPlaceholder.BringToFront();
            }));
        }

        private void InitializeForm()
        {
            userCRUD = new DL.UserCRUD();
            authCRUD = new DL.AuthCRUD();

            authCRUD.LoadUsers(userCRUD);

            InitializePlaceholders();
            SetupEventHandlers();
        }

        private void InitializePlaceholders()
        {
            lblEmailPlaceholder.Text = EMAIL_PLACEHOLDER;
            lblPasswordPlaceholder.Text = PASSWORD_PLACEHOLDER;
            lblConfirmPasswordPlaceholder.Text = CONFIRM_PASSWORD_PLACEHOLDER;

            lblEmailPlaceholder.BringToFront();
            lblPasswordPlaceholder.BringToFront();
            lblConfirmPasswordPlaceholder.BringToFront();

            emailTextbox.Text = "";
            passwordTextbox.Text = "";
            confirmPasswordTextbox.Text = "";

            lblEmailPlaceholder.ForeColor = Color.Gray;
            lblPasswordPlaceholder.ForeColor = Color.Gray;
            lblConfirmPasswordPlaceholder.ForeColor = Color.Gray;

            passwordTextbox.PasswordChar = '\0';
            confirmPasswordTextbox.PasswordChar = '\0';

            PositionPlaceholders();
        }

        private void SetupEventHandlers()
        {
        }

        private void PositionPlaceholders()
        {
            lblEmailPlaceholder.Location = new Point(
                emailTextbox.Left + 10,
                emailTextbox.Top + 6
            );

            lblPasswordPlaceholder.Location = new Point(
                passwordTextbox.Left + 10,
                passwordTextbox.Top + 6
            );

            lblConfirmPasswordPlaceholder.Location = new Point(
                confirmPasswordTextbox.Left + 10,
                confirmPasswordTextbox.Top + 6
            );

            lblEmailPlaceholder.BringToFront();
            lblPasswordPlaceholder.BringToFront();
            lblConfirmPasswordPlaceholder.BringToFront();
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
                else if (textBox == confirmPasswordTextbox && string.IsNullOrEmpty(confirmPasswordTextbox.Text))
                {
                    confirmPasswordTextbox.PasswordChar = '•';
                }
            }
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null && string.IsNullOrEmpty(textBox.Text))
            {
                ShowPlaceholder(textBox);

                if (textBox == passwordTextbox)
                {
                    passwordTextbox.PasswordChar = '\0';
                }
                else if (textBox == confirmPasswordTextbox)
                {
                    confirmPasswordTextbox.PasswordChar = '\0';
                }
            }
        }

        private void emailTextbox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(emailTextbox.Text))
            {
                lblEmailPlaceholder.BringToFront();
            }
            else
            {
                lblEmailPlaceholder.SendToBack();
            }
        }

        private void passwordTextbox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(passwordTextbox.Text))
            {
                passwordTextbox.PasswordChar = '\0';
                lblPasswordPlaceholder.BringToFront();
            }
            else
            {
                passwordTextbox.PasswordChar = passwordVisible ? '\0' : '•';
                lblPasswordPlaceholder.SendToBack();
            }
        }

        private void confirmPasswordTextbox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(confirmPasswordTextbox.Text))
            {
                confirmPasswordTextbox.PasswordChar = '\0';
                lblConfirmPasswordPlaceholder.BringToFront();
            }
            else
            {
                confirmPasswordTextbox.PasswordChar = confirmPasswordVisible ? '\0' : '•';
                lblConfirmPasswordPlaceholder.SendToBack();
            }
        }

        private void HideShow_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(passwordTextbox.Text))
            {
                passwordVisible = !passwordVisible;
                passwordTextbox.PasswordChar = passwordVisible ? '\0' : '•';

                HideShow.BackgroundImage = passwordVisible ?
                    Properties.Resources.view : Properties.Resources.hide;
                HideShow.Image = passwordVisible ?
                    Properties.Resources.view : Properties.Resources.hide;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(confirmPasswordTextbox.Text))
            {
                confirmPasswordVisible = !confirmPasswordVisible;
                confirmPasswordTextbox.PasswordChar = confirmPasswordVisible ? '\0' : '•';

                pictureBox1.BackgroundImage = confirmPasswordVisible ?
                    Properties.Resources.view : Properties.Resources.hide;
                pictureBox1.Image = confirmPasswordVisible ?
                    Properties.Resources.view : Properties.Resources.hide;
            }
        }

        private void HidePlaceholder(TextBox textBox)
        {
            if (textBox == emailTextbox)
                lblEmailPlaceholder.SendToBack();
            else if (textBox == passwordTextbox)
                lblPasswordPlaceholder.SendToBack();
            else if (textBox == confirmPasswordTextbox)
                lblConfirmPasswordPlaceholder.SendToBack();
        }

        private void ShowPlaceholder(TextBox textBox)
        {
            if (textBox == emailTextbox)
                lblEmailPlaceholder.BringToFront();
            else if (textBox == passwordTextbox)
                lblPasswordPlaceholder.BringToFront();
            else if (textBox == confirmPasswordTextbox)
                lblConfirmPasswordPlaceholder.BringToFront();
        }

   
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput())
                    return;

                string email = emailTextbox.Text.Trim();
                string newPassword = passwordTextbox.Text.Trim();

                BL.User user = authCRUD.FindUserByEmail(email);
                if (user == null)
                {
                    user = userCRUD.FindUserByEmail(email);
                    if (user == null)
                    {
                        MessageBox.Show("Email not found. Please enter a registered email address.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        emailTextbox.Focus();
                        return;
                    }
                }

                bool success = userCRUD.UpdatePassword(email, newPassword);

                if (success)
                {
                    authCRUD.UpdatePasswordByEmail(email, newPassword);

                    MessageBox.Show("Password updated successfully! You can now login with your new password.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearForm();

                    OpenLoginForm();
                }
                else
                {
                    MessageBox.Show("Failed to update password. Please try again.",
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

            if (passwordTextbox.Text != confirmPasswordTextbox.Text)
            {
                MessageBox.Show("Passwords do not match. Please enter the same password in both fields.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                confirmPasswordTextbox.Focus();
                confirmPasswordTextbox.SelectAll();
                return false;
            }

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
            emailTextbox.Text = "";
            passwordTextbox.Text = "";
            confirmPasswordTextbox.Text = "";

            lblEmailPlaceholder.BringToFront();
            lblPasswordPlaceholder.BringToFront();
            lblConfirmPasswordPlaceholder.BringToFront();

            passwordTextbox.PasswordChar = '\0';
            confirmPasswordTextbox.PasswordChar = '\0';
            passwordVisible = false;
            confirmPasswordVisible = false;

            HideShow.BackgroundImage = Properties.Resources.hide;
            HideShow.Image = Properties.Resources.hide;
            pictureBox1.BackgroundImage = Properties.Resources.hide;
            pictureBox1.Image = Properties.Resources.hide;

            this.ActiveControl = null;
        }

        private void OpenLoginForm()
        {
            LoginForm loginForm = new LoginForm();
            loginForm.StartPosition = FormStartPosition.Manual;
            loginForm.Location = this.Location;
            this.Hide();
            loginForm.Show();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenLoginForm();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                button1.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ForgetPasswordForm_Load(object sender, EventArgs e)
        {
            emailTextbox.Enter += TextBox_Enter;
            passwordTextbox.Enter += TextBox_Enter;
            confirmPasswordTextbox.Enter += TextBox_Enter;

            emailTextbox.Leave += TextBox_Leave;
            passwordTextbox.Leave += TextBox_Leave;
            confirmPasswordTextbox.Leave += TextBox_Leave;

            lblEmailPlaceholder.Click += (s, ev) => { lblEmailPlaceholder.SendToBack(); emailTextbox.Focus(); };
            lblPasswordPlaceholder.Click += (s, ev) => { lblPasswordPlaceholder.SendToBack(); passwordTextbox.Focus(); passwordTextbox.PasswordChar = '•'; };
            lblConfirmPasswordPlaceholder.Click += (s, ev) => { lblConfirmPasswordPlaceholder.SendToBack(); confirmPasswordTextbox.Focus(); confirmPasswordTextbox.PasswordChar = '•'; };

            PositionPlaceholders();
            this.ActiveControl = null;

        }

      

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(confirmPasswordTextbox.Text))
            {
                passwordVisible = !passwordVisible;
                confirmPasswordTextbox.PasswordChar = passwordVisible ? '\0' : '•';

                pictureBox6.BackgroundImage = passwordVisible ?
                    Properties.Resources.view : Properties.Resources.hide;
                pictureBox6.Image = passwordVisible ?
                    Properties.Resources.view : Properties.Resources.hide;
            }
        }
    }
}