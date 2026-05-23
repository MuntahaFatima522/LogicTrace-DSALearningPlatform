using System.Drawing;
using System.Windows.Forms;

namespace DSAFinalProject.UI
{
    partial class BinaryTreeVisualizer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BinaryTreeVisualizer));
            this.panelRight = new System.Windows.Forms.Panel();
            this.labelVisual = new System.Windows.Forms.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.btnRedo = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.labelCounter = new System.Windows.Forms.Label();
            this.labelOperations = new System.Windows.Forms.Label();
            this.labelTreeValue = new System.Windows.Forms.Label();
            this.numericTreeValue = new System.Windows.Forms.NumericUpDown();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnCountNodes = new System.Windows.Forms.Button();
            this.btnFindHeight = new System.Windows.Forms.Button();
            this.btnPostorder = new System.Windows.Forms.Button();
            this.btnPreorder = new System.Windows.Forms.Button();
            this.btnInorder = new System.Windows.Forms.Button();
            this.btnClearTree = new System.Windows.Forms.Button();
            this.btnCreateTree = new System.Windows.Forms.Button();
            this.btnDeleteNode = new System.Windows.Forms.Button();
            this.btnInsertNode = new System.Windows.Forms.Button();
            this.btnFindMax = new System.Windows.Forms.Button();
            this.btnFindMin = new System.Windows.Forms.Button();
            this.btnSearchNode = new System.Windows.Forms.Button();
            this.labelBack = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelUserName = new System.Windows.Forms.Label();
            this.panelRight.SuspendLayout();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericTreeValue)).BeginInit();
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
            this.labelVisual.Size = new System.Drawing.Size(364, 46);
            this.labelVisual.TabIndex = 0;
            this.labelVisual.Text = "Binary Tree Visualizer";
            // 
            // panelLeft
            // 
            this.panelLeft.AutoScroll = true;
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelLeft.Controls.Add(this.btnRedo);
            this.panelLeft.Controls.Add(this.btnUndo);
            this.panelLeft.Controls.Add(this.labelCounter);
            this.panelLeft.Controls.Add(this.labelOperations);
            this.panelLeft.Controls.Add(this.labelTreeValue);
            this.panelLeft.Controls.Add(this.numericTreeValue);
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
            // labelTreeValue
            // 
            this.labelTreeValue.AutoSize = true;
            this.labelTreeValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelTreeValue.ForeColor = System.Drawing.Color.White;
            this.labelTreeValue.Location = new System.Drawing.Point(12, 85);
            this.labelTreeValue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTreeValue.Name = "labelTreeValue";
            this.labelTreeValue.Size = new System.Drawing.Size(90, 19);
            this.labelTreeValue.TabIndex = 11;
            this.labelTreeValue.Text = "Node Value:";
            // 
            // numericTreeValue
            // 
            this.numericTreeValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.numericTreeValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericTreeValue.Location = new System.Drawing.Point(147, 83);
            this.numericTreeValue.Margin = new System.Windows.Forms.Padding(2);
            this.numericTreeValue.Minimum = new decimal(new int[] {
            -100,
            0,
            0,
            -2147483648});
            this.numericTreeValue.Name = "numericTreeValue";
            this.numericTreeValue.Size = new System.Drawing.Size(131, 25);
            this.numericTreeValue.TabIndex = 12;
            this.numericTreeValue.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // panelButtons
            // 
            this.panelButtons.AutoScroll = true;
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelButtons.Controls.Add(this.btnCountNodes);
            this.panelButtons.Controls.Add(this.btnFindHeight);
            this.panelButtons.Controls.Add(this.btnPostorder);
            this.panelButtons.Controls.Add(this.btnPreorder);
            this.panelButtons.Controls.Add(this.btnInorder);
            this.panelButtons.Controls.Add(this.btnClearTree);
            this.panelButtons.Controls.Add(this.btnCreateTree);
            this.panelButtons.Controls.Add(this.btnDeleteNode);
            this.panelButtons.Controls.Add(this.btnInsertNode);
            this.panelButtons.Controls.Add(this.btnFindMax);
            this.panelButtons.Controls.Add(this.btnFindMin);
            this.panelButtons.Controls.Add(this.btnSearchNode);
            this.panelButtons.Location = new System.Drawing.Point(2, 217);
            this.panelButtons.Margin = new System.Windows.Forms.Padding(2);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(283, 349);
            this.panelButtons.TabIndex = 1;
            // 
            // btnCountNodes
            // 
            this.btnCountNodes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnCountNodes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCountNodes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCountNodes.ForeColor = System.Drawing.Color.White;
            this.btnCountNodes.Location = new System.Drawing.Point(3, 348);
            this.btnCountNodes.Margin = new System.Windows.Forms.Padding(2);
            this.btnCountNodes.Name = "btnCountNodes";
            this.btnCountNodes.Size = new System.Drawing.Size(258, 31);
            this.btnCountNodes.TabIndex = 50;
            this.btnCountNodes.Text = "Count Nodes";
            this.btnCountNodes.UseVisualStyleBackColor = false;
            // 
            // btnFindHeight
            // 
            this.btnFindHeight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnFindHeight.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindHeight.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFindHeight.ForeColor = System.Drawing.Color.White;
            this.btnFindHeight.Location = new System.Drawing.Point(3, 314);
            this.btnFindHeight.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindHeight.Name = "btnFindHeight";
            this.btnFindHeight.Size = new System.Drawing.Size(258, 31);
            this.btnFindHeight.TabIndex = 49;
            this.btnFindHeight.Text = "Find Height";
            this.btnFindHeight.UseVisualStyleBackColor = false;
            // 
            // btnPostorder
            // 
            this.btnPostorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnPostorder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPostorder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPostorder.ForeColor = System.Drawing.Color.White;
            this.btnPostorder.Location = new System.Drawing.Point(3, 280);
            this.btnPostorder.Margin = new System.Windows.Forms.Padding(2);
            this.btnPostorder.Name = "btnPostorder";
            this.btnPostorder.Size = new System.Drawing.Size(258, 31);
            this.btnPostorder.TabIndex = 47;
            this.btnPostorder.Text = "Postorder Traversal";
            this.btnPostorder.UseVisualStyleBackColor = false;
            // 
            // btnPreorder
            // 
            this.btnPreorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnPreorder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreorder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPreorder.ForeColor = System.Drawing.Color.White;
            this.btnPreorder.Location = new System.Drawing.Point(3, 246);
            this.btnPreorder.Margin = new System.Windows.Forms.Padding(2);
            this.btnPreorder.Name = "btnPreorder";
            this.btnPreorder.Size = new System.Drawing.Size(258, 31);
            this.btnPreorder.TabIndex = 46;
            this.btnPreorder.Text = "Preorder Traversal";
            this.btnPreorder.UseVisualStyleBackColor = false;
            // 
            // btnInorder
            // 
            this.btnInorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnInorder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInorder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInorder.ForeColor = System.Drawing.Color.White;
            this.btnInorder.Location = new System.Drawing.Point(3, 212);
            this.btnInorder.Margin = new System.Windows.Forms.Padding(2);
            this.btnInorder.Name = "btnInorder";
            this.btnInorder.Size = new System.Drawing.Size(258, 31);
            this.btnInorder.TabIndex = 45;
            this.btnInorder.Text = "Inorder Traversal";
            this.btnInorder.UseVisualStyleBackColor = false;
            // 
            // btnClearTree
            // 
            this.btnClearTree.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnClearTree.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearTree.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClearTree.ForeColor = System.Drawing.Color.White;
            this.btnClearTree.Location = new System.Drawing.Point(5, 382);
            this.btnClearTree.Margin = new System.Windows.Forms.Padding(2);
            this.btnClearTree.Name = "btnClearTree";
            this.btnClearTree.Size = new System.Drawing.Size(258, 31);
            this.btnClearTree.TabIndex = 40;
            this.btnClearTree.Text = "Clear Tree";
            this.btnClearTree.UseVisualStyleBackColor = false;
            // 
            // btnCreateTree
            // 
            this.btnCreateTree.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.btnCreateTree.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateTree.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreateTree.ForeColor = System.Drawing.Color.White;
            this.btnCreateTree.Location = new System.Drawing.Point(3, 8);
            this.btnCreateTree.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreateTree.Name = "btnCreateTree";
            this.btnCreateTree.Size = new System.Drawing.Size(258, 31);
            this.btnCreateTree.TabIndex = 1;
            this.btnCreateTree.Text = "Create Binary Tree";
            this.btnCreateTree.UseVisualStyleBackColor = false;
            // 
            // btnDeleteNode
            // 
            this.btnDeleteNode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnDeleteNode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteNode.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeleteNode.ForeColor = System.Drawing.Color.White;
            this.btnDeleteNode.Location = new System.Drawing.Point(3, 76);
            this.btnDeleteNode.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteNode.Name = "btnDeleteNode";
            this.btnDeleteNode.Size = new System.Drawing.Size(258, 31);
            this.btnDeleteNode.TabIndex = 27;
            this.btnDeleteNode.Text = "Delete Node";
            this.btnDeleteNode.UseVisualStyleBackColor = false;
            // 
            // btnInsertNode
            // 
            this.btnInsertNode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnInsertNode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsertNode.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInsertNode.ForeColor = System.Drawing.Color.White;
            this.btnInsertNode.Location = new System.Drawing.Point(3, 42);
            this.btnInsertNode.Margin = new System.Windows.Forms.Padding(2);
            this.btnInsertNode.Name = "btnInsertNode";
            this.btnInsertNode.Size = new System.Drawing.Size(258, 31);
            this.btnInsertNode.TabIndex = 2;
            this.btnInsertNode.Text = "Insert Node";
            this.btnInsertNode.UseVisualStyleBackColor = false;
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
            // btnSearchNode
            // 
            this.btnSearchNode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnSearchNode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchNode.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearchNode.ForeColor = System.Drawing.Color.White;
            this.btnSearchNode.Location = new System.Drawing.Point(3, 110);
            this.btnSearchNode.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearchNode.Name = "btnSearchNode";
            this.btnSearchNode.Size = new System.Drawing.Size(258, 31);
            this.btnSearchNode.TabIndex = 32;
            this.btnSearchNode.Text = "Search Node";
            this.btnSearchNode.UseVisualStyleBackColor = false;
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
            // BinaryTreeVisualizer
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
            this.Name = "BinaryTreeVisualizer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Binary Tree";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BinaryTreeVisualizer_FormClosing);
            this.Load += new System.EventHandler(this.BinaryTreeVisualizer_Load);
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericTreeValue)).EndInit();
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
        private Label labelTreeValue;
        private NumericUpDown numericTreeValue;
        private Panel panelButtons;
        private Button btnCountNodes;
        private Button btnFindHeight;
        private Button btnPostorder;
        private Button btnPreorder;
        private Button btnInorder;
        private Button btnClearTree;
        private Button btnCreateTree;
        private Button btnDeleteNode;
        private Button btnInsertNode;
        private Button btnFindMax;
        private Button btnFindMin;
        private Button btnSearchNode;
        private Label labelBack;
        private Panel panelHeader;
        private Label labelUserName;
    }
}