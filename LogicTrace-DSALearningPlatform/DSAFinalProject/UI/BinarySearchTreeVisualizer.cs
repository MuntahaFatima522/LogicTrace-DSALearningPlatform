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
    public partial class BinarySearchTreeVisualizer : Form
    {
        private BinarySearchTree<int> binarySearchTree;
        private bool isTreeCreated = false;
        private int userId;
        private int dsId = 8;
        private UserProgressCRUD progressCRUD;
        private DataStructureCRUD dataStructureCRUD;
        private OperationHistoryCRUD operationHistory;

        private int totalOperations = 14;
        private int completedOperations = 0;
        private float progressPercentage = 0;
        private HashSet<string> completedOperationTypes = new HashSet<string>();

        private Stack<OperationState> undoStack = new Stack<OperationState>();
        private Stack<OperationState> redoStack = new Stack<OperationState>();
        private bool isUndoRedoInProgress = false;

        private Label lblOperationResult;
        private string lastOperationPerformed = "";
        private string lastOperationResult = "";
        private Color lastResultColor = Color.Black;

        private class OperationState
        {
            public TreeNodeData[] TreeData { get; set; }  
            public string OperationType { get; set; }
            public string OperationResult { get; set; }
            public Color ResultColor { get; set; }
            public int CompletedOperations { get; set; }
            public HashSet<string> CompletedOperationTypes { get; set; }
        }

        private class TreeNodeData
        {
            public int Data { get; set; }
            public TreeNodeData Left { get; set; }
            public TreeNodeData Right { get; set; }
        }

        private const int HEADER_HEIGHT = 70;
        private const int STATS_HEIGHT = 100;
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

        private Panel infoPanel;
        private Label lblProgress;
        private ProgressBar progressBar;
        private Label lblComplexity;
        private Button btnAttemptTest;
        private Panel visualizationContainer;
        private Panel drawingPanel;

        public BinarySearchTreeVisualizer()
        {
            InitializeComponent();
            btnCreateBST.Click += btnCreateBST_Click;
            btnInsertNode.Click += btnInsertNode_Click;
            btnDeleteNode.Click += btnDeleteNode_Click;
            btnSearchNode.Click += btnSearchNode_Click;
            btnFindMin.Click += btnFindMin_Click;
            btnFindMax.Click += btnFindMax_Click;
            btnInorder.Click += btnInorder_Click;
            btnPreorder.Click += btnPreorder_Click;
            btnPostorder.Click += btnPostorder_Click;
            btnFindHeight.Click += btnFindHeight_Click;
            btnCountNodes.Click += btnCountNodes_Click;
            btnIsBalanced.Click += btnIsBalanced_Click;
            btnBalanceBST.Click += btnBalanceBST_Click;
            btnClearTree.Click += btnClearTree_Click;
            btnUndo.Click += btnUndo_Click;
            btnRedo.Click += btnRedo_Click;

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
                Text = "Time Complexities (BST):\n" +
                      "Insert: O(log n) average, O(n) worst\n" +
                      "Search: O(log n) average, O(n) worst\n" +
                      "Delete: O(log n) average, O(n) worst\n" +
                      "Traversal: O(n)\n" +
                      "Height: O(n)",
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
                private TreeNodeData SaveTreeStructure(BinarySearchTree<int>.TreeNode node)
        {
            if (node == null) return null;

            return new TreeNodeData
            {
                Data = node.Data,
                Left = SaveTreeStructure(node.Left),
                Right = SaveTreeStructure(node.Right)
            };
        }

        private void RestoreTreeStructure(TreeNodeData nodeData, BinarySearchTree<int> tree)
        {
            if (nodeData == null) return;

            tree.Insert(nodeData.Data);
            RestoreTreeStructure(nodeData.Left, tree);
            RestoreTreeStructure(nodeData.Right, tree);
        }

        private void SaveStateBeforeOperation(string operationType, string operationResult = "", Color? resultColor = null)
        {
            try
            {
                redoStack.Clear();

                TreeNodeData[] currentState = null;
                if (binarySearchTree != null && binarySearchTree.Root != null)
                {
                    var rootData = SaveTreeStructure(binarySearchTree.Root);
                    currentState = new TreeNodeData[] { rootData };
                }

                var state = new OperationState
                {
                    TreeData = currentState,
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

                TreeNodeData[] currentState = null;
                if (binarySearchTree != null && binarySearchTree.Root != null)
                {
                    var rootData = SaveTreeStructure(binarySearchTree.Root);
                    currentState = new TreeNodeData[] { rootData };
                }

                var previousState = new
                {
                    TreeState = currentState,
                    IsTreeCreated = isTreeCreated,
                    Count = binarySearchTree?.Count ?? 0,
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
                    EntityType = "BinarySearchTree",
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

        private void RestoreState(OperationState state)
        {
            if (state == null) return;

            try
            {
                if (state.TreeData != null && state.TreeData.Length > 0 && state.TreeData[0] != null)
                {
                    binarySearchTree = new BinarySearchTree<int>();
                    RestoreTreeStructure(state.TreeData[0], binarySearchTree);
                    isTreeCreated = true;
                }
                else
                {
                    binarySearchTree = null;
                    isTreeCreated = false;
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
                drawingPanel.Invalidate(); 

                SaveProgressToDatabase();
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error restoring state: {ex.Message}", Color.Red);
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
                TreeNodeData[] currentState = null;
                if (binarySearchTree != null && binarySearchTree.Root != null)
                {
                    var rootData = SaveTreeStructure(binarySearchTree.Root);
                    currentState = new TreeNodeData[] { rootData };
                }

                var state = new OperationState
                {
                    TreeData = currentState,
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
                TreeNodeData[] currentState = null;
                if (binarySearchTree != null && binarySearchTree.Root != null)
                {
                    var rootData = SaveTreeStructure(binarySearchTree.Root);
                    currentState = new TreeNodeData[] { rootData };
                }

                var state = new OperationState
                {
                    TreeData = currentState,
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


        private void InitializeDataStructures()
        {
            binarySearchTree = null;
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

                        Console.WriteLine($"Loaded {completedOperationTypes.Count} operation types for Binary Search Tree (dsId: {dsId}):");
                        foreach (var op in completedOperationTypes)
                        {
                            Console.WriteLine($"  - {op}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No completed operations found in database for Binary Search Tree");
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

            if (operationType.StartsWith("Insert value"))
                return "Insert Node";
            else if (operationType.StartsWith("Delete value"))
                return "Delete Node";
            else if (operationType.StartsWith("Search for value"))
                return "Search Node";
            else if (operationType.StartsWith("Inorder Traversal"))
                return "Inorder Traversal";
            else if (operationType.StartsWith("Preorder Traversal"))
                return "Preorder Traversal";
            else if (operationType.StartsWith("Postorder Traversal"))
                return "Postorder Traversal";
            else if (operationType == "Find Minimum")
                return "Find Minimum";
            else if (operationType == "Find Maximum")
                return "Find Maximum";
            else if (operationType == "Find Height")
                return "Find Height";
            else if (operationType == "Count Nodes")
                return "Count Nodes";
            else if (operationType == "Check if Balanced")
                return "Check if Balanced";
            else if (operationType == "Balance BST")
                return "Balance BST";
            else if (operationType == "Clear BST")
                return "Clear BST";
            else if (operationType == "Create Binary Search Tree")
                return "Create Binary Search Tree";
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
            if (binarySearchTree == null || binarySearchTree.IsEmpty)
            {
                drawingPanel.Size = new Size(800, 600);
                return;
            }

            int treeHeight = binarySearchTree.Height();
            int nodeCount = binarySearchTree.Count;
            
            int nodeSize = GetNodeSize(nodeCount);
            int levelHeight = GetLevelHeight(nodeCount);

            int maxNodesAtBottom = (int)Math.Pow(2, treeHeight - 1);
            int minNodeSpacing = nodeSize + 20;

            int treeHeightPixels = treeHeight * levelHeight;
            int requiredBottomWidth = maxNodesAtBottom * minNodeSpacing;
            int requiredWidth = Math.Max(800, requiredBottomWidth + 200);
            int requiredHeight = HEADER_HEIGHT + PADDING + treeHeightPixels + STATS_HEIGHT + PADDING;

            if (lblOperationResult != null && lblOperationResult.Visible)
            {
                requiredHeight += 40;
            }

            requiredHeight = Math.Max(requiredHeight, 600);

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

        private void DrawingPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.ResetTransform();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(240, 245, 249));

            DrawHeader(g);

            if (binarySearchTree == null || binarySearchTree.IsEmpty)
            {
                DrawEmptyState(g);
                return;
            }

            int nodeCount = binarySearchTree.Count;
            int nodeSize = GetNodeSize(nodeCount);
            int levelHeight = GetLevelHeight(nodeCount);

            int treeHeight = binarySearchTree.Height();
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

            DrawTree(g, centerX, startY, baseXOffset, levelHeight, nodeSize);

            int statsY = Math.Max(startY + treeHeightPixels + PADDING,
                                 drawingPanel.Height - STATS_HEIGHT - PADDING);
            DrawStatistics(g, statsY);
        }

        private void DrawHeader(Graphics g)
        {
            using (var titleBrush = new SolidBrush(Color.FromArgb(8, 51, 53)))
            {
                g.DrawString("Binary Search Tree Visualization",
                           new Font("Segoe UI", 20, FontStyle.Bold),
                           titleBrush, 20, 20);
            }
        }

        private void DrawEmptyState(Graphics g)
        {
            using (Font emptyFont = new Font("Segoe UI", 12))
            using (Brush emptyBrush = new SolidBrush(Color.Gray))
            {
                string message = isTreeCreated
                    ? "Binary Search Tree is empty. Use operations to add nodes."
                    : "Click 'Create BST' to start.";

                g.DrawString(message, emptyFont, emptyBrush, 20, 100);
            }
        }

        private void EnsurePanelSize(int requiredBottomWidth, int treeHeightPixels)
        {
            int requiredWidth = Math.Max(800, requiredBottomWidth + 200);

            int requiredHeight = HEADER_HEIGHT + PADDING + treeHeightPixels + STATS_HEIGHT + PADDING;
            if (lblOperationResult != null && lblOperationResult.Visible)
            {
                requiredHeight += 40;
            }

            requiredHeight = Math.Max(requiredHeight, 600);

            if (drawingPanel.Width < requiredWidth || drawingPanel.Height < requiredHeight)
            {
                drawingPanel.Size = new Size(
                    Math.Max(requiredWidth, visualizationContainer.ClientSize.Width),
                    Math.Max(requiredHeight, visualizationContainer.ClientSize.Height)
                );
            }
        }

        private void DrawTree(Graphics g, int centerX, int startY, int baseXOffset, int levelHeight, int nodeSize)
        {
            Dictionary<BinarySearchTree<int>.TreeNode, Point> nodePositions =
                new Dictionary<BinarySearchTree<int>.TreeNode, Point>();

            Queue<(BinarySearchTree<int>.TreeNode node, int x, int y, int offset)> queue =
                new Queue<(BinarySearchTree<int>.TreeNode node, int x, int y, int offset)>();

            queue.Enqueue((binarySearchTree.Root, centerX, startY, baseXOffset));

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                nodePositions[current.node] = new Point(current.x, current.y);

                int nextOffset = current.offset / 2;

                if (current.node.Left != null)
                {
                    int childX = current.x - nextOffset;
                    int childY = current.y + levelHeight;
                    queue.Enqueue((current.node.Left, childX, childY, nextOffset));
                }

                if (current.node.Right != null)
                {
                    int childX = current.x + nextOffset;
                    int childY = current.y + levelHeight;
                    queue.Enqueue((current.node.Right, childX, childY, nextOffset));
                }
            }

            using (var linePen = new Pen(Color.FromArgb(80, 80, 100), 2))
            {
                linePen.EndCap = LineCap.Round;

                foreach (var kvp in nodePositions)
                {
                    var node = kvp.Key;
                    var position = kvp.Value;

                    if (node.Left != null && nodePositions.ContainsKey(node.Left))
                    {
                        var childPos = nodePositions[node.Left];
                        DrawConnection(g, linePen, position, childPos, nodeSize / 2);
                    }

                    if (node.Right != null && nodePositions.ContainsKey(node.Right))
                    {
                        var childPos = nodePositions[node.Right];
                        DrawConnection(g, linePen, position, childPos, nodeSize / 2);
                    }
                }
            }

            foreach (var kvp in nodePositions)
            {
                var node = kvp.Key;
                var position = kvp.Value;
                bool isRoot = (node == binarySearchTree.Root);
                bool isLeaf = (node.Left == null && node.Right == null);

                DrawTreeNode(g, node, position, nodeSize, isRoot, isLeaf);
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

        private void DrawTreeNode(Graphics g, BinarySearchTree<int>.TreeNode node, Point position,
                                 int size, bool isRoot, bool isLeaf)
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

            string valueStr = node.Data.ToString();
            using (var font = new Font("Segoe UI", Math.Max(8, size / 4), FontStyle.Bold))
            using (var textBrush = new SolidBrush(Color.Black))
            using (var sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(valueStr, font, textBrush, rect, sf);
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

        private void DrawStatistics(Graphics g, int y)
        {
            using (Font font = new Font("Segoe UI", 11, FontStyle.Bold))
            {
                string rootValue = binarySearchTree.Root != null
                    ? binarySearchTree.Root.Data.ToString()
                    : "null";

                bool isBalanced = binarySearchTree.IsBalanced();
                string balancedStatus = isBalanced ? "Balanced ✓" : "Unbalanced ✗";

                string firstLine = "Nodes: " + binarySearchTree.Count +
                                   " | Height: " + binarySearchTree.Height() +
                                   " | " + balancedStatus +
                                   " | Root: " + rootValue;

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
            }
        }


        private void btnCreateBST_Click(object sender, EventArgs e)
        {
            SaveStateBeforeOperation("Create Binary Search Tree");
            ClearOperationResult();

            binarySearchTree = new BinarySearchTree<int>();
            isTreeCreated = true;

            int[] initialValues = { 50, 30, 70, 20, 40, 60, 80, 10, 25, 35, 45, 55, 65, 75, 85 };
            foreach (int value in initialValues)
            {
                binarySearchTree.Insert(value);
            }

            string resultText = "Binary Search Tree created with initial values...";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);
            SaveStateAfterOperation("Create Binary Search Tree", resultText, resultColor);
            lastOperationPerformed = "Create Binary Search Tree";

            IncrementProgress("Create Binary Search Tree");
        }

        private void btnInsertNode_Click(object sender, EventArgs e)
        {
            if (!isTreeCreated)
            {
                DisplayOperationResult("Please create a BST first!", Color.Red);
                return;
            }

            int value = (int)numericTreeValue.Value;
            string operationType = $"Insert value {value}";

            SaveStateBeforeOperation(operationType);

            ClearOperationResult();

            binarySearchTree.Insert(value);

            string resultText = $"Node with value {value} inserted successfully";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation(operationType, resultText, resultColor);
            lastOperationPerformed = operationType;

            IncrementProgress(operationType);
        }


        private void btnDeleteNode_Click(object sender, EventArgs e)
        {
            if (!isTreeCreated)
            {
                DisplayOperationResult("Please create a BST first!", Color.Red);
                return;
            }

            if (binarySearchTree.IsEmpty)
            {
                DisplayOperationResult("BST is empty!", Color.Red);
                return;
            }

            int value = (int)numericTreeValue.Value;

            if (!binarySearchTree.Search(value))
            {
                DisplayOperationResult($"Value {value} not found in BST!", Color.Red);
                return;
            }

            string operationType = $"Delete value {value}";

            SaveStateBeforeOperation(operationType);

            ClearOperationResult();

            binarySearchTree.Delete(value);

            string resultText = $"Node with value {value} deleted successfully";
            Color resultColor = Color.Red;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation(operationType, resultText, resultColor);
            lastOperationPerformed = operationType;

            IncrementProgress(operationType);
        }

        private void btnSearchNode_Click(object sender, EventArgs e)
        {
            if (!isTreeCreated)
            {
                DisplayOperationResult("Please create a BST first!", Color.Red);
                return;
            }

            if (binarySearchTree.IsEmpty)
            {
                DisplayOperationResult("BST is empty!", Color.Red);
                return;
            }

            int value = (int)numericTreeValue.Value;
            string operationType = $"Search for value {value}";

            SaveStateBeforeOperation(operationType);

            ClearOperationResult();

            bool found = binarySearchTree.Search(value);

            string resultText = "";
            Color resultColor = Color.Black;

            if (found)
            {
                resultText = $"Found {value} in BST";
                resultColor = Color.Green;
            }
            else
            {
                resultText = $"{value} not found in BST";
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

        private void btnFindMin_Click(object sender, EventArgs e)
        {
            if (!isTreeCreated)
            {
                DisplayOperationResult("Please create a BST first!", Color.Red);
                return;
            }

            if (binarySearchTree.IsEmpty)
            {
                DisplayOperationResult("BST is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Find Minimum");

            ClearOperationResult();

            int minValue = binarySearchTree.FindMin();
            string resultText = $"Minimum value: {minValue}";
            Color resultColor = Color.Blue;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Find Minimum", resultText, resultColor);
            lastOperationPerformed = "Find Minimum";

            if (!completedOperationTypes.Contains("Find Minimum"))
            {
                IncrementProgress("Find Minimum");
            }

            numericTreeValue.Value = minValue;
        }

        private void btnFindMax_Click(object sender, EventArgs e)
        {
            if (!isTreeCreated)
            {
                DisplayOperationResult("Please create a BST first!", Color.Red);
                return;
            }

            if (binarySearchTree.IsEmpty)
            {
                DisplayOperationResult("BST is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Find Maximum");

            ClearOperationResult();

            int maxValue = binarySearchTree.FindMax();
            string resultText = $"Maximum value: {maxValue}";
            Color resultColor = Color.Blue;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Find Maximum", resultText, resultColor);
            lastOperationPerformed = "Find Maximum";

            if (!completedOperationTypes.Contains("Find Maximum"))
            {
                IncrementProgress("Find Maximum");
            }

            numericTreeValue.Value = maxValue;
        }

        private void btnInorder_Click(object sender, EventArgs e)
        {
            if (!isTreeCreated)
            {
                DisplayOperationResult("Please create a BST first!", Color.Red);
                return;
            }

            if (binarySearchTree.IsEmpty)
            {
                DisplayOperationResult("BST is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Inorder Traversal");

            ClearOperationResult();

            var traversal = binarySearchTree.InOrderTraversal();
            string result = string.Join(" → ", traversal);
            string resultText = $"Inorder Traversal (Sorted): {result}";
            Color resultColor = Color.DarkGreen;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Inorder Traversal", resultText, resultColor);
            lastOperationPerformed = "Inorder Traversal";

            if (!completedOperationTypes.Contains("Inorder Traversal"))
            {
                IncrementProgress("Inorder Traversal");
            }
        }

        private void btnPreorder_Click(object sender, EventArgs e)
        {
            if (!isTreeCreated)
            {
                DisplayOperationResult("Please create a BST first!", Color.Red);
                return;
            }

            if (binarySearchTree.IsEmpty)
            {
                DisplayOperationResult("BST is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Preorder Traversal");

            ClearOperationResult();

            var traversal = binarySearchTree.PreOrderTraversal();
            string result = string.Join(" → ", traversal);
            string resultText = $"Preorder Traversal: {result}";
            Color resultColor = Color.DarkGreen;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Preorder Traversal", resultText, resultColor);
            lastOperationPerformed = "Preorder Traversal";

            if (!completedOperationTypes.Contains("Preorder Traversal"))
            {
                IncrementProgress("Preorder Traversal");
            }
        }

        private void btnPostorder_Click(object sender, EventArgs e)
        {
            if (!isTreeCreated)
            {
                DisplayOperationResult("Please create a BST first!", Color.Red);
                return;
            }

            if (binarySearchTree.IsEmpty)
            {
                DisplayOperationResult("BST is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Postorder Traversal");

            ClearOperationResult();

            var traversal = binarySearchTree.PostOrderTraversal();
            string result = string.Join(" → ", traversal);
            string resultText = $"Postorder Traversal: {result}";
            Color resultColor = Color.DarkGreen;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Postorder Traversal", resultText, resultColor);
            lastOperationPerformed = "Postorder Traversal";

            if (!completedOperationTypes.Contains("Postorder Traversal"))
            {
                IncrementProgress("Postorder Traversal");
            }
        }

        private void btnFindHeight_Click(object sender, EventArgs e)
        {
            if (!isTreeCreated)
            {
                DisplayOperationResult("Please create a BST first!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Find Height");

            ClearOperationResult();

            int height = binarySearchTree.Height();
            string resultText = $"BST Height: {height}";
            Color resultColor = Color.Blue;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Find Height", resultText, resultColor);
            lastOperationPerformed = "Find Height";

            if (!completedOperationTypes.Contains("Find Height"))
            {
                IncrementProgress("Find Height");
            }
        }

        private void btnCountNodes_Click(object sender, EventArgs e)
        {
            if (!isTreeCreated)
            {
                DisplayOperationResult("Please create a BST first!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Count Nodes");

            ClearOperationResult();

            int count = binarySearchTree.Count;
            string resultText = $"BST contains {count} nodes";
            Color resultColor = Color.Blue;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Count Nodes", resultText, resultColor);
            lastOperationPerformed = "Count Nodes";

            if (!completedOperationTypes.Contains("Count Nodes"))
            {
                IncrementProgress("Count Nodes");
            }
        }

        private void btnIsBalanced_Click(object sender, EventArgs e)
        {
            if (!isTreeCreated)
            {
                DisplayOperationResult("Please create a BST first!", Color.Red);
                return;
            }

            if (binarySearchTree.IsEmpty)
            {
                DisplayOperationResult("BST is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Check if Balanced");

            ClearOperationResult();

            bool isBalanced = binarySearchTree.IsBalanced();
            string resultText = isBalanced ? "The BST is balanced ✓" : "The BST is NOT balanced ✗";
            Color resultColor = isBalanced ? Color.Green : Color.Red;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Check if Balanced", resultText, resultColor);
            lastOperationPerformed = "Check if Balanced";

            if (!completedOperationTypes.Contains("Check if Balanced"))
            {
                IncrementProgress("Check if Balanced");
            }
        }

        private void btnBalanceBST_Click(object sender, EventArgs e)
        {
            if (!isTreeCreated)
            {
                DisplayOperationResult("Please create a BST first!", Color.Red);
                return;
            }

            if (binarySearchTree.IsEmpty)
            {
                DisplayOperationResult("BST is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Balance BST");

            ClearOperationResult();

            var sortedValues = binarySearchTree.InOrderTraversal().ToArray();

            binarySearchTree.Clear();

            BuildBalancedBST(sortedValues, 0, sortedValues.Length - 1);

            string resultText = "BST has been rebalanced!";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Balance BST", resultText, resultColor);
            lastOperationPerformed = "Balance BST";

            if (!completedOperationTypes.Contains("Balance BST"))
            {
                IncrementProgress("Balance BST");
            }
        }

        private void BuildBalancedBST(int[] sortedArray, int start, int end)
        {
            if (start > end) return;

            int mid = (start + end) / 2;
            binarySearchTree.Insert(sortedArray[mid]);

            BuildBalancedBST(sortedArray, start, mid - 1);
            BuildBalancedBST(sortedArray, mid + 1, end);
        }

        private void btnClearTree_Click(object sender, EventArgs e)
        {
            if (!isTreeCreated)
            {
                DisplayOperationResult("Please create a BST first!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Clear BST");

            ClearOperationResult();

            binarySearchTree.Clear();

            string resultText = "BST cleared successfully";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Clear BST", resultText, resultColor);
            lastOperationPerformed = "Clear BST";

            if (!completedOperationTypes.Contains("Clear BST"))
            {
                IncrementProgress("Clear BST");
            }

            UpdateUI();
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            bool success = UndoOperation();
            if (success)
            {
                drawingPanel.Invalidate();
                visualizationContainer.Invalidate();
                this.Refresh();
            }
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            bool success = RedoOperation();
            if (success)
            {
                drawingPanel.Invalidate();
                visualizationContainer.Invalidate();
                this.Refresh();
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

        private void BinarySearchTreeVisualizer_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveProgressToDatabase();
        }

        private void labelBack_Click(object sender, EventArgs e)
        {
            SaveProgressToDatabase();
            NavigationManager.GoBack(this);
        }

        private void BinarySearchTreeVisualizer_Load(object sender, EventArgs e)
        {
            if (LoggedInUser.CurrentUser != null)
            {
                if (labelUserName != null)
                    labelUserName.Text = LoggedInUser.CurrentUser.Username;
                userId = LoggedInUser.CurrentUser.UserID;
            }
            UpdateUI();
        }
    }
}