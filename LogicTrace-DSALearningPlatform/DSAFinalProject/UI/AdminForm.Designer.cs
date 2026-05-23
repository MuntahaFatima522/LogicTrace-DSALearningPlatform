using System.Drawing;
using System.Windows.Forms;

namespace DSAFinalProject.UI
{
    partial class AdminForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminForm));
            this.label5 = new System.Windows.Forms.Label();
            this.labelBack = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.panelRight = new System.Windows.Forms.Panel();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.RatingBtn = new System.Windows.Forms.Button();
            this.RankingBtn = new System.Windows.Forms.Button();
            this.DashboardBtn = new System.Windows.Forms.Button();
            this.ProgressBtn = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.label5.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(33, 5);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 30);
            this.label5.TabIndex = 47;
            this.label5.Text = "Admin";
            // 
            // labelBack
            // 
            this.labelBack.AutoSize = true;
            this.labelBack.BackColor = System.Drawing.Color.White;
            this.labelBack.Font = new System.Drawing.Font("Segoe UI Black", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBack.ForeColor = System.Drawing.Color.Black;
            this.labelBack.Location = new System.Drawing.Point(3, 1);
            this.labelBack.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelBack.Name = "labelBack";
            this.labelBack.Size = new System.Drawing.Size(45, 41);
            this.labelBack.TabIndex = 31;
            this.labelBack.Text = "◀";
            this.labelBack.Click += new System.EventHandler(this.labelBack_Click_1);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelHeader.Controls.Add(this.label5);
            this.panelHeader.Location = new System.Drawing.Point(47, 1);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(2);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(987, 40);
            this.panelHeader.TabIndex = 30;
            // 
            // panelRight
            // 
            this.panelRight.AutoScroll = true;
            this.panelRight.BackColor = System.Drawing.SystemColors.Control;
            this.panelRight.Location = new System.Drawing.Point(300, 42);
            this.panelRight.Margin = new System.Windows.Forms.Padding(2);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(732, 568);
            this.panelRight.TabIndex = 33;
            // 
            // panelLeft
            // 
            this.panelLeft.AutoScroll = true;
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelLeft.Controls.Add(this.RatingBtn);
            this.panelLeft.Controls.Add(this.RankingBtn);
            this.panelLeft.Controls.Add(this.DashboardBtn);
            this.panelLeft.Controls.Add(this.ProgressBtn);
            this.panelLeft.Location = new System.Drawing.Point(1, 42);
            this.panelLeft.Margin = new System.Windows.Forms.Padding(2);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(297, 568);
            this.panelLeft.TabIndex = 32;
            this.panelLeft.Paint += new System.Windows.Forms.PaintEventHandler(this.panelLeft_Paint);
            // 
            // RatingBtn
            // 
            this.RatingBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.RatingBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RatingBtn.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.RatingBtn.ForeColor = System.Drawing.Color.White;
            this.RatingBtn.Location = new System.Drawing.Point(10, 281);
            this.RatingBtn.Margin = new System.Windows.Forms.Padding(2);
            this.RatingBtn.Name = "RatingBtn";
            this.RatingBtn.Size = new System.Drawing.Size(278, 41);
            this.RatingBtn.TabIndex = 57;
            this.RatingBtn.Text = "💬 Feedback and Rating";
            this.RatingBtn.UseVisualStyleBackColor = false;
            // 
            // RankingBtn
            // 
            this.RankingBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.RankingBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RankingBtn.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.RankingBtn.ForeColor = System.Drawing.Color.White;
            this.RankingBtn.Location = new System.Drawing.Point(10, 206);
            this.RankingBtn.Margin = new System.Windows.Forms.Padding(2);
            this.RankingBtn.Name = "RankingBtn";
            this.RankingBtn.Size = new System.Drawing.Size(278, 41);
            this.RankingBtn.TabIndex = 54;
            this.RankingBtn.Text = "🏆 Ranking and Leaderboard";
            this.RankingBtn.UseVisualStyleBackColor = false;
            // 
            // DashboardBtn
            // 
            this.DashboardBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.DashboardBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DashboardBtn.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.DashboardBtn.ForeColor = System.Drawing.Color.White;
            this.DashboardBtn.Location = new System.Drawing.Point(10, 57);
            this.DashboardBtn.Margin = new System.Windows.Forms.Padding(2);
            this.DashboardBtn.Name = "DashboardBtn";
            this.DashboardBtn.Size = new System.Drawing.Size(278, 41);
            this.DashboardBtn.TabIndex = 53;
            this.DashboardBtn.Text = "📊 Dashboard";
            this.DashboardBtn.UseVisualStyleBackColor = false;
            this.DashboardBtn.Click += new System.EventHandler(this.DashboardBtn_Click);
            // 
            // ProgressBtn
            // 
            this.ProgressBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.ProgressBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ProgressBtn.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.ProgressBtn.ForeColor = System.Drawing.Color.White;
            this.ProgressBtn.Location = new System.Drawing.Point(9, 131);
            this.ProgressBtn.Margin = new System.Windows.Forms.Padding(2);
            this.ProgressBtn.Name = "ProgressBtn";
            this.ProgressBtn.Size = new System.Drawing.Size(279, 41);
            this.ProgressBtn.TabIndex = 52;
            this.ProgressBtn.Text = "⏳ Users Progress";
            this.ProgressBtn.UseVisualStyleBackColor = false;
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1034, 611);
            this.Controls.Add(this.labelBack);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(1050, 650);
            this.MinimumSize = new System.Drawing.Size(1050, 650);
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminFeedbackForm";
            this.Load += new System.EventHandler(this.AdminFeedbackForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label labelBack;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Button DashboardBtn;
        private System.Windows.Forms.Button ProgressBtn;
        private System.Windows.Forms.Button RankingBtn;
        private System.Windows.Forms.Button RatingBtn;
    }
}