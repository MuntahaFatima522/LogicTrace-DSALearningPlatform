using DSAFinalProject.BL;
using DSAFinalProject.DL;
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
    public partial class AddFeedbackForm : Form
    {
        private int selectedRating = 0;
        private int currentUserID;

        public AddFeedbackForm()
        {
            InitializeComponent();
            currentUserID = LoggedInUser.UserID;
            label1.Text = LoggedInUser.CurrentUser.Username;
        }

        private void AddFeedbackForm_Load(object sender, EventArgs e)
        {
            label1.Text = LoggedInUser.CurrentUser.Username;

            foreach (var i in Enumerable.Range(1, 5))
            {
                PictureBox star = this.Controls.Find("star" + i, true).FirstOrDefault() as PictureBox;
                if (star != null)
                {
                    star.Click += Star_Click;
                    star.Cursor = Cursors.Hand;
                }
            }

            UpdateStarDisplay(0);
        }

        private void Star_Click(object sender, EventArgs e)
        {
            if (sender is PictureBox clickedStar)
            {
                if (int.TryParse(clickedStar.Name.Replace("star", ""), out int clickedNumber))
                {
                    selectedRating = clickedNumber;
                    UpdateStarDisplay(selectedRating);
                }
            }
        }

        private void UpdateStarDisplay(int rating)
        {
            for (int i = 1; i <= 5; i++)
            {
                PictureBox star = this.Controls.Find("star" + i, true).FirstOrDefault() as PictureBox;
                if (star != null)
                {
                    star.BackgroundImage = (i <= rating)
                        ? Properties.Resources.filled_star
                        : Properties.Resources.empty_star;
                }
            }
        }

        private void submitBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string comment = commentTextbox.Text.Trim();

                if (selectedRating == 0)
                {
                    MessageBox.Show("Please select a rating before submitting!", "Rating Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(comment))
                {
                    MessageBox.Show("Please enter your feedback message!", "Message Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                BL.Feedback feedback = new BL.Feedback
                {
                    UserID = currentUserID,
                    Rating = selectedRating,
                    Message = comment,
                    SubmittedAt = DateTime.Now
                };

                FeedbackCRUD feedbackCRUD = new FeedbackCRUD();
                bool isSubmitted = feedbackCRUD.SubmitFeedback(feedback);

                if (isSubmitted)
                {
                    MessageBox.Show("Feedback submitted successfully! Thank you for your feedback.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    commentTextbox.Clear();
                    selectedRating = 0;
                    UpdateStarDisplay(0);

                    ViewMyFeedbacksForm viewFeedbackForm = new ViewMyFeedbacksForm();
                    NavigationManager.NavigateTo(viewFeedbackForm, this);
                }
                else
                {
                    MessageBox.Show("Failed to submit feedback. Please try again.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting feedback: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label12_Click(object sender, EventArgs e)
        {
            NavigationManager.GoBack(this);
        }


    }
}