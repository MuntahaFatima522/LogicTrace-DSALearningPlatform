using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DSAFinalProject.UI;
using DSAFinalProject.BL;
using DSAFinalProject.DL;

namespace DSAFinalProject
{
    public partial class LoginForm : Form
    {
        private UserCRUD userCRUD;
        private AuthCRUD authCRUD;
        private bool passwordVisible = false;
        private const string EMAIL_PLACEHOLDER = "Enter Email";
        private const string PASSWORD_PLACEHOLDER = "Enter Password";

        public LoginForm()
        {
            InitializeComponent();
            InitializeLoginComponents();
        }

        private void InitializeLoginComponents()
        {
            userCRUD = new UserCRUD();
            authCRUD = new AuthCRUD();

            LoadUsersToHashTable();

            InitializePlaceholders();
            SetupEventHandlers();
        }

        private void InitializePlaceholders()
        {
            Placeholder3.Text = EMAIL_PLACEHOLDER;
            Placeholder2.Text = PASSWORD_PLACEHOLDER;

            Placeholder3.BringToFront();
            Placeholder2.BringToFront();

            emailTextbox.Text = "";
            passwordTextbox.Text = "";

            Placeholder3.ForeColor = Color.Gray;
            Placeholder2.ForeColor = Color.Gray;

            passwordTextbox.PasswordChar = '\0';
            PositionPlaceholders();
        }

        private void PositionPlaceholders()
        {
            Placeholder3.Location = new Point(
                emailTextbox.Left + 3,
                emailTextbox.Top + 5
            );
            Placeholder2.Location = new Point(
                passwordTextbox.Left + 3,
                passwordTextbox.Top + 5
            );

            Placeholder3.BringToFront();
            Placeholder2.BringToFront();
        }

        private void SetupEventHandlers()
        {
            loginBtn.Click -= loginBtn_Click;
            loginBtn.Click += loginBtn_Click;

            HideShow.Click -= HideShow_Click;
            HideShow.Click += HideShow_Click;

            emailTextbox.Enter -= TextBox_Enter;
            emailTextbox.Enter += TextBox_Enter;

            passwordTextbox.Enter -= TextBox_Enter;
            passwordTextbox.Enter += TextBox_Enter;

            emailTextbox.Leave -= TextBox_Leave;
            emailTextbox.Leave += TextBox_Leave;

            passwordTextbox.Leave -= TextBox_Leave;
            passwordTextbox.Leave += TextBox_Leave;

            emailTextbox.TextChanged -= TextBox_TextChanged;
            emailTextbox.TextChanged += TextBox_TextChanged;

            passwordTextbox.TextChanged -= TextBox_TextChanged;
            passwordTextbox.TextChanged += TextBox_TextChanged;

            Placeholder3.Click -= Placeholder_Click;
            Placeholder3.Click += Placeholder_Click;

            Placeholder2.Click -= Placeholder_Click;
            Placeholder2.Click += Placeholder_Click;

            this.Click -= Form_Click;
            this.Click += Form_Click;

            panel1.Click -= Form_Click;
            panel1.Click += Form_Click;

            panel2.Click -= Form_Click;
            panel2.Click += Form_Click;
        }

        private void LoadUsersToHashTable()
        {
            BL.User[] allUsers = userCRUD.GetAllUsers();
            foreach (var user in allUsers)
            {
                authCRUD.RegisterUser(user);
            }
        }

        private void LoginUser()
        {
            string email = emailTextbox.Text.Trim();
            string password = passwordTextbox.Text;

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter your email", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Placeholder3.BringToFront();
                emailTextbox.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter your password", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Placeholder2.BringToFront();
                passwordTextbox.Focus();
                return;
            }

            try
            {
                BL.User user = authCRUD.Login(email, password);

                if (user == null)
                {
                    user = userCRUD.AuthenticateUser(email, password);
                    if (user != null)
                    {
                        authCRUD.RegisterUser(user);
                    }
                }

                if (user != null)
                {
                    LoggedInUser.Login(user);

                    MessageBox.Show($"Welcome back, {user.Username}!", "Login Successful",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (user.UserType.ToLower() == "admin")
                    {
                        AdminForm adminForm = new AdminForm(); 
                        adminForm.StartPosition = FormStartPosition.Manual;
                        adminForm.Location = this.Location;
                        this.Hide();
                        adminForm.Show();
                    }
                    else if (user.UserType.ToLower() == "student")
                    {
                        UserMenu mainForm = new UserMenu();
                        mainForm.StartPosition = FormStartPosition.Manual;
                        mainForm.Location = this.Location;
                        this.Hide();
                        mainForm.Show();
                    }
                    else
                    {
                        MessageBox.Show("Unknown user type. Please contact administrator.",
                            "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        LoggedInUser.Login(null);
                    }
                }
                else
                {
                    MessageBox.Show("Invalid email or password. Please try again.",
                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during login: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TextBox_Enter(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null)
            {
                if (textBox == emailTextbox)
                    Placeholder3.SendToBack();
                else if (textBox == passwordTextbox)
                {
                    Placeholder2.SendToBack();
                    if (string.IsNullOrEmpty(passwordTextbox.Text))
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
                    if (textBox == emailTextbox)
                        Placeholder3.BringToFront();
                    else if (textBox == passwordTextbox)
                    {
                        Placeholder2.BringToFront();
                        passwordTextbox.PasswordChar = '\0';
                    }
                }
            }
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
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
            else if (textBox == emailTextbox)
            {
                if (string.IsNullOrEmpty(emailTextbox.Text))
                    Placeholder3.BringToFront();
                else
                    Placeholder3.SendToBack();
            }
        }

        private void Placeholder_Click(object sender, EventArgs e)
        {
            Label placeholder = sender as Label;
            TextBox textBox = null;

            if (placeholder == Placeholder3)
                textBox = emailTextbox;
            else if (placeholder == Placeholder2)
                textBox = passwordTextbox;

            if (textBox != null)
            {
                placeholder.SendToBack();
                textBox.Focus();

                if (textBox == passwordTextbox && string.IsNullOrEmpty(passwordTextbox.Text))
                    passwordTextbox.PasswordChar = '•';
            }
        }

        private void Form_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(emailTextbox.Text))
                Placeholder3.BringToFront();

            if (string.IsNullOrEmpty(passwordTextbox.Text))
            {
                Placeholder2.BringToFront();
                passwordTextbox.PasswordChar = '\0';
            }

            this.ActiveControl = null;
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



        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                LoginUser();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }


        private void LoginForm_Load(object sender, EventArgs e)
        {
            panel1.Focus();
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            LoginUser();
        }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SignupForm s = new SignupForm();
            s.StartPosition = FormStartPosition.Manual;
            s.Location = this.Location;

            this.Hide();
            s.Show();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ForgetPasswordForm s = new ForgetPasswordForm();
            s.StartPosition = FormStartPosition.Manual;
            s.Location = this.Location;

            this.Hide();
            s.Show();
        }

       
    }
}
