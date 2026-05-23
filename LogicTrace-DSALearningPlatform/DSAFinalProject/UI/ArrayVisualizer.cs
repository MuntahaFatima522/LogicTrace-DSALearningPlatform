using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using DSAFinalProject.BL;
using DSAFinalProject.DataStructures;
using DSAFinalProject.DL;

namespace DSAFinalProject.UI
{
    public partial class ArrayVisualizer : Form
    {
        private CustomArray<int> array;
        private int arraySize = 0;
        private bool isArrayCreated = false;
        private int userId;
        private int dsId = 1;
        private UserProgressCRUD progressCRUD;
        private DataStructureCRUD dataStructureCRUD;
        private OperationHistoryCRUD operationHistory;

        private int totalOperations = 15;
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
            public int[] ArrayData { get; set; }
            public int Capacity { get; set; }
            public int Count { get; set; }
            public string OperationType { get; set; }
            public string OperationResult { get; set; }
            public Color ResultColor { get; set; }
            public int CompletedOperations { get; set; }
            public HashSet<string> CompletedOperationTypes { get; set; }
        }

        public ArrayVisualizer()
        {
            InitializeComponent();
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
                Text = "Progress: 0/15 (0%)",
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
                      "Access: O(1) | Search: O(n)\n" +
                      "Insert Start: O(n) | Insert End: O(1)\n" +
                      "Insert at Index: O(n)\n" +
                      "Delete Start: O(n) | Delete End: O(1)\n" +
                      "Delete at Index: O(n)",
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

            this.Height = 600;
        }

        private void InitializeDataStructures()
        {
            array = null;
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
                            if (!completedOperationTypes.Contains(normalizedType))
                            {
                                completedOperationTypes.Add(normalizedType);
                            }
                        }
                    }
                    else
                    {
                        completedOperationTypes.Clear();
                    }

                    label2.Text = $"{completedOperations}/{totalOperations}";
                    lblProgress.Text = $"Progress: {completedOperations}/{totalOperations} ({progressPercentage:F1}%)";
                    progressBar.Value = completedOperations;
                }
                else
                {
                    completedOperations = 0;
                    progressPercentage = 0;
                    completedOperationTypes.Clear();

                    label2.Text = $"0/{totalOperations}";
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

                label2.Text = $"0/{totalOperations}";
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
                int currentCapacity = 0;
                int currentCount = 0;

                if (array != null)
                {
                    currentCapacity = array.Capacity;
                    currentCount = array.Count;
                    if (currentCount > 0)
                    {
                        currentState = new int[currentCount];
                        for (int i = 0; i < currentCount; i++)
                        {
                            currentState[i] = array.Get(i);
                        }
                    }
                    else
                    {
                        currentState = new int[0];
                    }
                }

                var state = new OperationState
                {
                    ArrayData = currentState,
                    Capacity = currentCapacity,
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
                int currentSize = 0;

                if (array != null)
                {
                    currentSize = array.Capacity;
                    if (array.Count > 0)
                    {
                        currentState = new int[array.Count];
                        for (int i = 0; i < array.Count; i++)
                        {
                            currentState[i] = array.Get(i);
                        }
                    }
                    else
                    {
                        currentState = new int[0];
                    }
                }

                var previousState = new
                {
                    ArrayState = currentState,
                    ArraySize = currentSize,
                    IsArrayCreated = isArrayCreated,
                    Count = array?.Count ?? 0,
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
                    EntityType = "Array",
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
                int currentCapacity = 0;
                int currentCount = 0;

                if (array != null)
                {
                    currentCapacity = array.Capacity;
                    currentCount = array.Count;
                    if (currentCount > 0)
                    {
                        currentState = new int[currentCount];
                        for (int i = 0; i < currentCount; i++)
                        {
                            currentState[i] = array.Get(i);
                        }
                    }
                    else
                    {
                        currentState = new int[0];
                    }
                }

                var state = new OperationState
                {
                    ArrayData = currentState,
                    Capacity = currentCapacity,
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
                int currentCapacity = 0;
                int currentCount = 0;

                if (array != null)
                {
                    currentCapacity = array.Capacity;
                    currentCount = array.Count;
                    if (currentCount > 0)
                    {
                        currentState = new int[currentCount];
                        for (int i = 0; i < currentCount; i++)
                        {
                            currentState[i] = array.Get(i);
                        }
                    }
                    else
                    {
                        currentState = new int[0];
                    }
                }

                var state = new OperationState
                {
                    ArrayData = currentState,
                    Capacity = currentCapacity,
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
                if (state.Capacity > 0)
                {
                    array = new CustomArray<int>(state.Capacity);
                    foreach (int value in state.ArrayData)
                    {
                        array.Add(value);
                    }
                    isArrayCreated = true;
                    arraySize = state.Capacity;
                }
                else
                {
                    array = null;
                    isArrayCreated = false;
                    arraySize = 0;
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

                if (isArrayCreated)
                {
                    numericArraySize.Value = Math.Max(1, arraySize);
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

            if (operationType.StartsWith("Insert at Index"))
                return "Insert at Index";
            else if (operationType.StartsWith("Delete at Index"))
                return "Delete at Index";
            else if (operationType.StartsWith("Search for value"))
                return "Search Element";
            else if (operationType.StartsWith("Resize to"))
                return "Resize Array";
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
            label2.Text = $"{completedOperations}/{totalOperations}";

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
            if (array == null || array.Count == 0)
            {
                drawingPanel.Size = new Size(800, 400);
                return;
            }

            int cellWidth = 80;
            int cellHeight = 60;
            int spacing = 15;
            int cellsPerRow = 8;

            int rows = (int)Math.Ceiling((double)array.Count / cellsPerRow);
            int requiredWidth = cellsPerRow * (cellWidth + spacing) + 100;
            int requiredHeight = rows * (cellHeight + spacing + 30) + 250;

            drawingPanel.Size = new Size(
                Math.Max(requiredWidth, visualizationContainer.ClientSize.Width),
                Math.Max(requiredHeight, visualizationContainer.ClientSize.Height)
            );
        }

        private void btnCreateArray_Click(object sender, EventArgs e)
        {
            arraySize = (int)numericArraySize.Value;

            if (arraySize <= 0)
            {
                DisplayOperationResult("Array size must be greater than 0!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Create Array");

            ClearOperationResult();

            array = new CustomArray<int>(arraySize);
            isArrayCreated = true;

            Random rand = new Random();
            int initialCount = Math.Min(6, arraySize);
            for (int i = 0; i < initialCount; i++)
            {
                array.Add(rand.Next(1, 100));
            }

            string resultText = "Array created with random elements";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Create Array", resultText, resultColor);
            lastOperationPerformed = "Create Array";

            IncrementProgress("Create Array");
        }

        private void btnInsertStart_Click(object sender, EventArgs e)
        {
            if (!isArrayCreated)
            {
                DisplayOperationResult("Please create an array first!", Color.Red);
                return;
            }

            if (array.Count >= array.Capacity)
            {
                DisplayOperationResult("Array is full! Cannot insert more elements.", Color.Red);
                return;
            }

            int value = (int)numericElementValue.Value;

            SaveStateBeforeOperation("Insert at Start");

            ClearOperationResult();

            bool success = array.Insert(0, value);

            string resultText = "";
            Color resultColor = Color.Black;

            if (success)
            {
                resultText = $"Value {value} inserted at start";
                resultColor = Color.Green;
            }
            else
            {
                resultText = "Failed to insert at start";
                resultColor = Color.Red;
            }

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Insert at Start", resultText, resultColor);
            lastOperationPerformed = "Insert at Start";

            if (success)
            {
                IncrementProgress("Insert at Start");
            }
        }

        private void btnInsertEnd_Click(object sender, EventArgs e)
        {
            if (!isArrayCreated)
            {
                DisplayOperationResult("Please create an array first!", Color.Red);
                return;
            }

            if (array.Count >= array.Capacity)
            {
                DisplayOperationResult("Array is full! Cannot insert more elements.", Color.Red);
                return;
            }

            int value = (int)numericElementValue.Value;

            SaveStateBeforeOperation("Insert at End");

            ClearOperationResult();

            bool success = array.Add(value);

            string resultText = "";
            Color resultColor = Color.Black;

            if (success)
            {
                resultText = $"Value {value} inserted at end";
                resultColor = Color.Green;
            }
            else
            {
                resultText = "Failed to insert at end";
                resultColor = Color.Red;
            }

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Insert at End", resultText, resultColor);
            lastOperationPerformed = "Insert at End";

            if (success)
            {
                IncrementProgress("Insert at End");
            }
        }

        private void btnInsertAtIndex_Click(object sender, EventArgs e)
        {
            if (!isArrayCreated)
            {
                DisplayOperationResult("Please create an array first!", Color.Red);
                return;
            }

            if (array.Count >= array.Capacity)
            {
                DisplayOperationResult("Array is full! Cannot insert more elements.", Color.Red);
                return;
            }

            int value = (int)numericElementValue.Value;
            int index = (int)numericIndex.Value;

            if (index < 0 || index > array.Count)
            {
                DisplayOperationResult($"Index must be between 0 and {array.Count}", Color.Red);
                return;
            }

            string operationType = $"Insert at Index {index}";

            SaveStateBeforeOperation(operationType);

            ClearOperationResult();

            bool success = array.Insert(index, value);

            string resultText = "";
            Color resultColor = Color.Black;

            if (success)
            {
                resultText = $"Value {value} inserted at index {index}";
                resultColor = Color.Green;
            }
            else
            {
                resultText = $"Failed to insert at index {index}";
                resultColor = Color.Red;
            }

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation(operationType, resultText, resultColor);
            lastOperationPerformed = operationType;

            if (success)
            {
                IncrementProgress(operationType);
            }
        }

        private void btnDeleteStart_Click(object sender, EventArgs e)
        {
            if (!isArrayCreated)
            {
                DisplayOperationResult("Please create an array first!", Color.Red);
                return;
            }

            if (array.Count == 0)
            {
                DisplayOperationResult("Array is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Delete from Start");

            ClearOperationResult();

            int removedValue = array.Remove(0);

            string resultText = "";
            Color resultColor = Color.Black;

            if (removedValue != default)
            {
                resultText = $"Value {removedValue} deleted from start";
                resultColor = Color.Red;
            }
            else
            {
                resultText = "Failed to delete from start";
                resultColor = Color.Red;
            }

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Delete from Start", resultText, resultColor);
            lastOperationPerformed = "Delete from Start";

            if (removedValue != default)
            {
                IncrementProgress("Delete from Start");
            }
        }

        private void btnDeleteEnd_Click(object sender, EventArgs e)
        {
            if (!isArrayCreated)
            {
                DisplayOperationResult("Please create an array first!", Color.Red);
                return;
            }

            if (array.Count == 0)
            {
                DisplayOperationResult("Array is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Delete from End");

            ClearOperationResult();

            int removedValue = array.Remove(array.Count - 1);

            string resultText = "";
            Color resultColor = Color.Black;

            if (removedValue != default)
            {
                resultText = $"Value {removedValue} deleted from end";
                resultColor = Color.Red;
            }
            else
            {
                resultText = "Failed to delete from end";
                resultColor = Color.Red;
            }

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Delete from End", resultText, resultColor);
            lastOperationPerformed = "Delete from End";

            if (removedValue != default)
            {
                IncrementProgress("Delete from End");
            }
        }

        private void btnDeleteAtIndex_Click(object sender, EventArgs e)
        {
            if (!isArrayCreated)
            {
                DisplayOperationResult("Please create an array first!", Color.Red);
                return;
            }

            int index = (int)numericIndex.Value;

            if (index < 0 || index >= array.Count)
            {
                DisplayOperationResult($"Index must be between 0 and {array.Count - 1}", Color.Red);
                return;
            }

            string operationType = $"Delete at Index {index}";

            SaveStateBeforeOperation(operationType);

            ClearOperationResult();

            int removedValue = array.Remove(index);

            string resultText = "";
            Color resultColor = Color.Black;

            if (removedValue != default)
            {
                resultText = $"Value {removedValue} deleted from index {index}";
                resultColor = Color.Red;
            }
            else
            {
                resultText = $"Failed to delete at index {index}";
                resultColor = Color.Red;
            }

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation(operationType, resultText, resultColor);
            lastOperationPerformed = operationType;

            if (removedValue != default)
            {
                IncrementProgress(operationType);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!isArrayCreated)
            {
                DisplayOperationResult("Please create an array first!", Color.Red);
                return;
            }

            if (array.Count == 0)
            {
                DisplayOperationResult("Array is empty!", Color.Red);
                return;
            }

            int value = (int)numericSearchValue.Value;
            string operationType = $"Search for value {value}";

            SaveStateBeforeOperation(operationType);

            ClearOperationResult();

            int index = array.LinearSearch(value);

            string resultText = "";
            Color resultColor = Color.Black;

            if (index != -1)
            {
                resultText = $"Found {value} at index {index}";
                resultColor = Color.Green;
            }
            else
            {
                resultText = $"{value} not found in array";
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
            if (!isArrayCreated)
            {
                DisplayOperationResult("Please create an array first!", Color.Red);
                return;
            }

            if (array.Count == 0)
            {
                DisplayOperationResult("Array is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Find Minimum");

            ClearOperationResult();

            int min = (int)array.FindMin();
            int minIndex = array.FindMinIndex();

            string resultText = $"Minimum value is {min} at index {minIndex}";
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

        private void btnFindMax_Click(object sender, EventArgs e)
        {
            if (!isArrayCreated)
            {
                DisplayOperationResult("Please create an array first!", Color.Red);
                return;
            }

            if (array.Count == 0)
            {
                DisplayOperationResult("Array is empty!", Color.Red);
                return;
            }
            SaveStateBeforeOperation("Find Maximum");

            ClearOperationResult();

            int max = (int)array.FindMax();
            int maxIndex = array.FindMaxIndex();

            string resultText = $"Maximum value is {max} at index {maxIndex}";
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

        private void btnSortAsc_Click(object sender, EventArgs e)
        {
            if (!isArrayCreated)
            {
                DisplayOperationResult("Please create an array first!", Color.Red);
                return;
            }

            if (array.Count < 2)
            {
                DisplayOperationResult("Array needs at least 2 elements!", Color.Red);
                return;
            }
            SaveStateBeforeOperation("Sort Ascending");

            ClearOperationResult();

            array.BubbleSort();

            string resultText = "Array sorted in ascending order";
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

        private void btnSortDesc_Click(object sender, EventArgs e)
        {
            if (!isArrayCreated)
            {
                DisplayOperationResult("Please create an array first!", Color.Red);
                return;
            }

            if (array.Count < 2)
            {
                DisplayOperationResult("Array needs at least 2 elements!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Sort Descending");

            ClearOperationResult();

            array.BubbleSortDescending();

            string resultText = "Array sorted in descending order";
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

        private void btnReverse_Click(object sender, EventArgs e)
        {
            if (!isArrayCreated)
            {
                DisplayOperationResult("Please create an array first!", Color.Red);
                return;
            }

            if (array.Count < 2)
            {
                DisplayOperationResult("Array needs at least 2 elements!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Reverse Array");

            ClearOperationResult();

            array.Reverse();

            string resultText = "Array has been reversed";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Reverse Array", resultText, resultColor);
            lastOperationPerformed = "Reverse Array";

            if (!completedOperationTypes.Contains("Reverse Array"))
            {
                IncrementProgress("Reverse Array");
            }

            UpdateUI();
        }

        private void btnResize_Click(object sender, EventArgs e)
        {
            if (!isArrayCreated)
            {
                DisplayOperationResult("Please create an array first!", Color.Red);
                return;
            }

            int newSize = (int)numericArraySize.Value;

            if (newSize <= 0)
            {
                DisplayOperationResult("Array size must be greater than 0!", Color.Red);
                return;
            }

            if (newSize < array.Count)
            {
                DisplayOperationResult($"Resizing will remove {array.Count - newSize} elements. Operation cancelled.", Color.Red);
                return;
            }

            string operationType = $"Resize to {newSize}";

            SaveStateBeforeOperation(operationType);

            ClearOperationResult();

            bool success = array.ResizeArray(newSize);

            string resultText = "";
            Color resultColor = Color.Black;

            if (success)
            {
                arraySize = newSize;
                numericArraySize.Value = newSize;
                resultText = $"Array resized to {newSize} capacity";
                resultColor = Color.Green;
            }
            else
            {
                resultText = "Failed to resize array!";
                resultColor = Color.Red;
            }

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation(operationType, resultText, resultColor);
            lastOperationPerformed = operationType;

            if (success && !completedOperationTypes.Contains(NormalizeOperationType(operationType)))
            {
                IncrementProgress(operationType);
            }

            UpdateUI();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (!isArrayCreated)
            {
                DisplayOperationResult("Please create an array first!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Clear Array");

            ClearOperationResult();
            
            array.Clear();

            string resultText = "Array cleared successfully";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);
            
            SaveStateAfterOperation("Clear Array", resultText, resultColor);
            lastOperationPerformed = "Clear Array";

            if (!completedOperationTypes.Contains("Clear Array"))
            {
                IncrementProgress("Clear Array");
            }

            UpdateUI();
        }

        private void button2_Click(object sender, EventArgs e) 
        {
            if (UndoOperation())
            {
                
            }
        }

        private void button3_Click(object sender, EventArgs e) 
        {
            if (RedoOperation())
            {
                
            }
        }

        private void DrawingPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.ResetTransform();
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(240, 245, 249));

            g.DrawString("Array Visualization",
                        new Font("Segoe UI", 20, FontStyle.Bold),
                        new SolidBrush(Color.FromArgb(8, 51, 53)), 20, 20);

            if (array == null || array.Count == 0)
            {
                g.DrawString(isArrayCreated ?
                           "Array is empty. Use operations to add elements." :
                           "Click 'Create Array' to start.",
                           new Font("Segoe UI", 12),
                           Brushes.Gray, 20, 100);
                return;
            }

            int cellWidth = 80;
            int cellHeight = 60;
            int spacing = 15;
            int cellsPerRow = 8;

            int rows = (int)Math.Ceiling((double)array.Count / cellsPerRow);
            int startX = 20;
            int startY = 100;

            if (lblOperationResult != null && lblOperationResult.Visible && !string.IsNullOrEmpty(lblOperationResult.Text))
            {
                startY += 40;
            }

            for (int i = 0; i < array.Count; i++)
            {
                int row = i / cellsPerRow;
                int col = i % cellsPerRow;

                int x = startX + col * (cellWidth + spacing);
                int y = startY + row * (cellHeight + spacing + 25);
                int value = array.Get(i);

                g.DrawString($"[{i}]",
                           new Font("Segoe UI", 9, FontStyle.Bold),
                           Brushes.DarkSlateGray, x, y - 20);

                using (var brush = new SolidBrush(Color.LightBlue))
                {
                    g.FillRectangle(brush, x, y, cellWidth, cellHeight);
                }
                g.DrawRectangle(Pens.Black, x, y, cellWidth, cellHeight);

                string valueStr = value.ToString();
                SizeF textSize = g.MeasureString(valueStr, new Font("Segoe UI", 12, FontStyle.Bold));
                g.DrawString(valueStr,
                           new Font("Segoe UI", 12, FontStyle.Bold),
                           Brushes.Black,
                           x + (cellWidth - textSize.Width) / 2,
                           y + (cellHeight - textSize.Height) / 2);

                if (i == array.Count - 1)
                {
                    int arrowX = x + cellWidth + 5;
                    int arrowY = y + cellHeight / 2;

                    using (Pen arrowPen = new Pen(Color.Red, 2))
                    {
                        g.DrawLine(arrowPen, arrowX, arrowY, arrowX + 30, arrowY);
                        Point[] arrowHead = new Point[]
                        {
                    new Point(arrowX + 30, arrowY),
                    new Point(arrowX + 25, arrowY - 5),
                    new Point(arrowX + 25, arrowY + 5)
                        };
                        g.FillPolygon(Brushes.Red, arrowHead);
                    }

                    g.DrawString("Last Element",
                               new Font("Segoe UI", 9, FontStyle.Bold),
                               Brushes.Red,
                               arrowX + 35, arrowY - 10);
                }
            }

            int bottomY = startY + rows * (cellHeight + spacing + 25) + 20;

            g.DrawString($"Elements: {array.Count} | Capacity: {array.Capacity} | Size: {arraySize}",
                       new Font("Segoe UI", 11, FontStyle.Bold),
                       Brushes.DarkGreen, 20, bottomY);

            g.DrawString($"Completed Operations: {completedOperations}/{totalOperations}",
                       new Font("Segoe UI", 10, FontStyle.Bold),
                       completedOperations >= totalOperations ? Brushes.Green : Brushes.Blue,
                       20, bottomY + 25);

            if (!string.IsNullOrEmpty(lastOperationPerformed))
            {
                g.DrawString($"Last Operation: {lastOperationPerformed}",
                           new Font("Segoe UI", 9, FontStyle.Italic),
                           Brushes.DarkSlateGray, 20, bottomY + 50);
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

        private void ArrayVisualizer_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveProgressToDatabase();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            SaveProgressToDatabase();
            NavigationManager.GoBack(this);
        }

        private void ArrayVisualizer_Load(object sender, EventArgs e)
        {
            label5.Text = LoggedInUser.CurrentUser.Username;
            userId = LoggedInUser.CurrentUser.UserID;
            UpdateUI();
        }
    }
}