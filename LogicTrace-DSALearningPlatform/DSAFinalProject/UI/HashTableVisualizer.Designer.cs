using System.Drawing;
using System.Windows.Forms;

namespace DSAFinalProject.UI
{
    partial class HashTableVisualizer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HashTableVisualizer));
            this.panelRight = new System.Windows.Forms.Panel();
            this.labelVisual = new System.Windows.Forms.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnRedo = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.labelCounter = new System.Windows.Forms.Label();
            this.labelOperations = new System.Windows.Forms.Label();
            this.labelValue = new System.Windows.Forms.Label();
            this.numericValue = new System.Windows.Forms.NumericUpDown();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnGetLoadFactor = new System.Windows.Forms.Button();
            this.btnClearTable = new System.Windows.Forms.Button();
            this.btnCreateHashTable = new System.Windows.Forms.Button();
            this.btnRemoveKey = new System.Windows.Forms.Button();
            this.btnInsertKey = new System.Windows.Forms.Button();
            this.btnResizeTable = new System.Windows.Forms.Button();
            this.btnFindKey = new System.Windows.Forms.Button();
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
            this.labelVisual.Size = new System.Drawing.Size(356, 46);
            this.labelVisual.TabIndex = 0;
            this.labelVisual.Text = "Hash Table Visualizer";
            // 
            // panelLeft
            // 
            this.panelLeft.AutoScroll = true;
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelLeft.Controls.Add(this.label2);
            this.panelLeft.Controls.Add(this.label1);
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
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(11, 139);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(224, 19);
            this.label2.TabIndex = 44;
            this.label2.Text = "Hash Function = Key% TableSize";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(11, 107);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(195, 19);
            this.label1.TabIndex = 43;
            this.label1.Text = "Hashing Method = Chaining";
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
            this.labelCounter.Text = "0/7";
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
            this.labelValue.Location = new System.Drawing.Point(12, 64);
            this.labelValue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelValue.Name = "labelValue";
            this.labelValue.Size = new System.Drawing.Size(34, 19);
            this.labelValue.TabIndex = 11;
            this.labelValue.Text = "Key";
            // 
            // numericValue
            // 
            this.numericValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.numericValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericValue.Location = new System.Drawing.Point(148, 62);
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
            this.panelButtons.Controls.Add(this.btnGetLoadFactor);
            this.panelButtons.Controls.Add(this.btnClearTable);
            this.panelButtons.Controls.Add(this.btnCreateHashTable);
            this.panelButtons.Controls.Add(this.btnRemoveKey);
            this.panelButtons.Controls.Add(this.btnInsertKey);
            this.panelButtons.Controls.Add(this.btnResizeTable);
            this.panelButtons.Controls.Add(this.btnFindKey);
            this.panelButtons.Location = new System.Drawing.Point(2, 216);
            this.panelButtons.Margin = new System.Windows.Forms.Padding(2);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(283, 349);
            this.panelButtons.TabIndex = 1;
            // 
            // btnGetLoadFactor
            // 
            this.btnGetLoadFactor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnGetLoadFactor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetLoadFactor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGetLoadFactor.ForeColor = System.Drawing.Color.White;
            this.btnGetLoadFactor.Location = new System.Drawing.Point(3, 178);
            this.btnGetLoadFactor.Margin = new System.Windows.Forms.Padding(2);
            this.btnGetLoadFactor.Name = "btnGetLoadFactor";
            this.btnGetLoadFactor.Size = new System.Drawing.Size(273, 31);
            this.btnGetLoadFactor.TabIndex = 52;
            this.btnGetLoadFactor.Text = "Get Load Factor";
            this.btnGetLoadFactor.UseVisualStyleBackColor = false;
            // 
            // btnClearTable
            // 
            this.btnClearTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnClearTable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearTable.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClearTable.ForeColor = System.Drawing.Color.White;
            this.btnClearTable.Location = new System.Drawing.Point(3, 212);
            this.btnClearTable.Margin = new System.Windows.Forms.Padding(2);
            this.btnClearTable.Name = "btnClearTable";
            this.btnClearTable.Size = new System.Drawing.Size(273, 31);
            this.btnClearTable.TabIndex = 40;
            this.btnClearTable.Text = "Clear Table";
            this.btnClearTable.UseVisualStyleBackColor = false;
            // 
            // btnCreateHashTable
            // 
            this.btnCreateHashTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.btnCreateHashTable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateHashTable.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreateHashTable.ForeColor = System.Drawing.Color.White;
            this.btnCreateHashTable.Location = new System.Drawing.Point(3, 8);
            this.btnCreateHashTable.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreateHashTable.Name = "btnCreateHashTable";
            this.btnCreateHashTable.Size = new System.Drawing.Size(273, 31);
            this.btnCreateHashTable.TabIndex = 1;
            this.btnCreateHashTable.Text = "Create Hash Table";
            this.btnCreateHashTable.UseVisualStyleBackColor = false;
            // 
            // btnRemoveKey
            // 
            this.btnRemoveKey.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnRemoveKey.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveKey.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRemoveKey.ForeColor = System.Drawing.Color.White;
            this.btnRemoveKey.Location = new System.Drawing.Point(3, 76);
            this.btnRemoveKey.Margin = new System.Windows.Forms.Padding(2);
            this.btnRemoveKey.Name = "btnRemoveKey";
            this.btnRemoveKey.Size = new System.Drawing.Size(273, 31);
            this.btnRemoveKey.TabIndex = 27;
            this.btnRemoveKey.Text = "Remove Key";
            this.btnRemoveKey.UseVisualStyleBackColor = false;
            // 
            // btnInsertKey
            // 
            this.btnInsertKey.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnInsertKey.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsertKey.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInsertKey.ForeColor = System.Drawing.Color.White;
            this.btnInsertKey.Location = new System.Drawing.Point(3, 42);
            this.btnInsertKey.Margin = new System.Windows.Forms.Padding(2);
            this.btnInsertKey.Name = "btnInsertKey";
            this.btnInsertKey.Size = new System.Drawing.Size(273, 31);
            this.btnInsertKey.TabIndex = 2;
            this.btnInsertKey.Text = "Insert Key-Value";
            this.btnInsertKey.UseVisualStyleBackColor = false;
            // 
            // btnResizeTable
            // 
            this.btnResizeTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnResizeTable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResizeTable.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnResizeTable.ForeColor = System.Drawing.Color.White;
            this.btnResizeTable.Location = new System.Drawing.Point(3, 144);
            this.btnResizeTable.Margin = new System.Windows.Forms.Padding(2);
            this.btnResizeTable.Name = "btnResizeTable";
            this.btnResizeTable.Size = new System.Drawing.Size(273, 31);
            this.btnResizeTable.TabIndex = 50;
            this.btnResizeTable.Text = "Resize Table";
            this.btnResizeTable.UseVisualStyleBackColor = false;
            // 
            // btnFindKey
            // 
            this.btnFindKey.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnFindKey.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindKey.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFindKey.ForeColor = System.Drawing.Color.White;
            this.btnFindKey.Location = new System.Drawing.Point(3, 110);
            this.btnFindKey.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindKey.Name = "btnFindKey";
            this.btnFindKey.Size = new System.Drawing.Size(273, 31);
            this.btnFindKey.TabIndex = 32;
            this.btnFindKey.Text = "Find Key";
            this.btnFindKey.UseVisualStyleBackColor = false;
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
            // HashTableVisualizer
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
            this.Name = "HashTableVisualizer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hash Table";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.HashTableVisualizer_FormClosing);
            this.Load += new System.EventHandler(this.HashTableVisualizer_Load);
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
        private Button btnGetLoadFactor;
        private Button btnClearTable;
        private Button btnCreateHashTable;
        private Button btnRemoveKey;
        private Button btnInsertKey;
        private Button btnResizeTable;
        private Button btnFindKey;
        private Label labelBack;
        private Panel panelHeader;
        private Label labelUserName;
        private Label label1;
        private Label label2;
    }
}