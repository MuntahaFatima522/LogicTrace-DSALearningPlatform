using System.Drawing;
using System.Windows.Forms;

namespace DSAFinalProject.UI
{
    partial class LinkedListVisualizer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LinkedListVisualizer));
            this.panelRight = new System.Windows.Forms.Panel();
            this.labelLinkedListVisual = new System.Windows.Forms.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.btnRedo = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.labelSearchValue = new System.Windows.Forms.Label();
            this.numericSearchValue = new System.Windows.Forms.NumericUpDown();
            this.labelLinkedListSize = new System.Windows.Forms.Label();
            this.labelPosition = new System.Windows.Forms.Label();
            this.numericPosition = new System.Windows.Forms.NumericUpDown();
            this.labelNodeValue = new System.Windows.Forms.Label();
            this.numericNodeValue = new System.Windows.Forms.NumericUpDown();
            this.numericListSize = new System.Windows.Forms.NumericUpDown();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnRemoveDuplicates = new System.Windows.Forms.Button();
            this.btnFindMiddle = new System.Windows.Forms.Button();
            this.btnDetectCycle = new System.Windows.Forms.Button();
            this.btnClearList = new System.Windows.Forms.Button();
            this.btnCreateList = new System.Windows.Forms.Button();
            this.btnCountNodes = new System.Windows.Forms.Button();
            this.btnInsertHead = new System.Windows.Forms.Button();
            this.btnReverseList = new System.Windows.Forms.Button();
            this.btnInsertAtPosition = new System.Windows.Forms.Button();
            this.btnInsertTail = new System.Windows.Forms.Button();
            this.btnSortDesc = new System.Windows.Forms.Button();
            this.btnDeleteTail = new System.Windows.Forms.Button();
            this.btnSortAsc = new System.Windows.Forms.Button();
            this.btnDeleteHead = new System.Windows.Forms.Button();
            this.btnFindMax = new System.Windows.Forms.Button();
            this.btnDeleteAtPosition = new System.Windows.Forms.Button();
            this.btnFindMin = new System.Windows.Forms.Button();
            this.btnSearchNode = new System.Windows.Forms.Button();
            this.labelBackButton = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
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
            this.panelRight.Controls.Add(this.labelLinkedListVisual);
            this.panelRight.Location = new System.Drawing.Point(291, 37);
            this.panelRight.Margin = new System.Windows.Forms.Padding(2);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(742, 539);
            this.panelRight.TabIndex = 23;
            // 
            // labelLinkedListVisual
            // 
            this.labelLinkedListVisual.AutoSize = true;
            this.labelLinkedListVisual.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLinkedListVisual.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.labelLinkedListVisual.Location = new System.Drawing.Point(8, 8);
            this.labelLinkedListVisual.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelLinkedListVisual.Name = "labelLinkedListVisual";
            this.labelLinkedListVisual.Size = new System.Drawing.Size(354, 46);
            this.labelLinkedListVisual.TabIndex = 0;
            this.labelLinkedListVisual.Text = "Linked List Visualizer";
            // 
            // panelLeft
            // 
            this.panelLeft.AutoScroll = true;
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelLeft.Controls.Add(this.btnRedo);
            this.panelLeft.Controls.Add(this.btnUndo);
            this.panelLeft.Controls.Add(this.label2);
            this.panelLeft.Controls.Add(this.label1);
            this.panelLeft.Controls.Add(this.labelSearchValue);
            this.panelLeft.Controls.Add(this.numericSearchValue);
            this.panelLeft.Controls.Add(this.labelLinkedListSize);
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
            this.panelLeft.TabIndex = 21;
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
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(204, 11);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 30);
            this.label2.TabIndex = 17;
            this.label2.Text = "0/16";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(11, 11);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 30);
            this.label1.TabIndex = 1;
            this.label1.Text = "Operations";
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
            // labelLinkedListSize
            // 
            this.labelLinkedListSize.AutoSize = true;
            this.labelLinkedListSize.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelLinkedListSize.ForeColor = System.Drawing.Color.White;
            this.labelLinkedListSize.Location = new System.Drawing.Point(12, 55);
            this.labelLinkedListSize.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelLinkedListSize.Name = "labelLinkedListSize";
            this.labelLinkedListSize.Size = new System.Drawing.Size(97, 19);
            this.labelLinkedListSize.TabIndex = 9;
            this.labelLinkedListSize.Text = "Initial Nodes:";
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
            5,
            0,
            0,
            0});
            // 
            // panelButtons
            // 
            this.panelButtons.AutoScroll = true;
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelButtons.Controls.Add(this.btnRemoveDuplicates);
            this.panelButtons.Controls.Add(this.btnFindMiddle);
            this.panelButtons.Controls.Add(this.btnDetectCycle);
            this.panelButtons.Controls.Add(this.btnClearList);
            this.panelButtons.Controls.Add(this.btnCreateList);
            this.panelButtons.Controls.Add(this.btnCountNodes);
            this.panelButtons.Controls.Add(this.btnInsertHead);
            this.panelButtons.Controls.Add(this.btnReverseList);
            this.panelButtons.Controls.Add(this.btnInsertAtPosition);
            this.panelButtons.Controls.Add(this.btnInsertTail);
            this.panelButtons.Controls.Add(this.btnSortDesc);
            this.panelButtons.Controls.Add(this.btnDeleteTail);
            this.panelButtons.Controls.Add(this.btnSortAsc);
            this.panelButtons.Controls.Add(this.btnDeleteHead);
            this.panelButtons.Controls.Add(this.btnFindMax);
            this.panelButtons.Controls.Add(this.btnDeleteAtPosition);
            this.panelButtons.Controls.Add(this.btnFindMin);
            this.panelButtons.Controls.Add(this.btnSearchNode);
            this.panelButtons.Location = new System.Drawing.Point(2, 217);
            this.panelButtons.Margin = new System.Windows.Forms.Padding(2);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(283, 349);
            this.panelButtons.TabIndex = 1;
            // 
            // btnRemoveDuplicates
            // 
            this.btnRemoveDuplicates.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnRemoveDuplicates.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveDuplicates.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRemoveDuplicates.ForeColor = System.Drawing.Color.White;
            this.btnRemoveDuplicates.Location = new System.Drawing.Point(3, 484);
            this.btnRemoveDuplicates.Margin = new System.Windows.Forms.Padding(2);
            this.btnRemoveDuplicates.Name = "btnRemoveDuplicates";
            this.btnRemoveDuplicates.Size = new System.Drawing.Size(258, 31);
            this.btnRemoveDuplicates.TabIndex = 43;
            this.btnRemoveDuplicates.Text = "Remove Duplicates";
            this.btnRemoveDuplicates.UseVisualStyleBackColor = false;
            // 
            // btnFindMiddle
            // 
            this.btnFindMiddle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnFindMiddle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindMiddle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFindMiddle.ForeColor = System.Drawing.Color.White;
            this.btnFindMiddle.Location = new System.Drawing.Point(3, 450);
            this.btnFindMiddle.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindMiddle.Name = "btnFindMiddle";
            this.btnFindMiddle.Size = new System.Drawing.Size(258, 31);
            this.btnFindMiddle.TabIndex = 42;
            this.btnFindMiddle.Text = "Find Middle";
            this.btnFindMiddle.UseVisualStyleBackColor = false;
            // 
            // btnDetectCycle
            // 
            this.btnDetectCycle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnDetectCycle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetectCycle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDetectCycle.ForeColor = System.Drawing.Color.White;
            this.btnDetectCycle.Location = new System.Drawing.Point(3, 416);
            this.btnDetectCycle.Margin = new System.Windows.Forms.Padding(2);
            this.btnDetectCycle.Name = "btnDetectCycle";
            this.btnDetectCycle.Size = new System.Drawing.Size(258, 31);
            this.btnDetectCycle.TabIndex = 41;
            this.btnDetectCycle.Text = "Detect Cycle";
            this.btnDetectCycle.UseVisualStyleBackColor = false;
            // 
            // btnClearList
            // 
            this.btnClearList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnClearList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearList.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClearList.ForeColor = System.Drawing.Color.White;
            this.btnClearList.Location = new System.Drawing.Point(5, 518);
            this.btnClearList.Margin = new System.Windows.Forms.Padding(2);
            this.btnClearList.Name = "btnClearList";
            this.btnClearList.Size = new System.Drawing.Size(258, 31);
            this.btnClearList.TabIndex = 40;
            this.btnClearList.Text = "Clear List";
            this.btnClearList.UseVisualStyleBackColor = false;
            // 
            // btnCreateList
            // 
            this.btnCreateList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.btnCreateList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateList.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreateList.ForeColor = System.Drawing.Color.White;
            this.btnCreateList.Location = new System.Drawing.Point(3, 8);
            this.btnCreateList.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreateList.Name = "btnCreateList";
            this.btnCreateList.Size = new System.Drawing.Size(258, 31);
            this.btnCreateList.TabIndex = 1;
            this.btnCreateList.Text = "Create Linked List";
            this.btnCreateList.UseVisualStyleBackColor = false;
            // 
            // btnCountNodes
            // 
            this.btnCountNodes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnCountNodes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCountNodes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCountNodes.ForeColor = System.Drawing.Color.White;
            this.btnCountNodes.Location = new System.Drawing.Point(5, 518);
            this.btnCountNodes.Margin = new System.Windows.Forms.Padding(2);
            this.btnCountNodes.Name = "btnCountNodes";
            this.btnCountNodes.Size = new System.Drawing.Size(258, 31);
            this.btnCountNodes.TabIndex = 39;
            this.btnCountNodes.Text = "Count Nodes";
            this.btnCountNodes.UseVisualStyleBackColor = false;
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
            // btnReverseList
            // 
            this.btnReverseList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnReverseList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReverseList.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReverseList.ForeColor = System.Drawing.Color.White;
            this.btnReverseList.Location = new System.Drawing.Point(4, 484);
            this.btnReverseList.Margin = new System.Windows.Forms.Padding(2);
            this.btnReverseList.Name = "btnReverseList";
            this.btnReverseList.Size = new System.Drawing.Size(258, 31);
            this.btnReverseList.TabIndex = 37;
            this.btnReverseList.Text = "Reverse List";
            this.btnReverseList.UseVisualStyleBackColor = false;
            // 
            // btnInsertAtPosition
            // 
            this.btnInsertAtPosition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnInsertAtPosition.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsertAtPosition.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInsertAtPosition.ForeColor = System.Drawing.Color.White;
            this.btnInsertAtPosition.Location = new System.Drawing.Point(3, 110);
            this.btnInsertAtPosition.Margin = new System.Windows.Forms.Padding(2);
            this.btnInsertAtPosition.Name = "btnInsertAtPosition";
            this.btnInsertAtPosition.Size = new System.Drawing.Size(258, 31);
            this.btnInsertAtPosition.TabIndex = 28;
            this.btnInsertAtPosition.Text = "Insert at Position";
            this.btnInsertAtPosition.UseVisualStyleBackColor = false;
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
            this.btnSortDesc.Location = new System.Drawing.Point(4, 382);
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
            this.btnSortAsc.Location = new System.Drawing.Point(3, 348);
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
            this.btnFindMax.Location = new System.Drawing.Point(3, 280);
            this.btnFindMax.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindMax.Name = "btnFindMax";
            this.btnFindMax.Size = new System.Drawing.Size(258, 31);
            this.btnFindMax.TabIndex = 34;
            this.btnFindMax.Text = "Find Maximum";
            this.btnFindMax.UseVisualStyleBackColor = false;
            // 
            // btnDeleteAtPosition
            // 
            this.btnDeleteAtPosition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnDeleteAtPosition.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteAtPosition.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeleteAtPosition.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAtPosition.Location = new System.Drawing.Point(3, 212);
            this.btnDeleteAtPosition.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteAtPosition.Name = "btnDeleteAtPosition";
            this.btnDeleteAtPosition.Size = new System.Drawing.Size(258, 31);
            this.btnDeleteAtPosition.TabIndex = 31;
            this.btnDeleteAtPosition.Text = "Delete at Position";
            this.btnDeleteAtPosition.UseVisualStyleBackColor = false;
            // 
            // btnFindMin
            // 
            this.btnFindMin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnFindMin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindMin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFindMin.ForeColor = System.Drawing.Color.White;
            this.btnFindMin.Location = new System.Drawing.Point(3, 246);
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
            this.btnSearchNode.Location = new System.Drawing.Point(3, 314);
            this.btnSearchNode.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearchNode.Name = "btnSearchNode";
            this.btnSearchNode.Size = new System.Drawing.Size(258, 31);
            this.btnSearchNode.TabIndex = 32;
            this.btnSearchNode.Text = "Search Node";
            this.btnSearchNode.UseVisualStyleBackColor = false;
            // 
            // labelBackButton
            // 
            this.labelBackButton.AutoSize = true;
            this.labelBackButton.BackColor = System.Drawing.Color.White;
            this.labelBackButton.Font = new System.Drawing.Font("Segoe UI Black", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBackButton.ForeColor = System.Drawing.Color.Black;
            this.labelBackButton.Location = new System.Drawing.Point(1, -1);
            this.labelBackButton.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelBackButton.Name = "labelBackButton";
            this.labelBackButton.Size = new System.Drawing.Size(45, 41);
            this.labelBackButton.TabIndex = 25;
            this.labelBackButton.Text = "◀";
            this.labelBackButton.Click += new System.EventHandler(this.labelBackButton_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.flowLayoutPanel1.Location = new System.Drawing.Point(46, 0);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(987, 40);
            this.flowLayoutPanel1.TabIndex = 24;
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
            // LinkedListVisualizer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1034, 611);
            this.Controls.Add(this.labelUserName);
            this.Controls.Add(this.labelBackButton);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximumSize = new System.Drawing.Size(1050, 650);
            this.MinimumSize = new System.Drawing.Size(1050, 650);
            this.Name = "LinkedListVisualizer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Linked List";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LinkedListVisualizer_FormClosing);
            this.Load += new System.EventHandler(this.LinkedListVisualizer_Load);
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
        private Label labelLinkedListVisual;
        private Panel panelLeft;
        private Label labelSearchValue;
        private NumericUpDown numericSearchValue;
        private Label labelLinkedListSize;
        private Label labelPosition;
        private NumericUpDown numericPosition;
        private Label labelNodeValue;
        private NumericUpDown numericNodeValue;
        private NumericUpDown numericListSize;
        private Panel panelButtons;
        private Button btnCreateList;
        private Button btnInsertHead;
        private Label labelBackButton;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnClearList;
        private Button btnCountNodes;
        private Button btnReverseList;
        private Button btnSortDesc;
        private Button btnSortAsc;
        private Button btnFindMax;
        private Button btnFindMin;
        private Button btnSearchNode;
        private Button btnDeleteHead;
        private Button btnInsertAtPosition;
        private Button btnInsertTail;
        private Button btnDeleteTail;
        private Button btnDeleteAtPosition;
        private Label label2;
        private Label label1;
        private Button btnUndo;
        private Button btnRedo;
        private Button btnDetectCycle;
        private Button btnFindMiddle;
        private Button btnRemoveDuplicates;
        private Label labelUserName;
    }
}