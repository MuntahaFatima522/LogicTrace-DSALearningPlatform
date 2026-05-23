using DSAFinalProject;
using DSAFinalProject.DL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DSAFinalProject.UI
{
    public partial class AdminForm : Form
    {
        private RankingCRUD rankingCRUD;
        private DatabaseHelper dbHelper;
        private Color primaryColor = Color.FromArgb(8, 51, 53);   
        private Color secondaryColor = Color.FromArgb(60, 140, 140); 
        private Color accentColor = Color.FromArgb(255, 193, 7); 

        private DataTable topStudents = new DataTable();

        public AdminForm()
        {
            InitializeComponent();
            dbHelper = DatabaseHelper.Instance;
            rankingCRUD = new RankingCRUD(); 
            SetupFormStyling();

            AdminNavigationManager.Initialize();
        }

        private void SetupFormStyling()
        {
            this.BackColor = Color.White;

            panelLeft.BackColor = primaryColor;

            panelHeader.BackColor = primaryColor;

            foreach (Control control in panelLeft.Controls)
            {
                if (control is Button btn)
                {
                    btn.BackColor = secondaryColor;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                    btn.Padding = new Padding(0, 0, 10, 0);
                    btn.MouseEnter += Button_MouseEnter;
                    btn.MouseLeave += Button_MouseLeave;
                }
            }
        }

        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = Color.FromArgb(80, 160, 160);
            btn.ForeColor = Color.White;
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = secondaryColor;
            btn.ForeColor = Color.White;
        }

        private void AdminFeedbackForm_Load(object sender, EventArgs e)
        {
            LoadTopStudents();
            LoadDashboard(); 

            AdminNavigationManager.Initialize();

            DashboardBtn.Click += DashboardBtn_Click;
            ProgressBtn.Click += ProgressBtn_Click;
            RankingBtn.Click += RankingBtn_Click;
            RatingBtn.Click += RatingBtn_Click;
        }

        #region Navigation Click Handlers
        private void DashboardBtn_Click(object sender, EventArgs e)
        {
            AdminNavigationManager.AddNavigation("Dashboard");
            LoadDashboard();
        }

        private void ProgressBtn_Click(object sender, EventArgs e)
        {
            AdminNavigationManager.AddNavigation("UsersProgress");
            LoadUsersProgress();
        }

        private void RankingBtn_Click(object sender, EventArgs e)
        {
            AdminNavigationManager.AddNavigation("RankingLeaderboard");
            LoadRankingLeaderboard();
        }

        private void RatingBtn_Click(object sender, EventArgs e)
        {
            AdminNavigationManager.AddNavigation("FeedbackRating");
            LoadFeedbackRating();
        }

        private void LabelBack_Click(object sender, EventArgs e)
        {
            AdminNavigationManager.NavigateBack(this);
        }
        #endregion

        #region Dashboard Methods
        public void LoadDashboard()
        {
            panelRight.Controls.Clear();
            panelRight.AutoScroll = true;
            panelRight.BackColor = Color.FromArgb(248, 249, 250);

            Label lblTitle = CreateTitleLabel("Admin Dashboard", new Point(30, 30));
            panelRight.Controls.Add(lblTitle);

            Panel statsGrid = new Panel();
            statsGrid.Location = new Point(30, 100);
            statsGrid.Size = new Size(680, 260);
            statsGrid.BackColor = Color.Transparent;
            panelRight.Controls.Add(statsGrid);

            int cardWidth = 320;
            int cardHeight = 120;
            int rowSpacing = 20;
            int colSpacing = 20;

            CreateStatCard("Total Users", GetTotalUsers().ToString(), "👥",
                new Point(0, 0), statsGrid, cardWidth, cardHeight);

            CreateStatCard("Total Tests", GetTotalTests().ToString(), "📝",
                new Point(cardWidth + colSpacing, 0), statsGrid, cardWidth, cardHeight);

            CreateStatCard("Avg Score", GetAverageScore().ToString("0.0") + "%", "📊",
                new Point(0, cardHeight + rowSpacing), statsGrid, cardWidth, cardHeight);

            CreateStatCard("Pending Feedback", GetPendingFeedback().ToString(), "💬",
                new Point(cardWidth + colSpacing, cardHeight + rowSpacing), statsGrid, cardWidth, cardHeight);

            Label lblTopStudents = CreateSubTitleLabel("🏆 Top 3 Students", new Point(30, 380));
            panelRight.Controls.Add(lblTopStudents);

            if (topStudents.Rows.Count > 0)
            {
                int studentY = 430;
                int studentWidth = 220;
                int studentSpacing = 15;

                for (int i = 0; i < Math.Min(3, topStudents.Rows.Count); i++)
                {
                    string username = topStudents.Rows[i]["Username"].ToString();
                    string avgScore = topStudents.Rows[i]["Average Score %"].ToString();
                    string bestScore = topStudents.Rows[i]["Best Score %"].ToString();
                    string medal = i == 0 ? "🥇" : i == 1 ? "🥈" : "🥉";
                    Color medalColor = i == 0 ? Color.Gold : i == 1 ? Color.Silver : Color.FromArgb(205, 127, 50);

                    CreateTopStudentCard(username, avgScore, bestScore, medal, medalColor,
                        new Point(30 + (i * (studentWidth + studentSpacing)), studentY), studentWidth);
                }
            }

            Label lblRecentActivity = CreateSubTitleLabel("📈 Recent Activity", new Point(30, 590));
            panelRight.Controls.Add(lblRecentActivity);

            DataGridView dgvRecentActivity = new DataGridView();
            dgvRecentActivity.Location = new Point(30, 640);
            dgvRecentActivity.Size = new Size(680, 200);
            dgvRecentActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentActivity.BackgroundColor = Color.White;
            dgvRecentActivity.BorderStyle = BorderStyle.None;
            dgvRecentActivity.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvRecentActivity.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 242, 245);
            dgvRecentActivity.ColumnHeadersDefaultCellStyle.ForeColor = primaryColor;
            dgvRecentActivity.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgvRecentActivity.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvRecentActivity.EnableHeadersVisualStyles = false;
            dgvRecentActivity.RowHeadersVisible = false;
            dgvRecentActivity.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvRecentActivity.DefaultCellStyle.ForeColor = Color.FromArgb(80, 80, 80);
            dgvRecentActivity.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgvRecentActivity.GridColor = Color.FromArgb(240, 240, 240);
            dgvRecentActivity.RowTemplate.Height = 35;

            dgvRecentActivity.DataSource = GetRecentActivity();
            panelRight.Controls.Add(dgvRecentActivity);
        }

        private Label CreateTitleLabel(string text, Point location)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            label.ForeColor = primaryColor;
            label.Location = location;
            label.Size = new Size(600, 50);
            return label;
        }

        private Label CreateSubTitleLabel(string text, Point location)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            label.ForeColor = primaryColor;
            label.Location = location;
            label.Size = new Size(400, 40);
            return label;
        }

        private void CreateStatCard(string title, string value, string emoji, Point location, Panel parentPanel, int width, int height)
        {
            Panel card = new Panel();
            card.Location = location;
            card.Size = new Size(width, height);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.None;
            card.Paint += (s, e) =>
            {
                using (GraphicsPath path = RoundedRectangle(card.ClientRectangle, 15))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    Rectangle shadowRect = card.ClientRectangle;
                    shadowRect.Offset(2, 2);
                    e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(240, 240, 240)), shadowRect);

                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        card.ClientRectangle,
                        Color.White,
                        Color.FromArgb(250, 250, 250),
                        LinearGradientMode.Vertical))
                    {
                        e.Graphics.FillPath(brush, path);
                    }

                    e.Graphics.DrawPath(new Pen(Color.FromArgb(230, 230, 230), 1), path);
                }
            };

            Label lblEmoji = new Label();
            lblEmoji.Text = emoji;
            lblEmoji.Font = new Font("Segoe UI", 32);
            lblEmoji.ForeColor = secondaryColor;
            lblEmoji.Location = new Point(20, 20);
            lblEmoji.Size = new Size(60, 60);
            lblEmoji.TextAlign = ContentAlignment.MiddleCenter;
            card.Controls.Add(lblEmoji);

            Label lblValue = new Label();
            lblValue.Text = value;
            lblValue.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            lblValue.ForeColor = primaryColor;
            lblValue.Location = new Point(100, 20);
            lblValue.Size = new Size(200, 40);
            lblValue.TextAlign = ContentAlignment.MiddleLeft;
            card.Controls.Add(lblValue);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblTitle.ForeColor = Color.FromArgb(100, 100, 100);
            lblTitle.Location = new Point(100, 65);
            lblTitle.Size = new Size(200, 30);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            card.Controls.Add(lblTitle);

            parentPanel.Controls.Add(card);
        }

        private void CreateTopStudentCard(string username, string avgScore, string bestScore, string medal, Color medalColor, Point location, int width)
        {
            Panel card = new Panel();
            card.Location = location;
            card.Size = new Size(width, 140);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.None;
            card.Paint += (s, e) =>
            {
                using (GraphicsPath path = RoundedRectangle(card.ClientRectangle, 15))
                using (Pen borderPen = new Pen(Color.FromArgb(230, 230, 230), 2))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    Rectangle shadowRect = card.ClientRectangle;
                    shadowRect.Offset(2, 2);
                    e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(240, 240, 240)), shadowRect);

                    e.Graphics.FillPath(Brushes.White, path);
                    e.Graphics.DrawPath(borderPen, path);
                }
            };

            Label lblMedal = new Label();
            lblMedal.Text = medal;
            lblMedal.Font = new Font("Segoe UI", 36);
            lblMedal.ForeColor = medalColor;
            lblMedal.Location = new Point(15, 20);
            lblMedal.Size = new Size(60, 60);
            lblMedal.TextAlign = ContentAlignment.MiddleCenter;
            card.Controls.Add(lblMedal);

            Label lblUsername = new Label();
            lblUsername.Text = username;
            lblUsername.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblUsername.ForeColor = primaryColor;
            lblUsername.Location = new Point(85, 20);
            lblUsername.Size = new Size(120, 30);
            lblUsername.TextAlign = ContentAlignment.MiddleLeft;
            card.Controls.Add(lblUsername);

            Label lblAvgScore = new Label();
            lblAvgScore.Text = $"Avg: {avgScore}%";
            lblAvgScore.Font = new Font("Segoe UI", 11);
            lblAvgScore.ForeColor = Color.FromArgb(80, 80, 80);
            lblAvgScore.Location = new Point(85, 55);
            lblAvgScore.Size = new Size(120, 25);
            lblAvgScore.TextAlign = ContentAlignment.MiddleLeft;
            card.Controls.Add(lblAvgScore);

            Label lblBestScore = new Label();
            lblBestScore.Text = $"Best: {bestScore}%";
            lblBestScore.Font = new Font("Segoe UI", 11);
            lblBestScore.ForeColor = Color.FromArgb(80, 80, 80);
            lblBestScore.Location = new Point(85, 80);
            lblBestScore.Size = new Size(120, 25);
            lblBestScore.TextAlign = ContentAlignment.MiddleLeft;
            card.Controls.Add(lblBestScore);

            Label lblRank = new Label();
            lblRank.Text = medal == "🥇" ? "1st" : medal == "🥈" ? "2nd" : "3rd";
            lblRank.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblRank.ForeColor = medalColor;
            lblRank.Location = new Point(25, 90);
            lblRank.Size = new Size(40, 20);
            lblRank.TextAlign = ContentAlignment.MiddleCenter;
            card.Controls.Add(lblRank);

            panelRight.Controls.Add(card);
        }

        private GraphicsPath RoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
            path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }
        #endregion

        #region Users Progress 
        public void LoadUsersProgress()
        {
            panelRight.Controls.Clear();
            panelRight.AutoScroll = false;
            panelRight.BackColor = Color.FromArgb(248, 249, 250);

            Panel mainContainer = new Panel();
            mainContainer.Dock = DockStyle.Fill;
            mainContainer.Padding = new Padding(30, 30, 30, 30); 
            mainContainer.BackColor = Color.FromArgb(248, 249, 250);
            panelRight.Controls.Add(mainContainer);

            Panel titlePanel = new Panel();
            titlePanel.Location = new Point(5, 0);
            titlePanel.Size = new Size(mainContainer.Width - 60, 100);
            titlePanel.BackColor = Color.Transparent;

            Label lblIcon = new Label();
            lblIcon.Text = "📊";
            lblIcon.Font = new Font("Segoe UI", 36);
            lblIcon.Location = new Point(5, 10);
            lblIcon.Size = new Size(60, 60);
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;
            titlePanel.Controls.Add(lblIcon);

            Label lblTitle = new Label();
            lblTitle.Text = "Users Progress";
            lblTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTitle.ForeColor = primaryColor;
            lblTitle.Location = new Point(75, 5);
            lblTitle.Size = new Size(450, 45);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            titlePanel.Controls.Add(lblTitle);

            Label lblDesc = new Label();
            lblDesc.Text = "Track student progress and performance";
            lblDesc.Font = new Font("Segoe UI", 11);
            lblDesc.ForeColor = Color.FromArgb(120, 120, 120);
            lblDesc.Location = new Point(75, 60);
            lblDesc.Size = new Size(500, 25);
            lblDesc.TextAlign = ContentAlignment.MiddleLeft;
            titlePanel.Controls.Add(lblDesc);

            mainContainer.Controls.Add(titlePanel);

            Panel controlPanel = new Panel();
            controlPanel.Location = new Point(5, 110);
            controlPanel.Size = new Size(mainContainer.Width - 60, 60);
            controlPanel.BackColor = Color.Transparent;

            Panel searchContainer = new Panel();
            searchContainer.Location = new Point(5, 10);
            searchContainer.Size = new Size(350, 40);
            searchContainer.BackColor = Color.White;

            TextBox txtSearch = new TextBox();
            txtSearch.Name = "txtSearchProgress";
            txtSearch.Location = new Point(50, 9);
            txtSearch.Size = new Size(290, 22);
            txtSearch.Font = new Font("Segoe UI", 11);
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.ForeColor = Color.FromArgb(150, 150, 150);
            txtSearch.Text = "Search students or topics...";

            txtSearch.Enter += (sender, e) =>
            {
                if (txtSearch.Text == "Search students or topics...")
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.FromArgb(80, 80, 80);
                }
                searchContainer.Invalidate(); 
            };

            txtSearch.Leave += (sender, e) =>
            {
                if (string.IsNullOrEmpty(txtSearch.Text))
                {
                    txtSearch.Text = "Search students or topics...";
                    txtSearch.ForeColor = Color.FromArgb(150, 150, 150);
                }
                searchContainer.Invalidate(); 
            };

            txtSearch.TextChanged += (s, ev) =>
            {
                if (txtSearch.Text != "Search students or topics...")
                {
                    FilterProgress(txtSearch.Text);
                }
            };

            searchContainer.Controls.Add(txtSearch);

            searchContainer.Paint += (s, e) =>
            {
                using (GraphicsPath path = RoundedRectangle(searchContainer.ClientRectangle, 20))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    e.Graphics.FillPath(Brushes.White, path);

                    Color borderColor = txtSearch.Focused ?
                        Color.FromArgb(100, 181, 246) :
                        Color.FromArgb(220, 220, 220);

                    using (Pen borderPen = new Pen(borderColor, txtSearch.Focused ? 2f : 1.5f))
                    {
                        e.Graphics.DrawPath(borderPen, path);
                    }
                }
            };

            Label lblSearchIcon = new Label();
            lblSearchIcon.Text = "🔍";
            lblSearchIcon.Font = new Font("Segoe UI", 14);
            lblSearchIcon.ForeColor = secondaryColor;
            lblSearchIcon.Location = new Point(20, 10);
            lblSearchIcon.Size = new Size(20, 20);
            lblSearchIcon.TextAlign = ContentAlignment.MiddleCenter;
            searchContainer.Controls.Add(lblSearchIcon);

            controlPanel.Controls.Add(searchContainer);

            Button btnClearSearch = new Button();
            btnClearSearch.Text = "Clear";
            btnClearSearch.Location = new Point(365, 10);
            btnClearSearch.Size = new Size(100, 40);
            btnClearSearch.BackColor = Color.Transparent;
            btnClearSearch.ForeColor = secondaryColor;
            btnClearSearch.FlatStyle = FlatStyle.Flat;
            btnClearSearch.FlatAppearance.BorderSize = 1;
            btnClearSearch.FlatAppearance.BorderColor = secondaryColor;
            btnClearSearch.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClearSearch.Cursor = Cursors.Hand;
            btnClearSearch.Click += (s, e) =>
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.FromArgb(150, 150, 150);
                txtSearch.Text = "Search students or topics...";
                FilterProgress("");
            };

            btnClearSearch.MouseEnter += (s, e) =>
            {
                btnClearSearch.BackColor = Color.FromArgb(240, 248, 255);
                btnClearSearch.FlatAppearance.BorderColor = Color.FromArgb(100, 181, 246);
                btnClearSearch.ForeColor = Color.FromArgb(100, 181, 246);
            };
            btnClearSearch.MouseLeave += (s, e) =>
            {
                btnClearSearch.BackColor = Color.Transparent;
                btnClearSearch.FlatAppearance.BorderColor = secondaryColor;
                btnClearSearch.ForeColor = secondaryColor;
            };

            controlPanel.Controls.Add(btnClearSearch);

            Button btnExport = new Button();
            btnExport.Text = "📥 Export";
            btnExport.Location = new Point(475, 10);
            btnExport.Size = new Size(100, 40);
            btnExport.BackColor = secondaryColor;
            btnExport.ForeColor = Color.White;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnExport.Cursor = Cursors.Hand;
            btnExport.Click += (s, e) => ExportProgressData();

            btnExport.MouseEnter += (s, e) => btnExport.BackColor = Color.FromArgb(80, 120, 120);
            btnExport.MouseLeave += (s, e) => btnExport.BackColor = secondaryColor;

            controlPanel.Controls.Add(btnExport);

            mainContainer.Controls.Add(controlPanel);

            DataGridView dgvProgress = new DataGridView();
            int dgvWidth = mainContainer.Width - 10; 
            int dgvHeight = mainContainer.Height - 250;

            dgvProgress.Location = new Point(5, 180); 
            dgvProgress.Size = new Size(dgvWidth, dgvHeight);

            dgvProgress.AutoGenerateColumns = false;
            dgvProgress.BackgroundColor = Color.White;
            dgvProgress.BorderStyle = BorderStyle.None;
            dgvProgress.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProgress.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvProgress.ColumnHeadersDefaultCellStyle.BackColor = primaryColor;
            dgvProgress.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProgress.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgvProgress.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvProgress.ColumnHeadersHeight = 75;
            dgvProgress.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProgress.EnableHeadersVisualStyles = false;
            dgvProgress.RowHeadersVisible = false;
            dgvProgress.AllowUserToResizeColumns = false;
            dgvProgress.AllowUserToResizeRows = false;
            dgvProgress.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvProgress.DefaultCellStyle.ForeColor = Color.FromArgb(80, 80, 80);
            dgvProgress.DefaultCellStyle.Padding = new Padding(15, 10, 15, 10);
            dgvProgress.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvProgress.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgvProgress.GridColor = Color.FromArgb(240, 240, 240);
            dgvProgress.RowTemplate.Height = 45;
            dgvProgress.Tag = "progress";
            dgvProgress.ScrollBars = ScrollBars.Vertical;
            dgvProgress.AllowUserToAddRows = false;
            dgvProgress.AllowUserToDeleteRows = false;
            dgvProgress.AllowUserToOrderColumns = false;
            dgvProgress.ReadOnly = true;
            dgvProgress.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProgress.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Fill available space

            DataTable progressData = GetUsersProgressData();

            dgvProgress.Columns.Clear();

            DataGridViewTextBoxColumn colStudent = new DataGridViewTextBoxColumn();
            colStudent.Name = "Student";
            colStudent.HeaderText = "Student\nName";
            colStudent.DataPropertyName = "Student";
            colStudent.MinimumWidth = 150;
            colStudent.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dgvProgress.Columns.Add(colStudent);

            DataGridViewTextBoxColumn colDataStructure = new DataGridViewTextBoxColumn();
            colDataStructure.Name = "Data Structure";
            colDataStructure.HeaderText = "Data\nStructure";
            colDataStructure.DataPropertyName = "Data Structure";
            colDataStructure.MinimumWidth = 120;
            colDataStructure.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dgvProgress.Columns.Add(colDataStructure);

            DataGridViewTextBoxColumn colCompleted = new DataGridViewTextBoxColumn();
            colCompleted.Name = "Completed";
            colCompleted.HeaderText = "Completed\nOperations";
            colCompleted.DataPropertyName = "Completed";
            colCompleted.MinimumWidth = 100;
            colCompleted.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            colCompleted.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCompleted.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvProgress.Columns.Add(colCompleted);

            DataGridViewTextBoxColumn colTotal = new DataGridViewTextBoxColumn();
            colTotal.Name = "Total";
            colTotal.HeaderText = "Total\nOperations";
            colTotal.DataPropertyName = "Total";
            colTotal.MinimumWidth = 80;
            colTotal.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            colTotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTotal.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvProgress.Columns.Add(colTotal);

            DataGridViewTextBoxColumn colProgress = new DataGridViewTextBoxColumn();
            colProgress.Name = "Progress %";
            colProgress.HeaderText = "Progress %";
            colProgress.DataPropertyName = "Progress %";
            colProgress.MinimumWidth = 120;
            colProgress.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // Takes remaining space
            colProgress.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colProgress.DefaultCellStyle.Format = "0.0";
            dgvProgress.Columns.Add(colProgress);

            dgvProgress.DataSource = progressData;

            dgvProgress.CellPainting += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvProgress.Columns[e.ColumnIndex].Name == "Progress %")
                {
                    if (e.Value != null && float.TryParse(e.Value.ToString(), out float progress))
                    {
                        e.PaintBackground(e.CellBounds, true);

                        int padding = 8;
                        Rectangle rect = new Rectangle(
                            e.CellBounds.X + padding,
                            e.CellBounds.Y + padding,
                            e.CellBounds.Width - (padding * 2),
                            e.CellBounds.Height - (padding * 2)
                        );

                        e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(245, 245, 245)), rect);
                        e.Graphics.DrawRectangle(new Pen(Color.FromArgb(230, 230, 230), 1), rect);

                        int fillWidth = (int)(rect.Width * (progress / 100));
                        if (fillWidth < 3 && progress > 0) fillWidth = 3;

                        if (fillWidth > 0)
                        {
                            Rectangle fillRect = new Rectangle(rect.X, rect.Y, fillWidth, rect.Height);
                            Color fillColor = GetProgressColor(progress);

                            using (SolidBrush brush = new SolidBrush(fillColor))
                            {
                                e.Graphics.FillRectangle(brush, fillRect);
                            }
                        }

                        string progressText = progress.ToString("0.0") + "%";
                        Font textFont = new Font("Segoe UI", 9, FontStyle.Bold);
                        SizeF textSize = e.Graphics.MeasureString(progressText, textFont);

                        PointF textLocation = new PointF(
                            e.CellBounds.X + (e.CellBounds.Width - textSize.Width) / 2,
                            e.CellBounds.Y + (e.CellBounds.Height - textSize.Height) / 2);

                        e.Graphics.DrawString(progressText, textFont, Brushes.Black, textLocation);

                        e.Handled = true;
                    }
                }
            };

            dgvProgress.RowPrePaint += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvProgress.Rows[e.RowIndex];

                    if (e.RowIndex % 2 == 0)
                    {
                        row.DefaultCellStyle.BackColor = Color.White;
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
                    }

                    row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 245, 255);
                    row.DefaultCellStyle.SelectionForeColor = primaryColor;
                }
            };

            dgvProgress.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewColumn column in dgvProgress.Columns)
                {
                    if (column.AutoSizeMode != DataGridViewAutoSizeColumnMode.Fill)
                    {
                        column.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    }
                }

                int totalWidth = 0;
                foreach (DataGridViewColumn column in dgvProgress.Columns)
                {
                    if (column.Visible)
                        totalWidth += column.Width;
                }

                int availableWidth = dgvProgress.ClientSize.Width - (dgvProgress.RowHeadersVisible ? dgvProgress.RowHeadersWidth : 0);

                if (totalWidth < availableWidth && dgvProgress.Columns["Progress %"] != null)
                {
                    int extraWidth = availableWidth - totalWidth;
                    dgvProgress.Columns["Progress %"].Width += extraWidth;
                }
            };

            mainContainer.Controls.Add(dgvProgress);

            Panel summaryPanel = new Panel();
            summaryPanel.Location = new Point(0, 180 + dgvHeight + 10);
            summaryPanel.Size = new Size(dgvWidth, 40);
            summaryPanel.BackColor = Color.Transparent;

            Label lblSummary = new Label();
            lblSummary.Text = $"Showing {progressData?.Rows.Count ?? 0} student records";
            lblSummary.Font = new Font("Segoe UI", 10);
            lblSummary.ForeColor = Color.FromArgb(100, 100, 100);
            lblSummary.Location = new Point(0, 10);
            lblSummary.Size = new Size(300, 20);
            lblSummary.TextAlign = ContentAlignment.MiddleLeft;
            summaryPanel.Controls.Add(lblSummary);

            mainContainer.Controls.Add(summaryPanel);
        }

        private DataTable GetUsersProgressData()
        {
            string query = @"
        SELECT 
            u.username as 'Student',
            ds.ds_name as 'Data Structure',
            up.completed_operations as 'Completed',
            ds.total_operations as 'Total',
            up.progress_percentage as 'Progress %'
        FROM userprogress up
        JOIN users u ON up.user_id = u.user_id
        JOIN datastructures ds ON up.ds_id = ds.ds_id
        ORDER BY u.username, ds.ds_id";

            return dbHelper.GetDataTable(query);
        }

        private Color GetProgressColor(float progress)
        {
            if (progress >= 90) return Color.FromArgb(46, 125, 50);    
            if (progress >= 80) return Color.FromArgb(76, 175, 80);    
            if (progress >= 70) return Color.FromArgb(139, 195, 74);   
            if (progress >= 60) return Color.FromArgb(255, 193, 7);   
            if (progress >= 50) return Color.FromArgb(255, 152, 0);    
            if (progress >= 40) return Color.FromArgb(255, 87, 34);    
            return Color.FromArgb(244, 67, 54);                      
        }

        private void FilterProgress(string searchText)
        {
            foreach (Control control in panelRight.Controls)
            {
                if (control is Panel mainContainer)
                {
                    DataGridView dgv = null;
                    foreach (Control child in mainContainer.Controls)
                    {
                        if (child is DataGridView && child.Tag?.ToString() == "progress")
                        {
                            dgv = (DataGridView)child;
                            break;
                        }
                    }

                    if (dgv != null)
                    {
                        DataTable filteredData;

                        if (searchText == "Search students or topics..." || string.IsNullOrWhiteSpace(searchText))
                        {
                            filteredData = GetUsersProgressData();
                        }
                        else
                        {
                            string safeSearch = searchText.Replace("'", "''");
                            string query = $@"
                        SELECT 
                            u.username as 'Student',
                            ds.ds_name as 'Data Structure',
                            up.completed_operations as 'Completed',
                            ds.total_operations as 'Total',
                            up.progress_percentage as 'Progress %'
                        FROM userprogress up
                        JOIN users u ON up.user_id = u.user_id
                        JOIN datastructures ds ON up.ds_id = ds.ds_id
                        WHERE u.username LIKE '%{safeSearch}%' 
                           OR ds.ds_name LIKE '%{safeSearch}%'
                        ORDER BY u.username, ds.ds_id";

                            filteredData = dbHelper.GetDataTable(query);
                        }

                        dgv.DataSource = filteredData;

                        foreach (Control child in mainContainer.Controls)
                        {
                            if (child is Panel panel)
                            {
                                foreach (Control panelChild in panel.Controls)
                                {
                                    if (panelChild is Label lbl && lbl.Text.StartsWith("Showing"))
                                    {
                                        lbl.Text = $"Showing {filteredData?.Rows.Count ?? 0} student records";
                                        break;
                                    }
                                }
                            }
                        }

                        break;
                    }
                }
            }
        }

        private void ExportProgressData()
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
            saveFileDialog.Title = "Export Progress Data";
            saveFileDialog.FileName = $"Student Progress {DateTime.Now:yyyy-MM-dd_HH-mm-ss}.csv";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable progressData = GetUsersProgressData();

                    if (progressData != null && progressData.Rows.Count > 0)
                    {
                        ExportToCSV(progressData, saveFileDialog.FileName);

                        MessageBox.Show($"Data exported successfully to {saveFileDialog.FileName}",
                            "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("No data to export", "Export Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting data: {ex.Message}",
                        "Export Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExportToCSV(DataTable data, string fileName)
        {
            using (StreamWriter sw = new StreamWriter(fileName, false, Encoding.UTF8))
            {
                for (int i = 0; i < data.Columns.Count; i++)
                {
                    sw.Write(data.Columns[i].ColumnName);
                    if (i < data.Columns.Count - 1)
                        sw.Write(",");
                }
                sw.WriteLine();

                foreach (DataRow row in data.Rows)
                {
                    for (int i = 0; i < data.Columns.Count; i++)
                    {
                        string value = row[i].ToString();

                        if (value.Contains(",") || value.Contains("\""))
                        {
                            value = $"\"{value.Replace("\"", "\"\"")}\"";
                        }

                        sw.Write(value);
                        if (i < data.Columns.Count - 1)
                            sw.Write(",");
                    }
                    sw.WriteLine();
                }
            }
        }
        #endregion

        #region Ranking Leaderboard
        public void LoadRankingLeaderboard()
{
    panelRight.Controls.Clear();
    panelRight.AutoScroll = false;
    panelRight.BackColor = Color.FromArgb(248, 249, 250);

    Panel mainContainer = new Panel();
    mainContainer.Dock = DockStyle.Fill;
    mainContainer.AutoScroll = false;
    mainContainer.BackColor = Color.FromArgb(248, 249, 250);
    mainContainer.Padding = new Padding(20, 30, 20, 30); 
    panelRight.Controls.Add(mainContainer);

    Panel titlePanel = new Panel();
    titlePanel.Location = new Point(0, 0);
    titlePanel.Size = new Size(mainContainer.Width - 40, 100); 
    titlePanel.BackColor = Color.Transparent;

    Label lblTrophy = new Label();
    lblTrophy.Text = "🏆";
    lblTrophy.Font = new Font("Segoe UI", 36);
    lblTrophy.Location = new Point(0, 10);
    lblTrophy.Size = new Size(60, 60);
    lblTrophy.TextAlign = ContentAlignment.MiddleCenter;
    titlePanel.Controls.Add(lblTrophy);

    Label lblTitle = new Label();
    lblTitle.Text = "Ranking Leaderboard";
    lblTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
    lblTitle.ForeColor = primaryColor;
    lblTitle.Location = new Point(70, 5);
    lblTitle.Size = new Size(450, 45);
    lblTitle.TextAlign = ContentAlignment.MiddleLeft;
    titlePanel.Controls.Add(lblTitle);

    Label lblDesc = new Label();
    lblDesc.Text = "Students ranked based on progress, scores, and completed data structures";
    lblDesc.Font = new Font("Segoe UI", 11);
    lblDesc.ForeColor = Color.FromArgb(120, 120, 120);
    lblDesc.Location = new Point(70, 60);
    lblDesc.Size = new Size(500, 25);
    lblDesc.TextAlign = ContentAlignment.MiddleLeft;
    titlePanel.Controls.Add(lblDesc);

    Button btnRefresh = new Button();
    btnRefresh.Text = "🔄 Refresh";
    btnRefresh.TextAlign = ContentAlignment.MiddleCenter;
    btnRefresh.Location = new Point(titlePanel.Width - 120, 50);
    btnRefresh.Size = new Size(120, 30);
    btnRefresh.BackColor = secondaryColor;
    btnRefresh.ForeColor = Color.White;
    btnRefresh.FlatStyle = FlatStyle.Flat;
    btnRefresh.FlatAppearance.BorderSize = 0;
    btnRefresh.Font = new Font("Segoe UI", 10, FontStyle.Bold);
    btnRefresh.Cursor = Cursors.Hand;
    btnRefresh.Click += (s, e) =>
    {
        rankingCRUD.RefreshRankings();
        LoadRankingLeaderboard();
    };
    titlePanel.Controls.Add(btnRefresh);

    mainContainer.Controls.Add(titlePanel);

    Panel statsPanel = new Panel();
    statsPanel.Location = new Point(10, 110); 
    statsPanel.Size = new Size(mainContainer.Width - 40, 100); 
    statsPanel.BackColor = Color.Transparent;

    int totalWidth = statsPanel.Width;
    int cardWidth = (totalWidth - 40) / 3; 
    int spacing = 20; 

    CreateRankingStatCard("Total Ranked", rankingCRUD.GetTotalRankedUsers().ToString(), "👥",
        0, statsPanel, cardWidth, spacing);
    CreateRankingStatCard("Top Progress", GetTopProgress().ToString("0.0") + "%", "📈",
        1, statsPanel, cardWidth, spacing);
    CreateRankingStatCard("Avg Completed", GetAvgCompletedDS().ToString("0.0"), "✅",
        2, statsPanel, cardWidth, spacing);

    mainContainer.Controls.Add(statsPanel);

    DataGridView dgvRanking = new DataGridView();
    int dgvWidth = mainContainer.Width - 40; 
    int dgvHeight = mainContainer.Height - 230;
    dgvRanking.Location = new Point(20, 200); 
    dgvRanking.Size = new Size(dgvWidth, dgvHeight);
    dgvRanking.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
    dgvRanking.BackgroundColor = Color.White;
    dgvRanking.BorderStyle = BorderStyle.None;
    dgvRanking.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
    dgvRanking.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
    dgvRanking.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 242, 245);
    dgvRanking.ColumnHeadersDefaultCellStyle.ForeColor = primaryColor;
    dgvRanking.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
    dgvRanking.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvRanking.ColumnHeadersHeight = 65;
            dgvRanking.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRanking.AllowUserToResizeColumns = false;
    dgvRanking.AllowUserToResizeRows = false;
    dgvRanking.EnableHeadersVisualStyles = false;
    dgvRanking.RowHeadersVisible = false;
    dgvRanking.DefaultCellStyle.Font = new Font("Segoe UI", 10);
    dgvRanking.DefaultCellStyle.ForeColor = Color.FromArgb(80, 80, 80);
    dgvRanking.DefaultCellStyle.Padding = new Padding(10, 5, 10, 5);
    dgvRanking.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
    dgvRanking.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
    dgvRanking.GridColor = Color.FromArgb(240, 240, 240);
    dgvRanking.RowTemplate.Height = 45;
    dgvRanking.ScrollBars = ScrollBars.Vertical;
    dgvRanking.Tag = "ranking";
            dgvRanking.AllowUserToAddRows = false;
            dgvRanking.AllowUserToDeleteRows = false;
            dgvRanking.AllowUserToOrderColumns = false;
            dgvRanking.ReadOnly = true;


            var rankings = rankingCRUD.GetAllRankings();
    DataTable rankingData = ConvertRankingsToDataTable(rankings);
    
    if (rankingData != null)
    {
        if (!rankingData.Columns.Contains("Avg Progress") && rankingData.Columns.Contains("Progress"))
        {
            rankingData.Columns["Progress"].ColumnName = "Avg Progress";
        }
        
        dgvRanking.DataSource = rankingData;
        
        if (rankingData.Rows.Count > 0)
        {
            ConfigureRankingColumns(dgvRanking, dgvWidth);
        }
    }

    dgvRanking.CellPainting += (s, e) =>
    {
        if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvRanking.Columns[e.ColumnIndex].Name == "Rank")
        {
            if (e.Value != null && int.TryParse(e.Value.ToString(), out int rank))
            {
                e.PaintBackground(e.CellBounds, true);

                int circleSize = 35;
                int x = e.CellBounds.X + (e.CellBounds.Width - circleSize) / 2;
                int y = e.CellBounds.Y + (e.CellBounds.Height - circleSize) / 2;

                Rectangle circleRect = new Rectangle(x, y, circleSize, circleSize);

                Color circleColor;
                Color textColor;

                if (rank == 1)
                {
                    circleColor = Color.Gold;
                    textColor = Color.FromArgb(133, 100, 4);
                }
                else if (rank == 2)
                {
                    circleColor = Color.Silver;
                    textColor = Color.FromArgb(105, 105, 105);
                }
                else if (rank == 3)
                {
                    circleColor = Color.FromArgb(205, 127, 50);
                    textColor = Color.FromArgb(133, 80, 33);
                }
                else if (rank <= 10)
                {
                    circleColor = Color.FromArgb(30, 136, 229);
                    textColor = Color.White;
                }
                else
                {
                    circleColor = Color.FromArgb(240, 240, 240);
                    textColor = Color.FromArgb(80, 80, 80);
                }

                using (GraphicsPath circlePath = new GraphicsPath())
                {
                    circlePath.AddEllipse(circleRect);

                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        circleRect,
                        Color.FromArgb(Math.Min(circleColor.R + 40, 255), Math.Min(circleColor.G + 40, 255), Math.Min(circleColor.B + 40, 255)),
                        circleColor,
                        LinearGradientMode.Vertical))
                    {
                        e.Graphics.FillPath(brush, circlePath);
                    }

                    e.Graphics.DrawPath(new Pen(Color.FromArgb(Math.Max(circleColor.R - 40, 0), Math.Max(circleColor.G - 40, 0), Math.Max(circleColor.B - 40, 0)), 2), circlePath);
                }

                string rankText = rank.ToString();
                Font rankFont = new Font("Segoe UI", 12, FontStyle.Bold);
                SizeF rankSize = e.Graphics.MeasureString(rankText, rankFont);
                PointF rankLocation = new PointF(
                    x + (circleSize - rankSize.Width) / 2,
                    y + (circleSize - rankSize.Height) / 2);

                e.Graphics.DrawString(rankText, rankFont, new SolidBrush(textColor), rankLocation);

                e.Handled = true;
            }
        }
    };

    dgvRanking.CellPainting += (s, e) =>
    {
        if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvRanking.Columns[e.ColumnIndex].Name == "Avg Progress")
        {
            string cellValue = e.Value?.ToString();
            if (!string.IsNullOrEmpty(cellValue) && float.TryParse(cellValue.Replace("%", ""), out float progress))
            {
                e.PaintBackground(e.CellBounds, true);

                Rectangle rect = new Rectangle(e.CellBounds.X + 5, e.CellBounds.Y + 10,
                                               e.CellBounds.Width - 10, e.CellBounds.Height - 20);

                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(240, 240, 240)), rect);

                int fillWidth = (int)(rect.Width * (progress / 100));
                if (fillWidth < 2 && progress > 0) fillWidth = 2;

                if (fillWidth > 0)
                {
                    Rectangle fillRect = new Rectangle(rect.X, rect.Y, fillWidth, rect.Height);
                    Color fillColor = GetProgressColor(progress);

                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        fillRect,
                        Color.FromArgb(Math.Min(fillColor.R + 40, 255), Math.Min(fillColor.G + 40, 255), Math.Min(fillColor.B + 40, 255)),
                        fillColor,
                        LinearGradientMode.Vertical))
                    {
                        e.Graphics.FillRectangle(brush, fillRect);
                    }

                    e.Graphics.DrawRectangle(new Pen(Color.FromArgb(Math.Max(fillColor.R - 40, 0), Math.Max(fillColor.G - 40, 0), Math.Max(fillColor.B - 40, 0)), 1), fillRect);
                }

                e.Graphics.DrawRectangle(new Pen(Color.FromArgb(220, 220, 220), 1), rect);

                string progressText = progress.ToString("0.0") + "%";
                Font textFont = new Font("Segoe UI", 9, FontStyle.Bold);
                SizeF textSize = e.Graphics.MeasureString(progressText, textFont);

                PointF textLocation = new PointF(
                    e.CellBounds.X + (e.CellBounds.Width - textSize.Width) / 2,
                    e.CellBounds.Y + (e.CellBounds.Height - textSize.Height) / 2);

                Color textColor = Color.Black;
                e.Graphics.DrawString(progressText, textFont, new SolidBrush(textColor), textLocation);

                e.Handled = true;
            }
        }
    };

    dgvRanking.RowPrePaint += (s, e) =>
    {
        if (e.RowIndex >= 0 && e.RowIndex < dgvRanking.RowCount)
        {
            DataGridViewRow row = dgvRanking.Rows[e.RowIndex];

            if (row.Cells["Rank"].Value != null && int.TryParse(row.Cells["Rank"].Value.ToString(), out int rank))
            {
                if (rank == 1)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 225);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(133, 100, 4);
                    row.DefaultCellStyle.Font = new Font(dgvRanking.DefaultCellStyle.Font, FontStyle.Bold);
                }
                else if (rank == 2)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(105, 105, 105);
                    row.DefaultCellStyle.Font = new Font(dgvRanking.DefaultCellStyle.Font, FontStyle.Bold);
                }
                else if (rank == 3)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 237, 221);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(133, 80, 33);
                    row.DefaultCellStyle.Font = new Font(dgvRanking.DefaultCellStyle.Font, FontStyle.Bold);
                }
                else if (rank <= 10)
                {
                    row.DefaultCellStyle.BackColor = e.RowIndex % 2 == 0 ? Color.White : Color.FromArgb(245, 245, 255);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30);
                }
                else
                {
                    row.DefaultCellStyle.BackColor = e.RowIndex % 2 == 0 ? Color.White : Color.FromArgb(250, 250, 250);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(80, 80, 80);
                }

                // Selection style
                row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 245, 255);
                row.DefaultCellStyle.SelectionForeColor = primaryColor;
            }
        }
    };

    mainContainer.Controls.Add(dgvRanking);

            
            Panel legendPanel = new Panel();
    legendPanel.Location = new Point(20, 180 + dgvHeight + 10);
    legendPanel.Size = new Size(dgvWidth, 40);
    legendPanel.BackColor = Color.Transparent;

    string[] legends = {
        "🥇 1st Place: Gold",
        "🥈 2nd Place: Silver",
        "🥉 3rd Place: Bronze",
        "🏅 Top 10: Blue Highlight"
    };

    int legendX = 0;
    int legendItemWidth = (legendPanel.Width - 30) / legends.Length;

    for (int i = 0; i < legends.Length; i++)
    {
        Label lblLegend = new Label();
        lblLegend.Text = legends[i];
        lblLegend.Font = new Font("Segoe UI", 9);
        lblLegend.ForeColor = Color.FromArgb(100, 100, 100);
        lblLegend.Location = new Point(legendX, 10);
        lblLegend.Size = new Size(legendItemWidth, 20);
        lblLegend.TextAlign = ContentAlignment.MiddleLeft;
        legendPanel.Controls.Add(lblLegend);
        legendX += legendItemWidth;
    }

    mainContainer.Controls.Add(legendPanel);
}

        private DataTable ConvertRankingsToDataTable(List<BL.UserRanking> rankings)
        {
            DataTable table = new DataTable();

            table.Columns.Add("Rank", typeof(int));
            table.Columns.Add("Student", typeof(string));
            table.Columns.Add("Avg Progress", typeof(string)); 
            table.Columns.Add("Best Score", typeof(string));
            table.Columns.Add("Avg Score", typeof(string));
            table.Columns.Add("Completed DS", typeof(int)); 

            var sortedRankings = rankings.OrderByDescending(r => r.AverageProgress)
                                         .ThenByDescending(r => r.AverageScore)
                                         .ThenByDescending(r => r.BestScore)
                                         .ThenByDescending(r => r.DataStructuresCompleted)
                                         .ToList();

            for (int i = 0; i < sortedRankings.Count; i++)
            {
                var ranking = sortedRankings[i];
                table.Rows.Add(
                    i + 1,
                    ranking.Username.Length > 15 ? ranking.Username.Substring(0, 12) + "..." : ranking.Username,
                    ranking.AverageProgress.ToString("0.0") + "%",
                    ranking.BestScore.ToString("0.0") + "%",
                    ranking.AverageScore.ToString("0.0") + "%",
                    ranking.DataStructuresCompleted
                );
            }

            return table;
        }

        private void CreateRankingStatCard(string title, string value, string icon, int position,
    Panel parentPanel, int cardWidth, int spacing)
{
    int x = position * (cardWidth + spacing);

    Panel card = new Panel();
    card.Location = new Point(x, 0);
    card.Size = new Size(cardWidth, 80);
    card.BackColor = Color.White;
    card.Paint += (s, e) =>
    {
        using (GraphicsPath path = RoundedRectangle(card.ClientRectangle, 10))
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.FillPath(Brushes.White, path);
            e.Graphics.DrawPath(new Pen(Color.FromArgb(230, 230, 230), 1), path);
        }
    };

    Label lblIcon = new Label();
    lblIcon.Text = icon;
    lblIcon.Font = new Font("Segoe UI", 20);
    lblIcon.ForeColor = secondaryColor;
    lblIcon.Location = new Point(15, 25);
    lblIcon.Size = new Size(40, 40);
    lblIcon.TextAlign = ContentAlignment.MiddleCenter;
    card.Controls.Add(lblIcon);

    Label lblValue = new Label();
    lblValue.Text = value;
    lblValue.Font = new Font("Segoe UI", 18, FontStyle.Bold);
    lblValue.ForeColor = primaryColor;
    lblValue.Location = new Point(70, 15);
    lblValue.Size = new Size(cardWidth - 80, 30);
    lblValue.TextAlign = ContentAlignment.MiddleLeft;
    card.Controls.Add(lblValue);

    Label lblTitle = new Label();
    lblTitle.Text = title;
    lblTitle.Font = new Font("Segoe UI", 10);
    lblTitle.ForeColor = Color.FromArgb(120, 120, 120);
    lblTitle.Location = new Point(70, 45);
    lblTitle.Size = new Size(cardWidth - 80, 25);
    lblTitle.TextAlign = ContentAlignment.MiddleLeft;
    card.Controls.Add(lblTitle);

    parentPanel.Controls.Add(card);
}

        private void ConfigureRankingColumns(DataGridView dgvRanking, int dgvWidth)
        {
            int[] columnWidths = {
        (int)(dgvWidth * 0.05),     
        (int)(dgvWidth * 0.25),     
        (int)(dgvWidth * 0.15),     
        (int)(dgvWidth * 0.10),     
        (int)(dgvWidth * 0.10),     
        (int)(dgvWidth * 0.35)      
    };

            if (dgvWidth > 0)
            {
                int currentTotal = columnWidths.Sum();
                if (currentTotal != dgvWidth)
                {
                    columnWidths[5] += (dgvWidth - currentTotal); 
                }
            }

            if (dgvRanking.Columns.Contains("Rank"))
            {
                dgvRanking.Columns["Rank"].Width = columnWidths[0];
                dgvRanking.Columns["Rank"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvRanking.Columns.Contains("Student"))
            {
                dgvRanking.Columns["Student"].Width = columnWidths[1];
                dgvRanking.Columns["Student"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            if (dgvRanking.Columns.Contains("Avg Progress"))
            {
                dgvRanking.Columns["Avg Progress"].Width = columnWidths[2];
                dgvRanking.Columns["Avg Progress"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else if (dgvRanking.Columns.Contains("Progress")) 
            {
                dgvRanking.Columns["Progress"].Width = columnWidths[2];
                dgvRanking.Columns["Progress"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvRanking.Columns["Progress"].HeaderText = "Avg Progress"; 
            }

            if (dgvRanking.Columns.Contains("Best Score"))
            {
                dgvRanking.Columns["Best Score"].Width = columnWidths[3];
                dgvRanking.Columns["Best Score"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvRanking.Columns.Contains("Avg Score"))
            {
                dgvRanking.Columns["Avg Score"].Width = columnWidths[4];
                dgvRanking.Columns["Avg Score"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvRanking.Columns.Contains("Completed DS"))
            {
                dgvRanking.Columns["Completed DS"].Width = columnWidths[5];
                dgvRanking.Columns["Completed DS"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else if (dgvRanking.Columns.Contains("DS Completed")) 
            {
                dgvRanking.Columns["DS Completed"].Width = columnWidths[5];
                dgvRanking.Columns["DS Completed"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvRanking.Columns["DS Completed"].HeaderText = "Completed DS"; 
            }
            dgvRanking.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private float GetTopProgress()
{
    var topRankings = rankingCRUD.GetTopRankings(1);
    if (topRankings.Count > 0)
        return topRankings[0].AverageProgress;
    return 0;
}

private float GetAvgCompletedDS()
{
    var allRankings = rankingCRUD.GetAllRankings();
    if (allRankings.Count == 0) return 0;

    float total = 0;
    foreach (var ranking in allRankings)
    {
        total += ranking.DataStructuresCompleted;
    }

    return total / allRankings.Count;
}
#endregion

        #region Feedback Rating
        private DataTable currentFeedbackData;
        private ComboBox cmbFeedbackFilter;

        public void LoadFeedbackRating()
        {
            panelRight.Controls.Clear();
            panelRight.AutoScroll = false;
            panelRight.BackColor = Color.FromArgb(248, 249, 250);

            Panel titlePanel = new Panel();
            titlePanel.Location = new Point(30, 30);
            titlePanel.Size = new Size(680, 80);
            titlePanel.BackColor = Color.Transparent;

            Label lblIcon = new Label();
            lblIcon.Text = "💬";
            lblIcon.Font = new Font("Segoe UI", 36);
            lblIcon.Location = new Point(0, 15);
            lblIcon.Size = new Size(60, 60);
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;
            titlePanel.Controls.Add(lblIcon);

            Label lblTitle = new Label();
            lblTitle.Text = "Student Feedback";
            lblTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTitle.ForeColor = primaryColor;
            lblTitle.Location = new Point(70, 0);
            lblTitle.Size = new Size(400, 40);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            titlePanel.Controls.Add(lblTitle);

            Label lblDesc = new Label();
            lblDesc.Text = "View and respond to student feedback";
            lblDesc.Font = new Font("Segoe UI", 11);
            lblDesc.ForeColor = Color.FromArgb(120, 120, 120);
            lblDesc.Location = new Point(70, 40);
            lblDesc.Size = new Size(400, 30);
            lblDesc.TextAlign = ContentAlignment.MiddleLeft;
            titlePanel.Controls.Add(lblDesc);

            panelRight.Controls.Add(titlePanel);

            Panel statsPanel = new Panel();
            statsPanel.Location = new Point(30, 120);
            statsPanel.Size = new Size(680, 80);
            statsPanel.BackColor = Color.Transparent;

            CreateFeedbackStatCard("Total", GetTotalFeedback().ToString(), "📝", 0, statsPanel);
            CreateFeedbackStatCard("Pending", GetPendingFeedback().ToString(), "⏳", 1, statsPanel);
            CreateFeedbackStatCard("Avg Rating", GetAverageRating().ToString("0.0"), "⭐", 2, statsPanel);

            panelRight.Controls.Add(statsPanel);

            Panel filterPanel = new Panel();
            filterPanel.Location = new Point(30, 210);
            filterPanel.Size = new Size(680, 50);
            filterPanel.BackColor = Color.Transparent;

            cmbFeedbackFilter = new ComboBox();
            cmbFeedbackFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFeedbackFilter.Items.AddRange(new string[] {
                "📋 All Feedback",
                "⏳ Pending Replies",
                "✅ Replied",
                "⭐⭐⭐⭐⭐ 5 Stars",
                "⭐⭐⭐⭐ 4 Stars",
                "⭐⭐⭐ 3 Stars & Below"
            });
            cmbFeedbackFilter.SelectedIndex = 0;
            cmbFeedbackFilter.Location = new Point(0, 10);
            cmbFeedbackFilter.Size = new Size(250, 30);
            cmbFeedbackFilter.Font = new Font("Segoe UI", 10);
            cmbFeedbackFilter.FlatStyle = FlatStyle.Flat;
            cmbFeedbackFilter.BackColor = Color.White;
            cmbFeedbackFilter.ForeColor = Color.FromArgb(80, 80, 80);
            cmbFeedbackFilter.SelectedIndexChanged += CmbFeedbackFilter_SelectedIndexChanged;

            cmbFeedbackFilter.DrawMode = DrawMode.OwnerDrawFixed;
            cmbFeedbackFilter.DrawItem += (s, e) =>
            {
                e.DrawBackground();
                if (e.Index >= 0)
                {
                    using (Brush brush = new SolidBrush(e.ForeColor))
                    {
                        e.Graphics.DrawString(cmbFeedbackFilter.Items[e.Index].ToString(),
                            e.Font, brush, e.Bounds);
                    }
                }
                e.DrawFocusRectangle();
            };

            filterPanel.Controls.Add(cmbFeedbackFilter);

            panelRight.Controls.Add(filterPanel);

            FlowLayoutPanel flowPanel = new FlowLayoutPanel();
            flowPanel.Location = new Point(30, 270);
            flowPanel.Size = new Size(680, 275);
            flowPanel.AutoScroll = true;
            flowPanel.BackColor = Color.Transparent;
            flowPanel.FlowDirection = FlowDirection.LeftToRight;
            flowPanel.WrapContents = true;
            flowPanel.Padding = new Padding(0, 0, 0, 10);
            flowPanel.Tag = "feedbackFlow";

            currentFeedbackData = GetFeedbackData();
            LoadFeedbackCards(flowPanel, currentFeedbackData);

            panelRight.Controls.Add(flowPanel);
        }

        private void CmbFeedbackFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFeedbackFilter.SelectedIndex >= 0)
            {
                DataTable filteredData = FilterFeedbackData(currentFeedbackData, cmbFeedbackFilter.SelectedIndex);

                foreach (Control control in panelRight.Controls)
                {
                    if (control is FlowLayoutPanel flowPanel && flowPanel.Tag?.ToString() == "feedbackFlow")
                    {
                        flowPanel.Controls.Clear();
                        LoadFeedbackCards(flowPanel, filteredData);
                        break;
                    }
                }
            }
        }

        private DataTable FilterFeedbackData(DataTable data, int filterIndex)
        {
            if (filterIndex == 0) return data; 

            DataTable filtered = data.Clone();

            foreach (DataRow row in data.Rows)
            {
                bool include = false;
                int rating = Convert.ToInt32(row["Rating"]);
                string adminReply = row["Admin Reply"].ToString();

                switch (filterIndex)
                {
                    case 1: 
                        include = string.IsNullOrEmpty(adminReply);
                        break;
                    case 2: 
                        include = !string.IsNullOrEmpty(adminReply);
                        break;
                    case 3: 
                        include = rating == 5;
                        break;
                    case 4: 
                        include = rating == 4;
                        break;
                    case 5: 
                        include = rating <= 3;
                        break;
                }

                if (include)
                {
                    filtered.ImportRow(row);
                }
            }

            return filtered;
        }

        private void LoadFeedbackCards(FlowLayoutPanel flowPanel, DataTable data)
        {
            foreach (DataRow row in data.Rows)
            {
                Panel feedbackCard = CreateFeedbackCard(row);
                flowPanel.Controls.Add(feedbackCard);
            }
        }

        private void CreateFeedbackStatCard(string title, string value, string icon, int position, Panel parentPanel)
        {
            int cardWidth = 220;
            int spacing = 10;
            int x = position * (cardWidth + spacing);

            Panel card = new Panel();
            card.Location = new Point(x, 0);
            card.Size = new Size(cardWidth, 80);
            card.BackColor = Color.White;
            card.Paint += (s, e) =>
            {
                using (GraphicsPath path = RoundedRectangle(card.ClientRectangle, 10))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(Brushes.White, path);
                    e.Graphics.DrawPath(new Pen(Color.FromArgb(230, 230, 230), 1), path);
                }
            };

            Label lblIcon = new Label();
            lblIcon.Text = icon;
            lblIcon.Font = new Font("Segoe UI", 20);
            lblIcon.ForeColor = secondaryColor;
            lblIcon.Location = new Point(15, 25);
            lblIcon.Size = new Size(40, 40);
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;
            card.Controls.Add(lblIcon);

            Label lblValue = new Label();
            lblValue.Text = value;
            lblValue.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblValue.ForeColor = primaryColor;
            lblValue.Location = new Point(70, 15);
            lblValue.Size = new Size(140, 30);
            lblValue.TextAlign = ContentAlignment.MiddleLeft;
            card.Controls.Add(lblValue);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 10);
            lblTitle.ForeColor = Color.FromArgb(120, 120, 120);
            lblTitle.Location = new Point(70, 45);
            lblTitle.Size = new Size(140, 25);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            card.Controls.Add(lblTitle);

            parentPanel.Controls.Add(card);
        }

        private Panel CreateFeedbackCard(DataRow row)
        {
            Panel card = new Panel();
            card.Size = new Size(320, 200);
            card.Margin = new Padding(5, 5, 5, 10);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.None;
            card.Paint += (s, e) =>
            {
                using (GraphicsPath path = RoundedRectangle(card.ClientRectangle, 10))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(Brushes.White, path);
                    e.Graphics.DrawPath(new Pen(Color.FromArgb(230, 230, 230), 1), path);
                }
            };

            Panel userPanel = new Panel();
            userPanel.Size = new Size(320, 50);
            userPanel.Location = new Point(0, 0);
            userPanel.BackColor = Color.FromArgb(248, 249, 250);
            userPanel.Paint += (s, e) =>
            {
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddArc(0, 0, 20, 20, 180, 90);
                    path.AddLine(10, 0, 310, 0);
                    path.AddArc(300, 0, 20, 20, 270, 90);
                    path.AddLine(320, 10, 320, 50);
                    path.AddLine(320, 50, 0, 50);
                    path.CloseFigure();
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(new SolidBrush(Color.FromArgb(248, 249, 250)), path);
                }
            };

            Label lblAvatar = new Label();
            lblAvatar.Text = "👤";
            lblAvatar.Font = new Font("Segoe UI", 14);
            lblAvatar.Location = new Point(10, 10);
            lblAvatar.Size = new Size(30, 30);
            lblAvatar.TextAlign = ContentAlignment.MiddleCenter;
            userPanel.Controls.Add(lblAvatar);

            Label lblUsername = new Label();
            lblUsername.Text = row["User"].ToString();
            lblUsername.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblUsername.ForeColor = primaryColor;
            lblUsername.Location = new Point(50, 8);
            lblUsername.Size = new Size(150, 20);
            lblUsername.TextAlign = ContentAlignment.MiddleLeft;
            userPanel.Controls.Add(lblUsername);

            Label lblDate = new Label();
            lblDate.Text = row["Submitted At"].ToString();
            lblDate.Font = new Font("Segoe UI", 9);
            lblDate.ForeColor = Color.FromArgb(150, 150, 150);
            lblDate.Location = new Point(50, 28);
            lblDate.Size = new Size(150, 15);
            lblDate.TextAlign = ContentAlignment.MiddleLeft;
            userPanel.Controls.Add(lblDate);

            int rating = Convert.ToInt32(row["Rating"]);
            Panel starsPanel = new Panel();
            starsPanel.Location = new Point(210, 10);
            starsPanel.Size = new Size(100, 30);

            for (int i = 0; i < 5; i++)
            {
                Label star = new Label();
                star.Text = i < rating ? "★" : "☆";
                star.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                star.ForeColor = i < rating ? Color.Gold : Color.LightGray;
                star.Location = new Point(i * 18, 5);
                star.Size = new Size(18, 18);
                star.TextAlign = ContentAlignment.MiddleCenter;
                starsPanel.Controls.Add(star);
            }
            userPanel.Controls.Add(starsPanel);

            card.Controls.Add(userPanel);

            TextBox txtMessage = new TextBox();
            txtMessage.Text = row["Message"].ToString();
            txtMessage.Location = new Point(10, 60);
            txtMessage.Size = new Size(300, 60);
            txtMessage.Multiline = true;
            txtMessage.ReadOnly = true;
            txtMessage.BorderStyle = BorderStyle.None;
            txtMessage.BackColor = Color.White;
            txtMessage.Font = new Font("Segoe UI", 9);
            txtMessage.ForeColor = Color.FromArgb(80, 80, 80);
            txtMessage.ScrollBars = ScrollBars.Vertical;
            card.Controls.Add(txtMessage);

            string adminReply = row["Admin Reply"].ToString();
            DateTime? repliedAt = row["Replied At"] as DateTime?;

            int buttonY = 125;

            if (!string.IsNullOrEmpty(adminReply))
            {
                Panel replyPanel = new Panel();
                replyPanel.Location = new Point(10, 125);
                replyPanel.Size = new Size(300, 40);
                replyPanel.BackColor = Color.FromArgb(240, 248, 255);
                replyPanel.Paint += (s, e) =>
                {
                    using (GraphicsPath path = RoundedRectangle(replyPanel.ClientRectangle, 5))
                    {
                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        e.Graphics.FillPath(new SolidBrush(Color.FromArgb(240, 248, 255)), path);
                        e.Graphics.DrawPath(new Pen(Color.FromArgb(200, 230, 255), 1), path);
                    }
                };

                Label lblReplyTitle = new Label();
                lblReplyTitle.Text = "📝 Admin:";
                lblReplyTitle.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                lblReplyTitle.ForeColor = Color.FromArgb(0, 100, 200);
                lblReplyTitle.Location = new Point(5, 5);
                lblReplyTitle.Size = new Size(60, 15);
                lblReplyTitle.TextAlign = ContentAlignment.MiddleLeft;
                replyPanel.Controls.Add(lblReplyTitle);

                TextBox txtReply = new TextBox();
                txtReply.Text = adminReply.Length > 50 ? adminReply.Substring(0, 50) + "..." : adminReply;
                txtReply.Location = new Point(5, 20);
                txtReply.Size = new Size(290, 15);
                txtReply.Multiline = false;
                txtReply.ReadOnly = true;
                txtReply.BorderStyle = BorderStyle.None;
                txtReply.Font = new Font("Segoe UI", 8);
                txtReply.ForeColor = Color.FromArgb(80, 80, 80);
                replyPanel.Controls.Add(txtReply);

                card.Controls.Add(replyPanel);

                buttonY = 170;
            }

            Button btnAction = new Button();
            btnAction.Tag = row["ID"].ToString();
            btnAction.Text = !string.IsNullOrEmpty(adminReply) ? "✏️ Edit Reply" : "💬 Reply Now";
            btnAction.Location = new Point(10, buttonY);
            btnAction.Size = new Size(120, 25);
            btnAction.BackColor = !string.IsNullOrEmpty(adminReply) ? secondaryColor : Color.FromArgb(76, 175, 80);
            btnAction.ForeColor = Color.White;
            btnAction.FlatStyle = FlatStyle.Flat;
            btnAction.FlatAppearance.BorderSize = 0;
            btnAction.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnAction.Cursor = Cursors.Hand;
            btnAction.TextAlign = ContentAlignment.MiddleCenter;
            btnAction.Padding = new Padding(5, 0, 5, 0);

            btnAction.Paint += (s, e) =>
            {
                using (GraphicsPath path = RoundedRectangle(btnAction.ClientRectangle, 12))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(new SolidBrush(btnAction.BackColor), path);
                }

                TextRenderer.DrawText(e.Graphics, btnAction.Text, btnAction.Font,
                    btnAction.ClientRectangle, btnAction.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            if (!string.IsNullOrEmpty(adminReply))
                btnAction.Click += BtnUpdateReply_Click;
            else
                btnAction.Click += BtnAddReply_Click;

            card.Controls.Add(btnAction);

            return card;
        }

        private void BtnAddReply_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string feedbackId = btn.Tag.ToString();
            ShowReplyDialog(feedbackId, "", false);
        }

        private void BtnUpdateReply_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string feedbackId = btn.Tag.ToString();

            string query = $"SELECT admin_reply FROM feedback WHERE feedback_id = {feedbackId}";
            object currentReply = dbHelper.GetScalarValue(query);

            ShowReplyDialog(feedbackId, currentReply?.ToString() ?? "", true);
        }

        private void ShowReplyDialog(string feedbackId, string currentReply, bool isEdit)
        {
            using (Form replyForm = new Form())
            {
                replyForm.Text = isEdit ? "Edit Reply" : "Add Reply";
                replyForm.Size = new Size(500, 320);
                replyForm.StartPosition = FormStartPosition.CenterScreen;
                replyForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                replyForm.MaximizeBox = false;
                replyForm.MinimizeBox = false;
                replyForm.BackColor = Color.White;

                TableLayoutPanel mainLayout = new TableLayoutPanel();
                mainLayout.Dock = DockStyle.Fill;
                mainLayout.Padding = new Padding(20);
                mainLayout.RowCount = 3;
                mainLayout.ColumnCount = 1;
                mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); 
                mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); 
                mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50)); 

                Label lblTitle = new Label();
                lblTitle.Text = replyForm.Text;
                lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                lblTitle.ForeColor = primaryColor;
                lblTitle.TextAlign = ContentAlignment.MiddleLeft;
                lblTitle.Dock = DockStyle.Fill;
                mainLayout.Controls.Add(lblTitle, 0, 0);

                TextBox txtReply = new TextBox();
                txtReply.Multiline = true;
                txtReply.Text = currentReply;
                txtReply.Dock = DockStyle.Fill;
                txtReply.Font = new Font("Segoe UI", 10);
                txtReply.BorderStyle = BorderStyle.FixedSingle;
                txtReply.BackColor = Color.FromArgb(250, 250, 250);
                txtReply.ScrollBars = ScrollBars.Vertical;
                txtReply.AcceptsReturn = true;
                mainLayout.Controls.Add(txtReply, 0, 1);

                FlowLayoutPanel buttonPanel = new FlowLayoutPanel();
                buttonPanel.Dock = DockStyle.Fill;
                buttonPanel.FlowDirection = FlowDirection.RightToLeft;
                buttonPanel.Padding = new Padding(0, 10, 0, 0);
                buttonPanel.BackColor = Color.Transparent;

                Button btnSubmit = new Button();
                btnSubmit.Text = "Submit";
                btnSubmit.Size = new Size(100, 35);
                btnSubmit.BackColor = secondaryColor;
                btnSubmit.ForeColor = Color.White;
                btnSubmit.FlatStyle = FlatStyle.Flat;
                btnSubmit.FlatAppearance.BorderSize = 0;
                btnSubmit.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btnSubmit.Cursor = Cursors.Hand;
                btnSubmit.Margin = new Padding(5, 0, 0, 0);
                btnSubmit.Click += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(txtReply.Text))
                    {
                        MessageBox.Show("Please enter a reply.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtReply.Focus();
                        return;
                    }

                    string updateQuery = $@"
                UPDATE feedback 
                SET admin_reply = '{txtReply.Text.Replace("'", "''")}', 
                    replied_at = NOW() 
                WHERE feedback_id = {feedbackId}";

                    int result = dbHelper.Update(updateQuery);

                    if (result > 0)
                    {
                        MessageBox.Show("Reply submitted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        replyForm.DialogResult = DialogResult.OK;
                        replyForm.Close();
                        LoadFeedbackRating();
                    }
                };

                Button btnCancel = new Button();
                btnCancel.Text = "Cancel";
                btnCancel.Size = new Size(100, 35);
                btnCancel.BackColor = Color.FromArgb(240, 240, 240);
                btnCancel.ForeColor = Color.FromArgb(80, 80, 80);
                btnCancel.FlatStyle = FlatStyle.Flat;
                btnCancel.FlatAppearance.BorderSize = 0;
                btnCancel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btnCancel.Cursor = Cursors.Hand;
                btnCancel.Margin = new Padding(5, 0, 0, 0);
                btnCancel.Click += (s, e) => replyForm.Close();

                buttonPanel.Controls.Add(btnSubmit);
                buttonPanel.Controls.Add(btnCancel);

                mainLayout.Controls.Add(buttonPanel, 0, 2);

                replyForm.Controls.Add(mainLayout);
                txtReply.Focus();
                txtReply.Select(txtReply.Text.Length, 0);

                replyForm.AcceptButton = btnSubmit;
                replyForm.CancelButton = btnCancel;

                if (replyForm.ShowDialog() == DialogResult.OK)
                {
                    LoadFeedbackRating();
                }
            }
        }

        private DataTable GetFeedbackData()
        {
            string query = @"
                SELECT 
                    f.feedback_id as 'ID',
                    u.username as 'User',
                    f.rating as 'Rating',
                    f.message as 'Message',
                    COALESCE(f.admin_reply, '') as 'Admin Reply',
                    DATE_FORMAT(f.submitted_at, '%Y-%m-%d %H:%i') as 'Submitted At',
                    DATE_FORMAT(f.replied_at, '%Y-%m-%d %H:%i') as 'Replied At'
                FROM feedback f
                JOIN users u ON f.user_id = u.user_id
                ORDER BY f.submitted_at ASC
                LIMIT 20";

            return dbHelper.GetDataTable(query);
        }

        private int GetTotalFeedback()
        {
            string query = "SELECT COUNT(*) FROM feedback";
            return dbHelper.GetScalarValueAsInt(query);
        }

        private float GetAverageRating()
        {
            string query = "SELECT AVG(rating) FROM feedback";
            object result = dbHelper.GetScalarValue(query);
            return result != null ? Convert.ToSingle(result) : 0;
        }
        #endregion

        #region Database Query Methods
        private void LoadTopStudents()
        {
            string query = @"
        WITH student_stats AS (
            SELECT 
                u.user_id,
                u.username,
                -- Average score across all tests
                ROUND(COALESCE(AVG(tr.percentage), 0), 1) as avg_score,
                -- Best score
                ROUND(COALESCE(MAX(tr.percentage), 0), 1) as best_score,
                -- Average progress across all data structures
                ROUND(COALESCE(AVG(up.progress_percentage), 0), 1) as avg_progress,
                -- Number of completed data structures (progress = 100%)
                COUNT(CASE WHEN up.progress_percentage >= 100 THEN 1 END) as completed_ds
            FROM users u
            LEFT JOIN test_results tr ON u.user_id = tr.user_id
            LEFT JOIN userprogress up ON u.user_id = up.user_id
            WHERE u.user_type = 'student'
            GROUP BY u.user_id, u.username
        ),
        ranked_students AS (
            SELECT 
                username,
                avg_score as 'Average Score %',
                best_score as 'Best Score %',
                avg_progress as 'Avg Progress %',
                completed_ds as 'Completed DS',
                -- Ranking logic: prioritize by avg_progress, then avg_score, then best_score
                ROW_NUMBER() OVER (
                    ORDER BY 
                        avg_progress DESC,
                        avg_score DESC,
                        best_score DESC,
                        completed_ds DESC
                ) as student_rank
            FROM student_stats
        )
        SELECT 
            Username,
            `Average Score %`,
            `Best Score %`,
            `Avg Progress %`,
            `Completed DS`
        FROM ranked_students
        WHERE student_rank <= 3
        ORDER BY student_rank";

            topStudents = dbHelper.GetDataTable(query);

        }

        private int GetTotalUsers()
        {
            string query = "SELECT COUNT(*) FROM users WHERE user_type = 'student'";
            return dbHelper.GetScalarValueAsInt(query);
        }

        private int GetTotalTests()
        {
            string query = "SELECT COUNT(*) FROM test_results";
            return dbHelper.GetScalarValueAsInt(query);
        }

        private float GetAverageScore()
        {
            string query = "SELECT AVG(percentage) FROM test_results";
            object result = dbHelper.GetScalarValue(query);
            return result != null ? Convert.ToSingle(result) : 0;
        }

        private int GetPendingFeedback()
        {
            string query = "SELECT COUNT(*) FROM feedback WHERE admin_reply IS NULL";
            return dbHelper.GetScalarValueAsInt(query);
        }

        private DataTable GetRecentActivity()
        {
            string query = @"
                SELECT 
                    CONCAT(u.username, ' completed test') as 'Activity',
                    CONCAT('Score: ', tr.score, '/', tr.total_questions, ' (', tr.percentage, '%)') as 'Details',
                    ds.ds_name as 'Topic',
                    DATE_FORMAT(tr.test_date, '%Y-%m-%d %H:%i') as 'Time'
                FROM test_results tr
                JOIN users u ON tr.user_id = u.user_id
                JOIN datastructures ds ON tr.ds_id = ds.ds_id
                ORDER BY tr.test_date DESC 
                LIMIT 10";

            return dbHelper.GetDataTable(query);
        }
        #endregion

        private void panelLeft_Paint(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                panelLeft.ClientRectangle,
                Color.FromArgb(8, 51, 53),
                Color.FromArgb(12, 75, 78),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, panelLeft.ClientRectangle);
            }
        }

        private void labelBack_Click_1(object sender, EventArgs e)
        {
            LabelBack_Click(sender, e);
        }
    }
}