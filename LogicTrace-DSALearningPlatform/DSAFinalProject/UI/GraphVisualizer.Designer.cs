using System.Drawing;
using System.Windows.Forms;

namespace DSAFinalProject.UI
{
    partial class GraphVisualizer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GraphVisualizer));
            this.panelRight = new System.Windows.Forms.Panel();
            this.labelVisual = new System.Windows.Forms.Label();
            this.labelBack = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelUserName = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.btnFindCycle = new System.Windows.Forms.Button();
            this.btnFindConnectedComponents = new System.Windows.Forms.Button();
            this.btnClearGraph = new System.Windows.Forms.Button();
            this.btnCreateGraph = new System.Windows.Forms.Button();
            this.btnRemoveEdge = new System.Windows.Forms.Button();
            this.btnAddEdge = new System.Windows.Forms.Button();
            this.btnRemoveVertex = new System.Windows.Forms.Button();
            this.btnAddVertex = new System.Windows.Forms.Button();
            this.btnDFS = new System.Windows.Forms.Button();
            this.btnBFS = new System.Windows.Forms.Button();
            this.labelFrom = new System.Windows.Forms.Label();
            this.numericFrom = new System.Windows.Forms.NumericUpDown();
            this.labelTo = new System.Windows.Forms.Label();
            this.numericTo = new System.Windows.Forms.NumericUpDown();
            this.comboBoxGraphType = new System.Windows.Forms.ComboBox();
            this.labelGraphType = new System.Windows.Forms.Label();
            this.numericWeight = new System.Windows.Forms.NumericUpDown();
            this.labelWeight = new System.Windows.Forms.Label();
            this.labelOperations = new System.Windows.Forms.Label();
            this.labelCounter = new System.Windows.Forms.Label();
            this.btnUndo = new System.Windows.Forms.Button();
            this.btnRedo = new System.Windows.Forms.Button();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.panelRight.SuspendLayout();
            this.panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericWeight)).BeginInit();
            this.panelLeft.SuspendLayout();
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
            this.labelVisual.Size = new System.Drawing.Size(281, 46);
            this.labelVisual.TabIndex = 0;
            this.labelVisual.Text = "Graph Visualizer";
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
            // panelButtons
            // 
            this.panelButtons.AutoScroll = true;
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelButtons.Controls.Add(this.button1);
            this.panelButtons.Controls.Add(this.btnFindCycle);
            this.panelButtons.Controls.Add(this.btnFindConnectedComponents);
            this.panelButtons.Controls.Add(this.btnClearGraph);
            this.panelButtons.Controls.Add(this.btnCreateGraph);
            this.panelButtons.Controls.Add(this.btnRemoveEdge);
            this.panelButtons.Controls.Add(this.btnAddEdge);
            this.panelButtons.Controls.Add(this.btnRemoveVertex);
            this.panelButtons.Controls.Add(this.btnAddVertex);
            this.panelButtons.Controls.Add(this.btnDFS);
            this.panelButtons.Controls.Add(this.btnBFS);
            this.panelButtons.Location = new System.Drawing.Point(2, 217);
            this.panelButtons.Margin = new System.Windows.Forms.Padding(2);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(283, 349);
            this.panelButtons.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(3, 144);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(258, 31);
            this.button1.TabIndex = 62;
            this.button1.Text = "Add Weight";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btnFindCycle
            // 
            this.btnFindCycle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnFindCycle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindCycle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFindCycle.ForeColor = System.Drawing.Color.White;
            this.btnFindCycle.Location = new System.Drawing.Point(3, 314);
            this.btnFindCycle.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindCycle.Name = "btnFindCycle";
            this.btnFindCycle.Size = new System.Drawing.Size(258, 31);
            this.btnFindCycle.TabIndex = 61;
            this.btnFindCycle.Text = "Find Cycle";
            this.btnFindCycle.UseVisualStyleBackColor = false;
            // 
            // btnFindConnectedComponents
            // 
            this.btnFindConnectedComponents.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnFindConnectedComponents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindConnectedComponents.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFindConnectedComponents.ForeColor = System.Drawing.Color.White;
            this.btnFindConnectedComponents.Location = new System.Drawing.Point(3, 280);
            this.btnFindConnectedComponents.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindConnectedComponents.Name = "btnFindConnectedComponents";
            this.btnFindConnectedComponents.Size = new System.Drawing.Size(258, 31);
            this.btnFindConnectedComponents.TabIndex = 60;
            this.btnFindConnectedComponents.Text = "Find Connected Components";
            this.btnFindConnectedComponents.UseVisualStyleBackColor = false;
            // 
            // btnClearGraph
            // 
            this.btnClearGraph.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnClearGraph.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearGraph.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClearGraph.ForeColor = System.Drawing.Color.White;
            this.btnClearGraph.Location = new System.Drawing.Point(3, 348);
            this.btnClearGraph.Margin = new System.Windows.Forms.Padding(2);
            this.btnClearGraph.Name = "btnClearGraph";
            this.btnClearGraph.Size = new System.Drawing.Size(258, 31);
            this.btnClearGraph.TabIndex = 40;
            this.btnClearGraph.Text = "Clear Graph";
            this.btnClearGraph.UseVisualStyleBackColor = false;
            // 
            // btnCreateGraph
            // 
            this.btnCreateGraph.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.btnCreateGraph.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateGraph.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreateGraph.ForeColor = System.Drawing.Color.White;
            this.btnCreateGraph.Location = new System.Drawing.Point(3, 8);
            this.btnCreateGraph.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreateGraph.Name = "btnCreateGraph";
            this.btnCreateGraph.Size = new System.Drawing.Size(258, 31);
            this.btnCreateGraph.TabIndex = 1;
            this.btnCreateGraph.Text = "Create Graph";
            this.btnCreateGraph.UseVisualStyleBackColor = false;
            // 
            // btnRemoveEdge
            // 
            this.btnRemoveEdge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnRemoveEdge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveEdge.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRemoveEdge.ForeColor = System.Drawing.Color.White;
            this.btnRemoveEdge.Location = new System.Drawing.Point(3, 178);
            this.btnRemoveEdge.Margin = new System.Windows.Forms.Padding(2);
            this.btnRemoveEdge.Name = "btnRemoveEdge";
            this.btnRemoveEdge.Size = new System.Drawing.Size(258, 31);
            this.btnRemoveEdge.TabIndex = 27;
            this.btnRemoveEdge.Text = "Remove Edge";
            this.btnRemoveEdge.UseVisualStyleBackColor = false;
            // 
            // btnAddEdge
            // 
            this.btnAddEdge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnAddEdge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddEdge.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddEdge.ForeColor = System.Drawing.Color.White;
            this.btnAddEdge.Location = new System.Drawing.Point(3, 110);
            this.btnAddEdge.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddEdge.Name = "btnAddEdge";
            this.btnAddEdge.Size = new System.Drawing.Size(258, 31);
            this.btnAddEdge.TabIndex = 2;
            this.btnAddEdge.Text = "Add Edge";
            this.btnAddEdge.UseVisualStyleBackColor = false;
            // 
            // btnRemoveVertex
            // 
            this.btnRemoveVertex.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnRemoveVertex.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveVertex.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRemoveVertex.ForeColor = System.Drawing.Color.White;
            this.btnRemoveVertex.Location = new System.Drawing.Point(3, 76);
            this.btnRemoveVertex.Margin = new System.Windows.Forms.Padding(2);
            this.btnRemoveVertex.Name = "btnRemoveVertex";
            this.btnRemoveVertex.Size = new System.Drawing.Size(258, 31);
            this.btnRemoveVertex.TabIndex = 34;
            this.btnRemoveVertex.Text = "Remove Vertex";
            this.btnRemoveVertex.UseVisualStyleBackColor = false;
            // 
            // btnAddVertex
            // 
            this.btnAddVertex.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnAddVertex.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddVertex.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddVertex.ForeColor = System.Drawing.Color.White;
            this.btnAddVertex.Location = new System.Drawing.Point(3, 42);
            this.btnAddVertex.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddVertex.Name = "btnAddVertex";
            this.btnAddVertex.Size = new System.Drawing.Size(258, 31);
            this.btnAddVertex.TabIndex = 33;
            this.btnAddVertex.Text = "Add Vertex";
            this.btnAddVertex.UseVisualStyleBackColor = false;
            // 
            // btnDFS
            // 
            this.btnDFS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnDFS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDFS.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDFS.ForeColor = System.Drawing.Color.White;
            this.btnDFS.Location = new System.Drawing.Point(3, 246);
            this.btnDFS.Margin = new System.Windows.Forms.Padding(2);
            this.btnDFS.Name = "btnDFS";
            this.btnDFS.Size = new System.Drawing.Size(258, 31);
            this.btnDFS.TabIndex = 48;
            this.btnDFS.Text = "Depth First Search";
            this.btnDFS.UseVisualStyleBackColor = false;
            // 
            // btnBFS
            // 
            this.btnBFS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnBFS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBFS.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBFS.ForeColor = System.Drawing.Color.White;
            this.btnBFS.Location = new System.Drawing.Point(3, 212);
            this.btnBFS.Margin = new System.Windows.Forms.Padding(2);
            this.btnBFS.Name = "btnBFS";
            this.btnBFS.Size = new System.Drawing.Size(258, 31);
            this.btnBFS.TabIndex = 47;
            this.btnBFS.Text = "Breadth First Search";
            this.btnBFS.UseVisualStyleBackColor = false;
            // 
            // labelFrom
            // 
            this.labelFrom.AutoSize = true;
            this.labelFrom.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelFrom.ForeColor = System.Drawing.Color.White;
            this.labelFrom.Location = new System.Drawing.Point(12, 50);
            this.labelFrom.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelFrom.Name = "labelFrom";
            this.labelFrom.Size = new System.Drawing.Size(48, 19);
            this.labelFrom.TabIndex = 54;
            this.labelFrom.Text = "From:";
            // 
            // numericFrom
            // 
            this.numericFrom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.numericFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericFrom.Location = new System.Drawing.Point(145, 49);
            this.numericFrom.Margin = new System.Windows.Forms.Padding(2);
            this.numericFrom.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericFrom.Name = "numericFrom";
            this.numericFrom.Size = new System.Drawing.Size(132, 25);
            this.numericFrom.TabIndex = 55;
            this.numericFrom.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelTo
            // 
            this.labelTo.AutoSize = true;
            this.labelTo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelTo.ForeColor = System.Drawing.Color.White;
            this.labelTo.Location = new System.Drawing.Point(12, 82);
            this.labelTo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTo.Name = "labelTo";
            this.labelTo.Size = new System.Drawing.Size(29, 19);
            this.labelTo.TabIndex = 56;
            this.labelTo.Text = "To:";
            // 
            // numericTo
            // 
            this.numericTo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.numericTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericTo.Location = new System.Drawing.Point(145, 81);
            this.numericTo.Margin = new System.Windows.Forms.Padding(2);
            this.numericTo.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericTo.Name = "numericTo";
            this.numericTo.Size = new System.Drawing.Size(133, 25);
            this.numericTo.TabIndex = 57;
            this.numericTo.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // comboBoxGraphType
            // 
            this.comboBoxGraphType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.comboBoxGraphType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxGraphType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboBoxGraphType.FormattingEnabled = true;
            this.comboBoxGraphType.Items.AddRange(new object[] {
            "Undirected",
            "Directed",
            "Weighted"});
            this.comboBoxGraphType.Location = new System.Drawing.Point(145, 113);
            this.comboBoxGraphType.Margin = new System.Windows.Forms.Padding(2);
            this.comboBoxGraphType.Name = "comboBoxGraphType";
            this.comboBoxGraphType.Size = new System.Drawing.Size(132, 25);
            this.comboBoxGraphType.TabIndex = 58;
            // 
            // labelGraphType
            // 
            this.labelGraphType.AutoSize = true;
            this.labelGraphType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelGraphType.ForeColor = System.Drawing.Color.White;
            this.labelGraphType.Location = new System.Drawing.Point(12, 117);
            this.labelGraphType.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelGraphType.Name = "labelGraphType";
            this.labelGraphType.Size = new System.Drawing.Size(90, 19);
            this.labelGraphType.TabIndex = 59;
            this.labelGraphType.Text = "Graph Type:";
            // 
            // numericWeight
            // 
            this.numericWeight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.numericWeight.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericWeight.Location = new System.Drawing.Point(147, 146);
            this.numericWeight.Margin = new System.Windows.Forms.Padding(2);
            this.numericWeight.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericWeight.Name = "numericWeight";
            this.numericWeight.Size = new System.Drawing.Size(131, 25);
            this.numericWeight.TabIndex = 12;
            this.numericWeight.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelWeight
            // 
            this.labelWeight.AutoSize = true;
            this.labelWeight.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelWeight.ForeColor = System.Drawing.Color.White;
            this.labelWeight.Location = new System.Drawing.Point(12, 149);
            this.labelWeight.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelWeight.Name = "labelWeight";
            this.labelWeight.Size = new System.Drawing.Size(61, 19);
            this.labelWeight.TabIndex = 11;
            this.labelWeight.Text = "Weight:";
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
            this.labelCounter.Text = "0/11";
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
            // panelLeft
            // 
            this.panelLeft.AutoScroll = true;
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(51)))), ((int)(((byte)(53)))));
            this.panelLeft.Controls.Add(this.btnRedo);
            this.panelLeft.Controls.Add(this.btnUndo);
            this.panelLeft.Controls.Add(this.labelGraphType);
            this.panelLeft.Controls.Add(this.labelCounter);
            this.panelLeft.Controls.Add(this.comboBoxGraphType);
            this.panelLeft.Controls.Add(this.labelOperations);
            this.panelLeft.Controls.Add(this.numericTo);
            this.panelLeft.Controls.Add(this.labelWeight);
            this.panelLeft.Controls.Add(this.labelTo);
            this.panelLeft.Controls.Add(this.numericWeight);
            this.panelLeft.Controls.Add(this.numericFrom);
            this.panelLeft.Controls.Add(this.panelButtons);
            this.panelLeft.Controls.Add(this.labelFrom);
            this.panelLeft.Location = new System.Drawing.Point(0, 42);
            this.panelLeft.Margin = new System.Windows.Forms.Padding(2);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(287, 568);
            this.panelLeft.TabIndex = 1;
            // 
            // GraphVisualizer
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
            this.Name = "GraphVisualizer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Graph";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GraphVisualizer_FormClosing);
            this.Load += new System.EventHandler(this.GraphVisualizer_Load);
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericWeight)).EndInit();
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Panel panelRight;
        private Label labelVisual;
        private Label labelBack;
        private Panel panelHeader;
        private Label labelUserName;
        private Panel panelButtons;
        private Button btnFindCycle;
        private Button btnFindConnectedComponents;
        private Button btnClearGraph;
        private Button btnCreateGraph;
        private Button btnRemoveEdge;
        private Button btnAddEdge;
        private Button btnRemoveVertex;
        private Button btnAddVertex;
        private Button btnDFS;
        private Button btnBFS;
        private Label labelFrom;
        private NumericUpDown numericFrom;
        private Label labelTo;
        private NumericUpDown numericTo;
        private ComboBox comboBoxGraphType;
        private Label labelGraphType;
        private NumericUpDown numericWeight;
        private Label labelWeight;
        private Label labelOperations;
        private Label labelCounter;
        private Button btnUndo;
        private Button btnRedo;
        private Panel panelLeft;
        private Button button1;
    }
}