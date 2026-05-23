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
    public partial class HeapVisualizer : Form
    {
        private CustomHeap<int> heap;
        private bool isHeapCreated = false;
        private int userId;
        private int dsId = 9;
        private UserProgressCRUD progressCRUD;
        private DataStructureCRUD dataStructureCRUD;
        private OperationHistoryCRUD operationHistory;

        private int totalOperations = 6;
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
        private string lastOperationResult = "";
        private Color lastResultColor = Color.Black;
        private string lastOperationPerformed = "";

        private Stack<OperationState> undoStack = new Stack<OperationState>();
        private Stack<OperationState> redoStack = new Stack<OperationState>();

        private class OperationState
        {
            public int[] HeapData { get; set; }
            public bool IsHeapCreated { get; set; }
            public bool IsMinHeap { get; set; }
            public string OperationType { get; set; }
            public string OperationResult { get; set; }
            public Color ResultColor { get; set; }
            public int CompletedOperations { get; set; }
            public HashSet<string> CompletedOperationTypes { get; set; }
        }

        private const int HEADER_HEIGHT = 70;
        private const int PADDING = 40;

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

        public HeapVisualizer()
        {
            InitializeComponent();

            btnCreateHeap.Click += btnCreateHeap_Click;
            btnInsert.Click += btnInsert_Click;
            btnDeleteRoot.Click += btnDeleteRoot_Click;
            btnFindMinMax.Click += btnFindMinMax_Click;
            btnHeapSort.Click += btnHeapSort_Click;
            btnClearHeap.Click += btnClearHeap_Click;
            btnUndo.Click += btnUndo_Click;
            btnRedo.Click += btnRedo_Click;
            comboBoxHeapType.SelectedIndexChanged += comboBoxHeapType_SelectedIndexChanged;

            comboBoxHeapType.SelectedIndex = 0;

            InitializeComponents();
            InitializeDataStructures();
            LoadUserProgress();
            UpdateUI();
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
                Text = "Progress: 0/6 (0%)",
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
                Text = "Time Complexities (Heap):\n" +
                      "Insert: O(log n)\n" +
                      "Delete Root: O(log n)\n" +
                      "Find Min/Max: O(1)\n" +
                      "Heap Sort: O(n log n)\n" +
                      "Build Heap: O(n)",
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

                int[] currentState = null;
                if (heap != null && !heap.IsEmpty)
                {
                    currentState = heap.ToArray();
                }

                var state = new OperationState
                {
                    HeapData = currentState,
                    IsHeapCreated = isHeapCreated,
                    IsMinHeap = comboBoxHeapType.SelectedIndex == 0,
                    OperationType = operationType, 
                    OperationResult = string.IsNullOrEmpty(operationResult) ? lastOperationResult : operationResult,
                    ResultColor = resultColor ?? lastResultColor,
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new HashSet<string>(completedOperationTypes)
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

                int[] currentState = null;
                if (heap != null && !heap.IsEmpty)
                {
                    currentState = heap.ToArray();
                }

                var previousState = new
                {
                    HeapState = currentState,
                    IsHeapCreated = isHeapCreated,
                    IsMinHeap = comboBoxHeapType.SelectedIndex == 0,
                    Count = heap?.Count ?? 0,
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
                    EntityType = "Heap",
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
                int[] currentState = null;
                if (heap != null && !heap.IsEmpty)
                {
                    currentState = heap.ToArray();
                }

                var state = new OperationState
                {
                    HeapData = currentState,
                    IsHeapCreated = isHeapCreated,
                    IsMinHeap = comboBoxHeapType.SelectedIndex == 0,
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
                int[] currentState = null;
                if (heap != null && !heap.IsEmpty)
                {
                    currentState = heap.ToArray();
                }

                var state = new OperationState
                {
                    HeapData = currentState,
                    IsHeapCreated = isHeapCreated,
                    IsMinHeap = comboBoxHeapType.SelectedIndex == 0,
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
                if (state.IsHeapCreated)
                {
                    heap = new CustomHeap<int>(state.IsMinHeap);
                    if (state.HeapData != null && state.HeapData.Length > 0)
                    {
                        heap.BuildHeap(state.HeapData);
                    }
                    isHeapCreated = true;
                }
                else
                {
                    heap = null;
                    isHeapCreated = false;
                }

                completedOperations = state.CompletedOperations;
                completedOperationTypes = state.CompletedOperationTypes;
                progressPercentage = (completedOperations / (float)totalOperations) * 100;

                lastOperationPerformed = state.OperationType;

                comboBoxHeapType.SelectedIndex = state.IsMinHeap ? 0 : 1;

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

            if (operationType.StartsWith("Insert value") || operationType == "Insert Value")
                return "Insert Value";
            else if (operationType.StartsWith("Delete Root") || operationType == "Delete Root")
                return "Delete Root";
            else if (operationType.StartsWith("Find Min/Max") || operationType == "Find Min/Max")
                return "Find Min/Max";
            else if (operationType.StartsWith("Heap Sort") || operationType == "Heap Sort")
                return "Heap Sort";
            else if (operationType.StartsWith("Clear Heap") || operationType == "Clear Heap")
                return "Clear Heap";
            else if (operationType.StartsWith("Create Heap") || operationType == "Create Heap")
                return "Create Heap";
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
            btnAttemptTest.BackColor = canTakeTest ?
                Color.FromArgb(60, 140, 140) : Color.LightGray;
            btnAttemptTest.ForeColor = canTakeTest ?
                Color.White : Color.Gray;

            UpdateDrawingPanelSize();
            drawingPanel.Invalidate();
        }

        private void UpdateDrawingPanelSize()
        {
            if (heap == null || heap.IsEmpty)
            {
                drawingPanel.Size = new Size(800, 500);
                return;
            }

            int heapSize = heap.Count;
            int treeHeight = (int)Math.Ceiling(Math.Log(heapSize + 1, 2));
            int nodeSize = GetNodeSize(heapSize);
            int levelHeight = GetLevelHeight(heapSize);

            int maxNodesAtBottom = (int)Math.Pow(2, treeHeight - 1);
            int minNodeSpacing = nodeSize + 20;

            int treeHeightPixels = treeHeight * levelHeight;
            int requiredBottomWidth = maxNodesAtBottom * minNodeSpacing;
            int requiredWidth = Math.Max(800, requiredBottomWidth + 200);
            int requiredHeight = HEADER_HEIGHT + PADDING + treeHeightPixels + 200;

            drawingPanel.Size = new Size(
                Math.Max(requiredWidth, visualizationContainer.ClientSize.Width),
                Math.Max(requiredHeight, visualizationContainer.ClientSize.Height)
            );
        }

        private int GetNodeSize(int nodeCount)
        {
            if (nodeCount <= 8) return 45;
            if (nodeCount <= 16) return 40;
            if (nodeCount <= 24) return 35;
            if (nodeCount <= 32) return 30;
            return 25;
        }

        private int GetLevelHeight(int nodeCount)
        {
            if (nodeCount <= 8) return 100;
            if (nodeCount <= 16) return 90;
            if (nodeCount <= 24) return 80;
            if (nodeCount <= 32) return 70;
            return 60;
        }

        private void btnCreateHeap_Click(object sender, EventArgs e)
        {
            bool isMinHeap = comboBoxHeapType.SelectedIndex == 0;

            SaveStateBeforeOperation("Create Heap");

            ClearOperationResult();

            heap = new CustomHeap<int>(isMinHeap);
            isHeapCreated = true;

            int[] initialValues = { 50, 30, 70, 20, 40, 60, 80, 10, 25, 35, 45, 55, 65, 75, 85 };
            foreach (int value in initialValues)
            {
                heap.Insert(value);
            }

            string resultText = $"{comboBoxHeapType.SelectedItem} created with {initialValues.Length} initial values";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);
            SaveStateAfterOperation("Create Heap", resultText, resultColor);
            lastOperationPerformed = "Create Heap";

            IncrementProgress("Create Heap");
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!isHeapCreated)
            {
                DisplayOperationResult("Please create a heap first!", Color.Red);
                return;
            }

            int value = (int)numericValue.Value;

            SaveStateBeforeOperation("Insert Value");

            ClearOperationResult();

            heap.Insert(value);

            string resultText = $"Value {value} inserted into heap";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);
            SaveStateAfterOperation("Insert Value", resultText, resultColor);
            lastOperationPerformed = "Insert Value";

            IncrementProgress("Insert Value");
        }

        private void btnDeleteRoot_Click(object sender, EventArgs e)
        {
            if (!isHeapCreated)
            {
                DisplayOperationResult("Please create a heap first!", Color.Red);
                return;
            }

            if (heap.IsEmpty)
            {
                DisplayOperationResult("Heap is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Delete Root");

            ClearOperationResult();

            int removedValue = heap.Extract();

            string resultText = $"Root value {removedValue} removed from heap";
            Color resultColor = Color.Red;

            DisplayOperationResult(resultText, resultColor);
            SaveStateAfterOperation("Delete Root", resultText, resultColor);
            lastOperationPerformed = "Delete Root";

            IncrementProgress("Delete Root");
        }

        private void btnFindMinMax_Click(object sender, EventArgs e)
        {
            if (!isHeapCreated)
            {
                DisplayOperationResult("Please create a heap first!", Color.Red);
                return;
            }

            if (heap.IsEmpty)
            {
                DisplayOperationResult("Heap is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Find Min/Max");

            ClearOperationResult();

            int rootValue = heap.Peek();
            string heapType = comboBoxHeapType.SelectedIndex == 0 ? "Min" : "Max";
            string resultText = $"{heapType} value (root): {rootValue}";
            Color resultColor = Color.Blue;

            DisplayOperationResult(resultText, resultColor);
            SaveStateAfterOperation("Find Min/Max", resultText, resultColor);
            lastOperationPerformed = "Find Min/Max";

            if (!completedOperationTypes.Contains("Find Min/Max"))
            {
                IncrementProgress("Find Min/Max");
            }
        }

        private void btnHeapSort_Click(object sender, EventArgs e)
        {
            if (!isHeapCreated)
            {
                DisplayOperationResult("Please create a heap first!", Color.Red);
                return;
            }

            if (heap.IsEmpty)
            {
                DisplayOperationResult("Heap is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Heap Sort");

            ClearOperationResult();

            var heapArray = heap.ToArray();
            bool isMinHeap = comboBoxHeapType.SelectedIndex == 0;

            var sortHeap = new CustomHeap<int>(isMinHeap);
            sortHeap.BuildHeap(heapArray);

            List<int> sortedList = new List<int>();
            while (!sortHeap.IsEmpty)
            {
                sortedList.Add(sortHeap.Extract());
            }

            string sortedString = string.Join(" → ", sortedList.Take(10));
            if (sortedList.Count > 10)
            {
                sortedString += " → ...";
            }

            string direction = isMinHeap ? "ascending" : "descending";
            string resultText = $"Heap Sort ({direction} order): {sortedString}";
            Color resultColor = Color.DarkGreen;

            DisplayOperationResult(resultText, resultColor);
            SaveStateAfterOperation("Heap Sort", resultText, resultColor);
            lastOperationPerformed = "Heap Sort";

            if (!completedOperationTypes.Contains("Heap Sort"))
            {
                IncrementProgress("Heap Sort");
            }
        }

        private void btnClearHeap_Click(object sender, EventArgs e)
        {
            if (!isHeapCreated)
            {
                DisplayOperationResult("Please create a heap first!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Clear Heap");

            ClearOperationResult();

            heap.Clear();

            string resultText = "Heap cleared";
            Color resultColor = Color.DarkRed;

            DisplayOperationResult(resultText, resultColor);
            SaveStateAfterOperation("Clear Heap", resultText, resultColor);
            lastOperationPerformed = "Clear Heap";

            IncrementProgress("Clear Heap");
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            if (UndoOperation())
            {
            }
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            if (RedoOperation())
            {
            }
        }

        private void comboBoxHeapType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isHeapCreated && heap != null)
            {
                ClearOperationResult();

                var currentValues = heap.ToArray();
                bool isMinHeap = comboBoxHeapType.SelectedIndex == 0;
                heap = new CustomHeap<int>(isMinHeap);

                if (currentValues.Length > 0)
                {
                    heap.BuildHeap(currentValues);
                }

                string resultText = $"Heap converted to {comboBoxHeapType.SelectedItem}";
                DisplayOperationResult(resultText, Color.Purple);

                UpdateUI();
            }
        }

        private void DrawingPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.ResetTransform();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(240, 245, 249));

            DrawHeader(g);

            if (heap == null || heap.IsEmpty)
            {
                DrawEmptyState(g);
                return;
            }

            var heapArray = heap.ToArray();
            int heapSize = heap.Count;

            int nodeSize = GetNodeSize(heapSize);
            int levelHeight = GetLevelHeight(heapSize);

            int treeHeight = (int)Math.Ceiling(Math.Log(heapSize + 1, 2));
            int maxNodesAtBottom = (int)Math.Pow(2, treeHeight - 1);

            int minNodeSpacing = nodeSize + 20;
            int requiredBottomWidth = maxNodesAtBottom * minNodeSpacing;

            int treeHeightPixels = treeHeight * levelHeight;

            EnsurePanelSize(requiredBottomWidth, treeHeightPixels);

            int centerX = drawingPanel.Width / 2;
            int startY = HEADER_HEIGHT + PADDING;

            if (lblOperationResult != null && lblOperationResult.Visible && !string.IsNullOrEmpty(lblOperationResult.Text))
            {
                startY += 40;
            }

            int baseXOffset = (int)(Math.Pow(2, treeHeight - 1) * (nodeSize / 2));

            DrawHeapTree(g, heapArray, centerX, startY, baseXOffset, levelHeight, nodeSize);

            int arrayY = startY + treeHeightPixels + 20;
            int arrayHeightUsed = DrawArrayRepresentation(g, heapArray, centerX, arrayY);

            int statsY = arrayY + arrayHeightUsed + 10;
            DrawStatistics(g, statsY);
        }

        private void DrawHeader(Graphics g)
        {
            using (var titleBrush = new SolidBrush(Color.FromArgb(8, 51, 53)))
            {
                string heapType = comboBoxHeapType.SelectedItem?.ToString() ?? "Min Heap";
                string title = $"{heapType} Visualization";

                g.DrawString(title,
                           new Font("Segoe UI", 20, FontStyle.Bold),
                           titleBrush, 20, 20);
            }
        }

        private void DrawEmptyState(Graphics g)
        {
            using (Font emptyFont = new Font("Segoe UI", 12))
            using (Brush emptyBrush = new SolidBrush(Color.Gray))
            {
                string message = isHeapCreated
                    ? "Heap is empty. Use operations to add values."
                    : "Click 'Create Heap' to start.";

                g.DrawString(message, emptyFont, emptyBrush, 20, 100);
            }
        }

        private void EnsurePanelSize(int requiredBottomWidth, int treeHeightPixels)
        {
            int requiredWidth = Math.Max(800, requiredBottomWidth + 200);
            int estimatedArrayHeight = ((heap.Count / 10) + 1) * 50;
            int requiredHeight = HEADER_HEIGHT + PADDING + treeHeightPixels +
                                 estimatedArrayHeight + 150 + PADDING * 2;

            requiredHeight = Math.Max(requiredHeight, 700);

            if (drawingPanel.Width < requiredWidth || drawingPanel.Height < requiredHeight)
            {
                drawingPanel.Size = new Size(
                    Math.Max(requiredWidth, visualizationContainer.ClientSize.Width),
                    Math.Max(requiredHeight, visualizationContainer.ClientSize.Height)
                );
            }
        }

        private void DrawHeapTree(Graphics g, int[] heapArray, int centerX, int startY,
                                 int baseXOffset, int levelHeight, int nodeSize)
        {
            int heapSize = heapArray.Length;
            if (heapSize == 0) return;

            Dictionary<int, Point> nodePositions = new Dictionary<int, Point>();

            Queue<(int index, int x, int y, int level, int offset)> queue =
                new Queue<(int index, int x, int y, int level, int offset)>();

            queue.Enqueue((0, centerX, startY, 0, baseXOffset));

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (current.index < heapSize)
                {
                    nodePositions[current.index] = new Point(current.x, current.y);

                    int nextOffset = current.offset / 2;

                    int leftChild = 2 * current.index + 1;
                    if (leftChild < heapSize)
                    {
                        int childX = current.x - nextOffset;
                        int childY = current.y + levelHeight;
                        queue.Enqueue((leftChild, childX, childY, current.level + 1, nextOffset));
                    }

                    int rightChild = 2 * current.index + 2;
                    if (rightChild < heapSize)
                    {
                        int childX = current.x + nextOffset;
                        int childY = current.y + levelHeight;
                        queue.Enqueue((rightChild, childX, childY, current.level + 1, nextOffset));
                    }
                }
            }

            using (var linePen = new Pen(Color.FromArgb(80, 80, 100), 2))
            {
                linePen.EndCap = LineCap.Round;

                foreach (var kvp in nodePositions)
                {
                    int index = kvp.Key;
                    var position = kvp.Value;

                    int leftChild = 2 * index + 1;
                    if (leftChild < heapSize && nodePositions.ContainsKey(leftChild))
                    {
                        var childPos = nodePositions[leftChild];
                        DrawConnection(g, linePen, position, childPos, nodeSize / 2);
                    }

                    int rightChild = 2 * index + 2;
                    if (rightChild < heapSize && nodePositions.ContainsKey(rightChild))
                    {
                        var childPos = nodePositions[rightChild];
                        DrawConnection(g, linePen, position, childPos, nodeSize / 2);
                    }
                }
            }

            foreach (var kvp in nodePositions)
            {
                int index = kvp.Key;
                var position = kvp.Value;
                bool isRoot = (index == 0);
                bool isLeaf = (2 * index + 1) >= heapSize;

                DrawHeapNode(g, heapArray[index], position, nodeSize, isRoot, isLeaf, index);
            }
        }

        private void DrawConnection(Graphics g, Pen pen, Point from, Point to, int nodeRadius)
        {
            float dx = to.X - from.X;
            float dy = to.Y - from.Y;
            float distance = (float)Math.Sqrt(dx * dx + dy * dy);

            if (distance == 0) return;

            dx /= distance;
            dy /= distance;

            int startX = from.X + (int)(dx * nodeRadius);
            int startY = from.Y + (int)(dy * nodeRadius);
            int endX = to.X - (int)(dx * nodeRadius);
            int endY = to.Y - (int)(dy * nodeRadius);

            g.DrawLine(pen, startX, startY, endX, endY);
            DrawArrowHead(g, endX, endY, dx, dy, pen.Color);
        }

        private void DrawArrowHead(Graphics g, int x, int y, float dx, float dy, Color color)
        {
            float arrowLength = 8;
            float arrowAngle = (float)(Math.PI / 6);

            float angle1 = (float)Math.Atan2(dy, dx) + arrowAngle;
            float angle2 = (float)Math.Atan2(dy, dx) - arrowAngle;

            PointF[] arrowPoints = new PointF[]
            {
                new PointF(x, y),
                new PointF(x - arrowLength * (float)Math.Cos(angle1),
                           y - arrowLength * (float)Math.Sin(angle1)),
                new PointF(x - arrowLength * (float)Math.Cos(angle2),
                           y - arrowLength * (float)Math.Sin(angle2))
            };

            using (var brush = new SolidBrush(color))
            {
                g.FillPolygon(brush, arrowPoints);
            }
        }

        private void DrawHeapNode(Graphics g, int value, Point position, int size, bool isRoot, bool isLeaf, int index)
        {
            int radius = size / 2;
            Rectangle rect = new Rectangle(position.X - radius, position.Y - radius, size, size);

            Color nodeColor;
            if (isRoot)
                nodeColor = Color.FromArgb(255, 200, 100);
            else if (isLeaf)
                nodeColor = Color.FromArgb(150, 255, 150);
            else
                nodeColor = Color.FromArgb(150, 200, 255);

            using (var nodeBrush = new SolidBrush(nodeColor))
            using (var borderPen = new Pen(Color.FromArgb(60, 60, 80), 2))
            {
                g.FillEllipse(nodeBrush, rect);
                g.DrawEllipse(borderPen, rect);
            }

            string valueStr = value.ToString();
            using (var font = new Font("Segoe UI", Math.Max(8, size / 4), FontStyle.Bold))
            using (var textBrush = new SolidBrush(Color.Black))
            using (var sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(valueStr, font, textBrush, rect, sf);
            }

            using (var indexFont = new Font("Segoe UI", 8, FontStyle.Regular))
            using (var indexBrush = new SolidBrush(Color.DarkSlateGray))
            {
                string indexText = $"[{index}]";
                SizeF indexSize = g.MeasureString(indexText, indexFont);
                g.DrawString(indexText, indexFont, indexBrush,
                            position.X - indexSize.Width / 2,
                            position.Y + radius + 5);
            }

            if (isRoot)
            {
                using (var rootPen = new Pen(Color.FromArgb(255, 100, 0), 2))
                {
                    g.DrawEllipse(rootPen, rect.X - 3, rect.Y - 3, rect.Width + 6, rect.Height + 6);
                }

                using (Font labelFont = new Font("Segoe UI", 8, FontStyle.Bold))
                using (Brush labelBrush = new SolidBrush(Color.FromArgb(255, 100, 0)))
                {
                    SizeF textSize = g.MeasureString("ROOT", labelFont);
                    g.DrawString("ROOT", labelFont, labelBrush,
                                position.X - textSize.Width / 2,
                                position.Y - radius - 15);
                }
            }
        }

        private int DrawArrayRepresentation(Graphics g, int[] heapArray, int centerX, int startY)
        {
            if (heapArray.Length == 0) return 0;

            using (var titleFont = new Font("Segoe UI", 12, FontStyle.Bold))
            using (var titleBrush = new SolidBrush(Color.FromArgb(8, 51, 53)))
            {
                g.DrawString("Heap Array Representation:", titleFont, titleBrush, 20, startY);
            }

            int boxWidth = 40;
            int boxHeight = 35;
            int spacing = 10;
            int topOffset = startY + 35;

            int availableWidth = drawingPanel.Width - 40;
            int boxesPerRow = Math.Max(1, availableWidth / (boxWidth + spacing));

            int xStart = 20;
            int y = topOffset;

            for (int i = 0; i < heapArray.Length; i++)
            {
                int row = i / boxesPerRow;
                int col = i % boxesPerRow;

                int x = xStart + col * (boxWidth + spacing);
                y = topOffset + row * (boxHeight + spacing);

                Rectangle boxRect = new Rectangle(x, y, boxWidth, boxHeight);

                using (var gradientBrush = new LinearGradientBrush(
                    boxRect,
                    Color.FromArgb(230, 240, 255),
                    Color.FromArgb(200, 220, 240),
                    LinearGradientMode.Vertical))
                {
                    g.FillRectangle(gradientBrush, boxRect);
                }

                using (var boxPen = new Pen(Color.FromArgb(60, 60, 80), 2))
                {
                    g.DrawRectangle(boxPen, boxRect);
                }

                using (var indexFont = new Font("Segoe UI", 8))
                using (var indexBrush = new SolidBrush(Color.DarkSlateGray))
                {
                    g.DrawString(i.ToString(), indexFont, indexBrush, x + 2, y + 2);
                }

                using (var valueFont = new Font("Segoe UI", 10, FontStyle.Bold))
                using (var valueBrush = new SolidBrush(Color.Black))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(heapArray[i].ToString(), valueFont, valueBrush, boxRect, sf);
                }
            }

            int totalRows = (int)Math.Ceiling(heapArray.Length / (float)boxesPerRow);
            return (totalRows * (boxHeight + spacing)) + 40;
        }

        private void DrawStatistics(Graphics g, int y)
        {
            using (Font font = new Font("Segoe UI", 11, FontStyle.Bold))
            {
                string heapType = comboBoxHeapType.SelectedItem?.ToString() ?? "Min Heap";
                string rootValue = heap != null && !heap.IsEmpty ? heap.Peek().ToString() : "null";
                int heapHeight = heap != null ? (int)Math.Ceiling(Math.Log(heap.Count + 1, 2)) : 0;

                string firstLine = $"Type: {heapType} | Size: {heap?.Count ?? 0} | Height: {heapHeight} | Root: {rootValue}";

                g.DrawString(firstLine, font, new SolidBrush(Color.DarkGreen), 20, y);

                Brush progressBrush =
                    completedOperations >= totalOperations
                    ? Brushes.Green
                    : new SolidBrush(Color.DarkGreen);

                string secondLine = "Completed Operations: " +
                                    completedOperations + "/" + totalOperations;

                g.DrawString(secondLine, font, progressBrush, 20, y + 25);

                if (!string.IsNullOrEmpty(lastOperationPerformed))
                {
                    using (Font italicFont = new Font("Segoe UI", 9, FontStyle.Italic))
                    {
                        string operationText = lastOperationPerformed;
                        if (operationText.Length > 40)
                            operationText = operationText.Substring(0, 40) + "...";

                        g.DrawString(
                            "Last Operation: " + operationText,
                            italicFont,
                            new SolidBrush(Color.DarkSlateGray),
                            20,
                            y + 50
                        );
                    }
                }

                string heapProperty = comboBoxHeapType.SelectedIndex == 0
                    ? "Min-Heap Property: Parent ≤ Children"
                    : "Max-Heap Property: Parent ≥ Children";

                using (Font propFont = new Font("Segoe UI", 9, FontStyle.Regular))
                {
                    g.DrawString(heapProperty, propFont, new SolidBrush(Color.DarkSlateGray),
                               20, y + 70);
                }
            }
        }

        private void InitializeDataStructures()
        {
            heap = null;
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

                        Console.WriteLine($"Loaded {completedOperationTypes.Count} operation types for Heap (dsId: {dsId}):");
                        foreach (var op in completedOperationTypes)
                        {
                            Console.WriteLine($"  - {op}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No completed operations found in database for Heap");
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

        private void HeapVisualizer_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveProgressToDatabase();
        }

        private void labelBack_Click(object sender, EventArgs e)
        {
            SaveProgressToDatabase();
            NavigationManager.GoBack(this);
        }

        private void HeapVisualizer_Load(object sender, EventArgs e)
        {
            labelUserName.Text = LoggedInUser.CurrentUser.Username;
            userId = LoggedInUser.CurrentUser.UserID;
            UpdateUI();
        }

        
    }
}