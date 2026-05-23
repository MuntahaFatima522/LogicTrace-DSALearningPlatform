using DSAFinalProject.BL;
using DSAFinalProject.DL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace DSAFinalProject.UI
{
    public partial class ProfileForm : Form
    {
        private UserCRUD userCRUD;
        private RankingCRUD rankingCRUD;
        private TestResultCRUD testResultCRUD;
        private UserProgressCRUD userProgressCRUD;
        private DataStructureCRUD dataStructureCRUD;
        private DatabaseHelper dbHelper;
        private bool isEditing = false;
        private string originalUsername = "";
        private string originalEmail = "";
        private string currentProfilePicturePath = "";
        private Image currentProfileImage = null;

        public ProfileForm()
        {
            InitializeComponent();
            userCRUD = new UserCRUD();
            rankingCRUD = new RankingCRUD();
            testResultCRUD = new TestResultCRUD();
            userProgressCRUD = new UserProgressCRUD();
            dataStructureCRUD = new DataStructureCRUD();
            dbHelper = DatabaseHelper.Instance;

            pictureBox1.Click += PictureBox1_Click;
            pictureBox2.Click += PictureBox2_Click;

            InitializeProfile();
            LoadProgressPreview();
            LoadRankingPreview();
            LoadRecentActivity();
        }

        private void InitializeProfile()
        {
            if (LoggedInUser.IsLoggedIn)
            {
                LoadUserData();
                SetEditMode(false);
            }
            else
            {
                MessageBox.Show("No user is logged in. Please log in first.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void LoadUserData()
        {
            try
            {
                var currentUser = LoggedInUser.CurrentUser;

                if (currentUser != null)
                {
                    lblUsername.Text = currentUser.Username;
                    lblEmail.Text = currentUser.Email;
                    lblUserType.Text = currentUser.UserType.ToLower();

                    txtEditUsername.Text = currentUser.Username;
                    txtEditEmail.Text = currentUser.Email;

                    originalUsername = currentUser.Username;
                    originalEmail = currentUser.Email;

                    LoadProfilePicture(currentUser);

                    if (label5 != null)
                    {
                        label5.Text = currentUser.Username;
                        label5.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                        label5.ForeColor = Color.White;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading profile: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProfilePicture(BL.User user)
        {
            try
            {
                Image profileImage = null;
                string profilePicturePath = user.ProfilePicture;

                if (!string.IsNullOrEmpty(profilePicturePath))
                {
                    if (File.Exists(profilePicturePath))
                    {
                        profileImage = Image.FromFile(profilePicturePath);
                        currentProfilePicturePath = profilePicturePath;
                    }
                    else
                    {
                        string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, profilePicturePath);
                        if (File.Exists(fullPath))
                        {
                            profileImage = Image.FromFile(fullPath);
                            currentProfilePicturePath = fullPath;
                        }
                    }
                }

                if (profileImage == null)
                {
                    profileImage = Properties.Resources.Summer_Mocktails__1_;
                    currentProfilePicturePath = null;
                }
                else
                {
                    currentProfileImage = profileImage;
                }

                SetProfileImage(profileImage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading profile picture: {ex.Message}");
                SetProfileImage(Properties.Resources.Summer_Mocktails__1_);
            }
        }

        private void SetProfileImage(Image image)
        {
            try
            {
                Image resizedImage = ResizeImage(image, 100, 100);

                pictureBox1.Image = resizedImage;
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

                pictureBox2.Image = resizedImage;
                pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;

                currentProfileImage = image;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error setting profile image: {ex.Message}");
            }
        }

        private Image ResizeImage(Image image, int width, int height)
        {
            try
            {
                var destRect = new Rectangle(0, 0, width, height);
                var destImage = new Bitmap(width, height);

                destImage.SetResolution(image.HorizontalResolution, image.VerticalResolution);

                using (var graphics = Graphics.FromImage(destImage))
                {
                    graphics.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
                    graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                    graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                    graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                    using (var wrapMode = new System.Drawing.Imaging.ImageAttributes())
                    {
                        wrapMode.SetWrapMode(System.Drawing.Drawing2D.WrapMode.TileFlipXY);
                        graphics.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrapMode);
                    }
                }

                return destImage;
            }
            catch
            {
                return image;
            }
        }

        private void SetEditMode(bool editMode)
        {
            isEditing = editMode;

            if (editMode)
            {
                panelProfileView.Visible = false;
                panelEditProfile.Visible = true;
                panelEditProfile.BringToFront();

                txtEditUsername.Text = lblUsername.Text;
                txtEditEmail.Text = lblEmail.Text;
                txtCurrentPassword.Text = "";
                txtNewPassword.Text = "";
                txtConfirmPassword.Text = "";
            }
            else
            {
                panelProfileView.Visible = true;
                panelEditProfile.Visible = false;
                panelProfileView.BringToFront();

                LoadUserData();
            }
        }

        private void PictureBox1_Click(object sender, EventArgs e)
        {
            ViewProfilePicture();
        }

        private void PictureBox2_Click(object sender, EventArgs e)
        {
            UploadProfilePicture();
        }

        private void UploadProfilePicture()
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                    openFileDialog.Title = "Select Profile Picture";
                    openFileDialog.Multiselect = false;

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string selectedFilePath = openFileDialog.FileName;

                        FileInfo fileInfo = new FileInfo(selectedFilePath);
                        if (fileInfo.Length > 5 * 1024 * 1024) 
                        {
                            MessageBox.Show("Please select an image smaller than 5MB.", "File Too Large",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        Image selectedImage = Image.FromFile(selectedFilePath);

                        if (selectedImage.Width > 1024 || selectedImage.Height > 1024)
                        {
                            selectedImage = ResizeImage(selectedImage, 800, 800);
                        }

                        SetProfileImage(selectedImage);

                        string savedPath = userCRUD.SaveProfileImage(selectedImage, LoggedInUser.Username);

                        if (!string.IsNullOrEmpty(savedPath))
                        {
                            currentProfilePicturePath = savedPath;
                            MessageBox.Show("Profile picture updated! Remember to save changes to apply.", "Picture Updated",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error uploading picture: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ViewProfilePicture()
        {
            if (currentProfileImage == null) return;

            try
            {
                Form pictureViewer = new Form
                {
                    Text = "Profile Picture",
                    Size = new Size(500, 500),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false
                };

                PictureBox pbViewer = new PictureBox
                {
                    Image = currentProfileImage,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Dock = DockStyle.Fill
                };

                pictureViewer.Controls.Add(pbViewer);
                pictureViewer.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error viewing picture: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveProfileChanges()
        {
            try
            {
                bool changesMade = false;
                bool passwordChanged = false;
                bool pictureChanged = false;
                var currentUser = LoggedInUser.CurrentUser;

                if (!string.IsNullOrEmpty(currentProfilePicturePath) &&
                    currentProfilePicturePath != currentUser.ProfilePicture)
                {
                    pictureChanged = true;
                }

                if (txtEditUsername.Text != originalUsername ||
                    txtEditEmail.Text != originalEmail ||
                    pictureChanged)
                {
                    bool updated = userCRUD.UpdateUserProfile(
                        currentUser.UserID,
                        txtEditUsername.Text,
                        txtEditEmail.Text,
                        pictureChanged ? currentProfilePicturePath : null
                    );

                    if (updated)
                    {
                        if (txtEditUsername.Text != originalUsername)
                        {
                            currentUser.Username = txtEditUsername.Text;
                            originalUsername = txtEditUsername.Text;
                            if (label5 != null)
                            {
                                label5.Text = currentUser.Username;
                            }
                        }

                        if (txtEditEmail.Text != originalEmail)
                        {
                            currentUser.Email = txtEditEmail.Text;
                            originalEmail = txtEditEmail.Text;
                        }

                        if (pictureChanged)
                        {
                            if (!string.IsNullOrEmpty(currentUser.ProfilePicture) &&
                                File.Exists(currentUser.ProfilePicture))
                            {
                                userCRUD.DeleteOldProfilePicture(currentUser.ProfilePicture);
                            }
                            currentUser.ProfilePicture = currentProfilePicturePath;
                        }

                        changesMade = true;
                    }
                }

                if (!string.IsNullOrWhiteSpace(txtCurrentPassword.Text))
                {
                    var authenticatedUser = userCRUD.AuthenticateUser(
                        currentUser.Email,
                        txtCurrentPassword.Text
                    );

                    if (authenticatedUser != null)
                    {
                        bool passwordUpdated = userCRUD.UpdatePassword(
                            currentUser.Email,
                            txtNewPassword.Text
                        );

                        if (passwordUpdated)
                        {
                            passwordChanged = true;
                            changesMade = true;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Current password is incorrect.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                if (changesMade || passwordChanged || pictureChanged)
                {
                    LoggedInUser.RefreshUserData();

                    MessageBox.Show(
                        $"Profile updated successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    SetEditMode(false);
                    LoadUserData();
                    LoadRankingPreview();
                    LoadRecentActivity();
                }
                else
                {
                    MessageBox.Show("No changes were made.", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SetEditMode(false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving changes: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProgressPreview()
        {
            try
            {
                if (!LoggedInUser.IsLoggedIn)
                {
                    SetSampleProgressData();
                    return;
                }

                var userProgressArray = userProgressCRUD.GetProgressForUser(LoggedInUser.UserID);

                if (userProgressArray == null || userProgressArray.Count == 0)
                {
                    SetSampleProgressData();
                    return;
                }

                int completedCount = 0;
                float totalProgress = 0;

                for (int i = 0; i < userProgressArray.Count; i++)
                {
                    var progress = userProgressArray.Get(i) as BL.UserProgress;
                    if (progress != null)
                    {
                        if (progress.ProgressPercentage >= 100)
                        {
                            completedCount++;
                        }
                        totalProgress += progress.ProgressPercentage;
                    }
                }

                lblCompletedCount.Text = completedCount.ToString();
                lblTotalTopics.Text = $"/{userProgressArray.Count}";

                float averageProgress = userProgressArray.Count > 0 ?
                    totalProgress / userProgressArray.Count : 0;
                lblAverageScore.Text = $"{averageProgress:F0}%";

                int streakDays = CountRecentActivityDays(LoggedInUser.UserID);
                lblStreakDays.Text = $"{streakDays} days";

                progressBar.Value = (int)averageProgress;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading progress: {ex.Message}");
                SetSampleProgressData();
            }
        }

        private int CountRecentActivityDays(int userId)
        {
            try
            {
                var testResults = testResultCRUD.GetTestResultsForUser(userId);
                if (testResults == null || testResults.Length == 0)
                    return 0;

                HashSet<DateTime> uniqueDays = new HashSet<DateTime>();
                DateTime thirtyDaysAgo = DateTime.Now.AddDays(-30);

                foreach (var test in testResults)
                {
                    if (test.TestDate.Date >= thirtyDaysAgo.Date)
                    {
                        uniqueDays.Add(test.TestDate.Date);
                    }
                }

                return Math.Min(uniqueDays.Count, 30);
            }
            catch
            {
                return 0;
            }
        }

        private void SetSampleProgressData()
        {
            lblCompletedCount.Text = "3";
            lblTotalTopics.Text = "/10";
            lblAverageScore.Text = "85%";
            lblStreakDays.Text = "5 days";
            progressBar.Value = 30;
        }

        private void LoadRankingPreview()
        {
            try
            {
                if (!LoggedInUser.IsLoggedIn)
                {
                    SetSampleRankingData();
                    return;
                }

                int userRank = GetUserRankByCompletedDS(LoggedInUser.UserID);
                if (userRank > 0)
                {
                    lblYourRank.Text = $"#{userRank}";
                }
                else
                {
                    lblYourRank.Text = "Not Ranked";
                }

                float userScore = GetUserAverageScore(LoggedInUser.UserID);
                lblTopScore.Text = $"{userScore:F0}%";

                var topRanker = GetTopRankerByCompletedDS();
                if (topRanker != null && !string.IsNullOrEmpty(topRanker.Username))
                {
                    lblTopRanker.Text = topRanker.Username;
                }
                else
                {
                    lblTopRanker.Text = "No Data";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading ranking: {ex.Message}");
                SetSampleRankingData();
            }
        }

        private int GetUserRankByCompletedDS(int userId)
        {
            try
            {
                string query = @"
                    SELECT 
                        u.user_id,
                        u.username,
                        COUNT(CASE WHEN up.progress_percentage >= 100 THEN 1 END) as completed_ds
                    FROM users u
                    LEFT JOIN userprogress up ON u.user_id = up.user_id
                    WHERE u.user_type = 'student'
                    GROUP BY u.user_id, u.username
                    ORDER BY completed_ds DESC, u.username ASC";

                using (var reader = dbHelper.getData(query))
                {
                    int rank = 1;
                    while (reader.Read())
                    {
                        int currentUserId = Convert.ToInt32(reader["user_id"]);
                        if (currentUserId == userId)
                        {
                            return rank;
                        }
                        rank++;
                    }
                }
                return -1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting user rank: {ex.Message}");
                return -1;
            }
        }

        private float GetUserAverageScore(int userId)
        {
            try
            {
                string query = @"
                    SELECT COALESCE(AVG(percentage), 0) as avg_score
                    FROM test_results 
                    WHERE user_id = @userId";

                var parameters = new Dictionary<string, object> { { "@userId", userId } };
                object result = dbHelper.GetScalarValue(query, parameters);

                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToSingle(result);
                }
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting user score: {ex.Message}");
                return 0;
            }
        }

        private BL.UserRanking GetTopRankerByCompletedDS()
        {
            try
            {
                string query = @"
                    SELECT 
                        u.user_id,
                        u.username,
                        COUNT(CASE WHEN up.progress_percentage >= 100 THEN 1 END) as completed_ds
                    FROM users u
                    LEFT JOIN userprogress up ON u.user_id = up.user_id
                    WHERE u.user_type = 'student'
                    GROUP BY u.user_id, u.username
                    ORDER BY completed_ds DESC, u.username ASC
                    LIMIT 1";

                using (var reader = dbHelper.getData(query))
                {
                    if (reader.Read())
                    {
                        return new BL.UserRanking
                        {
                            UserID = Convert.ToInt32(reader["user_id"]),
                            Username = reader["username"].ToString(),
                            DataStructuresCompleted = reader["completed_ds"] != DBNull.Value ?
                                Convert.ToInt32(reader["completed_ds"]) : 0
                        };
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting top ranker: {ex.Message}");
                return null;
            }
        }

        private void SetSampleRankingData()
        {
            lblYourRank.Text = "#15";
            lblTopRanker.Text = "Alex Johnson";
            lblTopScore.Text = "85%";
        }

        private void LoadRecentActivity()
        {
            try
            {
                flowRecentActivity.Controls.Clear();

                if (!LoggedInUser.IsLoggedIn)
                {
                    SetSampleRecentActivity();
                    return;
                }

                var recentActivities = GetRecentUserActivities(LoggedInUser.UserID, 5);

                if (recentActivities == null || recentActivities.Count == 0)
                {
                    SetSampleRecentActivity();
                    return;
                }

                foreach (var activity in recentActivities)
                {
                    string status = activity.ProgressPercentage >= 100 ?
                        "Completed" :
                        $"Progress: {activity.ProgressPercentage:F0}%";

                    AddActivityItem(
                        activity.ProgressPercentage >= 100 ? "✓" : "▶",
                        activity.DataStructureName,
                        status,
                        GetProgressColor(activity.ProgressPercentage)
                    );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading recent activity: {ex.Message}");
                SetSampleRecentActivity();
            }
        }

        private List<RecentActivity> GetRecentUserActivities(int userId, int limit = 5)
        {
            List<RecentActivity> activities = new List<RecentActivity>();

            try
            {
                var userProgressArray = userProgressCRUD.GetProgressForUser(userId);

                if (userProgressArray == null || userProgressArray.Count == 0)
                    return activities;

                var progressList = new List<BL.UserProgress>();

                for (int i = 0; i < userProgressArray.Count; i++)
                {
                    var progress = userProgressArray.Get(i) as BL.UserProgress;
                    if (progress != null && progress.ProgressPercentage > 0)
                    {
                        progressList.Add(progress);
                    }
                }

                progressList.Sort((a, b) => b.LastUpdated.CompareTo(a.LastUpdated));

                int count = Math.Min(limit, progressList.Count);
                for (int i = 0; i < count; i++)
                {
                    var progress = progressList[i];
                    var dataStructure = dataStructureCRUD.GetDataStructure(progress.DS_ID);

                    if (dataStructure != null)
                    {
                        activities.Add(new RecentActivity
                        {
                            DataStructureName = dataStructure.DsName,
                            ProgressPercentage = progress.ProgressPercentage,
                            CompletedOperations = progress.CompletedOperations,
                            ActivityDate = progress.LastUpdated
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting recent activities: {ex.Message}");
            }

            return activities;
        }

        private void SetSampleRecentActivity()
        {
            flowRecentActivity.Controls.Clear();
            AddActivityItem("✓", "Arrays", "Completed", Color.FromArgb(76, 175, 80));
            AddActivityItem("✓", "Linked Lists", "Progress: 85%", Color.FromArgb(33, 150, 243));
            AddActivityItem("▶", "Stacks", "Progress: 45%", Color.FromArgb(255, 152, 0));
        }

        private Color GetProgressColor(float progress)
        {
            if (progress >= 100) return Color.FromArgb(76, 175, 80);
            if (progress >= 75) return Color.FromArgb(33, 150, 243);
            if (progress >= 50) return Color.FromArgb(255, 193, 7);
            if (progress >= 25) return Color.FromArgb(255, 152, 0);
            return Color.FromArgb(244, 67, 54);
        }

        private void AddActivityItem(string icon, string title, string description, Color color)
        {
            var panel = new Panel
            {
                Size = new Size(326, 60),
                BackColor = Color.White,
                Padding = new Padding(10),
                Margin = new Padding(0, 0, 0, 10),
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = color,
                Size = new Size(30, 30),
                Location = new Point(10, 15),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(64, 64, 64),
                AutoSize = true,
                Location = new Point(50, 10)
            };

            var lblDesc = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(128, 128, 128),
                AutoSize = true,
                Location = new Point(50, 32)
            };

            panel.Controls.Add(lblIcon);
            panel.Controls.Add(lblTitle);
            panel.Controls.Add(lblDesc);
            flowRecentActivity.Controls.Add(panel);
        }

        private bool ValidateEditInputs()
        {
            if (string.IsNullOrWhiteSpace(txtEditUsername.Text))
            {
                MessageBox.Show("Username cannot be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEditUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEditEmail.Text) ||
                !IsValidEmail(txtEditEmail.Text))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEditEmail.Focus();
                return false;
            }

            if (txtEditEmail.Text != originalEmail)
            {
                var existingUser = userCRUD.FindUserByEmail(txtEditEmail.Text);
                if (existingUser != null && existingUser.UserID != LoggedInUser.UserID)
                {
                    MessageBox.Show("This email is already registered to another account.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEditEmail.Focus();
                    return false;
                }
            }

            if (txtEditUsername.Text != originalUsername)
            {
                var existingUser = userCRUD.FindUserByUsername(txtEditUsername.Text);
                if (existingUser != null && existingUser.UserID != LoggedInUser.UserID)
                {
                    MessageBox.Show("This username is already taken.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEditUsername.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(txtCurrentPassword.Text) ||
                !string.IsNullOrWhiteSpace(txtNewPassword.Text) ||
                !string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text) ||
                    string.IsNullOrWhiteSpace(txtNewPassword.Text) ||
                    string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
                {
                    MessageBox.Show("Please fill all password fields to change password.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (txtNewPassword.Text.Length < 6)
                {
                    MessageBox.Show("New password must be at least 6 characters long.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNewPassword.Focus();
                    return false;
                }

                if (txtNewPassword.Text != txtConfirmPassword.Text)
                {
                    MessageBox.Show("New password and confirmation do not match.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirmPassword.Focus();
                    return false;
                }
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

        private void btnEditProfile_Click(object sender, EventArgs e)
        {
            SetEditMode(true);
        }

        private void btnCancelEdit_Click(object sender, EventArgs e)
        {
            LoadUserData();
            SetEditMode(false);
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (ValidateEditInputs())
            {
                SaveProfileChanges();
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
            NavigationManager.GoBack(this);
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, panel2.ClientRectangle,
                Color.FromArgb(240, 240, 240), 1, ButtonBorderStyle.Solid,
                Color.FromArgb(240, 240, 240), 1, ButtonBorderStyle.Solid,
                Color.FromArgb(240, 240, 240), 1, ButtonBorderStyle.Solid,
                Color.FromArgb(240, 240, 240), 1, ButtonBorderStyle.Solid);
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, panel3.ClientRectangle,
                Color.FromArgb(240, 240, 240), 1, ButtonBorderStyle.Solid,
                Color.FromArgb(240, 240, 240), 1, ButtonBorderStyle.Solid,
                Color.FromArgb(240, 240, 240), 1, ButtonBorderStyle.Solid,
                Color.FromArgb(240, 240, 240), 1, ButtonBorderStyle.Solid);
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, panel4.ClientRectangle,
                Color.FromArgb(240, 240, 240), 1, ButtonBorderStyle.Solid,
                Color.FromArgb(240, 240, 240), 1, ButtonBorderStyle.Solid,
                Color.FromArgb(240, 240, 240), 1, ButtonBorderStyle.Solid,
                Color.FromArgb(240, 240, 240), 1, ButtonBorderStyle.Solid);
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, panel5.ClientRectangle,
                Color.FromArgb(240, 240, 240), 1, ButtonBorderStyle.Solid,
                Color.FromArgb(240, 240, 240), 1, ButtonBorderStyle.Solid,
                Color.FromArgb(240, 240, 240), 1, ButtonBorderStyle.Solid,
                Color.FromArgb(240, 240, 240), 1, ButtonBorderStyle.Solid);
        }

        private void btnViewFullProgress_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Full Progress Form will open here.", "Progress",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnViewFullRanking_Click(object sender, EventArgs e)
        {
            try
            {
                var RankingForm = new FullRankingForm();
                RankingForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening ranking form: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCurrentPassword_TextChanged(object sender, EventArgs e)
        {
            txtCurrentPassword.PasswordChar = cbShowPasswords.Checked ? '\0' : '•';
        }

        private void txtNewPassword_TextChanged(object sender, EventArgs e)
        {
            txtNewPassword.PasswordChar = cbShowPasswords.Checked ? '\0' : '•';
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            txtConfirmPassword.PasswordChar = cbShowPasswords.Checked ? '\0' : '•';
        }

        private void cbShowPasswords_CheckedChanged(object sender, EventArgs e)
        {
            txtCurrentPassword.PasswordChar = cbShowPasswords.Checked ? '\0' : '•';
            txtNewPassword.PasswordChar = cbShowPasswords.Checked ? '\0' : '•';
            txtConfirmPassword.PasswordChar = cbShowPasswords.Checked ? '\0' : '•';
        }

        private void txtEditUsername_TextChanged(object sender, EventArgs e)
        {
            if (txtEditUsername.Text.Length > 20)
            {
                txtEditUsername.Text = txtEditUsername.Text.Substring(0, 20);
                txtEditUsername.SelectionStart = txtEditUsername.Text.Length;
            }
        }

        private void txtEditEmail_TextChanged(object sender, EventArgs e)
        {
            if (txtEditEmail.Text.Contains("@"))
            {
                txtEditEmail.ForeColor = IsValidEmail(txtEditEmail.Text) ? Color.Green : Color.Red;
            }
            else
            {
                txtEditEmail.ForeColor = SystemColors.WindowText;
            }
        }

        private void ProfileForm_Load(object sender, EventArgs e)
        {
            if (LoggedInUser.IsLoggedIn && label5 != null)
            {
                label5.Text = LoggedInUser.Username;
            }
        }

        private void btnRefreshRecentActivity_Click(object sender, EventArgs e)
        {
            LoadRecentActivity();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            ViewMyFeedbacksForm other = new ViewMyFeedbacksForm();
            NavigationManager.NavigateTo(other, this);
        }

        private void label7_Click(object sender, EventArgs e)
        {
            FullRankingForm other = new FullRankingForm();
            NavigationManager.NavigateTo(other, this);
        }

        private void label8_Click(object sender, EventArgs e)
        {
            ProfileForm other = new ProfileForm();
            NavigationManager.NavigateTo(other, this);
        }

    }

    public class RecentActivity
    {
        public string DataStructureName { get; set; }
        public float ProgressPercentage { get; set; }
        public int CompletedOperations { get; set; }
        public DateTime ActivityDate { get; set; }

        public RecentActivity()
        {
            ActivityDate = DateTime.Now;
        }
    }
}