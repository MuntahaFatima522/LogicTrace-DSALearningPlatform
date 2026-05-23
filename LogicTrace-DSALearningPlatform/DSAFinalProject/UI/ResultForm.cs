using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DSAFinalProject.BL;
using DSAFinalProject.DataStructures;

namespace DSAFinalProject.UI
{
    public partial class ResultForm : Form
    {
        private int score;
        private int totalQuestions;
        private float percentage;
        private string status;
        private string dataStructureName;
        private TimeSpan timeTaken;
        private Dictionary<int, char> userAnswers;
        private CustomLinkedList<Test> questions;
        private int studentId;
        private int dsId;

        public ResultForm(int score, int totalQuestions, float percentage, string status,
                         string dataStructureName, TimeSpan timeTaken,
                         Dictionary<int, char> userAnswers, CustomLinkedList<Test> questions,
                         int studentId, int dsId)
        {
            this.score = score;
            this.totalQuestions = totalQuestions;
            this.percentage = percentage;
            this.status = status;
            this.dataStructureName = dataStructureName;
            this.timeTaken = timeTaken;
            this.userAnswers = userAnswers;
            this.questions = questions;
            this.studentId = studentId;
            this.dsId = dsId;

            InitializeComponent();

            StyleTabControl();

            LoadSummary();
            LoadQuestions();
            LoadAnalysis();

            SaveResultsToDatabase();
        }

        private void StyleTabControl()
        {
            tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl.DrawItem += (sender, e) =>
            {
                e.Graphics.FillRectangle(
                    e.Index == tabControl.SelectedIndex ?
                    new SolidBrush(Color.FromArgb(8, 51, 53)) :
                    new SolidBrush(Color.FromArgb(180, 180, 180)),
                    e.Bounds);

                Rectangle paddedBounds = e.Bounds;
                paddedBounds.Inflate(-2, -2);

                TextRenderer.DrawText(
                    e.Graphics,
                    tabControl.TabPages[e.Index].Text,
                    e.Font,
                    paddedBounds,
                    Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
        }

        private void GoBackToUserMenu()
        {
            UserMenu um=new UserMenu();
            um.Show();
        }

        private int CalculateSkipped()
        {
            int skipped = 0;
            for (int i = 0; i < totalQuestions; i++)
            {
                if (!userAnswers.ContainsKey(i))
                    skipped++;
            }
            return skipped;
        }

        private string GetResultMessage()
        {
            if (percentage >= 90) return "🎉 Outstanding! Perfect score!";
            if (percentage >= 75) return "👍 Excellent work! You've mastered this topic.";
            if (percentage >= 50) return "☑ Good job! You passed the test.";
            return "📚 Keep practicing! Review the material and try again.";
        }

        private string GetPerformanceRating()
        {
            if (percentage >= 90) return "Outstanding";
            if (percentage >= 75) return "Excellent";
            if (percentage >= 60) return "Good";
            if (percentage >= 50) return "Satisfactory";
            return "Needs Improvement";
        }

        private Color GetPerformanceColor(float percent)
        {
            if (percent >= 90) return Color.Green;
            if (percent >= 75) return Color.Blue;
            if (percent >= 60) return Color.Purple;
            if (percent >= 50) return Color.Orange;
            return Color.Red;
        }

        private Color GetPercentColor(float percent)
        {
            if (percent >= 80) return Color.Green;
            if (percent >= 60) return Color.Blue;
            if (percent >= 40) return Color.Orange;
            return Color.Red;
        }

        private string GetRecommendations(int easyCorrect, int easyTotal, int mediumCorrect, int mediumTotal, int hardCorrect, int hardTotal)
        {
            string rec = "📊 Recommendations:\n\n";

            if (easyTotal > 0 && (easyCorrect * 100.0f / easyTotal) < 70)
                rec += "• Review basic concepts and fundamentals\n";

            if (mediumTotal > 0 && (mediumCorrect * 100.0f / mediumTotal) < 60)
                rec += "• Practice more intermediate problems\n";

            if (hardTotal > 0 && (hardCorrect * 100.0f / hardTotal) < 50)
                rec += "• Work on advanced problem-solving techniques\n";

            if (percentage >= 50)
                rec += "\n✅ You're ready to move to the next topic!";
            else
                rec += "\n📘 Re-take this test after reviewing the material";

            return rec;
        }

        private void SaveResultsToDatabase()
        {
            try
            {
                // Database saving logic here
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving results: {ex.Message}");
            }
        }

        private void LoadSummary()
        {
            if (tabControl == null || tabControl.TabPages.Count == 0) return;

            TabPage summaryTab = tabControl.TabPages[0];
            summaryTab.Controls.Clear();

            Panel container = new Panel();
            container.Dock = DockStyle.Fill;
            container.BackColor = Color.White;
            container.Padding = new Padding(20);
            container.AutoScroll = true;
            container.Size = new Size(summaryTab.Width, summaryTab.Height);

            Panel topRow = new Panel();
            topRow.Size = new Size(container.Width - 40, 200);
            topRow.Location = new Point(0, 0);
            topRow.BackColor = Color.Transparent;

            Panel scorePanel = new Panel();
            scorePanel.Size = new Size((int)(topRow.Width * 0.4), 200);
            scorePanel.Location = new Point(0, 0);
            scorePanel.BackColor = Color.White;
            scorePanel.BorderStyle = BorderStyle.FixedSingle;
            scorePanel.Padding = new Padding(10);

            Label lblScore = new Label();
            lblScore.Text = $"{score}/{totalQuestions}";
            lblScore.Font = new Font("Segoe UI", 30, FontStyle.Bold);
            lblScore.ForeColor = percentage >= 50 ? Color.Green : Color.Red;
            lblScore.Location = new Point(0, 30);
            lblScore.Size = new Size(scorePanel.Width - 20, 50);
            lblScore.TextAlign = ContentAlignment.MiddleCenter;

            Label lblPercent = new Label();
            lblPercent.Text = $"{percentage:F1}%";
            lblPercent.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblPercent.ForeColor = Color.FromArgb(8, 51, 53);
            lblPercent.Location = new Point(0, 90);
            lblPercent.Size = new Size(scorePanel.Width - 20, 35);
            lblPercent.TextAlign = ContentAlignment.MiddleCenter;

            Label lblStatus = new Label();
            lblStatus.Text = status.ToUpper();
            lblStatus.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblStatus.ForeColor = percentage >= 50 ? Color.Green : Color.Red;
            lblStatus.Location = new Point(0, 135);
            lblStatus.Size = new Size(scorePanel.Width - 20, 35);
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;

            scorePanel.Controls.Add(lblScore);
            scorePanel.Controls.Add(lblPercent);
            scorePanel.Controls.Add(lblStatus);

            Panel statsPanel = new Panel();
            statsPanel.Size = new Size(topRow.Width - scorePanel.Width - 10, 200);
            statsPanel.Location = new Point(scorePanel.Width + 10, 0);
            statsPanel.BackColor = Color.White;
            statsPanel.BorderStyle = BorderStyle.FixedSingle;
            statsPanel.Padding = new Padding(15);

            Label lblDataStructure = new Label();
            lblDataStructure.Text = "Data Structure:";
            lblDataStructure.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblDataStructure.ForeColor = Color.FromArgb(8, 51, 53);
            lblDataStructure.Location = new Point(0, 10);
            lblDataStructure.Size = new Size(200, 30);

            Label lblDSName = new Label();
            lblDSName.Text = dataStructureName;
            lblDSName.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblDSName.ForeColor = Color.FromArgb(8, 51, 53);
            lblDSName.Location = new Point(0, 40);
            lblDSName.Size = new Size(statsPanel.Width - 30, 35);
            lblDSName.TextAlign = ContentAlignment.MiddleLeft;

            TableLayoutPanel statsTable = new TableLayoutPanel();
            statsTable.Location = new Point(0, 85);
            statsTable.Size = new Size(statsPanel.Width - 30, 95);
            statsTable.ColumnCount = 2;
            statsTable.RowCount = 5;

            statsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            statsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            for (int i = 0; i < 5; i++)
                statsTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 19F));

            int correct = score;
            int skipped = CalculateSkipped();
            int wrong = totalQuestions - correct - skipped;

            AddStatRow(statsTable, 0, "Total Questions:", totalQuestions.ToString(), Color.Black);
            AddStatRow(statsTable, 1, "Correct Answers:", $"{correct} ({percentage:F1}%)", Color.Green);
            AddStatRow(statsTable, 2, "Wrong Answers:", wrong.ToString(), Color.Red);
            AddStatRow(statsTable, 3, "Skipped:", skipped.ToString(), Color.Orange);
            AddStatRow(statsTable, 4, "Time Taken:", $"{timeTaken.Minutes}m {timeTaken.Seconds}s", Color.Blue);

            statsPanel.Controls.Add(lblDataStructure);
            statsPanel.Controls.Add(lblDSName);
            statsPanel.Controls.Add(statsTable);

            topRow.Controls.Add(scorePanel);
            topRow.Controls.Add(statsPanel);

            Panel breakdownPanel = new Panel();
            breakdownPanel.Size = new Size(container.Width - 40, 140);
            breakdownPanel.Location = new Point(0, 220);
            breakdownPanel.BackColor = Color.White;
            breakdownPanel.BorderStyle = BorderStyle.FixedSingle;
            breakdownPanel.Padding = new Padding(15);

            Label lblBreakdownTitle = new Label();
            lblBreakdownTitle.Text = "Score Breakdown";
            lblBreakdownTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblBreakdownTitle.ForeColor = Color.FromArgb(8, 51, 53);
            lblBreakdownTitle.Location = new Point(0, 0);
            lblBreakdownTitle.Size = new Size(200, 30);

            if (totalQuestions > 0)
            {
                int barWidth = breakdownPanel.Width - 40;
                int barHeight = 30;
                int barTop = 45;
                int barLeft = 10;

                int correctWidth = (int)(barWidth * (correct / (float)totalQuestions));
                int wrongWidth = (int)(barWidth * (wrong / (float)totalQuestions));
                int skippedWidth = barWidth - correctWidth - wrongWidth;

                Panel correctBar = new Panel();
                correctBar.Size = new Size(correctWidth, barHeight);
                correctBar.Location = new Point(barLeft, barTop);
                correctBar.BackColor = Color.FromArgb(76, 175, 80);
                correctBar.BorderStyle = BorderStyle.FixedSingle;

                Panel wrongBar = new Panel();
                wrongBar.Size = new Size(wrongWidth, barHeight);
                wrongBar.Location = new Point(barLeft + correctWidth, barTop);
                wrongBar.BackColor = Color.FromArgb(244, 67, 54);
                wrongBar.BorderStyle = BorderStyle.FixedSingle;

                Panel skippedBar = new Panel();
                skippedBar.Size = new Size(skippedWidth, barHeight);
                skippedBar.Location = new Point(barLeft + correctWidth + wrongWidth, barTop);
                skippedBar.BackColor = skipped > 0 ? Color.FromArgb(255, 152, 0) : Color.LightGray;
                skippedBar.BorderStyle = BorderStyle.FixedSingle;

                int labelTop = barTop + barHeight + 10;
                int labelWidth = 100;

                Label lblCorrect = new Label();
                lblCorrect.Text = $"Correct: {correct}";
                lblCorrect.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblCorrect.ForeColor = Color.FromArgb(76, 175, 80);
                lblCorrect.Location = new Point(barLeft, labelTop);
                lblCorrect.Size = new Size(labelWidth, 20);
                lblCorrect.TextAlign = ContentAlignment.MiddleLeft;

                Label lblWrong = new Label();
                lblWrong.Text = $"Wrong: {wrong}";
                lblWrong.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblWrong.ForeColor = Color.FromArgb(244, 67, 54);
                lblWrong.Location = new Point(barLeft + correctWidth, labelTop);
                lblWrong.Size = new Size(labelWidth, 20);
                lblWrong.TextAlign = ContentAlignment.MiddleLeft;

                Label lblSkipped = new Label();
                lblSkipped.Text = $"Skipped: {skipped}";
                lblSkipped.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblSkipped.ForeColor = skipped > 0 ? Color.FromArgb(255, 152, 0) : Color.Gray;
                lblSkipped.Location = new Point(barLeft + correctWidth + wrongWidth, labelTop);
                lblSkipped.Size = new Size(labelWidth, 20);
                lblSkipped.TextAlign = ContentAlignment.MiddleLeft;

                breakdownPanel.Controls.Add(correctBar);
                breakdownPanel.Controls.Add(wrongBar);
                breakdownPanel.Controls.Add(skippedBar);
                breakdownPanel.Controls.Add(lblCorrect);
                breakdownPanel.Controls.Add(lblWrong);
                breakdownPanel.Controls.Add(lblSkipped);
            }

            breakdownPanel.Controls.Add(lblBreakdownTitle);

            Panel messagePanel = new Panel();
            messagePanel.Size = new Size(container.Width - 40, 100);
            messagePanel.Location = new Point(0, 370);
            messagePanel.BackColor = Color.White;

            Label lblMessage = new Label();
            lblMessage.Text = GetResultMessage();
            lblMessage.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblMessage.ForeColor = percentage >= 50 ? Color.Green : Color.Red;
            lblMessage.Location = new Point(0, 10);
            lblMessage.Size = new Size(messagePanel.Width, 30);
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;

            Label lblRating = new Label();
            lblRating.Text = $"Performance Rating: {GetPerformanceRating()}";
            lblRating.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblRating.ForeColor = GetPerformanceColor(percentage);
            lblRating.Location = new Point(0, 50);
            lblRating.Size = new Size(messagePanel.Width, 30);
            lblRating.TextAlign = ContentAlignment.MiddleCenter;

            messagePanel.Controls.Add(lblMessage);
            messagePanel.Controls.Add(lblRating);

            Panel buttonPanel = new Panel();
            buttonPanel.Size = new Size(container.Width - 40, 50);
            buttonPanel.Location = new Point(0, 480);
            buttonPanel.BackColor = Color.Transparent;

            Button btnPrint = new Button();
            btnPrint.Text = "🖨️ Print Results";
            btnPrint.Size = new Size(140, 40);
            btnPrint.Location = new Point((buttonPanel.Width - 300) / 2, 5);
            btnPrint.BackColor = Color.FromArgb(8, 51, 53);
            btnPrint.ForeColor = Color.White;
            btnPrint.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Click += (s, e) => PrintResults();

            Button btnExport = new Button();
            btnExport.Text = "📥 Save Results";
            btnExport.Size = new Size(140, 40);
            btnExport.Location = new Point(btnPrint.Right + 20, 5);
            btnExport.BackColor = Color.FromArgb(74, 20, 140);
            btnExport.ForeColor = Color.White;
            btnExport.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += (s, e) => ExportToText();

            buttonPanel.Controls.Add(btnPrint);
            buttonPanel.Controls.Add(btnExport);

            container.Controls.Add(topRow);
            container.Controls.Add(breakdownPanel);
            container.Controls.Add(messagePanel);
            container.Controls.Add(buttonPanel);

            summaryTab.Controls.Add(container);
        }

        private void AddStatRow(TableLayoutPanel table, int row, string label, string value, Color color)
        {
            Label lblName = new Label();
            lblName.Text = label;
            lblName.Font = new Font("Segoe UI", 10);
            lblName.ForeColor = Color.FromArgb(73, 80, 87);
            lblName.Dock = DockStyle.Fill;
            lblName.TextAlign = ContentAlignment.MiddleLeft;
            lblName.Padding = new Padding(5, 0, 0, 0);

            Label lblValue = new Label();
            lblValue.Text = value;
            lblValue.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblValue.ForeColor = color;
            lblValue.Dock = DockStyle.Fill;
            lblValue.TextAlign = ContentAlignment.MiddleRight;
            lblValue.Padding = new Padding(0, 0, 5, 0);

            table.Controls.Add(lblName, 0, row);
            table.Controls.Add(lblValue, 1, row);
        }

        private void LoadQuestions()
        {
            if (tabControl == null || tabControl.TabPages.Count < 2) return;

            TabPage questionsTab = tabControl.TabPages[1];
            questionsTab.Controls.Clear();

            Panel mainContainer = new Panel();
            mainContainer.Dock = DockStyle.Fill;
            mainContainer.BackColor = Color.White;
            mainContainer.Padding = new Padding(20);

            Label lblHeader = new Label();
            lblHeader.Text = "📝 Review Your Answers";
            lblHeader.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(8, 51, 53);
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Height = 40;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;

            Panel scrollPanel = new Panel();
            scrollPanel.Dock = DockStyle.Fill;
            scrollPanel.AutoScroll = true;
            scrollPanel.BackColor = Color.White;
            scrollPanel.Padding = new Padding(0, 10, 0, 20);

            FlowLayoutPanel flowPanel = new FlowLayoutPanel();
            flowPanel.FlowDirection = FlowDirection.TopDown;
            flowPanel.WrapContents = false;
            flowPanel.AutoSize = true;
            flowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowPanel.Dock = DockStyle.Top;
            flowPanel.Padding = new Padding(10);

            for (int i = 0; i < totalQuestions && i < questions.Count; i++)
            {
                Test question = questions.Get(i);
                Panel card = CreateQuestionCard(i, question);
                card.Margin = new Padding(0, 0, 0, 15);
                flowPanel.Controls.Add(card);
            }

            scrollPanel.Controls.Add(flowPanel);
            mainContainer.Controls.Add(scrollPanel);
            mainContainer.Controls.Add(lblHeader);
            questionsTab.Controls.Add(mainContainer);

            mainContainer.PerformLayout();
        }

        private Panel CreateQuestionCard(int index, Test question)
        {
            Panel card = new Panel();
            card.Size = new Size(980, 110);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Padding = new Padding(10);

            bool hasAnswer = userAnswers.ContainsKey(index);
            bool isCorrect = hasAnswer && (userAnswers[index] == question.CorrectAnswer);

            Panel statusBar = new Panel();
            statusBar.Size = new Size(8, 90);
            statusBar.Location = new Point(5, 10);
            statusBar.BackColor = hasAnswer ? (isCorrect ? Color.Green : Color.Red) : Color.Orange;

            Label lblNumber = new Label();
            lblNumber.Text = $"Question {index + 1}";
            lblNumber.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblNumber.ForeColor = Color.FromArgb(8, 51, 53);
            lblNumber.Location = new Point(25, 15);
            lblNumber.Size = new Size(120, 25);

            Label lblDifficulty = new Label();
            lblDifficulty.Text = $"Difficulty: {question.Difficulty}";
            lblDifficulty.Font = new Font("Segoe UI", 9);
            lblDifficulty.ForeColor = Color.FromArgb(108, 117, 125);
            lblDifficulty.Location = new Point(25, 45);
            lblDifficulty.Size = new Size(120, 25);

            TableLayoutPanel answerTable = new TableLayoutPanel();
            answerTable.Location = new Point(160, 10);
            answerTable.Size = new Size(350, 80);
            answerTable.ColumnCount = 2;
            answerTable.RowCount = 2;
            answerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            answerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            answerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            answerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            Label lblYourAnswerTitle = new Label();
            lblYourAnswerTitle.Text = "Your Answer:";
            lblYourAnswerTitle.Font = new Font("Segoe UI", 9);
            lblYourAnswerTitle.ForeColor = Color.Gray;
            lblYourAnswerTitle.Dock = DockStyle.Fill;
            lblYourAnswerTitle.TextAlign = ContentAlignment.MiddleLeft;

            Label lblYourAnswer = new Label();
            lblYourAnswer.Text = hasAnswer ? userAnswers[index].ToString() : "Skipped";
            lblYourAnswer.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblYourAnswer.ForeColor = hasAnswer ? (isCorrect ? Color.Green : Color.Red) : Color.Orange;
            lblYourAnswer.Dock = DockStyle.Fill;
            lblYourAnswer.TextAlign = ContentAlignment.MiddleLeft;

            Label lblCorrectAnswerTitle = new Label();
            lblCorrectAnswerTitle.Text = "Correct Answer:";
            lblCorrectAnswerTitle.Font = new Font("Segoe UI", 9);
            lblCorrectAnswerTitle.ForeColor = Color.Gray;
            lblCorrectAnswerTitle.Dock = DockStyle.Fill;
            lblCorrectAnswerTitle.TextAlign = ContentAlignment.MiddleLeft;

            Label lblCorrectAnswer = new Label();
            lblCorrectAnswer.Text = question.CorrectAnswer.ToString();
            lblCorrectAnswer.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblCorrectAnswer.ForeColor = Color.Green;
            lblCorrectAnswer.Dock = DockStyle.Fill;
            lblCorrectAnswer.TextAlign = ContentAlignment.MiddleLeft;

            answerTable.Controls.Add(lblYourAnswerTitle, 0, 0);
            answerTable.Controls.Add(lblYourAnswer, 1, 0);
            answerTable.Controls.Add(lblCorrectAnswerTitle, 0, 1);
            answerTable.Controls.Add(lblCorrectAnswer, 1, 1);

            Label lblResult = new Label();
            lblResult.Text = hasAnswer ? (isCorrect ? "✓ CORRECT" : "✗ WRONG") : "⏭ SKIPPED";
            lblResult.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblResult.ForeColor = hasAnswer ? (isCorrect ? Color.Green : Color.Red) : Color.Orange;
            lblResult.Location = new Point(520, 30);
            lblResult.Size = new Size(120, 40);
            lblResult.TextAlign = ContentAlignment.MiddleCenter;

            Button btnDetails = new Button();
            btnDetails.Text = "View Details";
            btnDetails.Size = new Size(100, 35);
            btnDetails.Location = new Point(660, 30); 
            btnDetails.BackColor = Color.FromArgb(8, 51, 53);
            btnDetails.ForeColor = Color.White;
            btnDetails.FlatStyle = FlatStyle.Flat;
            btnDetails.FlatAppearance.BorderSize = 0;
            btnDetails.Font = new Font("Segoe UI", 9);
            btnDetails.Tag = index;
            btnDetails.Click += (s, e) => ShowQuestionDetails((int)btnDetails.Tag);

            card.Controls.Add(statusBar);
            card.Controls.Add(lblNumber);
            card.Controls.Add(lblDifficulty);
            card.Controls.Add(answerTable);
            card.Controls.Add(lblResult);
            card.Controls.Add(btnDetails);

            return card;
        }
        private void ShowQuestionDetails(int index)
        {
            if (index >= questions.Count) return;

            Test q = questions.Get(index);
            char userAnswer = userAnswers.ContainsKey(index) ? userAnswers[index] : '\0';
            bool isCorrect = (userAnswer == q.CorrectAnswer);

            Form details = new Form();
            details.Size = new Size(600, 500); 
            details.StartPosition = FormStartPosition.CenterParent;
            details.Text = $"Question {index + 1} Details";
            details.BackColor = Color.White;
            details.FormBorderStyle = FormBorderStyle.FixedDialog;
            details.MaximizeBox = false;
            details.MinimizeBox = false;

            Panel mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Padding = new Padding(20);
            mainPanel.AutoScroll = true;

            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 60;
            header.BackColor = isCorrect ? Color.FromArgb(220, 255, 220) : Color.FromArgb(255, 220, 220);
            header.Padding = new Padding(20);

            Label lblHeader = new Label();
            lblHeader.Text = $"Question {index + 1} - {(isCorrect ? "Correct ✓" : "Wrong ✗")}";
            lblHeader.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblHeader.ForeColor = isCorrect ? Color.Green : Color.Red;
            lblHeader.Dock = DockStyle.Fill;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;

            header.Controls.Add(lblHeader);

            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(0, 20, 0, 20);
            content.AutoScroll = true;

            Label lblQuestionTitle = new Label();
            lblQuestionTitle.Text = "Question:";
            lblQuestionTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblQuestionTitle.ForeColor = Color.FromArgb(8, 51, 53);
            lblQuestionTitle.Location = new Point(0, 0);
            lblQuestionTitle.Size = new Size(100, 25);

            TextBox txtQuestion = new TextBox();
            txtQuestion.Text = q.Question;
            txtQuestion.Multiline = true;
            txtQuestion.ReadOnly = true;
            txtQuestion.BorderStyle = BorderStyle.FixedSingle;
            txtQuestion.BackColor = Color.FromArgb(248, 249, 250);
            txtQuestion.Font = new Font("Segoe UI", 10);
            txtQuestion.Location = new Point(0, 30);
            txtQuestion.Size = new Size(520, 80);
            txtQuestion.ScrollBars = ScrollBars.Vertical;

            Label lblOptionsTitle = new Label();
            lblOptionsTitle.Text = "Options:";
            lblOptionsTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblOptionsTitle.ForeColor = Color.FromArgb(8, 51, 53);
            lblOptionsTitle.Location = new Point(0, 120);
            lblOptionsTitle.Size = new Size(100, 25);

            string[] options = { $"A) {q.OptionA}", $"B) {q.OptionB}", $"C) {q.OptionC}", $"D) {q.OptionD}" };
            char[] letters = { 'A', 'B', 'C', 'D' };

            int optionTop = 150;
            for (int i = 0; i < 4; i++)
            {
                Panel optionPanel = new Panel();
                optionPanel.Size = new Size(520, 35);
                optionPanel.Location = new Point(0, optionTop);
                optionPanel.BorderStyle = BorderStyle.FixedSingle;
                optionPanel.Padding = new Padding(10);

                Label lblOption = new Label();
                lblOption.Text = options[i];
                lblOption.Font = new Font("Segoe UI", 9);
                lblOption.Dock = DockStyle.Fill;
                lblOption.TextAlign = ContentAlignment.MiddleLeft;

                if (letters[i] == q.CorrectAnswer)
                {
                    optionPanel.BackColor = Color.FromArgb(220, 255, 220);
                    lblOption.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    lblOption.ForeColor = Color.Green;
                    lblOption.Text = $"✓ {options[i]} (Correct Answer)";
                }

                if (userAnswer != '\0' && letters[i] == userAnswer && letters[i] != q.CorrectAnswer)
                {
                    optionPanel.BackColor = Color.FromArgb(255, 220, 220);
                    lblOption.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    lblOption.ForeColor = Color.Red;
                    lblOption.Text = $"✗ {options[i]} (Your Answer)";
                }

                if (userAnswer != '\0' && letters[i] == userAnswer && letters[i] == q.CorrectAnswer)
                {
                    lblOption.Text = $"✓ {options[i]} (Correct & Your Answer)";
                }

                optionPanel.Controls.Add(lblOption);
                content.Controls.Add(optionPanel);
                optionTop += 40;
            }

            Panel summaryPanel = new Panel();
            summaryPanel.Size = new Size(520, 80);
            summaryPanel.Location = new Point(0, optionTop + 10);
            summaryPanel.BorderStyle = BorderStyle.FixedSingle;
            summaryPanel.Padding = new Padding(10);

            Label lblSummary = new Label();
            lblSummary.Text = $"📊 Summary:\n" +
                             $"• Difficulty: {q.Difficulty}\n" +
                             $"• Correct Answer: {q.CorrectAnswer}\n" +
                             $"• Your Answer: {(userAnswer != '\0' ? userAnswer.ToString() : "Skipped")}\n" +
                             $"• Result: {(isCorrect ? "Correct ✓" : userAnswer == '\0' ? "Skipped ⏭" : "Wrong ✗")}";
            lblSummary.Font = new Font("Segoe UI", 9);
            lblSummary.Dock = DockStyle.Fill;

            summaryPanel.Controls.Add(lblSummary);
            content.Controls.Add(summaryPanel);

            content.Controls.Add(lblQuestionTitle);
            content.Controls.Add(txtQuestion);
            content.Controls.Add(lblOptionsTitle);

            Button btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Size = new Size(100, 35);
            btnClose.Location = new Point(210, optionTop + 100);
            btnClose.BackColor = Color.FromArgb(108, 117, 125);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => details.Close();

            content.Controls.Add(btnClose);

            mainPanel.Controls.Add(content);

            details.Controls.Add(mainPanel);
            details.Controls.Add(header);
            details.ShowDialog();
        }

        private void LoadAnalysis()
        {
            if (tabControl == null || tabControl.TabPages.Count < 3) return;

            TabPage analysisTab = tabControl.TabPages[2];
            analysisTab.Controls.Clear();

            Panel mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = Color.White;
            mainPanel.Padding = new Padding(20);
            mainPanel.AutoScroll = true;
            mainPanel.AutoScrollMinSize = new Size(0, 500); 

            Label lblTitle = new Label();
            lblTitle.Text = "Performance Analysis";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(8, 51, 53);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(400, 30);

            int easyCorrect = 0, mediumCorrect = 0, hardCorrect = 0;
            int easyTotal = 0, mediumTotal = 0, hardTotal = 0;

            for (int i = 0; i < totalQuestions && i < questions.Count; i++)
            {
                Test q = questions.Get(i);
                bool correct = userAnswers.ContainsKey(i) && (userAnswers[i] == q.CorrectAnswer);

                switch (q.Difficulty.ToLower())
                {
                    case "easy":
                        easyTotal++;
                        if (correct) easyCorrect++;
                        break;
                    case "medium":
                        mediumTotal++;
                        if (correct) mediumCorrect++;
                        break;
                    case "hard":
                        hardTotal++;
                        if (correct) hardCorrect++;
                        break;
                }
            }

            TableLayoutPanel analysisTable = new TableLayoutPanel();
            analysisTable.Location = new Point(20, 70);
            analysisTable.Size = new Size(980, 200); 
            analysisTable.ColumnCount = 4;
            analysisTable.RowCount = 4;
            analysisTable.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;

            analysisTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            analysisTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            analysisTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            analysisTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

      
            analysisTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F)); 
            analysisTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F)); 
            analysisTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F)); 
            analysisTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F)); 

            AddTableHeader(analysisTable, 0, 0, "Difficulty Level");
            AddTableHeader(analysisTable, 1, 0, "Correct Answers");
            AddTableHeader(analysisTable, 2, 0, "Total Questions");
            AddTableHeader(analysisTable, 3, 0, "Percentage");

            AddDifficultyRow(analysisTable, 1, "Easy 🟢", easyCorrect, easyTotal);
            AddDifficultyRow(analysisTable, 2, "Medium 🟡", mediumCorrect, mediumTotal);
            AddDifficultyRow(analysisTable, 3, "Hard 🔴", hardCorrect, hardTotal);

            TextBox txtRecommend = new TextBox();
            txtRecommend.Text = GetRecommendations(easyCorrect, easyTotal, mediumCorrect, mediumTotal, hardCorrect, hardTotal);
            txtRecommend.Multiline = true;
            txtRecommend.ReadOnly = true;
            txtRecommend.BorderStyle = BorderStyle.FixedSingle;
            txtRecommend.BackColor = Color.FromArgb(248, 249, 250);
            txtRecommend.Font = new Font("Segoe UI", 10);
            txtRecommend.Location = new Point(20, 290);
            txtRecommend.Size = new Size(980, 120);
            txtRecommend.ScrollBars = ScrollBars.Vertical;

            Button btnRetake = new Button();
            btnRetake.Text = "🔄 Retake Test";
            btnRetake.Size = new Size(150, 40);
            btnRetake.Location = new Point(435, 430); 
            btnRetake.BackColor = Color.FromArgb(8, 51, 53);
            btnRetake.ForeColor = Color.White;
            btnRetake.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRetake.FlatStyle = FlatStyle.Flat;
            btnRetake.FlatAppearance.BorderSize = 0;
            btnRetake.Click += (s, e) => RetakeTest();

            mainPanel.Controls.Add(lblTitle);
            mainPanel.Controls.Add(analysisTable);
            mainPanel.Controls.Add(txtRecommend);
            mainPanel.Controls.Add(btnRetake);
            analysisTab.Controls.Add(mainPanel);
        }

        private void AddTableHeader(TableLayoutPanel table, int col, int row, string text)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(8, 51, 53);
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.BackColor = Color.FromArgb(240, 240, 240);
            lbl.Padding = new Padding(10);

            table.Controls.Add(lbl, col, row);
        }

        private void AddDifficultyRow(TableLayoutPanel table, int row, string difficulty, int correct, int total)
        {
            Label lblDiff = new Label();
            lblDiff.Text = difficulty;
            lblDiff.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblDiff.Dock = DockStyle.Fill;
            lblDiff.TextAlign = ContentAlignment.MiddleCenter;
            lblDiff.Padding = new Padding(10);

            Label lblCorrect = new Label();
            lblCorrect.Text = correct.ToString();
            lblCorrect.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblCorrect.Dock = DockStyle.Fill;
            lblCorrect.TextAlign = ContentAlignment.MiddleCenter;
            lblCorrect.ForeColor = Color.Green;

            Label lblTotal = new Label();
            lblTotal.Text = total.ToString();
            lblTotal.Font = new Font("Segoe UI", 10);
            lblTotal.Dock = DockStyle.Fill;
            lblTotal.TextAlign = ContentAlignment.MiddleCenter;

            float percent = total > 0 ? (correct * 100.0f / total) : 0;
            Label lblPercent = new Label();
            lblPercent.Text = $"{percent:F1}%";
            lblPercent.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblPercent.Dock = DockStyle.Fill;
            lblPercent.TextAlign = ContentAlignment.MiddleCenter;
            lblPercent.ForeColor = GetPercentColor(percent);

            table.Controls.Add(lblDiff, 0, row);
            table.Controls.Add(lblCorrect, 1, row);
            table.Controls.Add(lblTotal, 2, row);
            table.Controls.Add(lblPercent, 3, row);
        }

        private void PrintResults()
        {
            MessageBox.Show(
                          "This would typically use PrintDocument class to print the results.",
                          "Print Results",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ExportToText()
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Text Files (*.txt)|*.txt";
            saveDialog.FileName = $"TestResults_{dataStructureName}_{DateTime.Now:yyyyMMdd}.txt";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string resultText = GenerateResultText();
                    System.IO.File.WriteAllText(saveDialog.FileName, resultText);
                    MessageBox.Show("Results exported successfully!", "Export Complete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting results: {ex.Message}", "Export Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string GenerateResultText()
        {
            int correct = score;
            int skipped = CalculateSkipped();
            int wrong = totalQuestions - correct - skipped;

            string resultText = $"TEST RESULTS REPORT\n";
            resultText += $"====================\n\n";
            resultText += $"Data Structure: {dataStructureName}\n";
            resultText += $"Test Date: {DateTime.Now:yyyy-MM-dd HH:mm}\n\n";
            resultText += $"SCORE SUMMARY\n";
            resultText += $"-------------\n";
            resultText += $"Total Questions: {totalQuestions}\n";
            resultText += $"Correct Answers: {correct} ({percentage:F1}%)\n";
            resultText += $"Wrong Answers: {wrong}\n";
            resultText += $"Skipped: {skipped}\n";
            resultText += $"Time Taken: {timeTaken.Minutes}m {timeTaken.Seconds}s\n";
            resultText += $"Status: {status}\n";
            resultText += $"Performance Rating: {GetPerformanceRating()}\n\n";
            resultText += $"DETAILED ANSWERS\n";
            resultText += $"----------------\n";

            for (int i = 0; i < totalQuestions && i < questions.Count; i++)
            {
                Test q = questions.Get(i);
                char userAnswer = userAnswers.ContainsKey(i) ? userAnswers[i] : ' ';
                resultText += $"\nQuestion {i + 1}:\n";
                resultText += $"  Question: {q.Question}\n";
                resultText += $"  Your Answer: {(userAnswer != ' ' ? userAnswer.ToString() : "Skipped")}\n";
                resultText += $"  Correct Answer: {q.CorrectAnswer}\n";
                resultText += $"  Difficulty: {q.Difficulty}\n";
            }

            return resultText;
        }

        private void RetakeTest()
        {
            var result = MessageBox.Show("Do you want to retake this test?\n" +
                                       "Your current results will be saved.",
                                       "Retake Test",
                                       MessageBoxButtons.YesNo,
                                       MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide();
                TestForm testForm = new TestForm(studentId, dsId);
                testForm.ShowDialog();
              
            }
        }


        private void btnBack_Click(object sender, EventArgs e)
        {
            GoBackToUserMenu();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            GoBackToUserMenu();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            GoBackToUserMenu();
        }

    }
}