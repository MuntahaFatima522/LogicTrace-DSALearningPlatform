using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DSAFinalProject.BL;
using DSAFinalProject.DataStructures;
using DSAFinalProject.DL;

namespace DSAFinalProject.UI
{
    public partial class StackVisualizer : Form
    {
        private CustomStack<int> stack;
        private bool isStackCreated = false;
        private int userId;
        private int dsId = 5; 
        private UserProgressCRUD progressCRUD;
        private DataStructureCRUD dataStructureCRUD;
        private OperationHistoryCRUD operationHistory;

        private int totalOperations = 12;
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

        private Stack<OperationState> undoStack = new Stack<OperationState>();
        private Stack<OperationState> redoStack = new Stack<OperationState>();

        private class OperationState
        {
            public int[] StackData { get; set; }
            public bool IsStackCreated { get; set; }
            public int Count { get; set; }
            public string OperationType { get; set; }
            public string OperationResult { get; set; }
            public Color ResultColor { get; set; }
            public int CompletedOperations { get; set; }
            public HashSet<string> CompletedOperationTypes { get; set; }
        }

        public StackVisualizer()
        {
            InitializeComponent();

            btnCreateStack.Click += btnCreateStack_Click;
            btnPush.Click += btnPush_Click;
            btnPop.Click += btnPop_Click;
            btnPeek.Click += btnPeek_Click;
            btnSearch.Click += btnSearch_Click;
            btnFindMin.Click += btnFindMin_Click;
            btnFindMax.Click += btnFindMax_Click;
            btnSortAsc.Click += btnSortAsc_Click;
            btnSortDesc.Click += btnSortDesc_Click;
            btnReverse.Click += btnReverse_Click;
            btnCount.Click += btnCount_Click;
            btnClearStack.Click += btnClearStack_Click;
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
                AutoScrollMargin = new Size(0, 20)
            };
            visualizationContainer.Controls.Add(drawingPanel);

            infoPanel = new Panel
            {
                Location = new Point(291, 460),
                Size = new Size(742, 150),
                BackColor = Color.FromArgb(240, 245, 249),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblProgress = new Label
            {
                Location = new Point(20, 5),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Text = "Progress: 0/12 (0%)",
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
                      "Push: O(1)\n" +
                      "Pop: O(1)\n" +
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
            stack = null;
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

                        Console.WriteLine($"Loaded {completedOperationTypes.Count} operation types for Stack (dsId: {dsId}):");
                        foreach (var op in completedOperationTypes)
                        {
                            Console.WriteLine($"  - {op}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No completed operations found in database for Stack");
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
                int currentCount = 0;
                bool currentIsCreated = isStackCreated;

                if (stack != null && isStackCreated)
                {
                    currentCount = stack.Count;
                    if (currentCount > 0)
                    {
                        currentState = stack.ToArray();
                    }
                    else
                    {
                        currentState = new int[0];
                    }
                }

                var state = new OperationState
                {
                    StackData = currentState,
                    IsStackCreated = currentIsCreated,
                    Count = currentCount,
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

                if (stack != null && isStackCreated)
                {
                    if (stack.Count > 0)
                    {
                        currentState = stack.ToArray();
                    }
                    else
                    {
                        currentState = new int[0];
                    }
                }

                var previousState = new
                {
                    StackState = currentState,
                    IsStackCreated = isStackCreated,
                    Count = stack?.Count ?? 0,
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
                    EntityType = "Stack",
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
                int currentCount = 0;
                bool currentIsCreated = isStackCreated;

                if (stack != null && isStackCreated)
                {
                    currentCount = stack.Count;
                    if (currentCount > 0)
                    {
                        currentState = stack.ToArray();
                    }
                    else
                    {
                        currentState = new int[0];
                    }
                }

                var state = new OperationState
                {
                    StackData = currentState,
                    IsStackCreated = currentIsCreated,
                    Count = currentCount,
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
                int currentCount = 0;
                bool currentIsCreated = isStackCreated;

                if (stack != null && isStackCreated)
                {
                    currentCount = stack.Count;
                    if (currentCount > 0)
                    {
                        currentState = stack.ToArray();
                    }
                    else
                    {
                        currentState = new int[0];
                    }
                }

                var state = new OperationState
                {
                    StackData = currentState,
                    IsStackCreated = currentIsCreated,
                    Count = currentCount,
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
                if (state.IsStackCreated)
                {
                    stack = new CustomStack<int>();
                    if (state.StackData != null && state.StackData.Length > 0)
                    {
                        foreach (int value in state.StackData)
                        {
                            stack.Push(value);
                        }
                    }
                    isStackCreated = true;
                }
                else
                {
                    stack = null;
                    isStackCreated = false;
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

            if (operationType.StartsWith("Push value"))
                return "Push";
            else if (operationType == "Pop")
                return "Pop";
            else if (operationType == "Peek")
                return "Peek";
            else if (operationType.StartsWith("Search for value"))
                return "Search Element";
            else if (operationType == "Find Minimum")
                return "Find Minimum";
            else if (operationType == "Find Maximum")
                return "Find Maximum";
            else if (operationType == "Sort Ascending")
                return "Sort Ascending";
            else if (operationType == "Sort Descending")
                return "Sort Descending";
            else if (operationType == "Reverse Stack")
                return "Reverse Stack";
            else if (operationType == "Count Elements")
                return "Count Elements";
            else if (operationType == "Clear Stack")
                return "Clear Stack";
            else if (operationType == "Create Stack")
                return "Create Stack";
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
            else if (completedOperations < 0)
            {
                completedOperations = 0;
                progressPercentage = 0f;
            }
            else
            {
                progressPercentage = (completedOperations / (float)totalOperations) * 100;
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
            if (stack == null || stack.Count == 0)
            {
                drawingPanel.Size = new Size(800, 400);
                return;
            }

            int cellWidth = 180;
            int cellHeight = 60;
            int spacing = 5;
            int requiredWidth = cellWidth + 100;
            int requiredHeight = stack.Count * (cellHeight + spacing) + 300;

            drawingPanel.Size = new Size(
                Math.Max(requiredWidth, visualizationContainer.ClientSize.Width),
                Math.Max(requiredHeight, visualizationContainer.ClientSize.Height)
            );
        }

        private void btnCreateStack_Click(object sender, EventArgs e)
        {
            try
            {
                SaveStateBeforeOperation("Create Stack");

                ClearOperationResult();

                stack = new CustomStack<int>();
                isStackCreated = true;

                Random rand = new Random();
                int initialCount = 5;
                for (int i = 0; i < initialCount; i++)
                {
                    stack.Push(rand.Next(1, 100));
                }

                string resultText = "Stack created with 5 random elements";
                Color resultColor = Color.Green;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation("Create Stack", resultText, resultColor);
                lastOperationPerformed = "Create Stack";

                IncrementProgress("Create Stack");
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnPush_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isStackCreated)
                {
                    DisplayOperationResult("Please create a stack first!", Color.Red);
                    return;
                }

                int value = (int)numericStackValue.Value;
                string operationType = $"Push value {value}";

                SaveStateBeforeOperation(operationType);

                ClearOperationResult();

                stack.Push(value);

                string resultText = $"Pushed {value} onto stack";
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

        private void btnPop_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isStackCreated)
                {
                    DisplayOperationResult("Please create a stack first!", Color.Red);
                    return;
                }

                if (stack.IsEmpty)
                {
                    DisplayOperationResult("Stack is empty!", Color.Orange);
                    return;
                }

                SaveStateBeforeOperation("Pop");

                ClearOperationResult();

                int poppedValue = stack.Pop();

                string resultText = $"Popped value: {poppedValue}";
                Color resultColor = Color.Red;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation("Pop", resultText, resultColor);
                lastOperationPerformed = "Pop";

                IncrementProgress("Pop");
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnPeek_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isStackCreated)
                {
                    DisplayOperationResult("Please create a stack first!", Color.Red);
                    return;
                }

                if (stack.IsEmpty)
                {
                    DisplayOperationResult("Stack is empty!", Color.Orange);
                    return;
                }

                SaveStateBeforeOperation("Peek");

                ClearOperationResult();

                int topValue = stack.Peek();

                string resultText = $"Top value: {topValue}";
                Color resultColor = Color.Blue;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation("Peek", resultText, resultColor);
                lastOperationPerformed = "Peek";

                if (!completedOperationTypes.Contains("Peek"))
                {
                    IncrementProgress("Peek");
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
                if (!isStackCreated)
                {
                    DisplayOperationResult("Please create a stack first!", Color.Red);
                    return;
                }

                if (stack.IsEmpty)
                {
                    DisplayOperationResult("Stack is empty!", Color.Orange);
                    return;
                }

                int value = (int)numericStackValue.Value;
                string operationType = $"Search for value {value}";

                SaveStateBeforeOperation(operationType);

                ClearOperationResult();

                bool found = stack.Contains(value);

                string resultText = "";
                Color resultColor = Color.Black;

                if (found)
                {
                    resultText = $"Found {value} in stack";
                    resultColor = Color.Green;
                }
                else
                {
                    resultText = $"{value} not found in stack";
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
            catch (Exception ex)
            {
                DisplayOperationResult($"Error: {ex.Message}", Color.Red);
            }
        }

        private void btnFindMin_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isStackCreated)
                {
                    DisplayOperationResult("Please create a stack first!", Color.Red);
                    return;
                }

                if (stack.IsEmpty)
                {
                    DisplayOperationResult("Stack is empty!", Color.Orange);
                    return;
                }

                SaveStateBeforeOperation("Find Minimum");

                ClearOperationResult();

                int minValue = stack.FindMin();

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
                if (!isStackCreated)
                {
                    DisplayOperationResult("Please create a stack first!", Color.Red);
                    return;
                }

                if (stack.IsEmpty)
                {
                    DisplayOperationResult("Stack is empty!", Color.Orange);
                    return;
                }

                SaveStateBeforeOperation("Find Maximum");

                ClearOperationResult();

                int maxValue = stack.FindMax();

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
                if (!isStackCreated)
                {
                    DisplayOperationResult("Please create a stack first!", Color.Red);
                    return;
                }

                if (stack.Count < 2)
                {
                    DisplayOperationResult("Stack needs at least 2 elements!", Color.Orange);
                    return;
                }

                SaveStateBeforeOperation("Sort Ascending");

                ClearOperationResult();

                stack.SortAscending();

                string resultText = "Stack sorted in ascending order";
                Color resultColor = Color.DarkGreen;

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
                if (!isStackCreated)
                {
                    DisplayOperationResult("Please create a stack first!", Color.Red);
                    return;
                }

                if (stack.Count < 2)
                {
                    DisplayOperationResult("Stack needs at least 2 elements!", Color.Orange);
                    return;
                }

                SaveStateBeforeOperation("Sort Descending");

                ClearOperationResult();

                stack.SortDescending();

                string resultText = "Stack sorted in descending order";
                Color resultColor = Color.DarkGreen;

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
                if (!isStackCreated)
                {
                    DisplayOperationResult("Please create a stack first!", Color.Red);
                    return;
                }

                if (stack.Count < 2)
                {
                    DisplayOperationResult("Stack needs at least 2 elements!", Color.Orange);
                    return;
                }

                SaveStateBeforeOperation("Reverse Stack");

                ClearOperationResult();

                stack.Reverse();

                string resultText = "Stack has been reversed";
                Color resultColor = Color.DarkGreen;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation("Reverse Stack", resultText, resultColor);
                lastOperationPerformed = "Reverse Stack";

                if (!completedOperationTypes.Contains("Reverse Stack"))
                {
                    IncrementProgress("Reverse Stack");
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
                if (!isStackCreated)
                {
                    DisplayOperationResult("Please create a stack first!", Color.Red);
                    return;
                }

                SaveStateBeforeOperation("Count Elements");

                ClearOperationResult();

                int count = stack.Count;

                string resultText = $"Stack contains {count} elements";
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

        private void btnClearStack_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isStackCreated)
                {
                    DisplayOperationResult("Please create a stack first!", Color.Red);
                    return;
                }

                SaveStateBeforeOperation("Clear Stack");

                ClearOperationResult();

                stack.Clear();

                string resultText = "Stack cleared";
                Color resultColor = Color.Green;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation("Clear Stack", resultText, resultColor);
                lastOperationPerformed = "Clear Stack";

                if (!completedOperationTypes.Contains("Clear Stack"))
                {
                    IncrementProgress("Clear Stack");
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

        private void DrawingPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(240, 245, 249));

            g.DrawString("Stack Visualization",
                        new Font("Segoe UI", 20, FontStyle.Bold),
                        new SolidBrush(Color.FromArgb(8, 51, 53)), 20, 20);

            if (stack == null || stack.IsEmpty)
            {
                g.DrawString(isStackCreated ?
                           "Stack is empty. Use operations to add elements." :
                           "Click 'Create Stack' to start.",
                           new Font("Segoe UI", 12),
                           Brushes.Gray, 20, 100);
                return;
            }

            int cellWidth = 180;
            int cellHeight = 60;
            int spacing = 5;
            int startX = (drawingPanel.Width - cellWidth) / 2;
            int startY = 150;

            for (int i = 0; i < stack.Count; i++)
            {
                int x = startX;
                int y = startY + (stack.Count - 1 - i) * (cellHeight + spacing);
                int value = stack.Get(stack.Count - 1 - i);

                g.DrawString($"[{i}]",
                    new Font("Segoe UI", 9, FontStyle.Bold),
                    Brushes.DarkSlateGray,
                    x - 50,
                    y + cellHeight / 2 - 10);

                Color cellColor = (i == stack.Count - 1)
                    ? Color.LightGreen
                    : Color.LightBlue;

                using (var brush = new SolidBrush(cellColor))
                    g.FillRectangle(brush, x, y, cellWidth, cellHeight);

                g.DrawRectangle(Pens.Black, x, y, cellWidth, cellHeight);

                string valueStr = value.ToString();
                SizeF textSize = g.MeasureString(valueStr,
                    new Font("Segoe UI", 14, FontStyle.Bold));

                g.DrawString(valueStr,
                    new Font("Segoe UI", 14, FontStyle.Bold),
                    Brushes.Black,
                    x + (cellWidth - textSize.Width) / 2,
                    y + (cellHeight - textSize.Height) / 2);
            }

            if (stack.Count > 0)
            {
                int topY = startY;
                int topX = startX + cellWidth + 20;

                g.DrawString("TOP",
                    new Font("Segoe UI", 12, FontStyle.Bold),
                    Brushes.Green,
                    topX,
                    topY + cellHeight / 2 - 15);
            }

            if (stack.Count > 1)
            {
                int bottomY = startY + (stack.Count - 1) * (cellHeight + spacing);
                int bottomX = startX + cellWidth + 20;

                g.DrawString("BOTTOM",
                           new Font("Segoe UI", 12, FontStyle.Bold),
                           Brushes.Red,
                           bottomX, bottomY + cellHeight / 2 - 15);
            }

            int bottomStatsY = startY + stack.Count * (cellHeight + spacing) + 80;
            int topValue = 0;
            if (stack.Count > 0)
            {
                topValue = stack.Peek();
            }

            g.DrawString($"Elements: {stack.Count} | Top: {topValue}",
                       new Font("Segoe UI", 11, FontStyle.Bold),
                       Brushes.DarkGreen, 20, bottomStatsY);

            g.DrawString($"Completed Operations: {completedOperations}/{totalOperations}",
                       new Font("Segoe UI", 10, FontStyle.Bold),
                       completedOperations >= totalOperations ? Brushes.Green : Brushes.DarkGreen,
                       20, bottomStatsY + 25);

            if (!string.IsNullOrEmpty(lastOperationPerformed))
            {
                g.DrawString($"Last Operation: {lastOperationPerformed}",
                           new Font("Segoe UI", 9, FontStyle.Italic),
                           Brushes.DarkSlateGray, 20, bottomStatsY + 50);
            }
        }

        private void StackVisualizer_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveProgressToDatabase();
        }

        private void labelBack_Click(object sender, EventArgs e)
        {
            SaveProgressToDatabase();
            NavigationManager.GoBack(this);
        }

        private void StackVisualizer_Load(object sender, EventArgs e)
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