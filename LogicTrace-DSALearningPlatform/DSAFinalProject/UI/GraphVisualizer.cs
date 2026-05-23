using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using DSAFinalProject.BL;
using DSAFinalProject.DataStructures;
using DSAFinalProject.DL;

namespace DSAFinalProject.UI
{
    public partial class GraphVisualizer : Form
    {
        private CustomGraph graph;
        private bool isGraphCreated = false;
        private int userId;
        private int dsId = 11; 
        private UserProgressCRUD progressCRUD;
        private DataStructureCRUD dataStructureCRUD;
        private OperationHistoryCRUD operationHistory;

        private int totalOperations = 11;
        private int completedOperations = 0;
        private float progressPercentage = 0;
        private HashSet<string> completedOperationTypes = new HashSet<string>();

        private Panel infoPanel;
        private Label lblProgress;
        private ProgressBar progressBar;
        private Label lblComplexity;
        private Button btnAttemptTest;
        private Panel visualizationContainer;
        private Panel drawingPanel;
        private Label lblOperationResult;
        private bool isUndoRedoInProgress = false;

        private const int HEADER_HEIGHT = 70;
        private const int STATS_HEIGHT = 100;
        private const int PADDING = 40;
        private const int NODE_RADIUS = 30;
        private const int EDGE_WIDTH = 3;

        private Dictionary<int, Point> vertexPositions;
        private Dictionary<Tuple<int, int>, int> edgeWeights;
        private List<int> visitedVertices;
        private Random random;

        private Stack<OperationState> undoStack = new Stack<OperationState>();
        private Stack<OperationState> redoStack = new Stack<OperationState>();

        private string lastOperationPerformed = "";
        private string lastOperationResult = "";
        private Color lastResultColor = Color.Black;

        private class OperationState
        {
            public Dictionary<int, List<int>> GraphData { get; set; }
            public bool IsGraphCreated { get; set; }
            public Dictionary<Tuple<int, int>, int> EdgeWeights { get; set; }
            public string OperationType { get; set; }
            public string OperationResult { get; set; }
            public Color ResultColor { get; set; }
            public int CompletedOperations { get; set; }
            public HashSet<string> CompletedOperationTypes { get; set; }
            public string GraphType { get; set; }
            public List<int> VisitedVertices { get; set; }
        }

  
        public class DoubleBufferedPanel : Panel
        {
            public DoubleBufferedPanel()
            {
                this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                              ControlStyles.UserPaint |
                              ControlStyles.ResizeRedraw |
                              ControlStyles.OptimizedDoubleBuffer, true);
                this.UpdateStyles();
            }
        }

        public GraphVisualizer()
        {
            InitializeComponent();

            comboBoxGraphType.SelectedIndex = 0;

            btnCreateGraph.Click += btnCreateGraph_Click;
            btnAddVertex.Click += btnAddVertex_Click;
            btnRemoveVertex.Click += btnRemoveVertex_Click;
            btnAddEdge.Click += btnAddEdge_Click;
            btnRemoveEdge.Click += btnRemoveEdge_Click;
            btnBFS.Click += btnBFS_Click;
            btnDFS.Click += btnDFS_Click;
            btnFindConnectedComponents.Click += btnFindConnectedComponents_Click;
            btnFindCycle.Click += btnFindCycle_Click;
            btnClearGraph.Click += btnClearGraph_Click;
            btnUndo.Click += btnUndo_Click;
            btnRedo.Click += btnRedo_Click;
            button1.Click += btnAddWeight_Click; 
            comboBoxGraphType.SelectedIndexChanged += comboBoxGraphType_SelectedIndexChanged;

            InitializeComponents();
            InitializeDataStructures();
            LoadUserProgress();
            UpdateUI();
            UpdateButtonStates();
        }

        private void InitializeComponents()
        {
            drawingPanel = new DoubleBufferedPanel
            {
                Location = new Point(0, 0),
                Size = new Size(800, 500),
                BackColor = Color.FromArgb(240, 245, 249)
            };
            drawingPanel.Paint += DrawingPanel_Paint;

            visualizationContainer = new Panel
            {
                Location = new Point(291, 37),
                Size = new Size(742, 425),
                BackColor = Color.FromArgb(240, 245, 249),
                AutoScroll = true,
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            visualizationContainer.Controls.Add(drawingPanel);

            infoPanel = new Panel
            {
                Location = new Point(291, 460),
                Size = new Size(742, 150),
                BackColor = Color.FromArgb(240, 245, 249),
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            lblProgress = new Label
            {
                Location = new Point(20, 5),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Text = "Progress: 0/11 (0%)",
                ForeColor = Color.DarkBlue
            };

            progressBar = new ProgressBar
            {
                Location = new Point(20, 35),
                Size = new Size(300, 25),
                Minimum = 0,
                Maximum = totalOperations
            };

            lblComplexity = new Label
            {
                Location = new Point(400, 15),
                Size = new Size(320, 100),
                Font = new Font("Segoe UI", 9),
                Text = "Time Complexities:\n" +
                      "Add Vertex: O(1)\n" +
                      "Add Edge: O(1)\n" +
                      "BFS/DFS: O(V+E)\n" +
                      "Connected Components: O(V+E)\n" +
                      "Cycle Detection: O(V+E)",
                ForeColor = Color.DarkSlateGray
            };

            btnAttemptTest = new Button
            {
                Location = new Point(20, 75),
                Size = new Size(150, 40),
                Text = "Attempt Test",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.LightGray,
                ForeColor = Color.Gray,
                Enabled = false
            };
            btnAttemptTest.Click += btnAttemptTest_Click;

            infoPanel.Controls.Add(lblProgress);
            infoPanel.Controls.Add(progressBar);
            infoPanel.Controls.Add(lblComplexity);
            infoPanel.Controls.Add(btnAttemptTest);

            this.Controls.Remove(panelRight);
            this.Controls.Add(visualizationContainer);
            this.Controls.Add(infoPanel);

            this.Height = 650;
            this.Width = 1100;

            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.ResizeRedraw |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
            this.DoubleBuffered = true;

            vertexPositions = new Dictionary<int, Point>();
            edgeWeights = new Dictionary<Tuple<int, int>, int>();
            visitedVertices = new List<int>();
            random = new Random();
        }

        private void DisplayOperationResult(string result, Color color)
        {
            lastOperationResult = result;
            lastResultColor = color;

            if (lblOperationResult == null)
            {
                lblOperationResult = new Label
                {
                    Location = new Point(20, 70),
                    Size = new Size(750, 40),
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    ForeColor = color,
                    Text = result,
                    BackColor = Color.Transparent,
                    AutoSize = true
                };
                drawingPanel.Controls.Add(lblOperationResult);
            }
            else
            {
                lblOperationResult.Text = result;
                lblOperationResult.ForeColor = color;
                lblOperationResult.Visible = true;
            }

            drawingPanel.Invalidate();
        }

        private void ClearOperationResult()
        {
            lastOperationResult = "";

            if (lblOperationResult != null)
            {
                lblOperationResult.Text = "";
                lblOperationResult.Visible = false;
            }
        }

        private void UpdateButtonStates()
        {
            bool isWeighted = comboBoxGraphType.SelectedItem?.ToString() == "Weighted";
            button1.Enabled = isWeighted && isGraphCreated && graph != null && graph.VertexCount > 0;
            labelWeight.Enabled = isWeighted;
            numericWeight.Enabled = isWeighted;

            button1.BackColor = button1.Enabled ?
                Color.FromArgb(60, 140, 140) :
                Color.FromArgb(150, 150, 150);
        }

        private void DrawingPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.ResetTransform();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(240, 245, 249));

            DrawHeader(g);

            if (graph == null || graph.VertexCount == 0)
            {
                DrawEmptyState(g);
                return;
            }

            CalculateVertexPositions();

            DrawEdges(g);

            DrawVertices(g);

            DrawStatistics(g);
        }

        private void DrawHeader(Graphics g)
        {
            using (var titleBrush = new SolidBrush(Color.FromArgb(8, 51, 53)))
            {
                string graphType = comboBoxGraphType.SelectedItem?.ToString() ?? "Undirected";
                g.DrawString($"Graph Visualization ({graphType})",
                           new Font("Segoe UI", 20, FontStyle.Bold),
                           titleBrush, 20, 20);
            }
        }

        private void DrawEmptyState(Graphics g)
        {
            using (Font emptyFont = new Font("Segoe UI", 12))
            using (Brush emptyBrush = new SolidBrush(Color.Gray))
            {
                string message = isGraphCreated
                    ? "Graph is empty. Use operations to add vertices."
                    : "Click 'Create Graph' to start.";

                g.DrawString(message, emptyFont, emptyBrush, 20, 100);
            }
        }

        private void CalculateVertexPositions()
        {
            if (graph == null || graph.VertexCount == 0)
                return;

            vertexPositions.Clear();

            int centerX = drawingPanel.Width / 2;
            int centerY = drawingPanel.Height / 2;

            List<int> vertices = graph.AdjacencyList.Keys.ToList();

            int radius = 150;
            if (vertices.Count <= 5)
                radius = 120;
            else if (vertices.Count <= 10)
                radius = 180;
            else
                radius = 220;

            for (int i = 0; i < vertices.Count; i++)
            {
                double angle = 2 * Math.PI * i / vertices.Count;
                int x = centerX + (int)(radius * Math.Cos(angle));
                int y = centerY + (int)(radius * Math.Sin(angle));
                vertexPositions[vertices[i]] = new Point(x, y);
            }
        }

        private void DrawEdges(Graphics g)
        {
            if (graph == null || vertexPositions.Count == 0)
                return;

            bool isDirected = comboBoxGraphType.SelectedItem?.ToString() == "Directed";
            bool isWeighted = comboBoxGraphType.SelectedItem?.ToString() == "Weighted";

            foreach (var vertex in graph.AdjacencyList)
            {
                foreach (var neighbor in vertex.Value)
                {
                    if (vertexPositions.ContainsKey(vertex.Key) && vertexPositions.ContainsKey(neighbor))
                    {
                        Point fromPoint = vertexPositions[vertex.Key];
                        Point toPoint = vertexPositions[neighbor];

                        int weight = 1;
                        var edgeKey = new Tuple<int, int>(vertex.Key, neighbor);

                        if (edgeWeights.ContainsKey(edgeKey))
                            weight = edgeWeights[edgeKey];

                        if (vertex.Key == neighbor)
                        {
                            DrawSelfLoop(g, fromPoint, isDirected, isWeighted, weight);
                        }
                        else
                        {
                            DrawEdge(g, fromPoint, toPoint, isDirected, isWeighted, weight);

                            if (isWeighted && ShouldDrawWeight(vertex.Key, neighbor, isDirected))
                            {
                                DrawEdgeWeight(g, fromPoint, toPoint, weight);
                            }
                        }
                    }
                }
            }
        }

        private bool ShouldDrawWeight(int from, int to, bool isDirected)
        {
            if (!isDirected)
                return from < to;

            return true;
        }

        
        private void DrawEdge(Graphics g, Point from, Point to, bool isDirected, bool isWeighted, int weight)
        {
            Color edgeColor = isWeighted ? Color.FromArgb(80, 80, 180) : Color.FromArgb(80, 80, 100);

            using (Pen pen = new Pen(edgeColor, EDGE_WIDTH))
            {
                pen.EndCap = LineCap.Round;
                double angle = Math.Atan2(to.Y - from.Y, to.X - from.X);
                int offsetX = (int)(NODE_RADIUS * Math.Cos(angle));
                int offsetY = (int)(NODE_RADIUS * Math.Sin(angle));

                Point adjustedFrom = new Point(from.X + offsetX, from.Y + offsetY);
                Point adjustedTo = new Point(to.X - offsetX, to.Y - offsetY);

                g.DrawLine(pen, adjustedFrom, adjustedTo);

                if (isDirected)
                {
                    int arrowX = adjustedTo.X;
                    int arrowY = adjustedTo.Y;
                    int arrowOffset = 2;
                    arrowX -= (int)(arrowOffset * Math.Cos(angle));
                    arrowY -= (int)(arrowOffset * Math.Sin(angle));
                    DrawArrowHead(g, arrowX, arrowY, angle, pen.Color);
                }
            }
        }

        private void DrawArrowHead(Graphics g, int x, int y, double angle, Color color)
        {
            float arrowLength = 14;
            float arrowAngle = (float)(Math.PI / 6);

            float angle1 = (float)angle + arrowAngle;
            float angle2 = (float)angle - arrowAngle;

            PointF[] arrowPoints = new PointF[]
            {
                new PointF(x, y),
                new PointF(x - arrowLength * (float)Math.Cos(angle1),
                           y - arrowLength * (float)Math.Sin(angle1)),
                new PointF(x - arrowLength * (float)Math.Cos(angle2),
                           y - arrowLength * (float)Math.Sin(angle2))
            };

            using (var brush = new SolidBrush(color))
            using (var pen = new Pen(color, 1))
            {
                g.FillPolygon(brush, arrowPoints);
                g.DrawPolygon(pen, arrowPoints);
            }
        }

        private void DrawEdgeWeight(Graphics g, Point from, Point to, int weight)
        {
            int midX = (from.X + to.X) / 2;
            int midY = (from.Y + to.Y) / 2;

            double angle = Math.Atan2(to.Y - from.Y, to.X - from.X) + Math.PI / 2;
            int offset = 15;
            midX += (int)(offset * Math.Cos(angle));
            midY += (int)(offset * Math.Sin(angle));

            using (Font weightFont = new Font("Segoe UI", 8, FontStyle.Bold)) 
            using (Brush weightBrush = new SolidBrush(Color.DarkBlue))
            using (Brush backBrush = new SolidBrush(Color.White))
            {
                string weightStr = weight.ToString();
                SizeF textSize = g.MeasureString(weightStr, weightFont);

                int circleRadius = (int)Math.Max(textSize.Width, textSize.Height) / 2 + 2; 
                g.FillEllipse(backBrush,
                    midX - circleRadius,
                    midY - circleRadius,
                    circleRadius * 2,
                    circleRadius * 2);
                g.DrawEllipse(Pens.LightGray,
                    midX - circleRadius,
                    midY - circleRadius,
                    circleRadius * 2,
                    circleRadius * 2);

                g.DrawString(weightStr, weightFont, weightBrush,
                            midX - textSize.Width / 2,
                            midY - textSize.Height / 2);
            }
        }

        private void DrawSelfLoop(Graphics g, Point point, bool isDirected, bool isWeighted, int weight)
        {
            int loopHeight = 55;   
            int loopWidth = 45;   
            
            Point startPoint = new Point(point.X, point.Y - NODE_RADIUS);
            Point endPoint = new Point(point.X, point.Y - NODE_RADIUS);

            Point control1 = new Point(
                point.X - loopWidth,
                point.Y - NODE_RADIUS - loopHeight + 10
            );

            Point control2 = new Point(
                point.X + loopWidth,
                point.Y - NODE_RADIUS - loopHeight + 10
            );

            Color edgeColor = isWeighted
                ? Color.FromArgb(80, 80, 180)
                : Color.FromArgb(80, 80, 100);

            using (Pen pen = new Pen(edgeColor, EDGE_WIDTH))
            {
                pen.EndCap = LineCap.Round;

                g.DrawBezier(pen, startPoint, control1, control2, endPoint);

                if (isDirected)
                {
                    double dx = 3 * (endPoint.X - control2.X);
                    double dy = 3 * (endPoint.Y - control2.Y);

                    double angle = Math.Atan2(dy, dx);

                    DrawArrowHead(g, endPoint.X, endPoint.Y, angle, pen.Color);
                }
            }

            if (isWeighted)
            {
                int weightX = point.X;
                int weightY = point.Y - NODE_RADIUS - loopHeight / 2;

                using (Font font = new Font("Segoe UI", 8, FontStyle.Bold)) 
                using (Brush brush = new SolidBrush(Color.DarkBlue))
                using (Brush back = new SolidBrush(Color.White))
                {
                    string w = weight.ToString();
                    SizeF size = g.MeasureString(w, font);

                    int r = (int)Math.Max(size.Width, size.Height) / 2 -8; 

                    g.FillEllipse(back, weightX - r, weightY - r, r * 2, r * 2);
                    g.DrawEllipse(Pens.LightGray, weightX - r, weightY - r, r * 2, r * 2);

                    g.DrawString(w, font, brush,
                        weightX - size.Width / 2,
                        weightY - size.Height / 2);
                }
            }
        }

        private void DrawVertices(Graphics g)
        {
            foreach (var kvp in vertexPositions)
            {
                int vertex = kvp.Key;
                Point position = kvp.Value;

                bool isVisited = visitedVertices.Contains(vertex);
                bool isStartVertex = visitedVertices.Count > 0 && visitedVertices[0] == vertex;

                DrawVertex(g, position, vertex.ToString(), isVisited, isStartVertex);
            }
        }

        private void DrawVertex(Graphics g, Point position, string label, bool isVisited, bool isStartVertex)
        {
            Rectangle rect = new Rectangle(
                position.X - NODE_RADIUS,
                position.Y - NODE_RADIUS,
                NODE_RADIUS * 2,
                NODE_RADIUS * 2
            );

            Color vertexColor;
            if (isStartVertex)
                vertexColor = Color.FromArgb(255, 200, 100); 
            else if (isVisited)
                vertexColor = Color.FromArgb(150, 255, 150); 
            else
                vertexColor = Color.FromArgb(150, 200, 255); 

            using (var path = new GraphicsPath())
            {
                path.AddEllipse(rect);
                using (var pathBrush = new PathGradientBrush(path))
                {
                    Color centerColor = Color.FromArgb(
                        Math.Min(255, vertexColor.R + 50),
                        Math.Min(255, vertexColor.G + 50),
                        Math.Min(255, vertexColor.B + 50)
                    );

                    pathBrush.CenterColor = centerColor;
                    pathBrush.SurroundColors = new Color[] { vertexColor };
                    g.FillEllipse(pathBrush, rect);
                }
            }

            using (var borderPen = new Pen(Color.FromArgb(60, 60, 80), 2))
            {
                g.DrawEllipse(borderPen, rect);
            }

            using (var font = new Font("Segoe UI", 12, FontStyle.Bold))
            using (var textBrush = new SolidBrush(Color.Black))
            using (var sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(label, font, textBrush, rect, sf);
            }

            if (isStartVertex)
            {
                using (var startPen = new Pen(Color.FromArgb(255, 100, 0), 3))
                {
                    g.DrawEllipse(startPen, rect.X - 2, rect.Y - 2, rect.Width + 4, rect.Height + 4);
                }
            }
        }

        private void DrawStatistics(Graphics g)
        {
            int statsY = drawingPanel.Height - STATS_HEIGHT;

            using (Font font = new Font("Segoe UI", 11, FontStyle.Bold))
            {
                
                string graphType = comboBoxGraphType.SelectedItem?.ToString() ?? "Undirected";
                string firstLine = $"Vertices: {graph.VertexCount} | Edges: {CountEdges()} | Type: {graphType}";

                g.DrawString(firstLine, font, new SolidBrush(Color.DarkGreen), 20, statsY);

                Brush progressBrush =
                    completedOperations >= totalOperations
                    ? Brushes.Green
                    : new SolidBrush(Color.DarkGreen);

                string secondLine = $"Completed Operations: {completedOperations}/{totalOperations}";

                g.DrawString(secondLine, font, progressBrush, 20, statsY + 25);

                if (!string.IsNullOrEmpty(lastOperationPerformed))
                {
                    using (Font italicFont = new Font("Segoe UI", 9, FontStyle.Italic))
                    {
                        string operationText = lastOperationPerformed;
                        if (operationText.Length > 40)
                            operationText = operationText.Substring(0, 40) + "...";

                        g.DrawString(
                            $"Last Operation: {operationText}",
                            italicFont,
                            new SolidBrush(Color.DarkSlateGray),
                            20,
                            statsY + 50
                        );
                    }
                }
            }
        }

        private int CountEdges()
        {
            if (graph == null) return 0;

            int count = 0;
            bool isDirected = comboBoxGraphType.SelectedItem?.ToString() == "Directed";

            foreach (var vertex in graph.AdjacencyList)
            {
                count += vertex.Value.Count;
            }

            if (!isDirected)
                count /= 2;

            return count;
        }

        private void InitializeDataStructures()
        {
            graph = null;
            progressCRUD = new UserProgressCRUD();
            dataStructureCRUD = new DataStructureCRUD();
            operationHistory = new OperationHistoryCRUD();

            var dataStructure = dataStructureCRUD.GetDataStructure(dsId);
            if (dataStructure != null)
            {
                totalOperations = dataStructure.TotalOperations;
                progressBar.Maximum = totalOperations;
            }
        }

        private void LoadUserProgress()
        {
            try
            {
                if (LoggedInUser.CurrentUser != null)
                {
                    userId = LoggedInUser.CurrentUser.UserID;
                    if (labelUserName != null)
                        labelUserName.Text = LoggedInUser.CurrentUser.Username;
                }
                else
                {
                    DisplayOperationResult("User not logged in!", Color.Red);
                    return;
                }

                var progress = progressCRUD.GetProgressForDataStructure(userId, dsId);
                if (progress != null && progress.CompletedOperations > 0)
                {
                    completedOperations = progress.CompletedOperations;
                    progressPercentage = progress.ProgressPercentage;

                    var completedOps = operationHistory.GetCompletedOperationsForUser(userId, dsId);
                    if (completedOps != null && completedOps.Count > 0)
                    {
                        completedOperationTypes.Clear();
                        foreach (var op in completedOps)
                        {
                            string normalizedType = NormalizeOperationType(op);
                            completedOperationTypes.Add(normalizedType);
                        }
                    }

                    labelCounter.Text = $"{completedOperations}/{totalOperations}";
                    lblProgress.Text = $"Progress: {completedOperations}/{totalOperations} ({progressPercentage:F1}%)";
                    progressBar.Value = completedOperations;
                }
                else
                {
                    completedOperations = 0;
                    progressPercentage = 0;
                    completedOperationTypes.Clear();

                    labelCounter.Text = $"0/{totalOperations}";
                    lblProgress.Text = $"Progress: 0/{totalOperations} (0%)";
                    progressBar.Value = 0;
                }
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error loading progress: {ex.Message}", Color.Red);
                completedOperations = 0;
                progressPercentage = 0;
                completedOperationTypes.Clear();

                labelCounter.Text = $"0/{totalOperations}";
                lblProgress.Text = $"Progress: 0/{totalOperations} (0%)";
                progressBar.Value = 0;
            }
        }

        private void SaveStateBeforeOperation(string operationType, string operationResult = "", Color? resultColor = null)
        {
            try
            {
                
                redoStack.Clear();

                Dictionary<int, List<int>> currentState = null;
                Dictionary<Tuple<int, int>, int> currentWeights = null;

                if (graph != null && graph.VertexCount > 0)
                {
                    currentState = new Dictionary<int, List<int>>();
                    foreach (var kvp in graph.AdjacencyList)
                    {
                        currentState[kvp.Key] = new List<int>(kvp.Value);
                    }

                    currentWeights = new Dictionary<Tuple<int, int>, int>(edgeWeights);
                }

                var state = new OperationState
                {
                    GraphData = currentState,
                    IsGraphCreated = isGraphCreated,
                    EdgeWeights = currentWeights,
                    OperationType = operationType,
                    OperationResult = string.IsNullOrEmpty(operationResult) ? lastOperationResult : operationResult,
                    ResultColor = resultColor ?? lastResultColor,
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new HashSet<string>(completedOperationTypes),
                    GraphType = comboBoxGraphType.SelectedItem?.ToString(),
                    VisitedVertices = new List<int>(visitedVertices)
                };

                undoStack.Push(state);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving state: {ex.Message}");
            }
        }

        private void SaveStateAfterOperation(string operationType, string operationResult = "", Color? resultColor = null)
        {
            try
            {
                lastOperationPerformed = operationType;
                if (!string.IsNullOrEmpty(operationResult))
                {
                    lastOperationResult = operationResult;
                    lastResultColor = resultColor ?? Color.Black;
                }

                SaveToDatabase(operationType, operationResult, resultColor);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving to database: {ex.Message}");
            }
        }

        private void SaveToDatabase(string operationType, string operationResult = "", Color? resultColor = null)
        {
            try
            {
                if (userId <= 0)
                {
                    userId = LoggedInUser.CurrentUser?.UserID ?? 0;
                    if (userId <= 0) return;
                }

                Dictionary<int, List<int>> currentState = null;
                if (graph != null && graph.VertexCount > 0)
                {
                    currentState = new Dictionary<int, List<int>>();
                    foreach (var kvp in graph.AdjacencyList)
                    {
                        currentState[kvp.Key] = new List<int>(kvp.Value);
                    }
                }

                var previousState = new
                {
                    GraphState = currentState,
                    IsGraphCreated = isGraphCreated,
                    VertexCount = graph?.VertexCount ?? 0,
                    EdgeWeights = edgeWeights,
                    GraphType = comboBoxGraphType.SelectedItem?.ToString(),
                    OperationType = operationType,
                    OperationResult = operationResult,
                    ResultColor = resultColor?.ToArgb() ?? lastResultColor.ToArgb(),
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new List<string>(completedOperationTypes),
                    VisitedVertices = visitedVertices
                };

                Operation operation = new Operation
                {
                    UserId = userId,
                    OperationType = operationType,
                    EntityType = "Graph",
                    PreviousState = previousState,
                    Timestamp = DateTime.Now
                };

                operationHistory.RecordOperation(operation, dsId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving to database: {ex.Message}");
            }
        }

        private bool UndoOperation()
        {
            if (undoStack.Count == 0)
            {
                DisplayOperationResult("Nothing to undo!", Color.Blue);
                return false;
            }

            try
            {
                isUndoRedoInProgress = true;

                var stateToRestore = undoStack.Pop();

                SaveCurrentStateToRedoStack();

                RestoreState(stateToRestore);
                return true;
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Undo failed: {ex.Message}", Color.Red);
                return false;
            }
            finally
            {
                isUndoRedoInProgress = false;
            }
        }

        private bool RedoOperation()
        {
            if (redoStack.Count == 0)
            {
                DisplayOperationResult("Nothing to redo!", Color.Blue);
                return false;
            }

            try
            {
                isUndoRedoInProgress = true;

                var stateToRestore = redoStack.Pop();

                SaveCurrentStateToUndoStack();

                RestoreState(stateToRestore);

                return true;
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Redo failed: {ex.Message}", Color.Red);
                return false;
            }
            finally
            {
                isUndoRedoInProgress = false;
            }
        }

        private void SaveCurrentStateToRedoStack()
        {
            try
            {
                Dictionary<int, List<int>> currentState = null;
                Dictionary<Tuple<int, int>, int> currentWeights = null;

                if (graph != null && graph.VertexCount > 0)
                {
                    currentState = new Dictionary<int, List<int>>();
                    foreach (var kvp in graph.AdjacencyList)
                    {
                        currentState[kvp.Key] = new List<int>(kvp.Value);
                    }

                    currentWeights = new Dictionary<Tuple<int, int>, int>(edgeWeights);
                }

                var state = new OperationState
                {
                    GraphData = currentState,
                    IsGraphCreated = isGraphCreated,
                    EdgeWeights = currentWeights,
                    OperationType = lastOperationPerformed,
                    OperationResult = lastOperationResult,
                    ResultColor = lastResultColor,
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new HashSet<string>(completedOperationTypes),
                    GraphType = comboBoxGraphType.SelectedItem?.ToString(),
                    VisitedVertices = new List<int>(visitedVertices)
                };

                redoStack.Push(state);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving to redo stack: {ex.Message}");
            }
        }

        private void SaveCurrentStateToUndoStack()
        {
            try
            {
                Dictionary<int, List<int>> currentState = null;
                Dictionary<Tuple<int, int>, int> currentWeights = null;

                if (graph != null && graph.VertexCount > 0)
                {
                    currentState = new Dictionary<int, List<int>>();
                    foreach (var kvp in graph.AdjacencyList)
                    {
                        currentState[kvp.Key] = new List<int>(kvp.Value);
                    }

                    currentWeights = new Dictionary<Tuple<int, int>, int>(edgeWeights);
                }

                var state = new OperationState
                {
                    GraphData = currentState,
                    IsGraphCreated = isGraphCreated,
                    EdgeWeights = currentWeights,
                    OperationType = lastOperationPerformed,
                    OperationResult = lastOperationResult,
                    ResultColor = lastResultColor,
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new HashSet<string>(completedOperationTypes),
                    GraphType = comboBoxGraphType.SelectedItem?.ToString(),
                    VisitedVertices = new List<int>(visitedVertices)
                };

                undoStack.Push(state);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving to undo stack: {ex.Message}");
            }
        }

        private void RestoreState(OperationState state)
        {
            if (state == null) return;

            try
            {
          
                if (state.IsGraphCreated && state.GraphData != null)
                {
                    bool isDirected = state.GraphType == "Directed";
                    graph = new CustomGraph(isDirected);

                    foreach (int vertex in state.GraphData.Keys)
                    {
                        graph.AddVertex(vertex);
                    }

                    foreach (var kvp in state.GraphData)
                    {
                        foreach (int neighbor in kvp.Value)
                        {
                            graph.AddEdge(kvp.Key, neighbor);
                        }
                    }

                    edgeWeights.Clear();
                    if (state.EdgeWeights != null)
                    {
                        foreach (var kvp in state.EdgeWeights)
                        {
                            edgeWeights[kvp.Key] = kvp.Value;
                        }
                    }

                    isGraphCreated = true;
                }
                else
                {
                    graph = null;
                    isGraphCreated = false;
                    edgeWeights.Clear();
                }

                completedOperations = state.CompletedOperations;
                completedOperationTypes = state.CompletedOperationTypes;
                progressPercentage = (completedOperations / (float)totalOperations) * 100;

                lastOperationPerformed = state.OperationType;

          
                visitedVertices.Clear();
                if (state.VisitedVertices != null)
                {
                    visitedVertices.AddRange(state.VisitedVertices);
                }

                if (!string.IsNullOrEmpty(state.OperationResult))
                {
                    DisplayOperationResult(state.OperationResult, state.ResultColor);
                    lastOperationResult = state.OperationResult;
                    lastResultColor = state.ResultColor;
                }
                else
                {
                    ClearOperationResult();
                }

                if (!string.IsNullOrEmpty(state.GraphType))
                {
                    comboBoxGraphType.SelectedItem = state.GraphType;
                }

                UpdateUI();

                SaveProgressToDatabase();
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error restoring state: {ex.Message}", Color.Red);
            }
        }

        private void IncrementProgress(string operationType)
        {
            if (isUndoRedoInProgress)
                return;

            string normalizedType = NormalizeOperationType(operationType);

            if (completedOperationTypes.Contains(normalizedType))
            {
                UpdateUI();
                return;
            }

            completedOperations++;
            completedOperationTypes.Add(normalizedType);
            progressPercentage = (completedOperations / (float)totalOperations) * 100;

            SaveProgressToDatabase();
            UpdateUI();
        }


        private string NormalizeOperationType(string operationType)
        {
            if (string.IsNullOrEmpty(operationType))
                return operationType;

            if (operationType.StartsWith("Add vertex"))
                return "Add Vertex";
            else if (operationType.StartsWith("Remove vertex"))
                return "Remove Vertex";
            else if (operationType.StartsWith("Add edge"))
                return "Add Edge";
            else if (operationType.StartsWith("Remove edge"))
                return "Remove Edge";
            else if (operationType.StartsWith("Add weight"))
                return "Add Weight";
            else if (operationType.StartsWith("BFS from"))
                return "Breadth First Search";
            else if (operationType.StartsWith("DFS from"))
                return "Depth First Search";
            else if (operationType.StartsWith("Find Connected"))
                return "Find Connected Components";
            else if (operationType.StartsWith("Find Cycle"))
                return "Find Cycle";
            else if (operationType.StartsWith("Clear Graph"))
                return "Clear Graph";
            else if (operationType.StartsWith("Create"))
                return "Create Graph";
            else
                return operationType;
        }

        private void SaveProgressToDatabase()
        {
            try
            {
                if (userId <= 0)
                {
                    userId = LoggedInUser.CurrentUser?.UserID ?? 0;
                    if (userId <= 0)
                    {
                        DisplayOperationResult("User not logged in!", Color.Red);
                        return;
                    }
                }

                var progress = new BL.UserProgress
                {
                    UserID = userId,
                    DS_ID = dsId,
                    CompletedOperations = Math.Min(completedOperations, totalOperations),
                    ProgressPercentage = Math.Min(progressPercentage, 100f)
                };

                bool success = progressCRUD.SaveProgress(progress);
                if (!success)
                {
                    Console.WriteLine("Failed to save progress to database");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving progress: {ex.Message}");
            }
        }

        private void UpdateUI()
        {
            if (completedOperations > totalOperations)
            {
                completedOperations = totalOperations;
                progressPercentage = 100f;
            }

            lblProgress.Text = $"Progress: {completedOperations}/{totalOperations} ({progressPercentage:F1}%)";
            progressBar.Value = completedOperations;
            labelCounter.Text = $"{completedOperations}/{totalOperations}";

            bool canTakeTest = completedOperations >= totalOperations;
            btnAttemptTest.Enabled = canTakeTest;
            btnAttemptTest.BackColor = canTakeTest ? Color.FromArgb(60, 140, 140) : Color.LightGray;
            btnAttemptTest.ForeColor = canTakeTest ? Color.White : Color.Gray;

            drawingPanel.Size = new Size(
                Math.Max(800, visualizationContainer.ClientSize.Width),
                Math.Max(600, visualizationContainer.ClientSize.Height)
            );

            UpdateButtonStates();

            drawingPanel.Invalidate();
        }


        private void btnCreateGraph_Click(object sender, EventArgs e)
        {
            try
            {
                string graphType = comboBoxGraphType.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(graphType))
                {
                    DisplayOperationResult("Please select a graph type first!", Color.Red);
                    return;
                }

                SaveStateBeforeOperation($"Create {graphType} Graph");

                ClearOperationResult();

                bool isDirected = graphType == "Directed";
                graph = new CustomGraph(isDirected);
                isGraphCreated = true;

                edgeWeights.Clear();

                for (int i = 1; i <= 3; i++)
                {
                    graph.AddVertex(i);
                }

                graph.AddEdge(1, 2);
                graph.AddEdge(2, 3);
                graph.AddEdge(3, 1);


                if (graphType == "Weighted")
                {
                    edgeWeights[new Tuple<int, int>(1, 2)] = 5;
                    edgeWeights[new Tuple<int, int>(2, 3)] = 3;
                    edgeWeights[new Tuple<int, int>(3, 1)] = 7;
                }

                visitedVertices.Clear();

                string resultText = $"{graphType} graph created with 3 vertices";
                Color resultColor = Color.Green;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation($"Create {graphType} Graph", resultText, resultColor);
                lastOperationPerformed = $"Create {graphType} Graph";

                IncrementProgress("Create Graph");
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnAddVertex_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isGraphCreated)
                {
                    DisplayOperationResult("Please create a graph first!", Color.Red);
                    return;
                }

                int vertex = (int)numericFrom.Value;

                if (graph.AdjacencyList.ContainsKey(vertex))
                {
                    DisplayOperationResult($"Vertex {vertex} already exists!", Color.Red);
                    return;
                }

                string operationType = $"Add vertex {vertex}";

                SaveStateBeforeOperation(operationType);

                ClearOperationResult();

                graph.AddVertex(vertex);

                visitedVertices.Clear();

                string resultText = $"Vertex {vertex} added successfully";
                Color resultColor = Color.Green;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation(operationType, resultText, resultColor);
                lastOperationPerformed = operationType;

                IncrementProgress(operationType);
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnRemoveVertex_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isGraphCreated)
                {
                    DisplayOperationResult("Please create a graph first!", Color.Red);
                    return;
                }

                if (graph.VertexCount == 0)
                {
                    DisplayOperationResult("Graph is empty!", Color.Red);
                    return;
                }

                int vertex = (int)numericFrom.Value;

                if (!graph.AdjacencyList.ContainsKey(vertex))
                {
                    DisplayOperationResult($"Vertex {vertex} not found in graph!", Color.Red);
                    return;
                }

                string operationType = $"Remove vertex {vertex}";

                SaveStateBeforeOperation(operationType);

                ClearOperationResult();

                var edgesToRemove = edgeWeights.Keys
                    .Where(k => k.Item1 == vertex || k.Item2 == vertex)
                    .ToList();
                foreach (var edge in edgesToRemove)
                {
                    edgeWeights.Remove(edge);
                }

                graph.RemoveVertex(vertex);

                visitedVertices.Clear();

                string resultText = $"Vertex {vertex} removed successfully";
                Color resultColor = Color.Red;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation(operationType, resultText, resultColor);
                lastOperationPerformed = operationType;

                IncrementProgress(operationType);
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnAddEdge_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isGraphCreated)
                {
                    DisplayOperationResult("Please create a graph first!", Color.Red);
                    return;
                }

                int from = (int)numericFrom.Value;
                int to = (int)numericTo.Value;

                if (!graph.AdjacencyList.ContainsKey(from) || !graph.AdjacencyList.ContainsKey(to))
                {
                    DisplayOperationResult("One or both vertices do not exist!", Color.Red);
                    return;
                }

                if (graph.HasEdge(from, to))
                {
                    DisplayOperationResult($"Edge ({from}, {to}) already exists!", Color.Red);
                    return;
                }

                string operationType = $"Add edge ({from}, {to})";

                SaveStateBeforeOperation(operationType);

                ClearOperationResult();

                graph.AddEdge(from, to);
                if (comboBoxGraphType.SelectedItem?.ToString() == "Weighted")
                {
                    int weight = (int)numericWeight.Value;
                    edgeWeights[new Tuple<int, int>(from, to)] = weight;
                }

                visitedVertices.Clear();

                string resultText = $"Edge ({from}, {to}) added successfully";
                Color resultColor = Color.Green;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation(operationType, resultText, resultColor);
                lastOperationPerformed = operationType;

                IncrementProgress(operationType);
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnAddWeight_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isGraphCreated)
                {
                    DisplayOperationResult("Please create a graph first!", Color.Red);
                    return;
                }

                if (comboBoxGraphType.SelectedItem?.ToString() != "Weighted")
                {
                    DisplayOperationResult("Add Weight is only available for Weighted graphs!", Color.Red);
                    return;
                }

                if (graph.VertexCount == 0)
                {
                    DisplayOperationResult("Graph is empty!", Color.Red);
                    return;
                }

                int from = (int)numericFrom.Value;
                int to = (int)numericTo.Value;
                int weight = (int)numericWeight.Value;

                if (!graph.AdjacencyList.ContainsKey(from) || !graph.AdjacencyList.ContainsKey(to))
                {
                    DisplayOperationResult("One or both vertices do not exist!", Color.Red);
                    return;
                }

                if (!graph.HasEdge(from, to))
                {
                    DisplayOperationResult($"Edge ({from}, {to}) does not exist! Add edge first.", Color.Red);
                    return;
                }

                string operationType = $"Add weight {weight} to edge ({from}, {to})";

                SaveStateBeforeOperation(operationType);

                ClearOperationResult();

                edgeWeights[new Tuple<int, int>(from, to)] = weight;

                visitedVertices.Clear();

                string resultText = $"Weight {weight} added to edge ({from}, {to})";
                Color resultColor = Color.Green;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation(operationType, resultText, resultColor);
                lastOperationPerformed = operationType;

                if (!completedOperationTypes.Contains("Add Weight"))
                {
                    IncrementProgress("Add Weight");
                }
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnRemoveEdge_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isGraphCreated)
                {
                    DisplayOperationResult("Please create a graph first!", Color.Red);
                    return;
                }

                if (CountEdges() == 0)
                {
                    DisplayOperationResult("Graph has no edges!", Color.Red);
                    return;
                }

                int from = (int)numericFrom.Value;
                int to = (int)numericTo.Value;

                if (!graph.HasEdge(from, to))
                {
                    DisplayOperationResult($"Edge ({from}, {to}) not found in graph!", Color.Red);
                    return;
                }

                string operationType = $"Remove edge ({from}, {to})";

                SaveStateBeforeOperation(operationType);


                ClearOperationResult();

                graph.RemoveEdge(from, to);
                var edgeKey = new Tuple<int, int>(from, to);
                var reverseKey = new Tuple<int, int>(to, from);
                edgeWeights.Remove(edgeKey);
                edgeWeights.Remove(reverseKey);

                visitedVertices.Clear();

                string resultText = $"Edge ({from}, {to}) removed successfully";
                Color resultColor = Color.Red;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation(operationType, resultText, resultColor);
                lastOperationPerformed = operationType;

                IncrementProgress(operationType);
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnBFS_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isGraphCreated)
                {
                    DisplayOperationResult("Please create a graph first!", Color.Red);
                    return;
                }

                if (graph.VertexCount == 0)
                {
                    DisplayOperationResult("Graph is empty!", Color.Red);
                    return;
                }

                int startVertex = (int)numericFrom.Value;

                if (!graph.AdjacencyList.ContainsKey(startVertex))
                {
                    DisplayOperationResult($"Vertex {startVertex} not found in graph!", Color.Red);
                    return;
                }

                string operationType = $"BFS from {startVertex}";

                SaveStateBeforeOperation(operationType);

                ClearOperationResult();

                var bfsResult = graph.BreadthFirstSearch(startVertex);
                
                visitedVertices = bfsResult;

                string result = string.Join(" → ", bfsResult);
                string resultText = $"BFS Traversal: {result}";
                Color resultColor = Color.Blue;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation(operationType, resultText, resultColor);
                lastOperationPerformed = operationType;

                if (!completedOperationTypes.Contains(NormalizeOperationType(operationType)))
                {
                    IncrementProgress(operationType);
                }
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnDFS_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isGraphCreated)
                {
                    DisplayOperationResult("Please create a graph first!", Color.Red);
                    return;
                }

                if (graph.VertexCount == 0)
                {
                    DisplayOperationResult("Graph is empty!", Color.Red);
                    return;
                }

                int startVertex = (int)numericFrom.Value;

                if (!graph.AdjacencyList.ContainsKey(startVertex))
                {
                    DisplayOperationResult($"Vertex {startVertex} not found in graph!", Color.Red);
                    return;
                }

                string operationType = $"DFS from {startVertex}";

                SaveStateBeforeOperation(operationType);

                ClearOperationResult();

                var dfsResult = graph.DepthFirstSearch(startVertex);

                visitedVertices = dfsResult;

                string result = string.Join(" → ", dfsResult);
                string resultText = $"DFS Traversal: {result}";
                Color resultColor = Color.Blue;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation(operationType, resultText, resultColor);
                lastOperationPerformed = operationType;

                if (!completedOperationTypes.Contains(NormalizeOperationType(operationType)))
                {
                    IncrementProgress(operationType);
                }
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnFindConnectedComponents_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isGraphCreated)
                {
                    DisplayOperationResult("Please create a graph first!", Color.Red);
                    return;
                }

                if (graph.VertexCount == 0)
                {
                    DisplayOperationResult("Graph is empty!", Color.Red);
                    return;
                }

                string operationType = "Find Connected Components";

                SaveStateBeforeOperation(operationType);

                ClearOperationResult();

                int components = graph.CountConnectedComponents();

                string resultText = $"Number of connected components: {components}";
                Color resultColor = Color.Blue;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation(operationType, resultText, resultColor);
                lastOperationPerformed = operationType;

                if (!completedOperationTypes.Contains("Find Connected Components"))
                {
                    IncrementProgress(operationType);
                }
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnFindCycle_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isGraphCreated)
                {
                    DisplayOperationResult("Please create a graph first!", Color.Red);
                    return;
                }

                if (graph.VertexCount == 0)
                {
                    DisplayOperationResult("Graph is empty!", Color.Red);
                    return;
                }

                string operationType = "Find Cycle";

                SaveStateBeforeOperation(operationType);

                ClearOperationResult();

                bool hasCycle = CheckForCycle();

                string message = hasCycle
                    ? "Graph contains a cycle"
                    : "Graph does not contain a cycle";
                string resultText = message;
                Color resultColor = hasCycle ? Color.Red : Color.Green;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation(operationType, resultText, resultColor);
                lastOperationPerformed = operationType;

                if (!completedOperationTypes.Contains("Find Cycle"))
                {
                    IncrementProgress(operationType);
                }
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private bool CheckForCycle()
        {
            HashSet<int> visited = new HashSet<int>();
            bool isDirected = comboBoxGraphType.SelectedItem?.ToString() == "Directed";

            foreach (int vertex in graph.AdjacencyList.Keys)
            {
                if (!visited.Contains(vertex))
                {
                    if (HasCycleDFS(vertex, -1, visited, new HashSet<int>(), isDirected))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool HasCycleDFS(int current, int parent, HashSet<int> visited, HashSet<int> recursionStack, bool isDirected)
        {
            visited.Add(current);
            recursionStack.Add(current);

            foreach (int neighbor in graph.GetNeighbors(current))
            {
                if (!visited.Contains(neighbor))
                {
                    if (HasCycleDFS(neighbor, current, visited, recursionStack, isDirected))
                    {
                        return true;
                    }
                }
                else if (neighbor != parent || isDirected)
                {
                    if (recursionStack.Contains(neighbor))
                    {
                        return true;
                    }
                }
            }

            recursionStack.Remove(current);
            return false;
        }

        private void btnClearGraph_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isGraphCreated)
                {
                    DisplayOperationResult("Please create a graph first!", Color.Red);
                    return;
                }

                string operationType = "Clear Graph";

                SaveStateBeforeOperation(operationType);
                
                ClearOperationResult();
                graph.Clear();
                edgeWeights.Clear();
                visitedVertices.Clear();

                string resultText = "Graph cleared successfully";
                Color resultColor = Color.Green;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation(operationType, resultText, resultColor);
                lastOperationPerformed = operationType;

                if (!completedOperationTypes.Contains("Clear Graph"))
                {
                    IncrementProgress(operationType);
                }

                UpdateUI();
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            UndoOperation();
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            RedoOperation();
        }

        private void btnAttemptTest_Click(object sender, EventArgs e)
        {
            if (completedOperations >= totalOperations)
            {
                SaveProgressToDatabase();
                TestForm testForm = new TestForm(userId, dsId);
                testForm.Show();
                this.Hide();
            }
            else
            {
                DisplayOperationResult($"Complete all {totalOperations} operations first! Current: {completedOperations}/{totalOperations}",
                    Color.Red);
            }
        }

        private void GraphVisualizer_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveProgressToDatabase();
        }

        private void labelBack_Click(object sender, EventArgs e)
        {
            SaveProgressToDatabase();
            NavigationManager.GoBack(this);
        }

        private void GraphVisualizer_Load(object sender, EventArgs e)
        {
            if (LoggedInUser.CurrentUser != null)
            {
                if (labelUserName != null)
                    labelUserName.Text = LoggedInUser.CurrentUser.Username;
                userId = LoggedInUser.CurrentUser.UserID;
            }
            UpdateUI();
        }

      

        private void comboBoxGraphType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
            DisplayOperationResult("", Color.White);

            if (isGraphCreated && graph != null && graph.VertexCount > 0)
            {
                if (MessageBox.Show(
                    "Changing graph type will clear the current graph. Continue?",
                    "Confirm",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Warning) == DialogResult.OK)
                {
                    graph.Clear();
                    edgeWeights.Clear();
                    visitedVertices.Clear();
                    drawingPanel.Invalidate();
                }
            }
        }
    }
}