using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DSAFinalProject.BL;
using DSAFinalProject.DataStructures;
using DSAFinalProject.DL;

namespace DSAFinalProject.UI
{
    public partial class QueueVisualizer : Form
    {
        private CustomQueue<int> queue;
        private bool isQueueCreated = false;
        private int userId;
        private int dsId = 6;
        private UserProgressCRUD progressCRUD;
        private DataStructureCRUD dataStructureCRUD;
        private OperationHistoryCRUD operationHistory;

        private int totalOperations = 13;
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
        private string lastOperationPerformed = "";
        private string lastOperationResult = "";
        private Color lastResultColor = Color.Black;

        private Stack<QueueOperationState> undoStack = new Stack<QueueOperationState>();
        private Stack<QueueOperationState> redoStack = new Stack<QueueOperationState>();

        private class QueueOperationState
        {
            public int[] QueueData { get; set; }
            public string OperationType { get; set; }
            public string OperationResult { get; set; }
            public Color ResultColor { get; set; }
            public int CompletedOperations { get; set; }
            public HashSet<string> CompletedOperationTypes { get; set; }
            public bool IsQueueCreated { get; set; }
        }

        public QueueVisualizer()
        {
            InitializeComponent();

            btnCreateQueue.Click += btnCreateQueue_Click;
            btnEnqueue.Click += btnEnqueue_Click;
            btnDequeue.Click += btnDequeue_Click;
            btnPeekFront.Click += btnPeekFront_Click;
            btnPeekRear.Click += btnPeekRear_Click;
            btnSearch.Click += btnSearch_Click;
            btnFindMin.Click += btnFindMin_Click;
            btnFindMax.Click += btnFindMax_Click;
            btnSortAsc.Click += btnSortAsc_Click;
            btnSortDesc.Click += btnSortDesc_Click;
            btnReverse.Click += btnReverse_Click;
            btnCount.Click += btnCount_Click;
            btnClearQueue.Click += btnClearQueue_Click;
            btnUndo.Click += btnUndo_Click;
            btnRedo.Click += btnRedo_Click;

            InitializeComponents();
            InitializeDataStructures();
            LoadUserProgress();
            UpdateUI();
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
                Text = "Progress: 0/13 (0%)",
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
                      "Enqueue: O(1)\n" +
                      "Dequeue: O(1)\n" +
                      "Peek: O(1)\n" +
                      "Search: O(n)\n" +
                      "Clear: O(1)",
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
        }

        private void InitializeDataStructures()
        {
            queue = null;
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

                        Console.WriteLine($"Loaded {completedOperationTypes.Count} operation types for Queue (dsId: {dsId}):");
                        foreach (var op in completedOperationTypes)
                        {
                            Console.WriteLine($"  - {op}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No completed operations found in database for Queue");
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
                if (queue != null)
                {
                    currentState = queue.ToArray();
                }

                var state = new QueueOperationState
                {
                    QueueData = currentState,
                    OperationType = operationType,
                    OperationResult = string.IsNullOrEmpty(operationResult) ? lastOperationResult : operationResult,
                    ResultColor = resultColor ?? lastResultColor,
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new HashSet<string>(completedOperationTypes),
                    IsQueueCreated = isQueueCreated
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
                if (queue != null)
                {
                    currentState = queue.ToArray();
                }

                var previousState = new
                {
                    QueueState = currentState,
                    IsQueueCreated = isQueueCreated,
                    Count = queue?.Count ?? 0,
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
                    EntityType = "Queue",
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
                if (queue != null)
                {
                    currentState = queue.ToArray();
                }

                var state = new QueueOperationState
                {
                    QueueData = currentState,
                    OperationType = lastOperationPerformed,
                    OperationResult = lastOperationResult,
                    ResultColor = lastResultColor,
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new HashSet<string>(completedOperationTypes),
                    IsQueueCreated = isQueueCreated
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
                if (queue != null)
                {
                    currentState = queue.ToArray();
                }

                var state = new QueueOperationState
                {
                    QueueData = currentState,
                    OperationType = lastOperationPerformed,
                    OperationResult = lastOperationResult,
                    ResultColor = lastResultColor,
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new HashSet<string>(completedOperationTypes),
                    IsQueueCreated = isQueueCreated
                };

                undoStack.Push(state);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving to undo stack: {ex.Message}");
            }
        }

        private void RestoreState(QueueOperationState state)
        {
            if (state == null) return;

            try
            {
                if (state.IsQueueCreated)
                {
                    queue = new CustomQueue<int>();
                    if (state.QueueData != null && state.QueueData.Length > 0)
                    {
                        foreach (int value in state.QueueData)
                        {
                            queue.Enqueue(value);
                        }
                    }
                    isQueueCreated = true;
                }
                else
                {
                    queue = null;
                    isQueueCreated = false;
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

            if (operationType.StartsWith("Enqueue value") || operationType == "Enqueue")
                return "Enqueue";
            else if (operationType == "Dequeue")
                return "Dequeue";
            else if (operationType == "Peek Front")
                return "Peek Front";
            else if (operationType == "Peek Rear")
                return "Peek Rear";
            else if (operationType.StartsWith("Search for value") || operationType.Contains("Search"))
                return "Search Element";
            else if (operationType == "Find Minimum")
                return "Find Minimum";
            else if (operationType == "Find Maximum")
                return "Find Maximum";
            else if (operationType == "Sort Ascending")
                return "Sort Ascending";
            else if (operationType == "Sort Descending")
                return "Sort Descending";
            else if (operationType == "Reverse Queue")
                return "Reverse Queue";
            else if (operationType == "Count Elements")
                return "Count Elements";
            else if (operationType == "Clear Queue")
                return "Clear Queue";
            else if (operationType == "Create Queue")
                return "Create Queue";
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
            if (queue == null || queue.Count == 0)
            {
                drawingPanel.Size = new Size(800, 400);
                return;
            }

            int cellWidth = 100;
            int cellHeight = 80;
            int spacing = 10;
            int requiredWidth = queue.Count * (cellWidth + spacing) + 200;

            int baseHeight = 100;
            int queueAreaHeight = cellHeight + 50;
            int statsAreaHeight = 120;
            int operationResultSpace = (lblOperationResult != null && lblOperationResult.Visible) ? 40 : 0;

            int requiredHeight = baseHeight + queueAreaHeight + statsAreaHeight + operationResultSpace + 50;

            drawingPanel.Size = new Size(
                Math.Max(requiredWidth, visualizationContainer.ClientSize.Width),
                Math.Max(requiredHeight, visualizationContainer.ClientSize.Height)
            );
        }

        private void btnCreateQueue_Click(object sender, EventArgs e)
        {
            try
            {
                SaveStateBeforeOperation("Create Queue");

                ClearOperationResult();

                queue = new CustomQueue<int>();
                isQueueCreated = true;

                Random rand = new Random();
                int initialCount = 5;
                for (int i = 0; i < initialCount; i++)
                {
                    queue.Enqueue(rand.Next(1, 100));
                }

                string resultText = "Queue created with 5 random elements";
                Color resultColor = Color.Green;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation("Create Queue", resultText, resultColor);
                lastOperationPerformed = "Create Queue";

                IncrementProgress("Create Queue");
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnEnqueue_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isQueueCreated)
                {
                    DisplayOperationResult("Please create a queue first!", Color.Red);
                    return;
                }

                int value = (int)numericQueueValue.Value;
                string operationType = $"Enqueue value {value}";

                SaveStateBeforeOperation(operationType);

                ClearOperationResult();

                queue.Enqueue(value);

                string resultText = $"Enqueued value: {value}";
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

        private void btnDequeue_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isQueueCreated)
                {
                    DisplayOperationResult("Please create a queue first!", Color.Red);
                    return;
                }

                if (queue.IsEmpty)
                {
                    DisplayOperationResult("Queue is empty!", Color.Red);
                    return;
                }

                SaveStateBeforeOperation("Dequeue");

                ClearOperationResult();

                int dequeuedValue = queue.Dequeue();

                string resultText = $"Dequeued value: {dequeuedValue}";
                Color resultColor = Color.Red;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation("Dequeue", resultText, resultColor);
                lastOperationPerformed = "Dequeue";

                IncrementProgress("Dequeue");
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnPeekFront_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isQueueCreated)
                {
                    DisplayOperationResult("Please create a queue first!", Color.Red);
                    return;
                }

                if (queue.IsEmpty)
                {
                    DisplayOperationResult("Queue is empty!", Color.Red);
                    return;
                }

                SaveStateBeforeOperation("Peek Front");

                ClearOperationResult();

                int frontValue = queue.PeekFront();

                string resultText = $"Front value: {frontValue}";
                Color resultColor = Color.Blue;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation("Peek Front", resultText, resultColor);
                lastOperationPerformed = "Peek Front";

                if (!completedOperationTypes.Contains("Peek Front"))
                {
                    IncrementProgress("Peek Front");
                }
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnPeekRear_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isQueueCreated)
                {
                    DisplayOperationResult("Please create a queue first!", Color.Red);
                    return;
                }

                if (queue.IsEmpty)
                {
                    DisplayOperationResult("Queue is empty!", Color.Red);
                    return;
                }

                SaveStateBeforeOperation("Peek Rear");

                ClearOperationResult();

                int rearValue = queue.PeekRear();

                string resultText = $"Rear value: {rearValue}";
                Color resultColor = Color.Blue;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation("Peek Rear", resultText, resultColor);
                lastOperationPerformed = "Peek Rear";

                if (!completedOperationTypes.Contains("Peek Rear"))
                {
                    IncrementProgress("Peek Rear");
                }
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isQueueCreated)
                {
                    DisplayOperationResult("Please create a queue first!", Color.Red);
                    return;
                }

                if (queue.IsEmpty)
                {
                    DisplayOperationResult("Queue is empty!", Color.Red);
                    return;
                }

                int value = (int)numericQueueValue.Value;
                string operationType = $"Search for value {value}";

                SaveStateBeforeOperation(operationType);

                ClearOperationResult();

                bool found = queue.Contains(value);

                string resultText = found ?
                    $"Found {value} in queue" :
                    $"{value} not found in queue";
                Color resultColor = found ? Color.Green : Color.Red;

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

        private void btnFindMin_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isQueueCreated)
                {
                    DisplayOperationResult("Please create a queue first!", Color.Red);
                    return;
                }

                if (queue.IsEmpty)
                {
                    DisplayOperationResult("Queue is empty!", Color.Red);
                    return;
                }

                SaveStateBeforeOperation("Find Minimum");

                ClearOperationResult();

                int minValue = queue.FindMin();

                string resultText = $"Minimum value: {minValue}";
                Color resultColor = Color.Blue;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation("Find Minimum", resultText, resultColor);
                lastOperationPerformed = "Find Minimum";

                if (!completedOperationTypes.Contains("Find Minimum"))
                {
                    IncrementProgress("Find Minimum");
                }
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnFindMax_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isQueueCreated)
                {
                    DisplayOperationResult("Please create a queue first!", Color.Red);
                    return;
                }

                if (queue.IsEmpty)
                {
                    DisplayOperationResult("Queue is empty!", Color.Red);
                    return;
                }

                SaveStateBeforeOperation("Find Maximum");

                ClearOperationResult();

                int maxValue = queue.FindMax();

                string resultText = $"Maximum value: {maxValue}";
                Color resultColor = Color.Blue;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation("Find Maximum", resultText, resultColor);
                lastOperationPerformed = "Find Maximum";

                if (!completedOperationTypes.Contains("Find Maximum"))
                {
                    IncrementProgress("Find Maximum");
                }
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnSortAsc_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isQueueCreated)
                {
                    DisplayOperationResult("Please create a queue first!", Color.Red);
                    return;
                }

                if (queue.Count < 2)
                {
                    DisplayOperationResult("Queue needs at least 2 elements!", Color.Red);
                    return;
                }

                SaveStateBeforeOperation("Sort Ascending");

                ClearOperationResult();

                queue.SortAscending();

                string resultText = "Queue sorted in ascending order";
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
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnSortDesc_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isQueueCreated)
                {
                    DisplayOperationResult("Please create a queue first!", Color.Red);
                    return;
                }

                if (queue.Count < 2)
                {
                    DisplayOperationResult("Queue needs at least 2 elements!", Color.Red);
                    return;
                }

                SaveStateBeforeOperation("Sort Descending");

                ClearOperationResult();

                queue.SortDescending();

                string resultText = "Queue sorted in descending order";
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
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnReverse_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isQueueCreated)
                {
                    DisplayOperationResult("Please create a queue first!", Color.Red);
                    return;
                }

                if (queue.Count < 2)
                {
                    DisplayOperationResult("Queue needs at least 2 elements!", Color.Red);
                    return;
                }

                SaveStateBeforeOperation("Reverse Queue");

                ClearOperationResult();

                queue.Reverse();

                string resultText = "Queue has been reversed";
                Color resultColor = Color.Green;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation("Reverse Queue", resultText, resultColor);
                lastOperationPerformed = "Reverse Queue";

                if (!completedOperationTypes.Contains("Reverse Queue"))
                {
                    IncrementProgress("Reverse Queue");
                }

                UpdateUI();
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnCount_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isQueueCreated)
                {
                    DisplayOperationResult("Please create a queue first!", Color.Red);
                    return;
                }

                SaveStateBeforeOperation("Count Elements");

                ClearOperationResult();

                int count = queue.Count;

                string resultText = $"Queue contains {count} elements";
                Color resultColor = Color.Blue;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation("Count Elements", resultText, resultColor);
                lastOperationPerformed = "Count Elements";

                if (!completedOperationTypes.Contains("Count Elements"))
                {
                    IncrementProgress("Count Elements");
                }
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnClearQueue_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isQueueCreated)
                {
                    DisplayOperationResult("Please create a queue first!", Color.Red);
                    return;
                }

                SaveStateBeforeOperation("Clear Queue");

                ClearOperationResult();

                queue.Clear();

                string resultText = "Queue has been cleared";
                Color resultColor = Color.Green;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation("Clear Queue", resultText, resultColor);
                lastOperationPerformed = "Clear Queue";

                if (!completedOperationTypes.Contains("Clear Queue"))
                {
                    IncrementProgress("Clear Queue");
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

        private void DrawingPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(240, 245, 249));

            g.DrawString("Queue Visualization",
                        new Font("Segoe UI", 20, FontStyle.Bold),
                        new SolidBrush(Color.FromArgb(8, 51, 53)), 20, 20);

            int startY = 100;

            if (lblOperationResult != null && lblOperationResult.Visible && !string.IsNullOrEmpty(lblOperationResult.Text))
            {
                startY = 140;
            }

            if (queue == null || queue.IsEmpty)
            {
                g.DrawString(isQueueCreated ?
                           "Queue is empty. Use operations to add elements." :
                           "Click 'Create Queue' to start.",
                           new Font("Segoe UI", 12),
                           Brushes.Gray, 20, startY);
                return;
            }

            int cellWidth = 100;
            int cellHeight = 80;
            int spacing = 10;
            int startX = 50;

            startY += 20;

            for (int i = 0; i < queue.Count; i++)
            {
                int x = startX + i * (cellWidth + spacing);
                int y = startY;
                int value = queue.Get(i);

                g.DrawString($"Pos {i}",
                           new Font("Segoe UI", 9, FontStyle.Bold),
                           Brushes.DarkSlateGray, x + cellWidth / 2 - 15, y - 20);

                Color cellColor = i == 0 ? Color.LightGreen :
                                 i == queue.Count - 1 ? Color.LightCoral :
                                 Color.LightBlue;

                using (var brush = new SolidBrush(cellColor))
                {
                    g.FillRectangle(brush, x, y, cellWidth, cellHeight);
                }
                g.DrawRectangle(Pens.Black, x, y, cellWidth, cellHeight);

                string valueStr = value.ToString();
                SizeF textSize = g.MeasureString(valueStr, new Font("Segoe UI", 14, FontStyle.Bold));
                g.DrawString(valueStr,
                           new Font("Segoe UI", 14, FontStyle.Bold),
                           Brushes.Black,
                           x + (cellWidth - textSize.Width) / 2,
                           y + (cellHeight - textSize.Height) / 2);
            }

            if (queue.Count > 0)
            {
                int frontX = startX;
                int frontY = startY + cellHeight + 15;

                using (Pen frontPen = new Pen(Color.Green, 2))
                {
                    g.DrawLine(frontPen, frontX, frontY, frontX + cellWidth, frontY);
                }

                g.DrawString("FRONT",
                           new Font("Segoe UI", 10, FontStyle.Bold),
                           Brushes.Green,
                           frontX + cellWidth / 2 - 20, frontY + 5);
            }

            if (queue.Count > 1)
            {
                int rearX = startX + (queue.Count - 1) * (cellWidth + spacing);
                int rearY = startY + cellHeight + 15;

                using (Pen rearPen = new Pen(Color.Red, 2))
                {
                    g.DrawLine(rearPen, rearX, rearY, rearX + cellWidth, rearY);
                }

                g.DrawString("REAR",
                           new Font("Segoe UI", 10, FontStyle.Bold),
                           Brushes.Red,
                           rearX + cellWidth / 2 - 15, rearY + 5);
            }

            int statsStartY = startY + cellHeight + 80;

            int frontValue = 0;
            int rearValue = 0;
            if (queue.Count > 0)
            {
                frontValue = queue.PeekFront();
                rearValue = queue.PeekRear();
            }

            g.DrawString($"Elements: {queue.Count} | Front: {frontValue} | Rear: {rearValue}",
                       new Font("Segoe UI", 11, FontStyle.Bold),
                       Brushes.DarkGreen, 20, statsStartY);

            g.DrawString($"Completed Operations: {completedOperations}/{totalOperations}",
                       new Font("Segoe UI", 10, FontStyle.Bold),
                       completedOperations >= totalOperations ? Brushes.Green : Brushes.DarkGreen,
                       20, statsStartY + 30);

            if (!string.IsNullOrEmpty(lastOperationPerformed))
            {
                g.DrawString($"Last Operation: {lastOperationPerformed}",
                           new Font("Segoe UI", 9, FontStyle.Italic),
                           Brushes.DarkSlateGray, 20, statsStartY + 60);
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
                DisplayOperationResult($"Complete all {totalOperations} operations first! Current: {completedOperations}/{totalOperations}", Color.Red);
            }
        }

        private void QueueVisualizer_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveProgressToDatabase();
        }

        private void labelBack_Click(object sender, EventArgs e)
        {
            SaveProgressToDatabase();
            NavigationManager.GoBack(this);
        }

        private void QueueVisualizer_Load(object sender, EventArgs e)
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