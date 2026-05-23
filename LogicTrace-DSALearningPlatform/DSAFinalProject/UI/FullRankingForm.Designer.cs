namespace DSAFinalProject.UI
{
    partial class FullRankingForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTotalRanked;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.Label lblTotalText;
        private System.Windows.Forms.Panel panelTopProgress;
        private System.Windows.Forms.Panel panelAvgCompleted;
        private System.Windows.Forms.Label lblAvgCompletedValue;
        private System.Windows.Forms.Label lblAvgCompletedText;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FullRankingForm));
            this.labelBack = new System.Windows.Forms.Label();
            this.panelAvgCompleted = new System.Windows.Forms.Panel();
            this.lblAvgCompletedValue = new System.Windows.Forms.Label();
            this.lblAvgCompletedText = new System.Windows.Forms.Label();
            this.panelTopProgress = new System.Windows.Forms.Panel();
            this.labeltpv = new System.Windows.Forms.Label();
            this.labeltbt = new System.Windows.Forms.Label();
            this.panelTotalRanked = new System.Windows.Forms.Panel();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.lblTotalText = new System.Windows.Forms.Label();
            this.dgvRankings = new System.Windows.Forms.DataGridView();
            this.panelTop3 = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panelRight = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.panelAvgCompleted.SuspendLayout();
            this.panelTopProgress.SuspendLayout();
            this.panelTotalRanked.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRankings)).BeginInit();
            this.panelRight.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelBack
            // 
            this.labelBack.AutoSize = true;
            this.labelBack.BackColor = System.Drawing.Color.White;
            this.labelBack.Font = new System.Drawing.Font("Segoe UI Black", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBack.ForeColor = System.Drawing.Color.Black;
            this.labelBack.Location = new System.Drawing.Point(1, 0);
            this.labelBack.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelBack.Name = "labelBack";
            this.labelBack.Size = new System.Drawing.Size(45, 41);
            this.labelBack.TabIndex = 26;
            this.labelBack.Text = "◀";
            this.labelBack.Click += new System.EventHandler(this.labelBack_Click);
            // 
            // panelAvgCompleted
            // 
            this.panelAvgCompleted.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(225)))));
            this.panelAvgCompleted.Controls.Add(this.lblAvgCompletedValue);
            this.panelAvgCompleted.Controls.Add(this.lblAvgCompletedText);
            this.panelAvgCompleted.Location = new System.Drawing.Point(27, 240);
            this.panelAvgCompleted.Margin = new System.Windows.Forms.Padding(4);
            this.panelAvgCompleted.Name = "panelAvgCompleted";
            this.panelAvgCompleted.Size = new System.Drawing.Size(280, 100);
            this.panelAvgCompleted.TabIndex = 6;
            this.panelAvgCompleted.Paint += new System.Windows.Forms.PaintEventHandler(this.panelAvgCompleted_Paint);
            // 
            // lblAvgCompletedValue
            // 
            this.lblAvgCompletedValue.AutoSize = true;
            this.lblAvgCompletedValue.BackColor = System.Drawing.Color.Transparent;
            this.lblAvgCompletedValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblAvgCompletedValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.lblAvgCompletedValue.Location = new System.Drawing.Point(15, 20);
            this.lblAvgCompletedValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAvgCompletedValue.Name = "lblAvgCompletedValue";
            this.lblAvgCompletedValue.Size = new System.Drawing.Size(65, 45);
            this.lblAvgCompletedValue.TabIndex = 0;
            this.lblAvgCompletedValue.Text = "1.3";
            // 
            // lblAvgCompletedText
            // 
            this.lblAvgCompletedText.AutoSize = true;
            this.lblAvgCompletedText.BackColor = System.Drawing.Color.Transparent;
            this.lblAvgCompletedText.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAvgCompletedText.ForeColor = System.Drawing.Color.Black;
            this.lblAvgCompletedText.Location = new System.Drawing.Point(20, 70);
            this.lblAvgCompletedText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAvgCompletedText.Name = "lblAvgCompletedText";
            this.lblAvgCompletedText.Size = new System.Drawing.Size(125, 19);
            this.lblAvgCompletedText.TabIndex = 1;
            this.lblAvgCompletedText.Text = "Avg Completed DS";
            // 
            // panelTopProgress
            // 
            this.panelTopProgress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(255)))), ((int)(((byte)(240)))));
            this.panelTopProgress.Controls.Add(this.labeltpv);
            this.panelTopProgress.Controls.Add(this.labeltbt);
            this.panelTopProgress.Location = new System.Drawing.Point(27, 130);
            this.panelTopProgress.Margin = new System.Windows.Forms.Padding(4);
            this.panelTopProgress.Name = "panelTopProgress";
            this.panelTopProgress.Size = new System.Drawing.Size(280, 100);
            this.panelTopProgress.TabIndex = 5;
            this.panelTopProgress.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTopProgress_Paint);
            // 
            // labeltpv
            // 
            this.labeltpv.AutoSize = true;
            this.labeltpv.BackColor = System.Drawing.Color.Transparent;
            this.labeltpv.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.labeltpv.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.labeltpv.Location = new System.Drawing.Point(15, 15);
            this.labeltpv.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labeltpv.Name = "labeltpv";
            this.labeltpv.Size = new System.Drawing.Size(111, 45);
            this.labeltpv.TabIndex = 2;
            this.labeltpv.Text = "93.3%";
            // 
            // labeltbt
            // 
            this.labeltbt.AutoSize = true;
            this.labeltbt.BackColor = System.Drawing.Color.Transparent;
            this.labeltbt.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labeltbt.ForeColor = System.Drawing.Color.Black;
            this.labeltbt.Location = new System.Drawing.Point(20, 65);
            this.labeltbt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labeltbt.Name = "labeltbt";
            this.labeltbt.Size = new System.Drawing.Size(88, 19);
            this.labeltbt.TabIndex = 3;
            this.labeltbt.Text = "Top Progress";
            // 
            // panelTotalRanked
            // 
            this.panelTotalRanked.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(247)))), ((int)(((byte)(255)))));
            this.panelTotalRanked.Controls.Add(this.lblTotalCount);
            this.panelTotalRanked.Controls.Add(this.lblTotalText);
            this.panelTotalRanked.Location = new System.Drawing.Point(27, 350);
            this.panelTotalRanked.Margin = new System.Windows.Forms.Padding(4);
            this.panelTotalRanked.Name = "panelTotalRanked";
            this.panelTotalRanked.Size = new System.Drawing.Size(280, 100);
            this.panelTotalRanked.TabIndex = 4;
            this.panelTotalRanked.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTotalRanked_Paint);
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.AutoSize = true;
            this.lblTotalCount.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalCount.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalCount.ForeColor = System.Drawing.Color.Black;
            this.lblTotalCount.Location = new System.Drawing.Point(15, 20);
            this.lblTotalCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(38, 45);
            this.lblTotalCount.TabIndex = 0;
            this.lblTotalCount.Text = "3";
            // 
            // lblTotalText
            // 
            this.lblTotalText.AutoSize = true;
            this.lblTotalText.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalText.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTotalText.ForeColor = System.Drawing.Color.Black;
            this.lblTotalText.Location = new System.Drawing.Point(20, 70);
            this.lblTotalText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalText.Name = "lblTotalText";
            this.lblTotalText.Size = new System.Drawing.Size(87, 19);
            this.lblTotalText.TabIndex = 1;
            this.lblTotalText.Text = "Total Ranked";
            // 
            // dgvRankings
            // 
            this.dgvRankings.AllowUserToAddRows = false;
            this.dgvRankings.AllowUserToDeleteRows = false;
            this.dgvRankings.AllowUserToResizeRows = false;
            this.dgvRankings.BackgroundColor = System.Drawing.Color.White;
            this.dgvRankings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRankings.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRankings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRankings.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.dgvRankings.Location = new System.Drawing.Point(345, 271);
            this.dgvRankings.Margin = new System.Windows.Forms.Padding(4);
            this.dgvRankings.MultiSelect = false;
            this.dgvRankings.Name = "dgvRankings";
            this.dgvRankings.ReadOnly = true;
            this.dgvRankings.RowHeadersVisible = false;
            this.dgvRankings.RowHeadersWidth = 51;
            this.dgvRankings.RowTemplate.Height = 45;
            this.dgvRankings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRankings.Size = new System.Drawing.Size(676, 285);
            this.dgvRankings.TabIndex = 0;
            // 
            // panelTop3
            // 
            this.panelTop3.BackColor = System.Drawing.Color.Transparent;
            this.panelTop3.Location = new System.Drawing.Point(361, 103);
            this.panelTop3.Name = "panelTop3";
            this.panelTop3.Size = new System.Drawing.Size(650, 150);
            this.panelTop3.TabIndex = 3;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.flowLayoutPanel1.Location = new System.Drawing.Point(334, -1);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(700, 40);
            this.flowLayoutPanel1.TabIndex = 60;
            this.flowLayoutPanel1.WrapContents = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.label7.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(924, 2);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(48, 32);
            this.label7.TabIndex = 64;
            this.label7.Text = "🏆";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.label8.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(986, 1);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(48, 32);
            this.label8.TabIndex = 62;
            this.label8.Text = "👤";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.label4.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(967, -6);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(30, 45);
            this.label4.TabIndex = 65;
            this.label4.Text = "|";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(854, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 32);
            this.label1.TabIndex = 67;
            this.label1.Text = "💬";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.label2.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(899, -6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(30, 45);
            this.label2.TabIndex = 68;
            this.label2.Text = "|";
            // 
            // panelRight
            // 
            this.panelRight.BackColor = System.Drawing.SystemColors.Control;
            this.panelRight.Controls.Add(this.button1);
            this.panelRight.Controls.Add(this.panel1);
            this.panelRight.Controls.Add(this.label12);
            this.panelRight.Controls.Add(this.label2);
            this.panelRight.Controls.Add(this.label1);
            this.panelRight.Controls.Add(this.label4);
            this.panelRight.Controls.Add(this.label8);
            this.panelRight.Controls.Add(this.label7);
            this.panelRight.Controls.Add(this.panelTop3);
            this.panelRight.Controls.Add(this.dgvRankings);
            this.panelRight.Controls.Add(this.flowLayoutPanel1);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(0, 0);
            this.panelRight.Margin = new System.Windows.Forms.Padding(4);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(1034, 611);
            this.panelRight.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.button1.FlatAppearance.BorderSize = 2;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(901, 563);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(120, 40);
            this.button1.TabIndex = 71;
            this.button1.Text = "🔄 Refresh";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panel1.Controls.Add(this.labelBack);
            this.panel1.Controls.Add(this.panelTopProgress);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.panelTotalRanked);
            this.panel1.Controls.Add(this.panelAvgCompleted);
            this.panel1.Location = new System.Drawing.Point(-1, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(337, 621);
            this.panel1.TabIndex = 70;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.label13.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.Location = new System.Drawing.Point(60, 7);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(121, 30);
            this.label13.TabIndex = 45;
            this.label13.Text = "UserName";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.label12.Location = new System.Drawing.Point(519, 51);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(342, 45);
            this.label12.TabIndex = 69;
            this.label12.Text = "Ranking Leaderboard";
            // 
            // FullRankingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1034, 611);
            this.Controls.Add(this.panelRight);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1050, 650);
            this.Name = "FullRankingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ranking Leaderboard";
            this.Load += new System.EventHandler(this.FullRankingForm_Load);
            this.Resize += new System.EventHandler(this.FullRankingForm_Resize);
            this.panelAvgCompleted.ResumeLayout(false);
            this.panelAvgCompleted.PerformLayout();
            this.panelTopProgress.ResumeLayout(false);
            this.panelTopProgress.PerformLayout();
            this.panelTotalRanked.ResumeLayout(false);
            this.panelTotalRanked.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRankings)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }
        private System.Windows.Forms.DataGridView dgvRankings;
        private System.Windows.Forms.Panel panelTop3;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label labelBack;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label labeltpv;
        private System.Windows.Forms.Label labeltbt;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
    }
}