using DSAFinalProject.BL;
using DSAFinalProject.DL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace DSAFinalProject.UI
{
    public partial class FullRankingForm : Form
    {
        private RankingCRUD rankingCRUD;
        private Panel panelTop1Card;
        private Panel panelTop2Card;
        private Panel panelTop3Card;
        private Color primaryColor = Color.FromArgb(8, 51, 53);
        private Color secondaryColor = Color.FromArgb(60, 140, 140);

        public FullRankingForm()
        {
            InitializeComponent();
            rankingCRUD = new RankingCRUD();
            if (LoggedInUser.IsLoggedIn)
            {
                label13.Text = LoggedInUser.Username;

            }
            this.DoubleBuffered = true;
            SetupUI();
        }

        private void SetupUI()
        {
            SetupDataGridView();
            CreateTop3Cards();
        }

        private void SetupDataGridView()
        {
            dgvRankings.Columns.Clear();

            this.dgvRankings.DoubleBuffered(true);
            dgvRankings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvRankings.BackgroundColor = Color.White;
            dgvRankings.BorderStyle = BorderStyle.None;
            dgvRankings.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRankings.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvRankings.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 242, 245);
            dgvRankings.ColumnHeadersDefaultCellStyle.ForeColor = primaryColor;
            dgvRankings.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgvRankings.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvRankings.ColumnHeadersHeight = 55;
            dgvRankings.EnableHeadersVisualStyles = false;
            dgvRankings.RowHeadersVisible = false;
            dgvRankings.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvRankings.DefaultCellStyle.ForeColor = Color.FromArgb(80, 80, 80);
            dgvRankings.DefaultCellStyle.Padding = new Padding(10, 5, 10, 5);
            dgvRankings.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvRankings.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgvRankings.GridColor = Color.FromArgb(240, 240, 240);
            dgvRankings.RowTemplate.Height = 45;
            dgvRankings.ScrollBars = ScrollBars.Vertical;
            dgvRankings.AllowUserToAddRows = false;
            dgvRankings.AllowUserToDeleteRows = false;
            dgvRankings.ReadOnly = true;
            dgvRankings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRankings.MultiSelect = false;
            dgvRankings.AllowUserToResizeRows = false;
        }

        

        

       

        private void CreateTop3Cards()
        {
            panelTop3.Controls.Clear();
            panelTop3.BackColor = Color.Transparent;
            panelTop3.DoubleBuffered(true);

            Label lblTitle = new Label();
            lblTitle.Text = "Top 3 Students";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(20, 10);
            lblTitle.Size = new Size(250, 40);
            panelTop3.Controls.Add(lblTitle);
            
            int cardWidth = 180;
            int cardHeight = 100; 
            int spacing = 15;
            int startX = 20;
            int startY = 60;

            panelTop1Card = CreateRankCard("1st", "Wareesha", "90.5%", Color.Gold,
                new Point(startX, startY), cardWidth, cardHeight);
            panelTop3.Controls.Add(panelTop1Card);

         
            panelTop2Card = CreateRankCard("2nd", "Rabi", "60.0%", Color.Silver,
                new Point(startX + cardWidth + spacing, startY), cardWidth, cardHeight);
            panelTop3.Controls.Add(panelTop2Card);

            panelTop3Card = CreateRankCard("3rd", "Muntaha", "49.6%", Color.FromArgb(205, 127, 50),
                new Point(startX + (2 * (cardWidth + spacing)), startY), cardWidth, cardHeight);
            panelTop3.Controls.Add(panelTop3Card);
        }

        private Panel CreateRankCard(string rank, string name, string avgProgress, Color rankColor,
                                     Point location, int width, int height)
        {
            Panel card = new Panel();
            card.Location = location;
            card.Size = new Size(width, height);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.None;
            card.DoubleBuffered(true);

            card.Paint += (s, e) =>
            {
                using (GraphicsPath path = RoundedRectangle(card.ClientRectangle, 10))
                using (Pen borderPen = new Pen(Color.LightGray, 1))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(Brushes.White, path);
                    e.Graphics.DrawPath(borderPen, path);
                }
            };

            Label lblRankIcon = new Label();
            string rankIcon = rank == "1st" ? "🥇" : rank == "2nd" ? "🥈" : "🥉";
            lblRankIcon.Text = rankIcon;
            lblRankIcon.Font = new Font("Segoe UI", 24);
            lblRankIcon.ForeColor = rankColor;
            lblRankIcon.Location = new Point(15, 10);
            lblRankIcon.Size = new Size(40, 40);
            lblRankIcon.TextAlign = ContentAlignment.MiddleCenter;
            card.Controls.Add(lblRankIcon);

            Label lblName = new Label();
            lblName.Text = name;
            lblName.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblName.ForeColor = Color.Black;
            lblName.Location = new Point(70, 15);
            lblName.Size = new Size(width - 80, 25);
            lblName.TextAlign = ContentAlignment.MiddleLeft;
            card.Controls.Add(lblName);

            Label lblRankText = new Label();
            lblRankText.Text = rank;
            lblRankText.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblRankText.ForeColor = rankColor;
            lblRankText.Location = new Point(70, 40);
            lblRankText.Size = new Size(width - 80, 20);
            lblRankText.TextAlign = ContentAlignment.MiddleLeft;
            card.Controls.Add(lblRankText);

            Label lblProgress = new Label();
            lblProgress.Text = avgProgress + " Avg";
            lblProgress.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblProgress.ForeColor = Color.FromArgb(80, 80, 80);
            lblProgress.Location = new Point(70, 65);
            lblProgress.Size = new Size(width - 80, 20);
            lblProgress.TextAlign = ContentAlignment.MiddleLeft;
            card.Controls.Add(lblProgress);

            return card;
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

        private Color GetProgressColor(float progress)
        {
            if (progress >= 80) return Color.FromArgb(76, 175, 80); 
            if (progress >= 60) return Color.FromArgb(255, 193, 7); 
            if (progress >= 40) return Color.FromArgb(255, 152, 0); 
            return Color.FromArgb(244, 67, 54); 
        }

        private void FullRankingForm_Load(object sender, EventArgs e)
        {
           

            LoadFullRankings();
            UpdateStatistics();
            LoadTop3Rankers();

            this.Refresh();
        }

        private void LoadFullRankings()
        {
            try
            {
                var allRankings = rankingCRUD.GetAllRankings();

                if (allRankings == null || allRankings.Count == 0)
                {
                    AddSampleData();
                    return;
                }

                DataTable rankingData = ConvertRankingsToDataTable(allRankings);

                dgvRankings.SuspendLayout();
                dgvRankings.DataSource = null;
                dgvRankings.DataSource = rankingData;

                ConfigureRankingColumns(dgvRankings, dgvRankings.Width);

                ApplyRankingStyling();

                dgvRankings.ResumeLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading rankings: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable ConvertRankingsToDataTable(List<UserRanking> rankings)
        {
            DataTable table = new DataTable();

            table.Columns.Add("Rank", typeof(int));
            table.Columns.Add("Student", typeof(string));
            table.Columns.Add("Avg Progress", typeof(string));
            table.Columns.Add("Best Score", typeof(string));
            table.Columns.Add("Avg Score", typeof(string));
            table.Columns.Add("Completed DS", typeof(int));

            var sortedRankings = rankings.OrderByDescending(r => r.AverageProgress)
                                         .ThenByDescending(r => r.BestScore)
                                         .ThenByDescending(r => r.DataStructuresCompleted)
                                         .ToList();

            for (int i = 0; i < sortedRankings.Count; i++)
            {
                var ranking = sortedRankings[i];
                string studentName = ranking.Username;

                if (LoggedInUser.IsLoggedIn && ranking.UserID == LoggedInUser.UserID)
                {
                    studentName = LoggedInUser.Username + " (You)";
                }
                else if (studentName.Length > 15)
                {
                    studentName = studentName.Substring(0, 15) + "...";
                }

                table.Rows.Add(
                    i + 1,
                    studentName,
                    $"{ranking.AverageProgress:F1}%",
                    $"{ranking.BestScore:F1}%",
                    $"{ranking.AverageScore:F1}%",
                    ranking.DataStructuresCompleted
                );
            }

            return table;
        }

        private void ConfigureRankingColumns(DataGridView dgv, int totalWidth)
        {
            int[] columnWidths = {
                (int)(totalWidth * 0.12), 
                (int)(totalWidth * 0.23),  
                (int)(totalWidth * 0.17), 
                (int)(totalWidth * 0.15),  
                (int)(totalWidth * 0.15),  
                (int)(totalWidth * 0.18)   
            };

            for (int i = 0; i < dgv.Columns.Count && i < columnWidths.Length; i++)
            {
                dgv.Columns[i].Width = columnWidths[i];
            }

            dgv.Columns["Rank"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["Avg Progress"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["Best Score"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["Avg Score"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["Completed DS"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["Student"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgv.Columns["Rank"].HeaderText = "Rank";
            dgv.Columns["Student"].HeaderText = "Student";
            dgv.Columns["Avg Progress"].HeaderText = "Avg Progress";
            dgv.Columns["Best Score"].HeaderText = "Best Score";
            dgv.Columns["Avg Score"].HeaderText = "Avg Score";
            dgv.Columns["Completed DS"].HeaderText = "Completed DS";
        }

        private void ApplyRankingStyling()
        {
           
            dgvRankings.CellPainting -= DgvRankings_CellPainting;
            dgvRankings.RowPrePaint -= DgvRankings_RowPrePaint;

            dgvRankings.CellPainting += DgvRankings_CellPainting;
            dgvRankings.RowPrePaint += DgvRankings_RowPrePaint;
        }

        private void DgvRankings_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 0) 
            {
                if (e.Value != null && int.TryParse(e.Value.ToString(), out int rank))
                {
                    e.PaintBackground(e.CellBounds, true);


                    int circleSize = 32; 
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
                        using (SolidBrush brush = new SolidBrush(circleColor))
                        {
                            e.Graphics.FillPath(brush, circlePath);
                        }
                        e.Graphics.DrawPath(new Pen(Color.FromArgb(200, 200, 200), 1), circlePath);
                    }

                    string rankText = rank.ToString();
                    Font rankFont = new Font("Segoe UI", 11, FontStyle.Bold); 
                    SizeF rankSize = e.Graphics.MeasureString(rankText, rankFont);
                    PointF rankLocation = new PointF(
                        x + (circleSize - rankSize.Width) / 2,
                        y + (circleSize - rankSize.Height) / 2);

                    e.Graphics.DrawString(rankText, rankFont, new SolidBrush(textColor), rankLocation);
                    e.Handled = true;
                }
            }
            else if (e.RowIndex >= 0 && e.ColumnIndex == 2)
            {
                string cellValue = e.Value?.ToString();
                if (!string.IsNullOrEmpty(cellValue) && float.TryParse(cellValue.Replace("%", ""), out float progress))
                {
                    e.PaintBackground(e.CellBounds, true);

                    Rectangle rect = new Rectangle(e.CellBounds.X + 5, e.CellBounds.Y + 15,
                                                   e.CellBounds.Width - 10, e.CellBounds.Height - 30);

                    e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(240, 240, 240)), rect);

                    int fillWidth = (int)(rect.Width * (progress / 100));
                    if (fillWidth > 0)
                    {
                        Rectangle fillRect = new Rectangle(rect.X, rect.Y, fillWidth, rect.Height);
                        Color fillColor = GetProgressColor(progress);
                        e.Graphics.FillRectangle(new SolidBrush(fillColor), fillRect);
                    }

                    e.Graphics.DrawRectangle(new Pen(Color.FromArgb(220, 220, 220), 1), rect);

                    string progressText = progress.ToString("0.0") + "%";
                    Font textFont = new Font("Segoe UI", 9, FontStyle.Bold);
                    SizeF textSize = e.Graphics.MeasureString(progressText, textFont);

                    PointF textLocation = new PointF(
                        e.CellBounds.X + (e.CellBounds.Width - textSize.Width) / 2,
                        e.CellBounds.Y + (e.CellBounds.Height - textSize.Height) / 2);

                    Color textColor = progress > 50 ? Color.White : Color.FromArgb(80, 80, 80);
                    e.Graphics.DrawString(progressText, textFont, new SolidBrush(textColor), textLocation);

                    e.Handled = true;
                }
            }
        }

        private void DgvRankings_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvRankings.RowCount)
            {
                DataGridViewRow row = dgvRankings.Rows[e.RowIndex];

                if (row.Cells["Rank"].Value != null && int.TryParse(row.Cells["Rank"].Value.ToString(), out int rank))
                {
                    if (rank == 1)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 225);
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(133, 100, 4);
                        row.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    }
                    else if (rank == 2)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(105, 105, 105);
                        row.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    }
                    else if (rank == 3)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 237, 221);
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(133, 80, 33);
                        row.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    }
                    else if (rank <= 10)
                    {
                        row.DefaultCellStyle.BackColor = e.RowIndex % 2 == 0 ? Color.White : Color.FromArgb(245, 245, 255);
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30);
                    }

                    if (row.Cells["Student"].Value != null &&
                        row.Cells["Student"].Value.ToString().Contains("(You)"))
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(225, 245, 254);
                        row.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    }

                    row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 245, 255);
                    row.DefaultCellStyle.SelectionForeColor = primaryColor;
                }
            }
        }

        private void LoadTop3Rankers()
        {
            try
            {
                var allRankings = rankingCRUD.GetAllRankings();

                if (allRankings == null || allRankings.Count == 0)
                {
                    UpdateRankCard(panelTop1Card, "1st", "Wareesha", "90.5%", "120.0%", Color.Gold);
                    UpdateRankCard(panelTop2Card, "2nd", "Rabi", "60.0%", "100.0%", Color.Silver);
                    UpdateRankCard(panelTop3Card, "3rd", "Muntaha", "49.6%", "90.0%", Color.FromArgb(205, 127, 50));
                    return;
                }

                var sortedRankings = allRankings
                    .OrderByDescending(r => r.AverageProgress)
                    .ThenByDescending(r => r.BestScore)
                    .ThenByDescending(r => r.DataStructuresCompleted)
                    .ToList();

                if (sortedRankings.Count > 0)
                {
                    UpdateRankCard(panelTop1Card, "1st", sortedRankings[0].Username,
                        $"{sortedRankings[0].AverageProgress:F1}%",
                        $"{sortedRankings[0].BestScore:F1}%", Color.Gold);
                }

                if (sortedRankings.Count > 1)
                {
                    UpdateRankCard(panelTop2Card, "2nd", sortedRankings[1].Username,
                        $"{sortedRankings[1].AverageProgress:F1}%",
                        $"{sortedRankings[1].BestScore:F1}%", Color.Silver);
                }

                if (sortedRankings.Count > 2)
                {
                    UpdateRankCard(panelTop3Card, "3rd", sortedRankings[2].Username,
                        $"{sortedRankings[2].AverageProgress:F1}%",
                        $"{sortedRankings[2].BestScore:F1}%", Color.FromArgb(205, 127, 50));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading top rankers: {ex.Message}");
            }
        }

        private void UpdateRankCard(Panel card, string rank, string name, string avg, string best, Color rankColor)
        {
            if (card == null) return;

            card.SuspendLayout(); 

            foreach (Control control in card.Controls)
            {
                if (control is Label lbl)
                {
                    if (lbl.Text.Contains("🥇") || lbl.Text.Contains("🥈") || lbl.Text.Contains("🥉"))
                    {
                        lbl.Text = rank == "1st" ? "🥇" : rank == "2nd" ? "🥈" : "🥉";
                        lbl.ForeColor = rankColor;
                    }
                    else if (lbl.Font.Size == 12 && lbl.Font.Bold) 
                    {
                        if (name.Length > 10) name = name.Substring(0, 10) + "...";
                        lbl.Text = name;
                    }
                    else if (lbl.Font.Size == 10 && lbl.Font.Bold) 
                    {
                        lbl.Text = rank;
                        lbl.ForeColor = rankColor;
                    }
                    else if (lbl.Font.Size == 9 && lbl.Font.Bold && lbl.Text.Contains("Avg")) 
                    {
                        lbl.Text = avg + " Avg";
                    }
                }
            }

            card.ResumeLayout(true);
            card.Invalidate();
        }

        private void UpdateStatistics()
        {
            try
            {
                var allRankings = rankingCRUD.GetAllRankings();

                if (allRankings == null || allRankings.Count == 0)
                {
                    lblTotalCount.Text = "4";
                    labeltpv.Text = "90.5%";
                    lblAvgCompletedValue.Text = "2.3";
                    return;
                }

                int totalStudents = allRankings.Count;
                lblTotalCount.Text = totalStudents.ToString();

                double topProgress = allRankings.Max(r => r.AverageProgress);
                labeltpv.Text = $"{topProgress:F1}%";

                double avgCompleted = allRankings.Average(r => r.DataStructuresCompleted);
                lblAvgCompletedValue.Text = $"{avgCompleted:F1}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating statistics: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddSampleData()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Rank", typeof(int));
            table.Columns.Add("Student", typeof(string));
            table.Columns.Add("Avg Progress", typeof(string));
            table.Columns.Add("Best Score", typeof(string));
            table.Columns.Add("Avg Score", typeof(string));
            table.Columns.Add("Completed DS", typeof(int));

            table.Rows.Add(1, "Wareesha (You)", "90.5%", "120.0%", "70.0%", 6);
            table.Rows.Add(2, "Rabi", "60.0%", "100.0%", "100.0%", 3);
            table.Rows.Add(3, "Muntaha Fatima", "49.6%", "90.0%", "90.0%", 0);
            table.Rows.Add(4, "khairulwara", "0.0%", "0.0%", "0.0%", 0);

            dgvRankings.SuspendLayout();
            dgvRankings.DataSource = table;
            ConfigureRankingColumns(dgvRankings, dgvRankings.Width);
            ApplyRankingStyling();
            dgvRankings.ResumeLayout();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadFullRankings();
            UpdateStatistics();
            LoadTop3Rankers();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panelTotalRanked_Paint(object sender, PaintEventArgs e)
        {
            DrawRoundedPanel(panelTotalRanked, e.Graphics, 10);
        }

        private void panelTopProgress_Paint(object sender, PaintEventArgs e)
        {
            DrawRoundedPanel(panelTopProgress, e.Graphics, 10);
        }

        private void panelAvgCompleted_Paint(object sender, PaintEventArgs e)
        {
            DrawRoundedPanel(panelAvgCompleted, e.Graphics, 10);
        }

        private void DrawRoundedPanel(Panel panel, Graphics graphics, int radius)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                Rectangle rect = panel.ClientRectangle;
                rect.Inflate(-1, -1);

                path.AddArc(rect.Left, rect.Top, radius * 2, radius * 2, 180, 90);
                path.AddArc(rect.Right - radius * 2, rect.Top, radius * 2, radius * 2, 270, 90);
                path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
                path.AddArc(rect.Left, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
                path.CloseFigure();

                panel.Region = new Region(path);
            }
        }

        private void FullRankingForm_Resize(object sender, EventArgs e)
        {
            if (dgvRankings != null && panelRight != null)
            {
                int margin = 20;
                dgvRankings.Width = panelRight.ClientSize.Width - (2 * margin);
                dgvRankings.Left = margin;
                dgvRankings.Top = 300;

            

                panelTop3.Left = (panelRight.ClientSize.Width - panelTop3.Width) / 2;
                panelTop3.Top = 130;


                ConfigureRankingColumns(dgvRankings, dgvRankings.Width);
            }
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


        private void labelBack_Click(object sender, EventArgs e)
        {
            NavigationManager.GoBack(this);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadFullRankings();
            UpdateStatistics();
            LoadTop3Rankers();
        }
    }

    public static class ControlExtensions
    {
        public static void DoubleBuffered(this Control control, bool enable)
        {
            var doubleBufferPropertyInfo = control.GetType().GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            doubleBufferPropertyInfo?.SetValue(control, enable, null);
        }
    }
}