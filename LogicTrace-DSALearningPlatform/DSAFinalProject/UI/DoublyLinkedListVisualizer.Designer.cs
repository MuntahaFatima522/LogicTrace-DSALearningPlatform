using System;
using System.Drawing;
using System.Windows.Forms;

namespace DSAFinalProject.UI
{
    partial class DoublyLinkedListVisualizer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DoublyLinkedListVisualizer));
            this.panelRight = new System.Windows.Forms.Panel();
            this.labelVisual = new System.Windows.Forms.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.btnRedo = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.labelCounter = new System.Windows.Forms.Label();
            this.labelOperations = new System.Windows.Forms.Label();
            this.labelSearchValue = new System.Windows.Forms.Label();
            this.numericSearchValue = new System.Windows.Forms.NumericUpDown();
            this.labelListSize = new System.Windows.Forms.Label();
            this.labelPosition = new System.Windows.Forms.Label();
            this.numericPosition = new System.Windows.Forms.NumericUpDown();
            this.labelNodeValue = new System.Windows.Forms.Label();
            this.numericNodeValue = new System.Windows.Forms.NumericUpDown();
            this.numericListSize = new System.Windows.Forms.NumericUpDown();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnTraverseBackward = new System.Windows.Forms.Button();
            this.btnTraverseForward = new System.Windows.Forms.Button();
            this.btnFindMiddle = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnCount = new System.Windows.Forms.Button();
            this.btnInsertHead = new System.Windows.Forms.Button();
            this.btnReverse = new System.Windows.Forms.Button();
            this.btnInsertAtPos = new System.Windows.Forms.Button();
            this.btnInsertTail = new System.Windows.Forms.Button();
            this.btnSortDesc = new System.Windows.Forms.Button();
            this.btnDeleteTail = new System.Windows.Forms.Button();
            this.btnSortAsc = new System.Windows.Forms.Button();
            this.btnDeleteHead = new System.Windows.Forms.Button();
            this.btnFindMax = new System.Windows.Forms.Button();
            this.btnDeleteAtPos = new System.Windows.Forms.Button();
            this.btnFindMin = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.labelHeader = new System.Windows.Forms.Label();
            this.labelBack = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelUserName = new System.Windows.Forms.Label();
            this.panelRight.SuspendLayout();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericSearchValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericPosition)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericNodeValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericListSize)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelRight
            // 
            this.panelRight.AutoScroll = true;
            this.panelRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelRight.Controls.Add(this.labelVisual);
            this.panelRight.Location = new System.Drawing.Point(291, 37);
            this.panelRight.Margin = new System.Windows.Forms.Padding(2);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(742, 539);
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
            this.labelVisual.Size = new System.Drawing.Size(479, 46);
            this.labelVisual.TabIndex = 0;
            this.labelVisual.Text = "Doubly Linked List Visualizer";
            // 
            // panelLeft
            // 
            this.panelLeft.AutoScroll = true;
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelLeft.Controls.Add(this.btnRedo);
            this.panelLeft.Controls.Add(this.btnUndo);
            this.panelLeft.Controls.Add(this.labelCounter);
            this.panelLeft.Controls.Add(this.labelOperations);
            this.panelLeft.Controls.Add(this.labelSearchValue);
            this.panelLeft.Controls.Add(this.numericSearchValue);
            this.panelLeft.Controls.Add(this.labelListSize);
            this.panelLeft.Controls.Add(this.labelPosition);
            this.panelLeft.Controls.Add(this.numericPosition);
            this.panelLeft.Controls.Add(this.labelNodeValue);
            this.panelLeft.Controls.Add(this.numericNodeValue);
            this.panelLeft.Controls.Add(this.numericListSize);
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
            this.labelCounter.Text = "0/16";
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
            // labelSearchValue
            // 
            this.labelSearchValue.AutoSize = true;
            this.labelSearchValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelSearchValue.ForeColor = System.Drawing.Color.White;
            this.labelSearchValue.Location = new System.Drawing.Point(12, 146);
            this.labelSearchValue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelSearchValue.Name = "labelSearchValue";
            this.labelSearchValue.Size = new System.Drawing.Size(81, 19);
            this.labelSearchValue.TabIndex = 15;
            this.labelSearchValue.Text = "Find Value:";
            // 
            // numericSearchValue
            // 
            this.numericSearchValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.numericSearchValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericSearchValue.Location = new System.Drawing.Point(147, 143);
            this.numericSearchValue.Margin = new System.Windows.Forms.Padding(2);
            this.numericSearchValue.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.numericSearchValue.Name = "numericSearchValue";
            this.numericSearchValue.Size = new System.Drawing.Size(132, 25);
            this.numericSearchValue.TabIndex = 16;
            this.numericSearchValue.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelListSize
            // 
            this.labelListSize.AutoSize = true;
            this.labelListSize.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelListSize.ForeColor = System.Drawing.Color.White;
            this.labelListSize.Location = new System.Drawing.Point(12, 55);
            this.labelListSize.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelListSize.Name = "labelListSize";
            this.labelListSize.Size = new System.Drawing.Size(97, 19);
            this.labelListSize.TabIndex = 9;
            this.labelListSize.Text = "Initial Nodes:";
            // 
            // labelPosition
            // 
            this.labelPosition.AutoSize = true;
            this.labelPosition.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelPosition.ForeColor = System.Drawing.Color.White;
            this.labelPosition.Location = new System.Drawing.Point(12, 116);
            this.labelPosition.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelPosition.Name = "labelPosition";
            this.labelPosition.Size = new System.Drawing.Size(67, 19);
            this.labelPosition.TabIndex = 13;
            this.labelPosition.Text = "Position:";
            // 
            // numericPosition
            // 
            this.numericPosition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.numericPosition.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericPosition.Location = new System.Drawing.Point(147, 113);
            this.numericPosition.Margin = new System.Windows.Forms.Padding(2);
            this.numericPosition.Maximum = new decimal(new int[] {
            19,
            0,
            0,
            0});
            this.numericPosition.Name = "numericPosition";
            this.numericPosition.Size = new System.Drawing.Size(131, 25);
            this.numericPosition.TabIndex = 14;
            // 
            // labelNodeValue
            // 
            this.labelNodeValue.AutoSize = true;
            this.labelNodeValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelNodeValue.ForeColor = System.Drawing.Color.White;
            this.labelNodeValue.Location = new System.Drawing.Point(12, 85);
            this.labelNodeValue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelNodeValue.Name = "labelNodeValue";
            this.labelNodeValue.Size = new System.Drawing.Size(90, 19);
            this.labelNodeValue.TabIndex = 11;
            this.labelNodeValue.Text = "Node Value:";
            // 
            // numericNodeValue
            // 
            this.numericNodeValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.numericNodeValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericNodeValue.Location = new System.Drawing.Point(147, 83);
            this.numericNodeValue.Margin = new System.Windows.Forms.Padding(2);
            this.numericNodeValue.Minimum = new decimal(new int[] {
            -100,
            0,
            0,
            -2147483648});
            this.numericNodeValue.Name = "numericNodeValue";
            this.numericNodeValue.Size = new System.Drawing.Size(131, 25);
            this.numericNodeValue.TabIndex = 12;
            this.numericNodeValue.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numericListSize
            // 
            this.numericListSize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.numericListSize.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericListSize.Location = new System.Drawing.Point(147, 53);
            this.numericListSize.Margin = new System.Windows.Forms.Padding(2);
            this.numericListSize.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numericListSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericListSize.Name = "numericListSize";
            this.numericListSize.Size = new System.Drawing.Size(131, 25);
            this.numericListSize.TabIndex = 10;
            this.numericListSize.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // panelButtons
            // 
            this.panelButtons.AutoScroll = true;
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelButtons.Controls.Add(this.btnTraverseBackward);
            this.panelButtons.Controls.Add(this.btnTraverseForward);
            this.panelButtons.Controls.Add(this.btnFindMiddle);
            this.panelButtons.Controls.Add(this.btnClear);
            this.panelButtons.Controls.Add(this.btnCreate);
            this.panelButtons.Controls.Add(this.btnCount);
            this.panelButtons.Controls.Add(this.btnInsertHead);
            this.panelButtons.Controls.Add(this.btnReverse);
            this.panelButtons.Controls.Add(this.btnInsertAtPos);
            this.panelButtons.Controls.Add(this.btnInsertTail);
            this.panelButtons.Controls.Add(this.btnSortDesc);
            this.panelButtons.Controls.Add(this.btnDeleteTail);
            this.panelButtons.Controls.Add(this.btnSortAsc);
            this.panelButtons.Controls.Add(this.btnDeleteHead);
            this.panelButtons.Controls.Add(this.btnFindMax);
            this.panelButtons.Controls.Add(this.btnDeleteAtPos);
            this.panelButtons.Controls.Add(this.btnFindMin);
            this.panelButtons.Controls.Add(this.btnSearch);
            this.panelButtons.Location = new System.Drawing.Point(2, 217);
            this.panelButtons.Margin = new System.Windows.Forms.Padding(2);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(283, 349);
            this.panelButtons.TabIndex = 1;
            // 
            // btnTraverseBackward
            // 
            this.btnTraverseBackward.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnTraverseBackward.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTraverseBackward.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTraverseBackward.ForeColor = System.Drawing.Color.White;
            this.btnTraverseBackward.Location = new System.Drawing.Point(3, 450);
            this.btnTraverseBackward.Margin = new System.Windows.Forms.Padding(2);
            this.btnTraverseBackward.Name = "btnTraverseBackward";
            this.btnTraverseBackward.Size = new System.Drawing.Size(258, 31);
            this.btnTraverseBackward.TabIndex = 45;
            this.btnTraverseBackward.Text = "Traverse Backward ←";
            this.btnTraverseBackward.UseVisualStyleBackColor = false;
            // 
            // btnTraverseForward
            // 
            this.btnTraverseForward.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnTraverseForward.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTraverseForward.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTraverseForward.ForeColor = System.Drawing.Color.White;
            this.btnTraverseForward.Location = new System.Drawing.Point(3, 416);
            this.btnTraverseForward.Margin = new System.Windows.Forms.Padding(2);
            this.btnTraverseForward.Name = "btnTraverseForward";
            this.btnTraverseForward.Size = new System.Drawing.Size(258, 31);
            this.btnTraverseForward.TabIndex = 44;
            this.btnTraverseForward.Text = "Traverse Forward →";
            this.btnTraverseForward.UseVisualStyleBackColor = false;
            // 
            // btnFindMiddle
            // 
            this.btnFindMiddle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnFindMiddle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindMiddle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFindMiddle.ForeColor = System.Drawing.Color.White;
            this.btnFindMiddle.Location = new System.Drawing.Point(3, 382);
            this.btnFindMiddle.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindMiddle.Name = "btnFindMiddle";
            this.btnFindMiddle.Size = new System.Drawing.Size(258, 31);
            this.btnFindMiddle.TabIndex = 43;
            this.btnFindMiddle.Text = "Find Middle Node";
            this.btnFindMiddle.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(5, 518);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(258, 31);
            this.btnClear.TabIndex = 40;
            this.btnClear.Text = "Clear List";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.Location = new System.Drawing.Point(3, 8);
            this.btnCreate.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(258, 31);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "Create Doubly List";
            this.btnCreate.UseVisualStyleBackColor = false;
            // 
            // btnCount
            // 
            this.btnCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnCount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCount.ForeColor = System.Drawing.Color.White;
            this.btnCount.Location = new System.Drawing.Point(5, 484);
            this.btnCount.Margin = new System.Windows.Forms.Padding(2);
            this.btnCount.Name = "btnCount";
            this.btnCount.Size = new System.Drawing.Size(258, 31);
            this.btnCount.TabIndex = 39;
            this.btnCount.Text = "Count Nodes";
            this.btnCount.UseVisualStyleBackColor = false;
            // 
            // btnInsertHead
            // 
            this.btnInsertHead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnInsertHead.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsertHead.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInsertHead.ForeColor = System.Drawing.Color.White;
            this.btnInsertHead.Location = new System.Drawing.Point(3, 42);
            this.btnInsertHead.Margin = new System.Windows.Forms.Padding(2);
            this.btnInsertHead.Name = "btnInsertHead";
            this.btnInsertHead.Size = new System.Drawing.Size(258, 31);
            this.btnInsertHead.TabIndex = 2;
            this.btnInsertHead.Text = "Insert at Head";
            this.btnInsertHead.UseVisualStyleBackColor = false;
            // 
            // btnReverse
            // 
            this.btnReverse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnReverse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReverse.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReverse.ForeColor = System.Drawing.Color.White;
            this.btnReverse.Location = new System.Drawing.Point(4, 348);
            this.btnReverse.Margin = new System.Windows.Forms.Padding(2);
            this.btnReverse.Name = "btnReverse";
            this.btnReverse.Size = new System.Drawing.Size(258, 31);
            this.btnReverse.TabIndex = 37;
            this.btnReverse.Text = "Reverse List";
            this.btnReverse.UseVisualStyleBackColor = false;
            // 
            // btnInsertAtPos
            // 
            this.btnInsertAtPos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnInsertAtPos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsertAtPos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInsertAtPos.ForeColor = System.Drawing.Color.White;
            this.btnInsertAtPos.Location = new System.Drawing.Point(3, 110);
            this.btnInsertAtPos.Margin = new System.Windows.Forms.Padding(2);
            this.btnInsertAtPos.Name = "btnInsertAtPos";
            this.btnInsertAtPos.Size = new System.Drawing.Size(258, 31);
            this.btnInsertAtPos.TabIndex = 28;
            this.btnInsertAtPos.Text = "Insert at Position";
            this.btnInsertAtPos.UseVisualStyleBackColor = false;
            // 
            // btnInsertTail
            // 
            this.btnInsertTail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnInsertTail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsertTail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInsertTail.ForeColor = System.Drawing.Color.White;
            this.btnInsertTail.Location = new System.Drawing.Point(3, 76);
            this.btnInsertTail.Margin = new System.Windows.Forms.Padding(2);
            this.btnInsertTail.Name = "btnInsertTail";
            this.btnInsertTail.Size = new System.Drawing.Size(258, 31);
            this.btnInsertTail.TabIndex = 27;
            this.btnInsertTail.Text = "Insert at Tail";
            this.btnInsertTail.UseVisualStyleBackColor = false;
            // 
            // btnSortDesc
            // 
            this.btnSortDesc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnSortDesc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSortDesc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSortDesc.ForeColor = System.Drawing.Color.White;
            this.btnSortDesc.Location = new System.Drawing.Point(4, 314);
            this.btnSortDesc.Margin = new System.Windows.Forms.Padding(2);
            this.btnSortDesc.Name = "btnSortDesc";
            this.btnSortDesc.Size = new System.Drawing.Size(258, 31);
            this.btnSortDesc.TabIndex = 36;
            this.btnSortDesc.Text = "Sort Descending";
            this.btnSortDesc.UseVisualStyleBackColor = false;
            // 
            // btnDeleteTail
            // 
            this.btnDeleteTail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnDeleteTail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteTail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeleteTail.ForeColor = System.Drawing.Color.White;
            this.btnDeleteTail.Location = new System.Drawing.Point(3, 178);
            this.btnDeleteTail.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteTail.Name = "btnDeleteTail";
            this.btnDeleteTail.Size = new System.Drawing.Size(258, 31);
            this.btnDeleteTail.TabIndex = 30;
            this.btnDeleteTail.Text = "Delete Tail";
            this.btnDeleteTail.UseVisualStyleBackColor = false;
            // 
            // btnSortAsc
            // 
            this.btnSortAsc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnSortAsc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSortAsc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSortAsc.ForeColor = System.Drawing.Color.White;
            this.btnSortAsc.Location = new System.Drawing.Point(3, 280);
            this.btnSortAsc.Margin = new System.Windows.Forms.Padding(2);
            this.btnSortAsc.Name = "btnSortAsc";
            this.btnSortAsc.Size = new System.Drawing.Size(258, 31);
            this.btnSortAsc.TabIndex = 35;
            this.btnSortAsc.Text = "Sort Ascending";
            this.btnSortAsc.UseVisualStyleBackColor = false;
            // 
            // btnDeleteHead
            // 
            this.btnDeleteHead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnDeleteHead.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteHead.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeleteHead.ForeColor = System.Drawing.Color.White;
            this.btnDeleteHead.Location = new System.Drawing.Point(3, 144);
            this.btnDeleteHead.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteHead.Name = "btnDeleteHead";
            this.btnDeleteHead.Size = new System.Drawing.Size(258, 31);
            this.btnDeleteHead.TabIndex = 29;
            this.btnDeleteHead.Text = "Delete Head";
            this.btnDeleteHead.UseVisualStyleBackColor = false;
            // 
            // btnFindMax
            // 
            this.btnFindMax.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnFindMax.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindMax.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFindMax.ForeColor = System.Drawing.Color.White;
            this.btnFindMax.Location = new System.Drawing.Point(3, 246);
            this.btnFindMax.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindMax.Name = "btnFindMax";
            this.btnFindMax.Size = new System.Drawing.Size(258, 31);
            this.btnFindMax.TabIndex = 34;
            this.btnFindMax.Text = "Find Maximum";
            this.btnFindMax.UseVisualStyleBackColor = false;
            // 
            // btnDeleteAtPos
            // 
            this.btnDeleteAtPos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnDeleteAtPos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteAtPos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeleteAtPos.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAtPos.Location = new System.Drawing.Point(3, 212);
            this.btnDeleteAtPos.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteAtPos.Name = "btnDeleteAtPos";
            this.btnDeleteAtPos.Size = new System.Drawing.Size(258, 31);
            this.btnDeleteAtPos.TabIndex = 31;
            this.btnDeleteAtPos.Text = "Delete at Position";
            this.btnDeleteAtPos.UseVisualStyleBackColor = false;
            // 
            // btnFindMin
            // 
            this.btnFindMin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnFindMin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindMin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFindMin.ForeColor = System.Drawing.Color.White;
            this.btnFindMin.Location = new System.Drawing.Point(3, 382);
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
            this.btnSearch.Location = new System.Drawing.Point(3, 348);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(258, 31);
            this.btnSearch.TabIndex = 32;
            this.btnSearch.Text = "Search Node";
            this.btnSearch.UseVisualStyleBackColor = false;
            // 
            // labelHeader
            // 
            this.labelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.labelHeader.Location = new System.Drawing.Point(46, 0);
            this.labelHeader.Margin = new System.Windows.Forms.Padding(2);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(987, 40);
            this.labelHeader.TabIndex = 24;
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
            // DoublyLinkedListVisualizer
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
            this.Name = "DoublyLinkedListVisualizer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Doubly Linked List";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DoublyLinkedListVisualizer_FormClosing);
            this.Load += new System.EventHandler(this.DoublyLinkedListVisualizer_Load);
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericSearchValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericPosition)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericNodeValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericListSize)).EndInit();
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
        private Label labelSearchValue;
        private NumericUpDown numericSearchValue;
        private Label labelListSize;
        private Label labelPosition;
        private NumericUpDown numericPosition;
        private Label labelNodeValue;
        private NumericUpDown numericNodeValue;
        private NumericUpDown numericListSize;
        private Panel panelButtons;
        private Button btnTraverseBackward;
        private Button btnTraverseForward;
        private Button btnFindMiddle;
        private Button btnClear;
        private Button btnCreate;
        private Button btnCount;
        private Button btnInsertHead;
        private Button btnReverse;
        private Button btnInsertAtPos;
        private Button btnInsertTail;
        private Button btnSortDesc;
        private Button btnDeleteTail;
        private Button btnSortAsc;
        private Button btnDeleteHead;
        private Button btnFindMax;
        private Button btnDeleteAtPos;
        private Button btnFindMin;
        private Button btnSearch;
        private Label labelHeader;
        private Label labelBack;
        private Panel panelHeader;
        private Label labelUserName;
    }
}