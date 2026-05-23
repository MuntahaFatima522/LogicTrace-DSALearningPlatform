using System.Drawing;
using System.Windows.Forms;

namespace DSAFinalProject.UI
{
    partial class HeapVisualizer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HeapVisualizer));
            this.panelRight = new System.Windows.Forms.Panel();
            this.labelVisual = new System.Windows.Forms.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.labelHeapType = new System.Windows.Forms.Label();
            this.comboBoxHeapType = new System.Windows.Forms.ComboBox();
            this.btnRedo = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.labelCounter = new System.Windows.Forms.Label();
            this.labelOperations = new System.Windows.Forms.Label();
            this.labelValue = new System.Windows.Forms.Label();
            this.numericValue = new System.Windows.Forms.NumericUpDown();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnHeapSort = new System.Windows.Forms.Button();
            this.btnClearHeap = new System.Windows.Forms.Button();
            this.btnCreateHeap = new System.Windows.Forms.Button();
            this.btnDeleteRoot = new System.Windows.Forms.Button();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnFindMinMax = new System.Windows.Forms.Button();
            this.labelBack = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelUserName = new System.Windows.Forms.Label();
            this.panelRight.SuspendLayout();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericValue)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelRight
            // 
            this.panelRight.AutoScroll = true;
            this.panelRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelRight.Controls.Add(this.labelVisual);
            this.panelRight.Location = new System.Drawing.Point(290, 39);
            this.panelRight.Margin = new System.Windows.Forms.Padding(2);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(742, 538);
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
            this.labelVisual.Size = new System.Drawing.Size(267, 46);
            this.labelVisual.TabIndex = 0;
            this.labelVisual.Text = "Heap Visualizer";
            // 
            // panelLeft
            // 
            this.panelLeft.AutoScroll = true;
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelLeft.Controls.Add(this.labelHeapType);
            this.panelLeft.Controls.Add(this.comboBoxHeapType);
            this.panelLeft.Controls.Add(this.btnRedo);
            this.panelLeft.Controls.Add(this.btnUndo);
            this.panelLeft.Controls.Add(this.labelCounter);
            this.panelLeft.Controls.Add(this.labelOperations);
            this.panelLeft.Controls.Add(this.labelValue);
            this.panelLeft.Controls.Add(this.numericValue);
            this.panelLeft.Controls.Add(this.panelButtons);
            this.panelLeft.Location = new System.Drawing.Point(0, 42);
            this.panelLeft.Margin = new System.Windows.Forms.Padding(2);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(287, 568);
            this.panelLeft.TabIndex = 1;
            // 
            // labelHeapType
            // 
            this.labelHeapType.AutoSize = true;
            this.labelHeapType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelHeapType.ForeColor = System.Drawing.Color.White;
            this.labelHeapType.Location = new System.Drawing.Point(12, 119);
            this.labelHeapType.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelHeapType.Name = "labelHeapType";
            this.labelHeapType.Size = new System.Drawing.Size(85, 19);
            this.labelHeapType.TabIndex = 57;
            this.labelHeapType.Text = "Heap Type:";
            // 
            // comboBoxHeapType
            // 
            this.comboBoxHeapType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.comboBoxHeapType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxHeapType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboBoxHeapType.FormattingEnabled = true;
            this.comboBoxHeapType.Items.AddRange(new object[] {
            "Min Heap",
            "Max Heap"});
            this.comboBoxHeapType.Location = new System.Drawing.Point(145, 117);
            this.comboBoxHeapType.Margin = new System.Windows.Forms.Padding(2);
            this.comboBoxHeapType.Name = "comboBoxHeapType";
            this.comboBoxHeapType.Size = new System.Drawing.Size(134, 25);
            this.comboBoxHeapType.TabIndex = 56;
            this.comboBoxHeapType.SelectedIndexChanged += new System.EventHandler(this.comboBoxHeapType_SelectedIndexChanged);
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
            this.labelCounter.Size = new System.Drawing.Size(49, 30);
            this.labelCounter.TabIndex = 17;
            this.labelCounter.Text = "0/6";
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
            // labelValue
            // 
            this.labelValue.AutoSize = true;
            this.labelValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelValue.ForeColor = System.Drawing.Color.White;
            this.labelValue.Location = new System.Drawing.Point(12, 85);
            this.labelValue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelValue.Name = "labelValue";
            this.labelValue.Size = new System.Drawing.Size(49, 19);
            this.labelValue.TabIndex = 11;
            this.labelValue.Text = "Value:";
            // 
            // numericValue
            // 
            this.numericValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.numericValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericValue.Location = new System.Drawing.Point(147, 83);
            this.numericValue.Margin = new System.Windows.Forms.Padding(2);
            this.numericValue.Minimum = new decimal(new int[] {
            -100,
            0,
            0,
            -2147483648});
            this.numericValue.Name = "numericValue";
            this.numericValue.Size = new System.Drawing.Size(131, 25);
            this.numericValue.TabIndex = 12;
            this.numericValue.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // panelButtons
            // 
            this.panelButtons.AutoScroll = true;
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelButtons.Controls.Add(this.btnHeapSort);
            this.panelButtons.Controls.Add(this.btnClearHeap);
            this.panelButtons.Controls.Add(this.btnCreateHeap);
            this.panelButtons.Controls.Add(this.btnDeleteRoot);
            this.panelButtons.Controls.Add(this.btnInsert);
            this.panelButtons.Controls.Add(this.btnFindMinMax);
            this.panelButtons.Location = new System.Drawing.Point(2, 217);
            this.panelButtons.Margin = new System.Windows.Forms.Padding(2);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(283, 349);
            this.panelButtons.TabIndex = 1;
            // 
            // btnHeapSort
            // 
            this.btnHeapSort.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnHeapSort.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeapSort.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHeapSort.ForeColor = System.Drawing.Color.White;
            this.btnHeapSort.Location = new System.Drawing.Point(3, 144);
            this.btnHeapSort.Margin = new System.Windows.Forms.Padding(2);
            this.btnHeapSort.Name = "btnHeapSort";
            this.btnHeapSort.Size = new System.Drawing.Size(273, 31);
            this.btnHeapSort.TabIndex = 53;
            this.btnHeapSort.Text = "Heap Sort";
            this.btnHeapSort.UseVisualStyleBackColor = false;
            // 
            // btnClearHeap
            // 
            this.btnClearHeap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnClearHeap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearHeap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClearHeap.ForeColor = System.Drawing.Color.White;
            this.btnClearHeap.Location = new System.Drawing.Point(3, 178);
            this.btnClearHeap.Margin = new System.Windows.Forms.Padding(2);
            this.btnClearHeap.Name = "btnClearHeap";
            this.btnClearHeap.Size = new System.Drawing.Size(273, 31);
            this.btnClearHeap.TabIndex = 40;
            this.btnClearHeap.Text = "Clear Heap";
            this.btnClearHeap.UseVisualStyleBackColor = false;
            // 
            // btnCreateHeap
            // 
            this.btnCreateHeap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.btnCreateHeap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateHeap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreateHeap.ForeColor = System.Drawing.Color.White;
            this.btnCreateHeap.Location = new System.Drawing.Point(3, 8);
            this.btnCreateHeap.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreateHeap.Name = "btnCreateHeap";
            this.btnCreateHeap.Size = new System.Drawing.Size(273, 31);
            this.btnCreateHeap.TabIndex = 1;
            this.btnCreateHeap.Text = "Create Heap";
            this.btnCreateHeap.UseVisualStyleBackColor = false;
            // 
            // btnDeleteRoot
            // 
            this.btnDeleteRoot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnDeleteRoot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteRoot.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeleteRoot.ForeColor = System.Drawing.Color.White;
            this.btnDeleteRoot.Location = new System.Drawing.Point(3, 76);
            this.btnDeleteRoot.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteRoot.Name = "btnDeleteRoot";
            this.btnDeleteRoot.Size = new System.Drawing.Size(273, 31);
            this.btnDeleteRoot.TabIndex = 27;
            this.btnDeleteRoot.Text = "Delete Root";
            this.btnDeleteRoot.UseVisualStyleBackColor = false;
            // 
            // btnInsert
            // 
            this.btnInsert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnInsert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsert.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInsert.ForeColor = System.Drawing.Color.White;
            this.btnInsert.Location = new System.Drawing.Point(3, 42);
            this.btnInsert.Margin = new System.Windows.Forms.Padding(2);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(273, 31);
            this.btnInsert.TabIndex = 2;
            this.btnInsert.Text = "Insert Value";
            this.btnInsert.UseVisualStyleBackColor = false;
            // 
            // btnFindMinMax
            // 
            this.btnFindMinMax.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnFindMinMax.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindMinMax.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFindMinMax.ForeColor = System.Drawing.Color.White;
            this.btnFindMinMax.Location = new System.Drawing.Point(3, 110);
            this.btnFindMinMax.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindMinMax.Name = "btnFindMinMax";
            this.btnFindMinMax.Size = new System.Drawing.Size(273, 31);
            this.btnFindMinMax.TabIndex = 33;
            this.btnFindMinMax.Text = "Find Min/Max";
            this.btnFindMinMax.UseVisualStyleBackColor = false;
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
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelHeader.Location = new System.Drawing.Point(46, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(2);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(987, 40);
            this.panelHeader.TabIndex = 24;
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
            // HeapVisualizer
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
            this.Name = "HeapVisualizer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Heap";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.HeapVisualizer_FormClosing);
            this.Load += new System.EventHandler(this.HeapVisualizer_Load);
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericValue)).EndInit();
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
        private Label labelValue;
        private NumericUpDown numericValue;
        private Panel panelButtons;
        private Button btnHeapSort;
        private Button btnClearHeap;
        private Button btnCreateHeap;
        private Button btnDeleteRoot;
        private Button btnInsert;
        private Button btnFindMinMax;
        private Label labelBack;
        private Panel panelHeader;
        private Label labelUserName;
        private Label labelHeapType;
        private ComboBox comboBoxHeapType;
    }
}