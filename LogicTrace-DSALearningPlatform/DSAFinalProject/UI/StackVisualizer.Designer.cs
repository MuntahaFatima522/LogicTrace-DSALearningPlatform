using System.Drawing;
using System.Windows.Forms;

namespace DSAFinalProject.UI
{
    partial class StackVisualizer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StackVisualizer));
            this.panelRight = new System.Windows.Forms.Panel();
            this.labelVisual = new System.Windows.Forms.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.btnRedo = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.labelCounter = new System.Windows.Forms.Label();
            this.labelOperations = new System.Windows.Forms.Label();
            this.labelStackValue = new System.Windows.Forms.Label();
            this.numericStackValue = new System.Windows.Forms.NumericUpDown();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnPeek = new System.Windows.Forms.Button();
            this.btnClearStack = new System.Windows.Forms.Button();
            this.btnCreateStack = new System.Windows.Forms.Button();
            this.btnCount = new System.Windows.Forms.Button();
            this.btnPush = new System.Windows.Forms.Button();
            this.btnReverse = new System.Windows.Forms.Button();
            this.btnSortDesc = new System.Windows.Forms.Button();
            this.btnSortAsc = new System.Windows.Forms.Button();
            this.btnFindMax = new System.Windows.Forms.Button();
            this.btnFindMin = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnPop = new System.Windows.Forms.Button();
            this.labelBack = new System.Windows.Forms.Label();
            this.labelUserName = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.panelRight.SuspendLayout();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericStackValue)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelRight
            // 
            this.panelRight.AutoScroll = true;
            this.panelRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelRight.Controls.Add(this.labelVisual);
            this.panelRight.Location = new System.Drawing.Point(289, 38);
            this.panelRight.Margin = new System.Windows.Forms.Padding(2);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(742, 537);
            this.panelRight.TabIndex = 0;
            // 
            // labelVisual
            // 
            this.labelVisual.AutoSize = true;
            this.labelVisual.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelVisual.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.labelVisual.Location = new System.Drawing.Point(8, 8);
            this.labelVisual.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelVisual.Name = "labelVisual";
            this.labelVisual.Size = new System.Drawing.Size(268, 46);
            this.labelVisual.TabIndex = 0;
            this.labelVisual.Text = "Stack Visualizer";
            // 
            // panelLeft
            // 
            this.panelLeft.AutoScroll = true;
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelLeft.Controls.Add(this.btnRedo);
            this.panelLeft.Controls.Add(this.btnUndo);
            this.panelLeft.Controls.Add(this.labelCounter);
            this.panelLeft.Controls.Add(this.labelOperations);
            this.panelLeft.Controls.Add(this.labelStackValue);
            this.panelLeft.Controls.Add(this.numericStackValue);
            this.panelLeft.Controls.Add(this.panelButtons);
            this.panelLeft.Location = new System.Drawing.Point(0, 42);
            this.panelLeft.Margin = new System.Windows.Forms.Padding(2);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(287, 568);
            this.panelLeft.TabIndex = 1;
            // 
            // btnRedo
            // 
            this.btnRedo.BackColor = System.Drawing.Color.White;
            this.btnRedo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRedo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRedo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.btnRedo.Location = new System.Drawing.Point(145, 181);
            this.btnRedo.Margin = new System.Windows.Forms.Padding(2);
            this.btnRedo.Name = "btnRedo";
            this.btnRedo.Size = new System.Drawing.Size(134, 31);
            this.btnRedo.TabIndex = 42;
            this.btnRedo.Text = "REDO ⟳";
            this.btnRedo.UseVisualStyleBackColor = false;
            // 
            // btnUndo
            // 
            this.btnUndo.BackColor = System.Drawing.Color.White;
            this.btnUndo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUndo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUndo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.btnUndo.Location = new System.Drawing.Point(5, 181);
            this.btnUndo.Margin = new System.Windows.Forms.Padding(2);
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.Size = new System.Drawing.Size(134, 31);
            this.btnUndo.TabIndex = 41;
            this.btnUndo.Text = "UNDO ⟲";
            this.btnUndo.UseVisualStyleBackColor = false;
            // 
            // labelCounter
            // 
            this.labelCounter.AutoSize = true;
            this.labelCounter.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCounter.ForeColor = System.Drawing.Color.White;
            this.labelCounter.Location = new System.Drawing.Point(204, 11);
            this.labelCounter.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelCounter.Name = "labelCounter";
            this.labelCounter.Size = new System.Drawing.Size(62, 30);
            this.labelCounter.TabIndex = 17;
            this.labelCounter.Text = "0/12";
            // 
            // labelOperations
            // 
            this.labelOperations.AutoSize = true;
            this.labelOperations.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelOperations.ForeColor = System.Drawing.Color.White;
            this.labelOperations.Location = new System.Drawing.Point(11, 11);
            this.labelOperations.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelOperations.Name = "labelOperations";
            this.labelOperations.Size = new System.Drawing.Size(128, 30);
            this.labelOperations.TabIndex = 1;
            this.labelOperations.Text = "Operations";
            // 
            // labelStackValue
            // 
            this.labelStackValue.AutoSize = true;
            this.labelStackValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelStackValue.ForeColor = System.Drawing.Color.White;
            this.labelStackValue.Location = new System.Drawing.Point(12, 70);
            this.labelStackValue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelStackValue.Name = "labelStackValue";
            this.labelStackValue.Size = new System.Drawing.Size(102, 19);
            this.labelStackValue.TabIndex = 11;
            this.labelStackValue.Text = "Value to Push:";
            // 
            // numericStackValue
            // 
            this.numericStackValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.numericStackValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericStackValue.Location = new System.Drawing.Point(147, 68);
            this.numericStackValue.Margin = new System.Windows.Forms.Padding(2);
            this.numericStackValue.Minimum = new decimal(new int[] {
            -100,
            0,
            0,
            -2147483648});
            this.numericStackValue.Name = "numericStackValue";
            this.numericStackValue.Size = new System.Drawing.Size(131, 25);
            this.numericStackValue.TabIndex = 12;
            this.numericStackValue.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // panelButtons
            // 
            this.panelButtons.AutoScroll = true;
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelButtons.Controls.Add(this.btnPeek);
            this.panelButtons.Controls.Add(this.btnClearStack);
            this.panelButtons.Controls.Add(this.btnCreateStack);
            this.panelButtons.Controls.Add(this.btnCount);
            this.panelButtons.Controls.Add(this.btnPush);
            this.panelButtons.Controls.Add(this.btnReverse);
            this.panelButtons.Controls.Add(this.btnSortDesc);
            this.panelButtons.Controls.Add(this.btnSortAsc);
            this.panelButtons.Controls.Add(this.btnFindMax);
            this.panelButtons.Controls.Add(this.btnFindMin);
            this.panelButtons.Controls.Add(this.btnSearch);
            this.panelButtons.Controls.Add(this.btnPop);
            this.panelButtons.Location = new System.Drawing.Point(2, 217);
            this.panelButtons.Margin = new System.Windows.Forms.Padding(2);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(283, 349);
            this.panelButtons.TabIndex = 1;
            // 
            // btnPeek
            // 
            this.btnPeek.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnPeek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPeek.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPeek.ForeColor = System.Drawing.Color.White;
            this.btnPeek.Location = new System.Drawing.Point(3, 314);
            this.btnPeek.Margin = new System.Windows.Forms.Padding(2);
            this.btnPeek.Name = "btnPeek";
            this.btnPeek.Size = new System.Drawing.Size(258, 31);
            this.btnPeek.TabIndex = 44;
            this.btnPeek.Text = "Peek";
            this.btnPeek.UseVisualStyleBackColor = false;
            // 
            // btnClearStack
            // 
            this.btnClearStack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnClearStack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearStack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClearStack.ForeColor = System.Drawing.Color.White;
            this.btnClearStack.Location = new System.Drawing.Point(3, 382);
            this.btnClearStack.Margin = new System.Windows.Forms.Padding(2);
            this.btnClearStack.Name = "btnClearStack";
            this.btnClearStack.Size = new System.Drawing.Size(258, 31);
            this.btnClearStack.TabIndex = 40;
            this.btnClearStack.Text = "Clear Stack";
            this.btnClearStack.UseVisualStyleBackColor = false;
            // 
            // btnCreateStack
            // 
            this.btnCreateStack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.btnCreateStack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateStack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreateStack.ForeColor = System.Drawing.Color.White;
            this.btnCreateStack.Location = new System.Drawing.Point(3, 8);
            this.btnCreateStack.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreateStack.Name = "btnCreateStack";
            this.btnCreateStack.Size = new System.Drawing.Size(258, 31);
            this.btnCreateStack.TabIndex = 1;
            this.btnCreateStack.Text = "Create Stack";
            this.btnCreateStack.UseVisualStyleBackColor = false;
            // 
            // btnCount
            // 
            this.btnCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnCount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCount.ForeColor = System.Drawing.Color.White;
            this.btnCount.Location = new System.Drawing.Point(3, 348);
            this.btnCount.Margin = new System.Windows.Forms.Padding(2);
            this.btnCount.Name = "btnCount";
            this.btnCount.Size = new System.Drawing.Size(258, 31);
            this.btnCount.TabIndex = 39;
            this.btnCount.Text = "Count Elements";
            this.btnCount.UseVisualStyleBackColor = false;
            // 
            // btnPush
            // 
            this.btnPush.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnPush.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPush.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPush.ForeColor = System.Drawing.Color.White;
            this.btnPush.Location = new System.Drawing.Point(3, 42);
            this.btnPush.Margin = new System.Windows.Forms.Padding(2);
            this.btnPush.Name = "btnPush";
            this.btnPush.Size = new System.Drawing.Size(258, 31);
            this.btnPush.TabIndex = 2;
            this.btnPush.Text = "Push";
            this.btnPush.UseVisualStyleBackColor = false;
            // 
            // btnReverse
            // 
            this.btnReverse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnReverse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReverse.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReverse.ForeColor = System.Drawing.Color.White;
            this.btnReverse.Location = new System.Drawing.Point(4, 280);
            this.btnReverse.Margin = new System.Windows.Forms.Padding(2);
            this.btnReverse.Name = "btnReverse";
            this.btnReverse.Size = new System.Drawing.Size(258, 31);
            this.btnReverse.TabIndex = 37;
            this.btnReverse.Text = "Reverse Stack";
            this.btnReverse.UseVisualStyleBackColor = false;
            // 
            // btnSortDesc
            // 
            this.btnSortDesc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnSortDesc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSortDesc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSortDesc.ForeColor = System.Drawing.Color.White;
            this.btnSortDesc.Location = new System.Drawing.Point(4, 246);
            this.btnSortDesc.Margin = new System.Windows.Forms.Padding(2);
            this.btnSortDesc.Name = "btnSortDesc";
            this.btnSortDesc.Size = new System.Drawing.Size(258, 31);
            this.btnSortDesc.TabIndex = 36;
            this.btnSortDesc.Text = "Sort Descending";
            this.btnSortDesc.UseVisualStyleBackColor = false;
            // 
            // btnSortAsc
            // 
            this.btnSortAsc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnSortAsc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSortAsc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSortAsc.ForeColor = System.Drawing.Color.White;
            this.btnSortAsc.Location = new System.Drawing.Point(3, 212);
            this.btnSortAsc.Margin = new System.Windows.Forms.Padding(2);
            this.btnSortAsc.Name = "btnSortAsc";
            this.btnSortAsc.Size = new System.Drawing.Size(258, 31);
            this.btnSortAsc.TabIndex = 35;
            this.btnSortAsc.Text = "Sort Ascending";
            this.btnSortAsc.UseVisualStyleBackColor = false;
            // 
            // btnFindMax
            // 
            this.btnFindMax.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnFindMax.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindMax.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFindMax.ForeColor = System.Drawing.Color.White;
            this.btnFindMax.Location = new System.Drawing.Point(3, 178);
            this.btnFindMax.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindMax.Name = "btnFindMax";
            this.btnFindMax.Size = new System.Drawing.Size(258, 31);
            this.btnFindMax.TabIndex = 34;
            this.btnFindMax.Text = "Find Maximum";
            this.btnFindMax.UseVisualStyleBackColor = false;
            // 
            // btnFindMin
            // 
            this.btnFindMin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnFindMin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindMin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFindMin.ForeColor = System.Drawing.Color.White;
            this.btnFindMin.Location = new System.Drawing.Point(3, 144);
            this.btnFindMin.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindMin.Name = "btnFindMin";
            this.btnFindMin.Size = new System.Drawing.Size(258, 31);
            this.btnFindMin.TabIndex = 33;
            this.btnFindMin.Text = "Find Minimum";
            this.btnFindMin.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(3, 110);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(258, 31);
            this.btnSearch.TabIndex = 32;
            this.btnSearch.Text = "Search Element";
            this.btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnPop
            // 
            this.btnPop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnPop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPop.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPop.ForeColor = System.Drawing.Color.White;
            this.btnPop.Location = new System.Drawing.Point(3, 76);
            this.btnPop.Margin = new System.Windows.Forms.Padding(2);
            this.btnPop.Name = "btnPop";
            this.btnPop.Size = new System.Drawing.Size(258, 31);
            this.btnPop.TabIndex = 27;
            this.btnPop.Text = "Pop";
            this.btnPop.UseVisualStyleBackColor = false;
            // 
            // labelBack
            // 
            this.labelBack.AutoSize = true;
            this.labelBack.BackColor = System.Drawing.Color.White;
            this.labelBack.Font = new System.Drawing.Font("Segoe UI Black", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBack.ForeColor = System.Drawing.Color.Black;
            this.labelBack.Location = new System.Drawing.Point(1, -1);
            this.labelBack.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelBack.Name = "labelBack";
            this.labelBack.Size = new System.Drawing.Size(45, 41);
            this.labelBack.TabIndex = 25;
            this.labelBack.Text = "◀";
            this.labelBack.Click += new System.EventHandler(this.labelBack_Click);
            // 
            // labelUserName
            // 
            this.labelUserName.AutoSize = true;
            this.labelUserName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.labelUserName.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelUserName.ForeColor = System.Drawing.Color.White;
            this.labelUserName.Location = new System.Drawing.Point(77, 4);
            this.labelUserName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelUserName.Name = "labelUserName";
            this.labelUserName.Size = new System.Drawing.Size(121, 30);
            this.labelUserName.TabIndex = 43;
            this.labelUserName.Text = "UserName";
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelHeader.Location = new System.Drawing.Point(46, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(2);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(987, 40);
            this.panelHeader.TabIndex = 24;
            // 
            // StackVisualizer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1034, 611);
            this.Controls.Add(this.labelUserName);
            this.Controls.Add(this.labelBack);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximumSize = new System.Drawing.Size(1050, 650);
            this.MinimumSize = new System.Drawing.Size(1050, 650);
            this.Name = "StackVisualizer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Stack";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.StackVisualizer_FormClosing);
            this.Load += new System.EventHandler(this.StackVisualizer_Load);
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericStackValue)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Panel panelRight;
        private Label labelVisual;
        private Panel panelLeft;
        private Button btnRedo;
        private Button btnUndo;
        private Label labelCounter;
        private Label labelOperations;
        private Label labelStackValue;
        private NumericUpDown numericStackValue;
        private Panel panelButtons;
        private Button btnPeek;
        private Button btnClearStack;
        private Button btnCreateStack;
        private Button btnCount;
        private Button btnPush;
        private Button btnReverse;
        private Button btnSortDesc;
        private Button btnSortAsc;
        private Button btnFindMax;
        private Button btnFindMin;
        private Button btnSearch;
        private Button btnPop;
        private Label labelBack;
        private Label labelUserName;
        private Panel panelHeader;
    }

}