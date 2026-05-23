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
    public partial class DoublyLinkedListVisualizer : Form
    {
        private CustomDoublyLinkedList<int> linkedList;
        private bool isListCreated = false;
        private int userId;
        private int dsId = 3;
        private UserProgressCRUD progressCRUD;
        private DataStructureCRUD dataStructureCRUD;
        private OperationHistoryCRUD operationHistory;

        private int totalOperations = 16;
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

        private int[] array = null;

        private const int DATA_WIDTH = 60;
        private const int POINTER_WIDTH = 40;
        private const int NODE_HEIGHT = 60;
        private const int SPACING = 40;
        private const int NODES_PER_ROW = 3;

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
            public int ListSize { get; set; }
        }

        public DoublyLinkedListVisualizer()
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
                Text = "Progress: 0/16 (0%)",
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
            btnFindMiddle.Click += BtnFindMiddle_Click;
            btnTraverseForward.Click += BtnTraverseForward_Click;
            btnTraverseBackward.Click += BtnTraverseBackward_Click;
            btnUndo.Click += BtnUndo_Click;
            btnRedo.Click += BtnRedo_Click;

            this.FormClosing += DoublyLinkedListVisualizer_FormClosing;
            this.Load += DoublyLinkedListVisualizer_Load;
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

        private void SaveStateBeforeOperation(string operationType, string operationResult = "", Color? resultColor = null)
        {
            try
            {
                redoStack.Clear();

                List<int> currentState = null;
                if (linkedList != null && linkedList.Count > 0)
                {
                    currentState = new List<int>();
                    var currentNode = linkedList.Head;
                    while (currentNode != null)
                    {
                        currentState.Add(currentNode.Data);
                        currentNode = currentNode.Next;
                    }
                }

                var state = new OperationState
                {
                    ListData = currentState,
                    IsListCreated = isListCreated,
                    OperationType = operationType, 
                    OperationResult = string.IsNullOrEmpty(operationResult) ? lastOperationResult : operationResult,
                    ResultColor = resultColor ?? lastResultColor,
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new HashSet<string>(completedOperationTypes),
                    ListSize = linkedList?.Count ?? 0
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

                List<int> currentState = null;
                if (linkedList != null && linkedList.Count > 0)
                {
                    currentState = new List<int>();
                    var currentNode = linkedList.Head;
                    while (currentNode != null)
                    {
                        currentState.Add(currentNode.Data);
                        currentNode = currentNode.Next;
                    }
                }

                var previousState = new
                {
                    ListState = currentState,
                    IsListCreated = isListCreated,
                    Count = linkedList?.Count ?? 0,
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
                    EntityType = "DoublyLinkedList",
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
                if (linkedList != null && linkedList.Count > 0)
                {
                    currentState = new List<int>();
                    var currentNode = linkedList.Head;
                    while (currentNode != null)
                    {
                        currentState.Add(currentNode.Data);
                        currentNode = currentNode.Next;
                    }
                }

                var state = new OperationState
                {
                    ListData = currentState,
                    IsListCreated = isListCreated,
                    OperationType = lastOperationPerformed,
                    OperationResult = lastOperationResult,
                    ResultColor = lastResultColor,
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new HashSet<string>(completedOperationTypes),
                    ListSize = linkedList?.Count ?? 0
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
                if (linkedList != null && linkedList.Count > 0)
                {
                    currentState = new List<int>();
                    var currentNode = linkedList.Head;
                    while (currentNode != null)
                    {
                        currentState.Add(currentNode.Data);
                        currentNode = currentNode.Next;
                    }
                }

                var state = new OperationState
                {
                    ListData = currentState,
                    IsListCreated = isListCreated,
                    OperationType = lastOperationPerformed,
                    OperationResult = lastOperationResult,
                    ResultColor = lastResultColor,
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new HashSet<string>(completedOperationTypes),
                    ListSize = linkedList?.Count ?? 0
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
                    linkedList = new CustomDoublyLinkedList<int>();
                    if (state.ListData != null && state.ListData.Count > 0)
                    {
                        foreach (int value in state.ListData)
                        {
                            linkedList.AddLast(value);
                        }
                    }
                    isListCreated = true;
                    array = linkedList.ToArray();
                }
                else
                {
                    linkedList = null;
                    isListCreated = false;
                    array = null;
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

                if (state.ListSize > 0)
                {
                    numericListSize.Value = Math.Max(1, state.ListSize);
                }

                UpdateUI();

                SaveProgressToDatabase();
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error restoring state: {ex.Message}", Color.Red);
            }
        }

        private void DrawingPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.ResetTransform();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(240, 245, 249));

            using (var titleFont = new Font("Segoe UI", 20, FontStyle.Bold))
            using (var titleBrush = new SolidBrush(Color.FromArgb(8, 51, 53)))
            {
                g.DrawString("Doubly Linked List Visualization", titleFont, titleBrush, 20, 20);
            }

            int titleHeight = 40;
            int resultLabelHeight = 0;

            if (lblOperationResult != null && lblOperationResult.Visible && !string.IsNullOrEmpty(lblOperationResult.Text))
            {
                resultLabelHeight = 40;
            }

            if (linkedList == null || linkedList.Count == 0)
            {
                using (var emptyFont = new Font("Segoe UI", 12))
                using (var emptyBrush = new SolidBrush(Color.Gray))
                {
                    string message = isListCreated ?
                        "Doubly linked list is empty. Use operations to add nodes." :
                        "Click 'Create Doubly List' to start.";
                    g.DrawString(message, emptyFont, emptyBrush, 20, titleHeight + resultLabelHeight + 40);
                }
                return;
            }

            if (array == null || array.Length != linkedList.Count)
            {
                array = linkedList.ToArray();
            }

            int totalNodeWidth = DATA_WIDTH + (POINTER_WIDTH * 2);
            int startX = 40;
            int startY = titleHeight + resultLabelHeight + 80;
            int spacing = 60;
            int nodesPerRow = NODES_PER_ROW;
            int rowSpacing = NODE_HEIGHT + 80;

            List<Rectangle> nodeRects = new List<Rectangle>();
            List<Point> nodeCenters = new List<Point>();

            for (int i = 0; i < array.Length; i++)
            {
                int row = i / nodesPerRow;
                int col = i % nodesPerRow;

                int x = startX + col * (totalNodeWidth + spacing);
                int y = startY + row * rowSpacing;

                Rectangle nodeRect = new Rectangle(x, y, totalNodeWidth, NODE_HEIGHT);
                nodeRects.Add(nodeRect);
                nodeCenters.Add(new Point(x + totalNodeWidth / 2, y + NODE_HEIGHT / 2));

                DrawDoublyListNode(g, x, y, array[i], i);
            }

            if (array.Length > 0)
            {
                using (var font = new Font("Segoe UI", 10, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.Red))
                {
                    string headText = "HEAD";
                    SizeF textSize = g.MeasureString(headText, font);
                    Rectangle firstNode = nodeRects[0];
                    g.DrawString(headText, font, brush,
                        firstNode.X + totalNodeWidth / 2 - textSize.Width / 2,
                        firstNode.Y - 35);
                }
            }

            if (array.Length > 0)
            {
                using (var font = new Font("Segoe UI", 10, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.Red))
                {
                    string tailText = "TAIL";
                    SizeF textSize = g.MeasureString(tailText, font);
                    Rectangle lastNode = nodeRects[nodeRects.Count - 1];
                    g.DrawString(tailText, font, brush,
                        lastNode.X + totalNodeWidth / 2 - textSize.Width / 2,
                        lastNode.Bottom + 10);
                }
            }

            for (int i = 0; i < array.Length - 1; i++)
            {
                Rectangle currentRect = nodeRects[i];
                Rectangle nextRect = nodeRects[i + 1];

                int currentRow = i / nodesPerRow;
                int nextRow = (i + 1) / nodesPerRow;

                Point startPoint = new Point(currentRect.Right - POINTER_WIDTH / 2, currentRect.Y + NODE_HEIGHT / 2);
                Point endPoint = new Point(nextRect.X + POINTER_WIDTH / 2, nextRect.Y + NODE_HEIGHT / 2);

                if (currentRow == nextRow)
                {
                    DrawBidirectionalArrow(g, startPoint, endPoint, Color.Purple);
                }
                else
                {
                    DrawWrappedBidirectionalArrow(g, startPoint, endPoint, currentRect.Bottom, nextRect.Top, Color.Purple);
                }
            }

            int lastRow = (array.Length - 1) / nodesPerRow;
            int statsY = startY + (lastRow + 1) * rowSpacing - 10;
            DrawStatistics(g, statsY);

            UpdateDrawingPanelSize(nodeRects.Count, nodesPerRow, totalNodeWidth, spacing, rowSpacing);
        }

        private void DrawBidirectionalArrow(Graphics g, Point start, Point end, Color color)
        {
            using (Pen arrowPen = new Pen(color, 2))
            {
                g.DrawLine(arrowPen, start.X, start.Y, end.X, end.Y);
                DrawArrowHead(g, end.X, end.Y, 0, color);
                DrawArrowHead(g, start.X, start.Y, 180, color);
            }
        }

        private void DrawWrappedBidirectionalArrow(Graphics g, Point start, Point end, int currentBottom, int nextTop, Color color)
        {
            using (Pen arrowPen = new Pen(color, 2))
            {
                int midY = (currentBottom + nextTop) / 2;
                Point[] points = new Point[]
                {
                    new Point(start.X, start.Y),
                    new Point(start.X + 30, start.Y),
                    new Point(start.X + 30, midY),
                    new Point(end.X - 30, midY),
                    new Point(end.X - 30, end.Y),
                    new Point(end.X, end.Y)
                };

                for (int i = 0; i < points.Length - 1; i++)
                {
                    g.DrawLine(arrowPen, points[i], points[i + 1]);
                }

                DrawArrowHead(g, end.X, end.Y, 0, color);
                DrawArrowHead(g, start.X, start.Y, 180, color);
            }
        }

        private void DrawArrowHead(Graphics g, int x, int y, float degrees, Color color)
        {
            float angle = degrees * (float)Math.PI / 180f;
            PointF[] arrowHead = new PointF[3];
            arrowHead[0] = new PointF(x, y);
            arrowHead[1] = new PointF(
                x - 8 * (float)Math.Cos(angle),
                y - 8 * (float)Math.Sin(angle));
            arrowHead[2] = new PointF(
                x - 8 * (float)Math.Cos(angle - Math.PI / 6),
                y - 8 * (float)Math.Sin(angle - Math.PI / 6));

            using (var brush = new SolidBrush(color))
            {
                g.FillPolygon(brush, arrowHead);
            }
        }

        private void UpdateDrawingPanelSize(int nodeCount, int nodesPerRow, int nodeWidth, int spacing, int rowSpacing)
        {
            if (linkedList == null || linkedList.Count == 0)
            {
                drawingPanel.Size = new Size(800, 500);
                return;
            }

            int rows = (int)Math.Ceiling((double)nodeCount / nodesPerRow);
            int requiredWidth = nodesPerRow * (nodeWidth + spacing) + 100;
            int requiredHeight = 120 + (rows * rowSpacing) + 100;

            drawingPanel.Size = new Size(
                Math.Max(requiredWidth, visualizationContainer.ClientSize.Width),
                Math.Max(requiredHeight, visualizationContainer.ClientSize.Height)
            );
        }

        private void UpdateDrawingPanelSize()
        {
            if (linkedList == null || linkedList.Count == 0)
            {
                drawingPanel.Size = new Size(800, 500);
                return;
            }

            int totalNodeWidth = DATA_WIDTH + (POINTER_WIDTH * 2);
            int nodesPerRow = NODES_PER_ROW;
            int spacing = 60;
            int rowSpacing = NODE_HEIGHT + 80;

            int nodeCount = linkedList.Count;
            int rows = (int)Math.Ceiling((double)nodeCount / nodesPerRow);
            int requiredWidth = nodesPerRow * (totalNodeWidth + spacing) + 100;
            int requiredHeight = 120 + (rows * rowSpacing) + 100;

            drawingPanel.Size = new Size(
                Math.Max(requiredWidth, visualizationContainer.ClientSize.Width),
                Math.Max(requiredHeight, visualizationContainer.ClientSize.Height)
            );
        }

        private void DrawDoublyListNode(Graphics g, int x, int y, int value, int index)
        {
            int totalWidth = DATA_WIDTH + (POINTER_WIDTH * 2);
            g.DrawRectangle(Pens.Black, x, y, totalWidth, NODE_HEIGHT);
            g.DrawLine(Pens.Black, x + POINTER_WIDTH, y, x + POINTER_WIDTH, y + NODE_HEIGHT);
            g.DrawLine(Pens.Black, x + POINTER_WIDTH + DATA_WIDTH, y, x + POINTER_WIDTH + DATA_WIDTH, y + NODE_HEIGHT);

            using (var prevBrush = new SolidBrush(Color.FromArgb(255, 230, 200)))
                g.FillRectangle(prevBrush, x + 1, y + 1, POINTER_WIDTH - 1, NODE_HEIGHT - 1);
            using (var dataBrush = new SolidBrush(Color.FromArgb(230, 245, 255)))
                g.FillRectangle(dataBrush, x + POINTER_WIDTH + 1, y + 1, DATA_WIDTH - 1, NODE_HEIGHT - 1);
            using (var nextBrush = new SolidBrush(Color.FromArgb(230, 255, 230)))
                g.FillRectangle(nextBrush, x + POINTER_WIDTH + DATA_WIDTH + 1, y + 1, POINTER_WIDTH - 1, NODE_HEIGHT - 1);

            using (var indexFont = new Font("Segoe UI", 8, FontStyle.Bold))
            using (var indexBrush = new SolidBrush(Color.DarkSlateGray))
            {
                string indexText = $"[{index}]";
                SizeF indexSize = g.MeasureString(indexText, indexFont);
                g.DrawString(indexText, indexFont, indexBrush,
                    x + (totalWidth - indexSize.Width) / 2,
                    y - 20);
            }

            string valueStr = value.ToString();
            using (var valueFont = new Font("Segoe UI", 11, FontStyle.Bold))
            using (var valueBrush = new SolidBrush(Color.Black))
            {
                SizeF textSize = g.MeasureString(valueStr, valueFont);
                g.DrawString(valueStr, valueFont, valueBrush,
                    x + POINTER_WIDTH + (DATA_WIDTH - textSize.Width) / 2,
                    y + (NODE_HEIGHT - textSize.Height) / 2);
            }

            using (var labelFont = new Font("Segoe UI", 7, FontStyle.Italic))
            {
                string prevLabel = "prev";
                SizeF prevSize = g.MeasureString(prevLabel, labelFont);
                g.DrawString(prevLabel, labelFont, Brushes.DarkRed,
                    x + (POINTER_WIDTH - prevSize.Width) / 2,
                    y + NODE_HEIGHT - 15);

                string dataLabel = "data";
                SizeF dataSize = g.MeasureString(dataLabel, labelFont);
                g.DrawString(dataLabel, labelFont, Brushes.DarkBlue,
                    x + POINTER_WIDTH + (DATA_WIDTH - dataSize.Width) / 2,
                    y + NODE_HEIGHT - 15);

                string nextLabel = "next";
                SizeF nextSize = g.MeasureString(nextLabel, labelFont);
                g.DrawString(nextLabel, labelFont, Brushes.DarkGreen,
                    x + POINTER_WIDTH + DATA_WIDTH + (POINTER_WIDTH - nextSize.Width) / 2,
                    y + NODE_HEIGHT - 15);
            }

            using (var textFont = new Font("Segoe UI", 8, FontStyle.Bold))
            {
                if (index == 0)
                {
                    string nullText = "NULL";
                    SizeF nullSize = g.MeasureString(nullText, textFont);
                    g.DrawString(nullText, textFont, Brushes.DarkRed,
                        x + (POINTER_WIDTH - nullSize.Width) / 2,
                        y + (NODE_HEIGHT - nullSize.Height) / 2);
                }

                if (index == array.Length - 1)
                {
                    string nullText = "NULL";
                    SizeF nullSize = g.MeasureString(nullText, textFont);
                    g.DrawString(nullText, textFont, Brushes.DarkGreen,
                        x + POINTER_WIDTH + DATA_WIDTH + (POINTER_WIDTH - nullSize.Width) / 2,
                        y + (NODE_HEIGHT - nullSize.Height) / 2);
                }
            }
        }

        private void DrawStatistics(Graphics g, int y)
        {
            using (var font = new Font("Segoe UI", 11, FontStyle.Bold))
            {
                string firstLine = $"Nodes: {linkedList.Count} | Head: {array[0]} | Tail: {array[array.Length - 1]}";
                g.DrawString(firstLine, font, Brushes.DarkGreen, 20, y);

                string secondLine = $"Completed Operations: {completedOperations}/{totalOperations}";
                g.DrawString(secondLine, font,
                    completedOperations >= totalOperations ? Brushes.Green : Brushes.DarkGreen,
                    20, y + 25);

                if (!string.IsNullOrEmpty(lastOperationPerformed))
                {
                    g.DrawString($"Last Operation: {lastOperationPerformed}",
                        new Font("Segoe UI", 9, FontStyle.Italic),
                        Brushes.DarkSlateGray, 20, y + 50);
                }
            }
        }

        private void InitializeDataStructures()
        {
            linkedList = null;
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

                        Console.WriteLine($"Loaded {completedOperationTypes.Count} operation types for Doubly Linked List:");
                        foreach (var op in completedOperationTypes)
                        {
                            Console.WriteLine($"  - {op}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No completed operations found in database");
                        completedOperationTypes.Clear();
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
            btnAttemptTest.BackColor = canTakeTest ?
                Color.FromArgb(60, 140, 140) : Color.LightGray;
            btnAttemptTest.ForeColor = canTakeTest ?
                Color.White : Color.Gray;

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
            else if (operationType.Contains("Doubly List") || operationType.Contains("Create Doubly"))
                return "Create Doubly List";
            else if (operationType.Contains("Sort"))
                return operationType.Contains("Ascending") ? "Sort Ascending" : "Sort Descending";
            else if (operationType.Contains("Reverse"))
                return "Reverse List";
            else if (operationType.Contains("Count"))
                return "Count Nodes";
            else if (operationType.Contains("Clear"))
                return "Clear List";
            else if (operationType.Contains("Middle"))
                return "Find Middle Node";
            else if (operationType.Contains("Traverse"))
                return operationType.Contains("Forward") ? "Traverse Forward" : "Traverse Backward";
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

            SaveStateBeforeOperation("Create Doubly List");

            ClearOperationResult();

            linkedList = new CustomDoublyLinkedList<int>();
            isListCreated = true;

            Random rand = new Random();
            for (int i = 0; i < initialNodes; i++)
            {
                linkedList.AddLast(rand.Next(1, 100));
            }

            array = linkedList.ToArray();

            string resultText = "Doubly linked list created with random elements";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Create Doubly List", resultText, resultColor);
            lastOperationPerformed = "Create Doubly List";

            IncrementProgress("Create Doubly List");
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

            linkedList.AddFirst(value);
            array = linkedList.ToArray();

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

            linkedList.AddLast(value);
            array = linkedList.ToArray();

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

            if (position < 0 || position > linkedList.Count)
            {
                DisplayOperationResult($"Position must be between 0 and {linkedList.Count}", Color.Red);
                return;
            }

            string operationType = $"Insert at Position {position}";

            SaveStateBeforeOperation(operationType);

            ClearOperationResult();

            linkedList.InsertAtPosition(position, value);
            array = linkedList.ToArray();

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

            if (linkedList.Count == 0)
            {
                DisplayOperationResult("List is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Delete Head");

            ClearOperationResult();

            int removedValue = linkedList.Head.Data;
            linkedList.RemoveFirst();

            if (linkedList.Count > 0)
            {
                array = linkedList.ToArray();
            }
            else
            {
                array = null;
            }

            string resultText = $"Value {removedValue} deleted from head";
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

            if (linkedList.Count == 0)
            {
                DisplayOperationResult("List is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Delete Tail");

            ClearOperationResult();

            int removedValue = linkedList.Tail.Data;
            linkedList.RemoveLast();

            if (linkedList.Count > 0)
            {
                array = linkedList.ToArray();
            }
            else
            {
                array = null;
            }

            string resultText = $"Value {removedValue} deleted from tail";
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

            if (linkedList.Count == 0)
            {
                DisplayOperationResult("List is empty!", Color.Red);
                return;
            }

            int position = (int)numericPosition.Value;

            if (position < 0 || position >= linkedList.Count)
            {
                DisplayOperationResult($"Position must be between 0 and {linkedList.Count - 1}", Color.Red);
                return;
            }

            string operationType = $"Delete at Position {position}";

            SaveStateBeforeOperation(operationType);

            ClearOperationResult();

            int removedValue = linkedList.GetValueAtPosition(position);
            linkedList.RemoveAtPosition(position);

            if (linkedList.Count > 0)
            {
                array = linkedList.ToArray();
            }
            else
            {
                array = null;
            }

            string resultText = $"Value {removedValue} deleted from position {position}";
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

            if (linkedList.Count == 0)
            {
                DisplayOperationResult("List is empty!", Color.Red);
                return;
            }

            int value = (int)numericSearchValue.Value;
            string operationType = $"Search for value {value}";

            SaveStateBeforeOperation(operationType);

            ClearOperationResult();

            int position = linkedList.Search(value);

            string resultText = "";
            Color resultColor = Color.Black;

            if (position != -1)
            {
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

            if (linkedList.Count == 0)
            {
                DisplayOperationResult("List is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Find Minimum");

            ClearOperationResult();

            int min = linkedList.FindMinimum();
            int position = linkedList.Search(min);

            string resultText = $"Minimum value is {min} at position {position}";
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

            if (linkedList.Count == 0)
            {
                DisplayOperationResult("List is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Find Maximum");

            ClearOperationResult();

            int max = linkedList.FindMaximum();
            int position = linkedList.Search(max);

            string resultText = $"Maximum value is {max} at position {position}";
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

            if (linkedList.Count < 2)
            {
                DisplayOperationResult("List needs at least 2 elements!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Sort Ascending");

            ClearOperationResult();

            linkedList.SortAscending();
            array = linkedList.ToArray();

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

            if (linkedList.Count < 2)
            {
                DisplayOperationResult("List needs at least 2 elements!", Color.Red);
                return;
            }

            
            SaveStateBeforeOperation("Sort Descending");

            ClearOperationResult();

            List<int> tempList = new List<int>();
            var current = linkedList.Head;
            while (current != null)
            {
                tempList.Add(current.Data);
                current = current.Next;
            }

            tempList.Sort((a, b) => b.CompareTo(a));

            linkedList.Clear();
            foreach (int value in tempList)
            {
                linkedList.AddLast(value);
            }

            array = linkedList.ToArray();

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

            if (linkedList.Count < 2)
            {
                DisplayOperationResult("List needs at least 2 elements!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Reverse List");

            ClearOperationResult();

            linkedList.Reverse();
            array = linkedList.ToArray();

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

            linkedList.Clear();
            array = null;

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

            string resultText = $"List has {linkedList.Count} nodes";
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

        private void BtnFindMiddle_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            if (linkedList.Count == 0)
            {
                DisplayOperationResult("List is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Find Middle Node");

            ClearOperationResult();

            var slow = linkedList.Head;
            var fast = linkedList.Head;

            while (fast != null && fast.Next != null)
            {
                slow = slow.Next;
                fast = fast.Next.Next;
            }

            string resultText = $"Middle node value is {slow.Data}";
            Color resultColor = Color.Blue;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Find Middle Node", resultText, resultColor);
            lastOperationPerformed = "Find Middle Node";

            if (!completedOperationTypes.Contains("Find Middle Node"))
            {
                IncrementProgress("Find Middle Node");
            }

            UpdateUI();
        }

        private void BtnTraverseForward_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            if (linkedList.Count == 0)
            {
                DisplayOperationResult("List is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Traverse Forward");

            ClearOperationResult();

            string result = "Forward Traversal: ";
            var current = linkedList.Head;
            while (current != null)
            {
                result += current.Data + " → ";
                current = current.Next;
            }
            result = result.TrimEnd('→', ' ', '→');

            string resultText = result;
            Color resultColor = Color.Blue;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Traverse Forward", resultText, resultColor);
            lastOperationPerformed = "Traverse Forward";

            if (!completedOperationTypes.Contains("Traverse Forward"))
            {
                IncrementProgress("Traverse Forward");
            }

            UpdateUI();
        }

        private void BtnTraverseBackward_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a list first!", Color.Red);
                return;
            }

            if (linkedList.Count == 0)
            {
                DisplayOperationResult("List is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Traverse Backward");

            ClearOperationResult();

            StringBuilder result = new StringBuilder("Backward Traversal: ");

            var current = linkedList.Tail;
            while (current != null)
            {
                result.Append(current.Data);

                if (current.Previous != null)
                {
                    result.Append(" ← ");
                }

                current = current.Previous;
            }

            string resultText = result.ToString();
            Color resultColor = Color.Blue;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Traverse Backward", resultText, resultColor);
            lastOperationPerformed = "Traverse Backward";

            if (!completedOperationTypes.Contains("Traverse Backward"))
            {
                IncrementProgress("Traverse Backward");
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

        private void DoublyLinkedListVisualizer_Load(object sender, EventArgs e)
        {
            labelUserName.Text = LoggedInUser.CurrentUser.Username;
            userId = LoggedInUser.CurrentUser.UserID;
            UpdateUI();
        }

        private void DoublyLinkedListVisualizer_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveProgressToDatabase();
        }

        private void labelBack_Click(object sender, EventArgs e)
        {
            SaveProgressToDatabase();
            NavigationManager.GoBack(this);
        }
    }
}