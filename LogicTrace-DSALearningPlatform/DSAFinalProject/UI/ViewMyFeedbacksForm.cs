using DSAFinalProject.BL;
using DSAFinalProject.DL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DSAFinalProject.UI
{
    public partial class ViewMyFeedbacksForm : Form
    {
        private int currentUserID;
        private FeedbackCRUD feedbackCRUD;
        private DataStructures.CustomQueue<FeedbackWithReply> feedbackQueue;

        private Color cardBgColor = Color.White;
        private Color primaryColor = Color.FromArgb(8, 51, 53);
        private Color secondaryColor = Color.FromArgb(76, 175, 80);
        private Color pendingColor = Color.FromArgb(255, 193, 7);
        private Color textColor = Color.FromArgb(33, 33, 33);
        private Color mutedTextColor = Color.FromArgb(117, 117, 117);
        private Color borderColor = Color.FromArgb(224, 224, 224);
        private Color hoverColor = Color.FromArgb(250, 250, 250);

        private const int CARD_WIDTH = 430;
        private const int CARD_HEIGHT = 200; 
        private const int CARD_MARGIN = 20;
        private const int PANEL_PADDING = 20;

        public ViewMyFeedbacksForm()
        {
            InitializeComponent();
            this.currentUserID = LoggedInUser.UserID;
            feedbackCRUD = new FeedbackCRUD();
            feedbackQueue = new DataStructures.CustomQueue<FeedbackWithReply>();
            InitializeUI();
            LoadFeedbacksFromDatabaseToQueue();
        }

        private void InitializeUI()
        {
            flowLayoutPanelFeedbacks.BackColor = Color.Transparent;
            flowLayoutPanelFeedbacks.AutoScroll = true;
            flowLayoutPanelFeedbacks.WrapContents = false;
            flowLayoutPanelFeedbacks.FlowDirection = FlowDirection.TopDown; 
            flowLayoutPanelFeedbacks.Padding = new Padding(PANEL_PADDING);

            btnAddFeedback.FlatStyle = FlatStyle.Flat;
            btnAddFeedback.FlatAppearance.BorderSize = 0;
            btnAddFeedback.Cursor = Cursors.Hand;
            btnAddFeedback.Font = new Font("Segoe UI", 11, FontStyle.Bold); 

            btnAddFeedback.MouseEnter += (s, e) =>
            {
                btnAddFeedback.BackColor = Color.FromArgb(6, 41, 43);
            };
            btnAddFeedback.MouseLeave += (s, e) =>
            {
                btnAddFeedback.BackColor = primaryColor;
            };
        }

        private void LoadFeedbacksFromDatabaseToQueue()
        {
            try
            {
                feedbackQueue.Clear();

                var feedbacks = feedbackCRUD.GetUserFeedbacks(currentUserID);

                foreach (var feedback in feedbacks)
                {
                    feedbackQueue.Enqueue(feedback);
                }

                DisplayFeedbacksFromQueue();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading feedbacks: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayFeedbacksFromQueue()
        {
            flowLayoutPanelFeedbacks.Controls.Clear();

            if (feedbackQueue.IsEmpty)
            {
                ShowEmptyState();
                return;
            }

            var tempQueue = new DataStructures.CustomQueue<FeedbackWithReply>();
            var feedbackList = new List<FeedbackWithReply>();

            while (!feedbackQueue.IsEmpty)
            {
                var feedback = feedbackQueue.Dequeue();

                tempQueue.Enqueue(feedback);
                feedbackList.Add(feedback);
            }

            while (!tempQueue.IsEmpty)
            {
                feedbackQueue.Enqueue(tempQueue.Dequeue());
            }

            for (int i = 0; i < feedbackList.Count; i += 2)
            {
                Panel rowPanel = new Panel();
                rowPanel.Width = flowLayoutPanelFeedbacks.ClientRectangle.Width - (PANEL_PADDING * 2);
                rowPanel.Height = CARD_HEIGHT;
                rowPanel.BackColor = Color.Transparent;
                rowPanel.Margin = new Padding(0, 0, 0, CARD_MARGIN);

                if (i < feedbackList.Count)
                {
                    var card1 = CreateFeedbackCard(feedbackList[i]);
                    card1.Location = new Point(0, 0);
                    rowPanel.Controls.Add(card1);
                }

                if (i + 1 < feedbackList.Count)
                {
                    var card2 = CreateFeedbackCard(feedbackList[i + 1]);
                    card2.Location = new Point(CARD_WIDTH + CARD_MARGIN, 0);
                    rowPanel.Controls.Add(card2);
                }

                flowLayoutPanelFeedbacks.Controls.Add(rowPanel);
            }
        }

        private Panel CreateFeedbackCard(FeedbackWithReply feedback)
        {
            Panel cardPanel = new Panel();
            cardPanel.Width = CARD_WIDTH;
            cardPanel.Height = CARD_HEIGHT;
            cardPanel.BackColor = cardBgColor;
            cardPanel.Margin = new Padding(0);
            cardPanel.Padding = new Padding(0);
            cardPanel.Cursor = Cursors.Default;

            cardPanel.Paint += (sender, e) =>
            {
                DrawRoundedCard(e.Graphics, cardPanel);
            };

            Panel headerPanel = new Panel();
            headerPanel.Width = CARD_WIDTH - 30;
            headerPanel.Height = 30; 
            headerPanel.Location = new Point(15, 10);
            headerPanel.BackColor = Color.Transparent;

            Label lblStars = new Label();
            lblStars.Text = GetStarIcons(feedback.Rating);
            lblStars.Font = new Font("Segoe UI", 15, FontStyle.Bold); 
            lblStars.ForeColor = Color.FromArgb(255, 193, 7);
            lblStars.AutoSize = true;
            lblStars.Location = new Point(0, 5);
            headerPanel.Controls.Add(lblStars);

            Label lblRatingValue = new Label();
            lblRatingValue.Text = $"({feedback.Rating}/5)";
            lblRatingValue.Font = new Font("Segoe UI", 11, FontStyle.Regular); 
            lblRatingValue.ForeColor = mutedTextColor;
            lblRatingValue.AutoSize = true;
            lblRatingValue.Location = new Point(lblStars.Right + 8, 10);
            headerPanel.Controls.Add(lblRatingValue);

            Label lblDate = new Label();
            lblDate.Text = feedback.SubmittedAt.ToString("MMM dd, yyyy");
            lblDate.Font = new Font("Segoe UI", 11); 
            lblDate.ForeColor = mutedTextColor;
            lblDate.AutoSize = true;
            lblDate.Location = new Point(headerPanel.Width - lblDate.Width, 10);
            headerPanel.Controls.Add(lblDate);

            cardPanel.Controls.Add(headerPanel);

            Panel separator = new Panel();
            separator.Width = CARD_WIDTH - 30;
            separator.Height = 1;
            separator.BackColor = borderColor;
            separator.Location = new Point(15, 65);
            cardPanel.Controls.Add(separator);

            Label lblMessageTitle = new Label();
            lblMessageTitle.Text = "Feedback:";
            lblMessageTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold); 
            lblMessageTitle.ForeColor = primaryColor;
            lblMessageTitle.AutoSize = true;
            lblMessageTitle.Location = new Point(15, 75);
            cardPanel.Controls.Add(lblMessageTitle);

            string messageText = feedback.Message;

            TextBox txtMessage = new TextBox();
            txtMessage.Text = messageText;
            txtMessage.Font = new Font("Segoe UI", 11); 
            txtMessage.ForeColor = textColor;
            txtMessage.BorderStyle = BorderStyle.None;
            txtMessage.Multiline = true;
            txtMessage.ReadOnly = true;
            txtMessage.Width = CARD_WIDTH - 40;
            txtMessage.Height = 40;
            txtMessage.Location = new Point(15, 100);
            txtMessage.WordWrap = true;
            txtMessage.ScrollBars = ScrollBars.Vertical;
            cardPanel.Controls.Add(txtMessage);

            Panel statusBar = new Panel();
            statusBar.Width = CARD_WIDTH - 20;
            statusBar.Height = 40;
            statusBar.Location = new Point(10, CARD_HEIGHT - 50);

            Label lblStatus = new Label();
            lblStatus.Font = new Font("Segoe UI", 11, FontStyle.Bold); 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(15, 10);

            if (feedback.HasReply)
            {
                lblStatus.Text = "✓ Admin Replied";
                lblStatus.ForeColor = secondaryColor;
                statusBar.BackColor = Color.FromArgb(232, 245, 233);

                Button btnViewReply = new Button();
                btnViewReply.Text = "View Reply";
                btnViewReply.Font = new Font("Segoe UI", 10, FontStyle.Bold); 
                btnViewReply.ForeColor = secondaryColor;
                btnViewReply.BackColor = Color.Transparent;
                btnViewReply.FlatStyle = FlatStyle.Flat;
                btnViewReply.FlatAppearance.BorderColor = secondaryColor;
                btnViewReply.FlatAppearance.BorderSize = 1;
                btnViewReply.Width = 90; 
                btnViewReply.Height = 30; 
                btnViewReply.Location = new Point(CARD_WIDTH - 110, 5); 
                btnViewReply.Cursor = Cursors.Hand;
                btnViewReply.Tag = feedback;
                btnViewReply.Click += (s, e) => ShowReplyDialog(feedback);

                btnViewReply.MouseEnter += (sender, e) =>
                {
                    btnViewReply.BackColor = Color.FromArgb(240, 255, 240);
                };
                btnViewReply.MouseLeave += (sender, e) =>
                {
                    btnViewReply.BackColor = Color.Transparent;
                };

                statusBar.Controls.Add(btnViewReply);
            }
            else
            {
                lblStatus.Text = "⏳ Pending Response";
                lblStatus.ForeColor = pendingColor;
                statusBar.BackColor = Color.FromArgb(255, 248, 225);
            }

            statusBar.Controls.Add(lblStatus);
            cardPanel.Controls.Add(statusBar);

            cardPanel.MouseEnter += (sender, e) =>
            {
                cardPanel.BackColor = hoverColor;
                cardPanel.Invalidate();
            };
            cardPanel.MouseLeave += (sender, e) =>
            {
                cardPanel.BackColor = cardBgColor;
                cardPanel.Invalidate();
            };

            return cardPanel;
        }

        private void DrawRoundedCard(Graphics g, Panel panel)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int radius = 10; 
            Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

            Rectangle shadowRect = new Rectangle(rect.Location, rect.Size);
            shadowRect.Offset(3, 3);
            using (GraphicsPath shadowPath = CreateRoundedRectangle(shadowRect, radius))
            using (Brush shadowBrush = new SolidBrush(Color.FromArgb(25, 0, 0, 0))) 
            {
                g.FillPath(shadowBrush, shadowPath);
            }

            using (GraphicsPath path = CreateRoundedRectangle(rect, radius))
            using (Brush brush = new SolidBrush(panel.BackColor))
            using (Pen pen = new Pen(borderColor, 1))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }
        }

        private GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(rect.Location, size);

            path.AddArc(arc, 180, 90);

            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);

            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }

        private void ShowReplyDialog(FeedbackWithReply feedback)
        {
            Form replyForm = new Form();
            replyForm.Text = "Admin's Reply";
            replyForm.StartPosition = FormStartPosition.CenterParent;
            replyForm.Width = 500;
            replyForm.Height = 250; 
            replyForm.BackColor = Color.White;
            replyForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            replyForm.MaximizeBox = false;
            replyForm.MinimizeBox = false;

            Label yourFeedbackLabel = new Label();
            yourFeedbackLabel.Text = "Your Feedback:";
            yourFeedbackLabel.Font = new Font("Segoe UI", 14, FontStyle.Bold); 
            yourFeedbackLabel.ForeColor = primaryColor;
            yourFeedbackLabel.AutoSize = true;
            yourFeedbackLabel.Location = new Point(25, 10);
            replyForm.Controls.Add(yourFeedbackLabel);

            TextBox txtYourFeedback = new TextBox();
            txtYourFeedback.Text = feedback.Message;
            txtYourFeedback.Multiline = true;
            txtYourFeedback.ReadOnly = true;
            txtYourFeedback.Font = new Font("Segoe UI", 12); 
            txtYourFeedback.ForeColor = textColor;
            txtYourFeedback.BackColor = Color.FromArgb(248, 249, 250);
            txtYourFeedback.BorderStyle = BorderStyle.FixedSingle;
            txtYourFeedback.Location = new Point(25, 35);
            txtYourFeedback.Width = 440;
            txtYourFeedback.Height = 50;
            txtYourFeedback.WordWrap = true;
            txtYourFeedback.ScrollBars = ScrollBars.Vertical;
            replyForm.Controls.Add(txtYourFeedback);

            Label adminReplyLabel = new Label();
            adminReplyLabel.Text = "Admin Reply:";
            adminReplyLabel.Font = new Font("Segoe UI", 14, FontStyle.Bold); 
            adminReplyLabel.ForeColor = secondaryColor;
            adminReplyLabel.AutoSize = true;
            adminReplyLabel.Location = new Point(25, 90);
            replyForm.Controls.Add(adminReplyLabel);

            TextBox txtAdminReply = new TextBox();
            txtAdminReply.Text = feedback.AdminReply;
            txtAdminReply.Multiline = true;
            txtAdminReply.ReadOnly = true;
            txtAdminReply.Font = new Font("Segoe UI", 12); 
            txtAdminReply.ForeColor = Color.FromArgb(27, 94, 32);
            txtAdminReply.BackColor = Color.FromArgb(240, 255, 240);
            txtAdminReply.BorderStyle = BorderStyle.FixedSingle;
            txtAdminReply.Location = new Point(25, 120);
            txtAdminReply.Width = 440;
            txtAdminReply.Height = 50;
            txtAdminReply.WordWrap = true;
            txtAdminReply.ScrollBars = ScrollBars.Vertical;
            replyForm.Controls.Add(txtAdminReply);

            Panel infoPanel = new Panel();
            infoPanel.Width = 440;
            infoPanel.Height = 40;
            infoPanel.Location = new Point(25, 180);
            infoPanel.BackColor = Color.Transparent;

            Label infoLabel = new Label();
            string repliedTime = feedback.RepliedAt.HasValue ?
                feedback.RepliedAt.Value.ToString("MMM dd, yyyy HH:mm") : "Pending";
            infoLabel.Text = $"Submitted: {feedback.SubmittedAt:MMM dd, yyyy HH:mm} | Replied: {repliedTime}";
            infoLabel.Font = new Font("Segoe UI", 10); 
            infoLabel.ForeColor = mutedTextColor;
            infoLabel.AutoSize = true;
            infoPanel.Controls.Add(infoLabel);
            replyForm.Controls.Add(infoPanel);

            Label ratingLabel = new Label();
            ratingLabel.Text = $"Your Rating: {GetStarIcons(feedback.Rating)} ({feedback.Rating}/5)";
            ratingLabel.Font = new Font("Segoe UI", 10); 
            ratingLabel.ForeColor = Color.FromArgb(255, 193, 7);
            ratingLabel.AutoSize = true;
            ratingLabel.Location = new Point(25, 350);
            replyForm.Controls.Add(ratingLabel);

            Button btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Font = new Font("Segoe UI", 11, FontStyle.Bold); 
            btnClose.BackColor = secondaryColor;
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Width = 100;
            btnClose.Height = 35;
            btnClose.Location = new Point(415, 320);
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, e) => replyForm.Close();

            btnClose.MouseEnter += (sender, e) =>
            {
                btnClose.BackColor = Color.FromArgb(56, 142, 60);
            };
            btnClose.MouseLeave += (sender, e) =>
            {
                btnClose.BackColor = secondaryColor;
            };

            replyForm.Controls.Add(btnClose);
            replyForm.ShowDialog();
        }

        private void ShowEmptyState()
        {
            Panel emptyPanel = new Panel();
            emptyPanel.Width = flowLayoutPanelFeedbacks.ClientRectangle.Width - (PANEL_PADDING * 2);
            emptyPanel.Height = 300;
            emptyPanel.BackColor = Color.Transparent;
            emptyPanel.Margin = new Padding(PANEL_PADDING);

            Label emptyLabel = new Label();
            emptyLabel.Text = "📝 No Feedbacks Yet";
            emptyLabel.Font = new Font("Segoe UI", 20, FontStyle.Bold); 
            emptyLabel.ForeColor = mutedTextColor;
            emptyLabel.AutoSize = true;
            emptyLabel.Location = new Point(
                (emptyPanel.Width - emptyLabel.Width) / 2,
                100
            );
            emptyPanel.Controls.Add(emptyLabel);

            Label subLabel = new Label();
            subLabel.Text = "Share your thoughts by submitting your first feedback";
            subLabel.Font = new Font("Segoe UI", 13); 
            subLabel.ForeColor = Color.FromArgb(158, 158, 158);
            subLabel.AutoSize = true;
            subLabel.Location = new Point(
                (emptyPanel.Width - subLabel.Width) / 2,
                145
            );
            emptyPanel.Controls.Add(subLabel);

            flowLayoutPanelFeedbacks.Controls.Add(emptyPanel);
        }

        private string GetStarIcons(int rating)
        {
            string stars = "";
            switch (rating)
            {
                case 1:
                    stars = "★☆☆☆☆";
                    break;
                case 2:
                    stars = "★★☆☆☆";
                    break;
                case 3:
                    stars = "★★★☆☆";
                    break;
                case 4:
                    stars = "★★★★☆";
                    break;
                case 5:
                    stars = "★★★★★";
                    break;
                default:
                    stars = "☆☆☆☆☆";
                    break;
            }
            return stars;
        }

        private void btnAddFeedback_Click(object sender, EventArgs e)
        {
            AddFeedbackForm addFeedbackForm = new AddFeedbackForm();
            NavigationManager.NavigateTo(addFeedbackForm, this);
        }

        private void ViewMyFeedbacksForm_Load(object sender, EventArgs e)
        {
            label5.Text=LoggedInUser.CurrentUser.Username;
            this.CenterToScreen();

            DisplayFeedbacksFromQueue();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (flowLayoutPanelFeedbacks != null && flowLayoutPanelFeedbacks.Controls.Count > 0)
            {
                DisplayFeedbacksFromQueue();
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {
            ProfileForm other = new ProfileForm();
            NavigationManager.NavigateTo(other, this);
        }

        private void label7_Click(object sender, EventArgs e)
        {
            FullRankingForm other = new FullRankingForm();
            NavigationManager.NavigateTo(other, this);
        }

        private void label6_Click_1(object sender, EventArgs e)
        {
            NavigationManager.GoBack(this);
        }

        private void RefreshFeedbacks_Click(object sender, EventArgs e)
        {
            LoadFeedbacksFromDatabaseToQueue();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            ViewMyFeedbacksForm other = new ViewMyFeedbacksForm();
            NavigationManager.NavigateTo(other, this);
        }
    }
}