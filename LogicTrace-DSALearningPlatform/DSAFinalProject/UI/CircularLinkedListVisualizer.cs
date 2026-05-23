using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using DSAFinalProject.BL;
using DSAFinalProject.DataStructures;
using DSAFinalProject.DL;

namespace DSAFinalProject.UI
{
    public partial class CircularLinkedListVisualizer : Form
    {
        private CustomCircularLinkedList<int> circularList;
        private bool isListCreated = false;
        private int userId;
        private int dsId = 4;
        private UserProgressCRUD progressCRUD;
        private DataStructureCRUD dataStructureCRUD;
        private OperationHistoryCRUD operationHistory;

        private int totalOperations = 14;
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

        private readonly object drawingLock = new object();

        private List<Point> nodePositions = new List<Point>();

        private string lastOperationPerformed = "";
        private string lastOperationResult = "";
        private Color lastResultColor = Color.Black;

        private Stack<OperationState> undoStack = new Stack<OperationState>();
        private Stack<OperationState> redoStack = new Stack<OperationState>();

        private class OperationState
        {
            public List<int> ListData { get; set; }
            public bool IsListCreated { get; set; }
            public string OperationType { get; set; }
            public string OperationResult { get; set; }
            public Color ResultColor { get; set; }
            public int CompletedOperations { get; set; }
            public HashSet<string> CompletedOperationTypes { get; set; }
        }

        public CircularLinkedListVisualizer()
        {
            InitializeComponent();
            InitializeComponents();
            InitializeDataStructures();
            LoadUserProgress();
            UpdateUI();
            SetupEventHandlers();
        }

        private void InitializeComponents()
        {
            drawingPanel = new Panel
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
                Text = "Progress: 0/14 (0%)",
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
                      "Access: O(n) | Search: O(n)\n" +
                      "Insert Head: O(1) | Insert Tail: O(1)\n" +
                      "Insert at Position: O(n)\n" +
                      "Delete Head: O(1) | Delete Tail: O(1)\n" +
                      "Delete at Position: O(n)",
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
            btnAttemptTest.Click += BtnAttemptTest_Click;

            infoPanel.Controls.Add(lblProgress);
            infoPanel.Controls.Add(progressBar);
            infoPanel.Controls.Add(lblComplexity);
            infoPanel.Controls.Add(btnAttemptTest);

            this.Controls.Remove(panelRight);
            this.Controls.Add(visualizationContainer);
            this.Controls.Add(infoPanel);

            this.Height = 650;
            this.Width = 1100;
        }

        private void SetupEventHandlers()
        {
            btnCreate.Click += BtnCreate_Click;
            btnInsertHead.Click += BtnInsertHead_Click;
            btnInsertTail.Click += BtnInsertTail_Click;
            btnInsertAtPos.Click += BtnInsertAtPos_Click;
            btnDeleteHead.Click += BtnDeleteHead_Click;
            btnDeleteTail.Click += BtnDeleteTail_Click;
            btnDeleteAtPos.Click += BtnDeleteAtPos_Click;
            btnSearch.Click += BtnSearch_Click;
            btnFindMin.Click += BtnFindMin_Click;
            btnFindMax.Click += BtnFindMax_Click;
            btnSortAsc.Click += BtnSortAsc_Click;
            btnSortDesc.Click += BtnSortDesc_Click;
            btnReverse.Click += BtnReverse_Click;
            btnCount.Click += BtnCount_Click;
            btnClear.Click += BtnClear_Click;
            btnFindStartOfCycle.Click += BtnFindStartOfCycle_Click;
            btnUndo.Click += BtnUndo_Click;
            btnRedo.Click += BtnRedo_Click;

            this.FormClosing += CircularLinkedListVisualizer_FormClosing;
            this.Load += CircularLinkedListVisualizer_Load;

            labelBack.Click += LabelBack_Click;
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
                    Size = new Size(750, 25),
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    ForeColor = color,
                    Text = result,
                    BackColor = Color.Transparent
                };
                drawingPanel.Controls.Add(lblOperationResult);
            }
            else
            {
                lblOperationResult.Text = result;
                lblOperationResult.ForeColor = color;
                lblOperationResult.Visible = true;
                lblOperationResult.Location = new Point(20, 70); 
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

        private void RestoreOperationResult(string result, Color color)
        {
            lastOperationResult = result;
            lastResultColor = color;

            if (!string.IsNullOrEmpty(result))
            {
                DisplayOperationResult(result, color);
            }
            else if (lblOperationResult != null)
            {
                lblOperationResult.Text = "";
                lblOperationResult.Visible = false;
            }
        }
        private void SaveStateBeforeOperation(string operationType)
        {
            try
            {
                redoStack.Clear();

                List<int> currentState = null;
                bool currentIsListCreated = false;

                if (circularList != null)
                {
                    currentIsListCreated = isListCreated;
                    if (circularList.Count > 0)
                    {
                        currentState = circularList.ToList();
                    }
                    else
                    {
                        currentState = new List<int>();
                    }
                }

                var state = new OperationState
                {
                    ListData = currentState,
                    IsListCreated = currentIsListCreated,
                    OperationType = operationType, 
                    OperationResult = lastOperationResult,
                    ResultColor = lastResultColor,
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new HashSet<string>(completedOperationTypes)
                };

                undoStack.Push(state);
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error saving state: {ex.Message}", Color.Red);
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
                DisplayOperationResult($"Error saving to database: {ex.Message}", Color.Red);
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

                List<int> currentState = null;

                if (circularList != null && circularList.Count > 0)
                {
                    currentState = circularList.ToList();
                }

                var previousState = new
                {
                    ListState = currentState,
                    IsListCreated = isListCreated,
                    Count = circularList?.Count ?? 0,
                    OperationType = operationType,
                    OperationResult = operationResult,
                    ResultColor = resultColor?.ToArgb() ?? lastResultColor.ToArgb(),
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new List<string>(completedOperationTypes)
                };

                Operation operation = new Operation
                {
                    UserId = userId,
                    OperationType = operationType,
                    EntityType = "CircularLinkedList",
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
                List<int> currentState = null;
                bool currentIsListCreated = false;

                if (circularList != null)
                {
                    currentIsListCreated = isListCreated;
                    if (circularList.Count > 0)
                    {
                        currentState = circularList.ToList();
                    }
                    else
                    {
                        currentState = new List<int>();
                    }
                }

                var state = new OperationState
                {
                    ListData = currentState,
                    IsListCreated = currentIsListCreated,
                    OperationType = lastOperationPerformed,
                    OperationResult = lastOperationResult,
                    ResultColor = lastResultColor,
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new HashSet<string>(completedOperationTypes)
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
                List<int> currentState = null;
                bool currentIsListCreated = false;

                if (circularList != null)
                {
                    currentIsListCreated = isListCreated;
                    if (circularList.Count > 0)
                    {
                        currentState = circularList.ToList();
                    }
                    else
                    {
                        currentState = new List<int>();
                    }
                }

                var state = new OperationState
                {
                    ListData = currentState,
                    IsListCreated = currentIsListCreated,
                    OperationType = lastOperationPerformed,
                    OperationResult = lastOperationResult,
                    ResultColor = lastResultColor,
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new HashSet<string>(completedOperationTypes)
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
                if (state.IsListCreated)
                {
                    circularList = new CustomCircularLinkedList<int>();
                    if (state.ListData != null && state.ListData.Count > 0)
                    {
                        foreach (int value in state.ListData)
                        {
                            circularList.Add(value);
                        }
                    }
                    isListCreated = true;
                }
                else
                {
                    circularList = null;
                    isListCreated = false;
                }

                completedOperations = state.CompletedOperations;
                completedOperationTypes = state.CompletedOperationTypes;
                progressPercentage = (completedOperations / (float)totalOperations) * 100;

                lastOperationPerformed = state.OperationType;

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

                UpdateUI();

                SaveProgressToDatabase();
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error restoring state: {ex.Message}", Color.Red);
            }
        }

        private const int HEADER_HEIGHT = 70;
        private const int STATS_HEIGHT = 100;
        private const int PADDING = 40;

        private void DrawingPanel_Paint(object sender, PaintEventArgs e)
        {
            lock (drawingLock)
            {
                DrawCircularList(e.Graphics);
            }
        }

        private void DrawCircularList(Graphics g)
        {
            g.ResetTransform();
            g.Clear(Color.FromArgb(240, 245, 249));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DrawHeader(g);

            if (circularList == null || circularList.Count == 0)
            {
                DrawEmptyState(g);
                return;
            }

            int nodeSize = GetNodeSize(circularList.Count);
            int minSpacing = nodeSize + 20;

            double requiredCircumference = circularList.Count * minSpacing;
            int requiredRadius = (int)(requiredCircumference / (2 * Math.PI));

            EnsurePanelSize(requiredRadius);

            int drawableTop = HEADER_HEIGHT + PADDING;
            int drawableBottom = drawingPanel.Height - STATS_HEIGHT - PADDING;
            int drawableHeight = drawableBottom - drawableTop;

            int centerX = drawingPanel.Width / 2;
            int centerY = drawableTop + drawableHeight / 2;

            DrawCircularLayout(g, centerX, centerY, requiredRadius, nodeSize);
            DrawStatistics(g, drawingPanel.Height - STATS_HEIGHT);
        }

        private void DrawEmptyState(Graphics g)
        {
            using (Font titleFont = new Font("Segoe UI", 20, FontStyle.Bold))
            using (Brush titleBrush = new SolidBrush(Color.FromArgb(8, 51, 53)))
            {
                g.DrawString(
                    "Circular Linked List Visualization",
                    titleFont,
                    titleBrush,
                    20,
                    20
                );
            }

            using (Font emptyFont = new Font("Segoe UI", 12))
            using (Brush emptyBrush = new SolidBrush(Color.Gray))
            {
                string message = isListCreated
                    ? "Circular linked list is empty. Use operations to add nodes."
                    : "Click 'Create Circular List' to start.";

                g.DrawString(message, emptyFont, emptyBrush, 20, 100);
            }
        }

        private void DrawHeader(Graphics g)
        {
            using (Font font = new Font("Segoe UI", 20, FontStyle.Bold))
            using (Brush brush = new SolidBrush(Color.FromArgb(8, 51, 53)))
            {
                g.DrawString("Circular Linked List Visualization", font, brush, 20, 20);
            }
        }

        private void EnsurePanelSize(int radius)
        {
            int requiredHeight =
                HEADER_HEIGHT +
                PADDING +
                (radius * 2) +
                PADDING +
                STATS_HEIGHT;

            int requiredWidth = Math.Max(800, radius * 2 + 200);

            if (drawingPanel.Height < requiredHeight ||
                drawingPanel.Width < requiredWidth)
            {
                drawingPanel.Size = new Size(
                    Math.Max(drawingPanel.Width, requiredWidth),
                    Math.Max(drawingPanel.Height, requiredHeight)
                );
            }
        }

        private void DrawCircularLayout(Graphics g, int cx, int cy, int radius, int nodeSize)
        {
            var nodes = circularList.GetNodes();

            int count = nodes.Count;

            float step = 360f / count;
            float angle = -90f;

            List<Point> positions = new List<Point>();

            for (int i = 0; i < count; i++)
            {
                float rad = angle * (float)Math.PI / 180f;
                positions.Add(new Point(
                    (int)(cx + radius * Math.Cos(rad)),
                    (int)(cy + radius * Math.Sin(rad))
                ));
                angle += step;
            }

            for (int i = 0; i < count; i++)
            {
                DrawArrow(
                    g,
                    positions[i],
                    positions[(i + 1) % count],
                    i == count - 1,
                    nodeSize
                );
            }

            for (int i = 0; i < count; i++)
            {
                DrawNode(g, positions[i], nodes[i].Data.ToString(), nodeSize);
            }

            DrawLabels(g, positions[0], positions[count - 1]);
        }

        private int GetNodeSize(int count)
        {
            if (count <= 8) return 60;
            if (count <= 14) return 50;
            if (count <= 20) return 40;
            return 32;
        }

        private void DrawNode(Graphics g, Point c, string value, int size)
        {
            Rectangle r = new Rectangle(c.X - size / 2, c.Y - size / 2, size, size);

            using (LinearGradientBrush brush =
                new LinearGradientBrush(r, Color.LightBlue, Color.DodgerBlue, LinearGradientMode.Vertical))
            {
                g.FillEllipse(brush, r);
            }

            g.DrawEllipse(Pens.DarkBlue, r);

            using (Font font = new Font("Arial", size < 40 ? 8 : 10, FontStyle.Bold))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(value, font, Brushes.Black, r, sf);
            }
        }

        private void DrawArrow(Graphics g, Point s, Point e, bool circular, int nodeSize)
        {
            int r = nodeSize / 2;
            double a = Math.Atan2(e.Y - s.Y, e.X - s.X);

            Point p1 = new Point(
                (int)(s.X + r * Math.Cos(a)),
                (int)(s.Y + r * Math.Sin(a))
            );

            Point p2 = new Point(
                (int)(e.X - r * Math.Cos(a)),
                (int)(e.Y - r * Math.Sin(a))
            );

            using (Pen pen = new Pen(circular ? Color.Red : Color.Green, 2))
            {
                if (circular)
                    pen.DashStyle = DashStyle.Dash;

                g.DrawLine(pen, p1, p2);
                DrawArrowHead(g, p2, a, pen.Color);
            }
        }

        private void DrawArrowHead(Graphics g, Point tip, double angle, Color color)
        {
            int size = 10;

            Point[] arrow = new Point[3];
            arrow[0] = tip;
            arrow[1] = new Point(
                (int)(tip.X - size * Math.Cos(angle - Math.PI / 6)),
                (int)(tip.Y - size * Math.Sin(angle - Math.PI / 6))
            );
            arrow[2] = new Point(
                (int)(tip.X - size * Math.Cos(angle + Math.PI / 6)),
                (int)(tip.Y - size * Math.Sin(angle + Math.PI / 6))
            );

            using (Brush brush = new SolidBrush(color))
            {
                g.FillPolygon(brush, arrow);
            }
        }

        private void DrawLabels(Graphics g, Point head, Point tail)
        {
            g.DrawString("HEAD", new Font("Arial", 10, FontStyle.Bold),
                Brushes.DarkBlue, head.X - 25, head.Y - 50);

            if (circularList.Count > 1)
            {
                g.DrawString("TAIL", new Font("Arial", 10, FontStyle.Bold),
                    Brushes.DarkRed, tail.X - 25, tail.Y - 50);
            }
        }

        private void DrawStatistics(Graphics g, int y)
        {
            using (Font font = new Font("Segoe UI", 11, FontStyle.Bold))
            {                 string head = circularList.GetHeadValue().ToString();
                string tail = circularList.GetTailValue().ToString();

                string firstLine = "Nodes: " + circularList.Count +
                                   " | Head: " + head +
                                   " | Tail: " + tail;

                g.DrawString(firstLine, font, Brushes.DarkGreen, 20, y);

                Brush progressBrush =
                    completedOperations >= totalOperations
                    ? Brushes.Green
                    : Brushes.DarkGreen;

                string secondLine = "Completed Operations: " +
                                    completedOperations + "/" + totalOperations;

                g.DrawString(secondLine, font, progressBrush, 20, y + 25);

                if (!string.IsNullOrEmpty(lastOperationPerformed))
                {
                    using (Font italicFont = new Font("Segoe UI", 9, FontStyle.Italic))
                    {
                        g.DrawString(
                            "Last Operation: " + lastOperationPerformed,
                            italicFont,
                            Brushes.DarkSlateGray,
                            20,
                            y + 50
                        );
                    }
                }
            }
        }

        private void UpdateDrawingPanelSize()
        {
            if (circularList == null || circularList.Count == 0)
            {
                drawingPanel.Size = new Size(800, 600);
                return;
            }

            int centerX = drawingPanel.Width / 2;
            int centerY = drawingPanel.Height / 2;
            int baseRadius = Math.Min(centerX, centerY) - 150;
            int dynamicRadius = baseRadius;

            if (circularList.Count > 10)
            {
                dynamicRadius = baseRadius - (circularList.Count - 10) * 5;
                dynamicRadius = Math.Max(dynamicRadius, 100);
            }

            int circleDiameter = dynamicRadius * 2;
            int titleHeight = 60;
            int statsHeight = 100;
            int padding = 100;

            int requiredHeight = titleHeight + circleDiameter + statsHeight + padding;
            int requiredWidth = Math.Max(800, circleDiameter + 200);

            drawingPanel.Size = new Size(
                Math.Max(requiredWidth, visualizationContainer.ClientSize.Width),
                Math.Max(requiredHeight, visualizationContainer.ClientSize.Height)
            );
        }

        private void InitializeDataStructures()
        {
            circularList = null;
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
                            if (!string.IsNullOrEmpty(normalizedType) && !completedOperationTypes.Contains(normalizedType))
                            {
                                completedOperationTypes.Add(normalizedType);
                            }
                        }

                        Console.WriteLine($"Loaded {completedOperationTypes.Count} operation types for Circular Linked List (dsId: {dsId}):");
                        foreach (var op in completedOperationTypes)
                        {
                            Console.WriteLine($"  - {op}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No completed operations found in database for Circular Linked List");
                        completedOperationTypes.Clear();
                    }

                    if (labelCounter != null)
                        labelCounter.Text = $"{completedOperations}/{totalOperations}";

                    lblProgress.Text = $"Progress: {completedOperations}/{totalOperations} ({progressPercentage:F1}%)";
                    progressBar.Value = completedOperations;
                }
                else
                {
                    completedOperations = 0;
                    progressPercentage = 0;
                    completedOperationTypes.Clear();

                    if (labelCounter != null)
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

                if (labelCounter != null)
                    labelCounter.Text = $"0/{totalOperations}";

                lblProgress.Text = $"Progress: 0/{totalOperations} (0%)";
                progressBar.Value = 0;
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

            if (labelCounter != null)
                labelCounter.Text = $"{completedOperations}/{totalOperations}";

            bool canTakeTest = completedOperations >= totalOperations;
            btnAttemptTest.Enabled = canTakeTest;
            btnAttemptTest.BackColor = canTakeTest ? Color.FromArgb(60, 140, 140) : Color.LightGray;
            btnAttemptTest.ForeColor = canTakeTest ? Color.White : Color.Gray;

            UpdateDrawingPanelSize();
            drawingPanel.Invalidate();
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

            if (operationType.StartsWith("Insert at Position"))
                return "Insert at Position";
            else if (operationType.StartsWith("Delete at Position"))
                return "Delete at Position";
            else if (operationType.StartsWith("Search for value"))
                return "Search Element";
            else if (operationType.Contains("Head") && operationType.Contains("Insert"))
                return "Insert at Head";
            else if (operationType.Contains("Head") && operationType.Contains("Delete"))
                return "Delete Head";
            else if (operationType.Contains("Tail") && operationType.Contains("Insert"))
                return "Insert at Tail";
            else if (operationType.Contains("Tail") && operationType.Contains("Delete"))
                return "Delete Tail";
            else if (operationType.Contains("Circular List") || operationType.Contains("Create Circular"))
                return "Create Circular List";
            else if (operationType.Contains("Sort"))
                return operationType.Contains("Ascending") ? "Sort Ascending" : "Sort Descending";
            else if (operationType.Contains("Reverse"))
                return "Reverse List";
            else if (operationType.Contains("Count"))
                return "Count Nodes";
            else if (operationType.Contains("Clear"))
                return "Clear List";
            else if (operationType.Contains("Cycle Start") || operationType.Contains("Find Cycle"))
                return "Find Cycle Start";
            else if (operationType.Contains("Minimum"))
                return "Find Minimum";
            else if (operationType.Contains("Maximum"))
                return "Find Maximum";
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

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            int initialNodes = (int)numericListSize.Value;

            if (initialNodes <= 0)
            {
                DisplayOperationResult("Number of nodes must be greater than 0!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Create Circular List");

            ClearOperationResult();

            circularList = new CustomCircularLinkedList<int>();
            isListCreated = true;

            Random rand = new Random();
            for (int i = 0; i < initialNodes; i++)
            {
                circularList.Add(rand.Next(1, 100));
            }

            string resultText = $"Circular linked list created with {initialNodes} random nodes";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Create Circular List", resultText, resultColor);
            lastOperationPerformed = "Create Circular List";

            IncrementProgress("Create Circular List");
        }

        private void BtnInsertHead_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            int value = (int)numericNodeValue.Value;

            SaveStateBeforeOperation("Insert at Head");

            ClearOperationResult();

            circularList.AddAtBeginning(value);

            string resultText = $"Value {value} inserted at head";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Insert at Head", resultText, resultColor);
            lastOperationPerformed = "Insert at Head";

            IncrementProgress("Insert at Head");
        }

        private void BtnInsertTail_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            int value = (int)numericNodeValue.Value;

            SaveStateBeforeOperation("Insert at Tail");

            ClearOperationResult();

            circularList.Add(value);

            string resultText = $"Value {value} inserted at tail";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Insert at Tail", resultText, resultColor);
            lastOperationPerformed = "Insert at Tail";

            IncrementProgress("Insert at Tail");
        }

        private void BtnInsertAtPos_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            int value = (int)numericNodeValue.Value;
            int position = (int)numericPosition.Value;

            if (position < 1 || position > circularList.Count + 1)
            {
                DisplayOperationResult($"Position must be between 1 and {circularList.Count + 1}", Color.Red);
                return;
            }

            string operationType = $"Insert at Position {position}";

            SaveStateBeforeOperation(operationType);

            ClearOperationResult();

            circularList.InsertAtPosition(value, position);

            string resultText = $"Value {value} inserted at position {position}";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation(operationType, resultText, resultColor);
            lastOperationPerformed = operationType;

            IncrementProgress(operationType);
        }

        private void BtnDeleteHead_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            if (circularList.Count == 0)
            {
                DisplayOperationResult("List is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Delete Head");

            ClearOperationResult();

            circularList.RemoveHead();

            string resultText = "Head node deleted";
            Color resultColor = Color.Red;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Delete Head", resultText, resultColor);
            lastOperationPerformed = "Delete Head";

            IncrementProgress("Delete Head");
        }

        private void BtnDeleteTail_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            if (circularList.Count == 0)
            {
                DisplayOperationResult("List is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Delete Tail");

            ClearOperationResult();

            circularList.RemoveTail();

            string resultText = "Tail node deleted";
            Color resultColor = Color.Red;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Delete Tail", resultText, resultColor);
            lastOperationPerformed = "Delete Tail";

            IncrementProgress("Delete Tail");
        }

        private void BtnDeleteAtPos_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            if (circularList.Count == 0)
            {
                DisplayOperationResult("List is empty!", Color.Red);
                return;
            }

            int position = (int)numericPosition.Value;

            if (position < 1 || position > circularList.Count)
            {
                DisplayOperationResult($"Position must be between 1 and {circularList.Count}", Color.Red);
                return;
            }

            string operationType = $"Delete at Position {position}";

            SaveStateBeforeOperation(operationType);

            ClearOperationResult();

            circularList.RemoveAtPosition(position);

            string resultText = $"Node at position {position} deleted";
            Color resultColor = Color.Red;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation(operationType, resultText, resultColor);
            lastOperationPerformed = operationType;

            IncrementProgress(operationType);
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            if (circularList.Count == 0)
            {
                DisplayOperationResult("List is empty!", Color.Red);
                return;
            }

            int value = (int)numericSearchValue.Value;
            string operationType = $"Search for value {value}";

            SaveStateBeforeOperation(operationType);

            ClearOperationResult();

            var result = circularList.Search(value);

            string resultText = "";
            Color resultColor = Color.Black;

            if (result != null)
            {
                int position = circularList.FindPosition(value);
                resultText = $"Found {value} at position {position}";
                resultColor = Color.Green;
            }
            else
            {
                resultText = $"{value} not found in list";
                resultColor = Color.Red;
            }

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation(operationType, resultText, resultColor);
            lastOperationPerformed = operationType;

            if (!completedOperationTypes.Contains(NormalizeOperationType(operationType)))
            {
                IncrementProgress(operationType);
            }
        }

        private void BtnFindMin_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            if (circularList.Count == 0)
            {
                DisplayOperationResult("List is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Find Minimum");

            ClearOperationResult();

            var values = circularList.ToList();
            int min = values[0];
            int minPosition = 1;

            for (int i = 1; i < values.Count; i++)
            {
                if (values[i] < min)
                {
                    min = values[i];
                    minPosition = i + 1;
                }
            }

            string resultText = $"Minimum value is {min} at position {minPosition}";
            Color resultColor = Color.Blue;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Find Minimum", resultText, resultColor);
            lastOperationPerformed = "Find Minimum";

            if (!completedOperationTypes.Contains("Find Minimum"))
            {
                IncrementProgress("Find Minimum");
            }

            numericSearchValue.Value = min;
        }

        private void BtnFindMax_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            if (circularList.Count == 0)
            {
                DisplayOperationResult("List is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Find Maximum");

            ClearOperationResult();

            var values = circularList.ToList();
            int max = values[0];
            int maxPosition = 1;

            for (int i = 1; i < values.Count; i++)
            {
                if (values[i] > max)
                {
                    max = values[i];
                    maxPosition = i + 1;
                }
            }

            string resultText = $"Maximum value is {max} at position {maxPosition}";
            Color resultColor = Color.Blue;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Find Maximum", resultText, resultColor);
            lastOperationPerformed = "Find Maximum";

            if (!completedOperationTypes.Contains("Find Maximum"))
            {
                IncrementProgress("Find Maximum");
            }

            numericSearchValue.Value = max;
        }

        private void BtnSortAsc_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            if (circularList.Count < 2)
            {
                DisplayOperationResult("List needs at least 2 elements!", Color.Red);
                return;
            }
            SaveStateBeforeOperation("Sort Ascending");

            ClearOperationResult();

            var values = circularList.ToList();
            values.Sort();

            circularList.Clear();
            foreach (int value in values)
            {
                circularList.Add(value);
            }

            string resultText = "List sorted in ascending order";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Sort Ascending", resultText, resultColor);
            lastOperationPerformed = "Sort Ascending";

            if (!completedOperationTypes.Contains("Sort Ascending"))
            {
                IncrementProgress("Sort Ascending");
            }

            UpdateUI();
        }

        private void BtnSortDesc_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            if (circularList.Count < 2)
            {
                DisplayOperationResult("List needs at least 2 elements!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Sort Descending");

            ClearOperationResult();

            var values = circularList.ToList();
            values.Sort((a, b) => b.CompareTo(a));

            circularList.Clear();
            foreach (int value in values)
            {
                circularList.Add(value);
            }

            string resultText = "List sorted in descending order";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Sort Descending", resultText, resultColor);
            lastOperationPerformed = "Sort Descending";

            if (!completedOperationTypes.Contains("Sort Descending"))
            {
                IncrementProgress("Sort Descending");
            }

            UpdateUI();
        }

        private void BtnReverse_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            if (circularList.Count < 2)
            {
                DisplayOperationResult("List needs at least 2 elements!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Reverse List");

            ClearOperationResult();

            circularList.Reverse();

            string resultText = "List has been reversed";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Reverse List", resultText, resultColor);
            lastOperationPerformed = "Reverse List";

            if (!completedOperationTypes.Contains("Reverse List"))
            {
                IncrementProgress("Reverse List");
            }

            UpdateUI();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Clear List");

            ClearOperationResult();

            circularList.Clear();

            string resultText = "List cleared successfully";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Clear List", resultText, resultColor);
            lastOperationPerformed = "Clear List";

            if (!completedOperationTypes.Contains("Clear List"))
            {
                IncrementProgress("Clear List");
            }

            UpdateUI();
        }

        private void BtnCount_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Count Nodes");

            ClearOperationResult();

            int count = circularList.Count;

            string resultText = $"List has {count} nodes";
            Color resultColor = Color.Blue;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Count Nodes", resultText, resultColor);
            lastOperationPerformed = "Count Nodes";

            if (!completedOperationTypes.Contains("Count Nodes"))
            {
                IncrementProgress("Count Nodes");
            }

            UpdateUI();
        }

        private void BtnFindStartOfCycle_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            if (circularList.Count == 0)
            {
                DisplayOperationResult("List is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Find Cycle Start");

            ClearOperationResult();

            int headValue = circularList.GetHeadValue();

            string resultText = $"Cycle starts at HEAD with value {headValue}";
            Color resultColor = Color.Blue;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Find Cycle Start", resultText, resultColor);
            lastOperationPerformed = "Find Cycle Start";

            if (!completedOperationTypes.Contains("Find Cycle Start"))
            {
                IncrementProgress("Find Cycle Start");
            }

            UpdateUI();
        }

        private void BtnUndo_Click(object sender, EventArgs e)
        {
            UndoOperation();
        }

        private void BtnRedo_Click(object sender, EventArgs e)
        {
            RedoOperation();
        }

        private void CircularLinkedListVisualizer_Load(object sender, EventArgs e)
        {
            if (LoggedInUser.CurrentUser != null)
            {
                if (labelUserName != null)
                    labelUserName.Text = LoggedInUser.CurrentUser.Username;
                userId = LoggedInUser.CurrentUser.UserID;
            }
            UpdateUI();
        }

        private void CircularLinkedListVisualizer_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveProgressToDatabase();
        }

        private void BtnAttemptTest_Click(object sender, EventArgs e)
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

        private void LabelBack_Click(object sender, EventArgs e)
        {
            SaveProgressToDatabase();
            NavigationManager.GoBack(this);
        }
    }
}