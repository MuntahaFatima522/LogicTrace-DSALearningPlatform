using System.Drawing;
using System.Windows.Forms;

namespace DSAFinalProject.UI
{
    partial class ArrayVisualizer
    {
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ArrayVisualizer));
            this.panelRight = new System.Windows.Forms.Panel();
            this.labelArrayVisual = new System.Windows.Forms.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.labelSearchValue = new System.Windows.Forms.Label();
            this.numericSearchValue = new System.Windows.Forms.NumericUpDown();
            this.labelArraySize = new System.Windows.Forms.Label();
            this.labelIndex = new System.Windows.Forms.Label();
            this.numericIndex = new System.Windows.Forms.NumericUpDown();
            this.labelElementValue = new System.Windows.Forms.Label();
            this.numericElementValue = new System.Windows.Forms.NumericUpDown();
            this.numericArraySize = new System.Windows.Forms.NumericUpDown();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnCreateArray = new System.Windows.Forms.Button();
            this.btnInsertStart = new System.Windows.Forms.Button();
            this.btnReverse = new System.Windows.Forms.Button();
            this.btnResize = new System.Windows.Forms.Button();
            this.btnInsertEnd = new System.Windows.Forms.Button();
            this.btnInsertAtIndex = new System.Windows.Forms.Button();
            this.btnSortDesc = new System.Windows.Forms.Button();
            this.btnDeleteEnd = new System.Windows.Forms.Button();
            this.btnSortAsc = new System.Windows.Forms.Button();
            this.btnDeleteStart = new System.Windows.Forms.Button();
            this.btnFindMax = new System.Windows.Forms.Button();
            this.btnDeleteAtIndex = new System.Windows.Forms.Button();
            this.btnFindMin = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panelRight.SuspendLayout();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericSearchValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericIndex)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericElementValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericArraySize)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelRight
            // 
            this.panelRight.AutoScroll = true;
            this.panelRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelRight.Controls.Add(this.labelArrayVisual);
            this.panelRight.Location = new System.Drawing.Point(291, 37);
            this.panelRight.Margin = new System.Windows.Forms.Padding(2);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(742, 571);
            this.panelRight.TabIndex = 23;
            // 
            // labelArrayVisual
            // 
            this.labelArrayVisual.AutoSize = true;
            this.labelArrayVisual.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelArrayVisual.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.labelArrayVisual.Location = new System.Drawing.Point(8, 8);
            this.labelArrayVisual.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelArrayVisual.Name = "labelArrayVisual";
            this.labelArrayVisual.Size = new System.Drawing.Size(272, 46);
            this.labelArrayVisual.TabIndex = 0;
            this.labelArrayVisual.Text = "Array Visualizer";
            // 
            // panelLeft
            // 
            this.panelLeft.AutoScroll = true;
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelLeft.Controls.Add(this.button3);
            this.panelLeft.Controls.Add(this.button2);
            this.panelLeft.Controls.Add(this.label2);
            this.panelLeft.Controls.Add(this.label1);
            this.panelLeft.Controls.Add(this.labelSearchValue);
            this.panelLeft.Controls.Add(this.numericSearchValue);
            this.panelLeft.Controls.Add(this.labelArraySize);
            this.panelLeft.Controls.Add(this.labelIndex);
            this.panelLeft.Controls.Add(this.numericIndex);
            this.panelLeft.Controls.Add(this.labelElementValue);
            this.panelLeft.Controls.Add(this.numericElementValue);
            this.panelLeft.Controls.Add(this.numericArraySize);
            this.panelLeft.Controls.Add(this.panelButtons);
            this.panelLeft.Location = new System.Drawing.Point(0, 42);
            this.panelLeft.Margin = new System.Windows.Forms.Padding(2);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(287, 568);
            this.panelLeft.TabIndex = 21;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.White;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.button3.Location = new System.Drawing.Point(145, 181);
            this.button3.Margin = new System.Windows.Forms.Padding(2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(134, 31);
            this.button3.TabIndex = 42;
            this.button3.Text = "REDO ⟳";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.button2.Location = new System.Drawing.Point(5, 181);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(134, 31);
            this.button2.TabIndex = 41;
            this.button2.Text = "UNDO ⟲";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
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
            this.label2.Text = "0/15";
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
            // labelArraySize
            // 
            this.labelArraySize.AutoSize = true;
            this.labelArraySize.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelArraySize.ForeColor = System.Drawing.Color.White;
            this.labelArraySize.Location = new System.Drawing.Point(12, 55);
            this.labelArraySize.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelArraySize.Name = "labelArraySize";
            this.labelArraySize.Size = new System.Drawing.Size(82, 19);
            this.labelArraySize.TabIndex = 9;
            this.labelArraySize.Text = "Array Size:";
            // 
            // labelIndex
            // 
            this.labelIndex.AutoSize = true;
            this.labelIndex.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelIndex.ForeColor = System.Drawing.Color.White;
            this.labelIndex.Location = new System.Drawing.Point(12, 116);
            this.labelIndex.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelIndex.Name = "labelIndex";
            this.labelIndex.Size = new System.Drawing.Size(50, 19);
            this.labelIndex.TabIndex = 13;
            this.labelIndex.Text = "Index:";
            // 
            // numericIndex
            // 
            this.numericIndex.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.numericIndex.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericIndex.Location = new System.Drawing.Point(147, 113);
            this.numericIndex.Margin = new System.Windows.Forms.Padding(2);
            this.numericIndex.Maximum = new decimal(new int[] {
            19,
            0,
            0,
            0});
            this.numericIndex.Name = "numericIndex";
            this.numericIndex.Size = new System.Drawing.Size(131, 25);
            this.numericIndex.TabIndex = 14;
            // 
            // labelElementValue
            // 
            this.labelElementValue.AutoSize = true;
            this.labelElementValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelElementValue.ForeColor = System.Drawing.Color.White;
            this.labelElementValue.Location = new System.Drawing.Point(12, 85);
            this.labelElementValue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelElementValue.Name = "labelElementValue";
            this.labelElementValue.Size = new System.Drawing.Size(49, 19);
            this.labelElementValue.TabIndex = 11;
            this.labelElementValue.Text = "Value:";
            // 
            // numericElementValue
            // 
            this.numericElementValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.numericElementValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericElementValue.Location = new System.Drawing.Point(147, 83);
            this.numericElementValue.Margin = new System.Windows.Forms.Padding(2);
            this.numericElementValue.Minimum = new decimal(new int[] {
            -100,
            0,
            0,
            -2147483648});
            this.numericElementValue.Name = "numericElementValue";
            this.numericElementValue.Size = new System.Drawing.Size(131, 25);
            this.numericElementValue.TabIndex = 12;
            this.numericElementValue.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numericArraySize
            // 
            this.numericArraySize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.numericArraySize.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericArraySize.Location = new System.Drawing.Point(147, 53);
            this.numericArraySize.Margin = new System.Windows.Forms.Padding(2);
            this.numericArraySize.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numericArraySize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericArraySize.Name = "numericArraySize";
            this.numericArraySize.Size = new System.Drawing.Size(131, 25);
            this.numericArraySize.TabIndex = 10;
            this.numericArraySize.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // panelButtons
            // 
            this.panelButtons.AutoScroll = true;
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelButtons.Controls.Add(this.btnClear);
            this.panelButtons.Controls.Add(this.btnCreateArray);
            this.panelButtons.Controls.Add(this.btnInsertStart);
            this.panelButtons.Controls.Add(this.btnReverse);
            this.panelButtons.Controls.Add(this.btnResize);
            this.panelButtons.Controls.Add(this.btnInsertEnd);
            this.panelButtons.Controls.Add(this.btnInsertAtIndex);
            this.panelButtons.Controls.Add(this.btnSortDesc);
            this.panelButtons.Controls.Add(this.btnDeleteEnd);
            this.panelButtons.Controls.Add(this.btnSortAsc);
            this.panelButtons.Controls.Add(this.btnDeleteStart);
            this.panelButtons.Controls.Add(this.btnFindMax);
            this.panelButtons.Controls.Add(this.btnDeleteAtIndex);
            this.panelButtons.Controls.Add(this.btnFindMin);
            this.panelButtons.Controls.Add(this.btnSearch);
            this.panelButtons.Location = new System.Drawing.Point(2, 217);
            this.panelButtons.Margin = new System.Windows.Forms.Padding(2);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(283, 349);
            this.panelButtons.TabIndex = 1;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(5, 484);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(258, 31);
            this.btnClear.TabIndex = 40;
            this.btnClear.Text = "Clear Array";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnCreateArray
            // 
            this.btnCreateArray.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.btnCreateArray.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateArray.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreateArray.ForeColor = System.Drawing.Color.White;
            this.btnCreateArray.Location = new System.Drawing.Point(3, 8);
            this.btnCreateArray.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreateArray.Name = "btnCreateArray";
            this.btnCreateArray.Size = new System.Drawing.Size(258, 31);
            this.btnCreateArray.TabIndex = 1;
            this.btnCreateArray.Text = "Create Array";
            this.btnCreateArray.UseVisualStyleBackColor = false;
            this.btnCreateArray.Click += new System.EventHandler(this.btnCreateArray_Click);
            // 
            // btnInsertStart
            // 
            this.btnInsertStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnInsertStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsertStart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInsertStart.ForeColor = System.Drawing.Color.White;
            this.btnInsertStart.Location = new System.Drawing.Point(3, 42);
            this.btnInsertStart.Margin = new System.Windows.Forms.Padding(2);
            this.btnInsertStart.Name = "btnInsertStart";
            this.btnInsertStart.Size = new System.Drawing.Size(258, 31);
            this.btnInsertStart.TabIndex = 2;
            this.btnInsertStart.Text = "Insert Start";
            this.btnInsertStart.UseVisualStyleBackColor = false;
            this.btnInsertStart.Click += new System.EventHandler(this.btnInsertStart_Click);
            // 
            // btnReverse
            // 
            this.btnReverse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnReverse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReverse.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReverse.ForeColor = System.Drawing.Color.White;
            this.btnReverse.Location = new System.Drawing.Point(4, 450);
            this.btnReverse.Margin = new System.Windows.Forms.Padding(2);
            this.btnReverse.Name = "btnReverse";
            this.btnReverse.Size = new System.Drawing.Size(258, 31);
            this.btnReverse.TabIndex = 37;
            this.btnReverse.Text = "Reverse Array";
            this.btnReverse.UseVisualStyleBackColor = false;
            this.btnReverse.Click += new System.EventHandler(this.btnReverse_Click);
            // 
            // btnResize
            // 
            this.btnResize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnResize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResize.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnResize.ForeColor = System.Drawing.Color.White;
            this.btnResize.Location = new System.Drawing.Point(4, 416);
            this.btnResize.Margin = new System.Windows.Forms.Padding(2);
            this.btnResize.Name = "btnResize";
            this.btnResize.Size = new System.Drawing.Size(258, 31);
            this.btnResize.TabIndex = 38;
            this.btnResize.Text = "Resize Array";
            this.btnResize.UseVisualStyleBackColor = false;
            this.btnResize.Click += new System.EventHandler(this.btnResize_Click);
            // 
            // btnInsertEnd
            // 
            this.btnInsertEnd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnInsertEnd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsertEnd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInsertEnd.ForeColor = System.Drawing.Color.White;
            this.btnInsertEnd.Location = new System.Drawing.Point(3, 76);
            this.btnInsertEnd.Margin = new System.Windows.Forms.Padding(2);
            this.btnInsertEnd.Name = "btnInsertEnd";
            this.btnInsertEnd.Size = new System.Drawing.Size(258, 31);
            this.btnInsertEnd.TabIndex = 27;
            this.btnInsertEnd.Text = "Insert End";
            this.btnInsertEnd.UseVisualStyleBackColor = false;
            this.btnInsertEnd.Click += new System.EventHandler(this.btnInsertEnd_Click);
            // 
            // btnInsertAtIndex
            // 
            this.btnInsertAtIndex.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnInsertAtIndex.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsertAtIndex.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInsertAtIndex.ForeColor = System.Drawing.Color.White;
            this.btnInsertAtIndex.Location = new System.Drawing.Point(3, 110);
            this.btnInsertAtIndex.Margin = new System.Windows.Forms.Padding(2);
            this.btnInsertAtIndex.Name = "btnInsertAtIndex";
            this.btnInsertAtIndex.Size = new System.Drawing.Size(258, 31);
            this.btnInsertAtIndex.TabIndex = 28;
            this.btnInsertAtIndex.Text = "Insert at Index";
            this.btnInsertAtIndex.UseVisualStyleBackColor = false;
            this.btnInsertAtIndex.Click += new System.EventHandler(this.btnInsertAtIndex_Click);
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
            this.btnSortDesc.Click += new System.EventHandler(this.btnSortDesc_Click);
            // 
            // btnDeleteEnd
            // 
            this.btnDeleteEnd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnDeleteEnd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteEnd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeleteEnd.ForeColor = System.Drawing.Color.White;
            this.btnDeleteEnd.Location = new System.Drawing.Point(3, 178);
            this.btnDeleteEnd.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteEnd.Name = "btnDeleteEnd";
            this.btnDeleteEnd.Size = new System.Drawing.Size(258, 31);
            this.btnDeleteEnd.TabIndex = 30;
            this.btnDeleteEnd.Text = "Delete End";
            this.btnDeleteEnd.UseVisualStyleBackColor = false;
            this.btnDeleteEnd.Click += new System.EventHandler(this.btnDeleteEnd_Click);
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
            this.btnSortAsc.Click += new System.EventHandler(this.btnSortAsc_Click);
            // 
            // btnDeleteStart
            // 
            this.btnDeleteStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnDeleteStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteStart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeleteStart.ForeColor = System.Drawing.Color.White;
            this.btnDeleteStart.Location = new System.Drawing.Point(3, 144);
            this.btnDeleteStart.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteStart.Name = "btnDeleteStart";
            this.btnDeleteStart.Size = new System.Drawing.Size(258, 31);
            this.btnDeleteStart.TabIndex = 29;
            this.btnDeleteStart.Text = "Delete Start";
            this.btnDeleteStart.UseVisualStyleBackColor = false;
            this.btnDeleteStart.Click += new System.EventHandler(this.btnDeleteStart_Click);
            // 
            // btnFindMax
            // 
            this.btnFindMax.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnFindMax.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindMax.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFindMax.ForeColor = System.Drawing.Color.White;
            this.btnFindMax.Location = new System.Drawing.Point(3, 314);
            this.btnFindMax.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindMax.Name = "btnFindMax";
            this.btnFindMax.Size = new System.Drawing.Size(258, 31);
            this.btnFindMax.TabIndex = 34;
            this.btnFindMax.Text = "Find Maximum";
            this.btnFindMax.UseVisualStyleBackColor = false;
            this.btnFindMax.Click += new System.EventHandler(this.btnFindMax_Click);
            // 
            // btnDeleteAtIndex
            // 
            this.btnDeleteAtIndex.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnDeleteAtIndex.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteAtIndex.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeleteAtIndex.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAtIndex.Location = new System.Drawing.Point(3, 212);
            this.btnDeleteAtIndex.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteAtIndex.Name = "btnDeleteAtIndex";
            this.btnDeleteAtIndex.Size = new System.Drawing.Size(258, 31);
            this.btnDeleteAtIndex.TabIndex = 31;
            this.btnDeleteAtIndex.Text = "Delete at Index";
            this.btnDeleteAtIndex.UseVisualStyleBackColor = false;
            this.btnDeleteAtIndex.Click += new System.EventHandler(this.btnDeleteAtIndex_Click);
            // 
            // btnFindMin
            // 
            this.btnFindMin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnFindMin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindMin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFindMin.ForeColor = System.Drawing.Color.White;
            this.btnFindMin.Location = new System.Drawing.Point(3, 280);
            this.btnFindMin.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindMin.Name = "btnFindMin";
            this.btnFindMin.Size = new System.Drawing.Size(258, 31);
            this.btnFindMin.TabIndex = 33;
            this.btnFindMin.Text = "Find Minimum";
            this.btnFindMin.UseVisualStyleBackColor = false;
            this.btnFindMin.Click += new System.EventHandler(this.btnFindMin_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(3, 246);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(258, 31);
            this.btnSearch.TabIndex = 32;
            this.btnSearch.Text = "Search Element";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.White;
            this.label6.Font = new System.Drawing.Font("Segoe UI Black", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(1, -1);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 41);
            this.label6.TabIndex = 25;
            this.label6.Text = "◀";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.label5.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(77, 4);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(121, 30);
            this.label5.TabIndex = 43;
            this.label5.Text = "UserName";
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
            // ArrayVisualizer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1034, 611);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximumSize = new System.Drawing.Size(1050, 650);
            this.MinimumSize = new System.Drawing.Size(1050, 650);
            this.Name = "ArrayVisualizer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Array";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ArrayVisualizer_FormClosing);
            this.Load += new System.EventHandler(this.ArrayVisualizer_Load);
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericSearchValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericIndex)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericElementValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericArraySize)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label labelArrayVisual;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Label labelSearchValue;
        private System.Windows.Forms.NumericUpDown numericSearchValue;
        private System.Windows.Forms.Label labelArraySize;
        private System.Windows.Forms.Label labelIndex;
        private System.Windows.Forms.NumericUpDown numericIndex;
        private System.Windows.Forms.Label labelElementValue;
        private System.Windows.Forms.NumericUpDown numericElementValue;
        private System.Windows.Forms.NumericUpDown numericArraySize;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnCreateArray;
        private System.Windows.Forms.Button btnInsertStart;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnResize;
        private System.Windows.Forms.Button btnReverse;
        private System.Windows.Forms.Button btnSortDesc;
        private System.Windows.Forms.Button btnSortAsc;
        private System.Windows.Forms.Button btnFindMax;
        private System.Windows.Forms.Button btnFindMin;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnDeleteStart;
        private System.Windows.Forms.Button btnInsertAtIndex;
        private System.Windows.Forms.Button btnInsertEnd;
        private System.Windows.Forms.Button btnDeleteEnd;
        private System.Windows.Forms.Button btnDeleteAtIndex;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label5;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}