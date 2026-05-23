using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using DSAFinalProject.BL;
using DSAFinalProject.DataStructures;
using DSAFinalProject.DL;

namespace DSAFinalProject.UI
{
    public partial class HashTableVisualizer : Form
    {
        private CustomHashTable<int, int> hashTable;
        private bool isTableCreated = false;
        private int userId;
        private int dsId = 10; 
        private UserProgressCRUD progressCRUD;
        private DataStructureCRUD dataStructureCRUD;
        private OperationHistoryCRUD operationHistory;

        private int totalOperations = 8;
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

        private Stack<OperationState> undoStack = new Stack<OperationState>();
        private Stack<OperationState> redoStack = new Stack<OperationState>();

        private string lastOperationPerformed = "";
        private string lastOperationResult = "";
        private Color lastResultColor = Color.Black;

        private int currentTableSize = 10;

        private class OperationState
        {
            public List<KeyValuePair<int, int>> TableData { get; set; }
            public bool IsTableCreated { get; set; }
            public string OperationType { get; set; }
            public string OperationResult { get; set; }
            public Color ResultColor { get; set; }
            public int CompletedOperations { get; set; }
            public HashSet<string> CompletedOperationTypes { get; set; }
            public int TableSize { get; set; }
        }

        private const int HEADER_HEIGHT = 70;
        private const int TABLE_START_Y = 150;
        private const int BUCKET_WIDTH = 40;
        private const int BUCKET_HEIGHT = 40;
        private const int NODE_WIDTH = 35;
        private const int NODE_HEIGHT = 35;
        private const int NODE_SPACING = 5;
        private const int INDEX_HEIGHT = 30;
        private const int PADDING = 20;
        private const int MIN_STATS_MARGIN = 40; 

        private int currentKey = 0;
        private int currentValue = 0;
        private int calculatedIndex = -1;
        private bool showHashCalculation = false;
        private bool showInsertion = false;
        private string currentOperation = "";

        private int maxChainHeight = 0;

        public HashTableVisualizer()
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
                Size = new Size(800, 600), 
                BackColor = Color.FromArgb(240, 245, 249),
                AutoScroll = false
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
                Text = "Progress: 0/8 (0%)",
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
                Text = "Time Complexities (Chaining):\n" +
                      "Insert: O(1) average\n" +
                      "Search: O(1) average\n" +
                      "Delete: O(1) average\n" +
                      "Hash Function: Key % TableSize",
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

            btnCreateHashTable.Click += btnCreateHashTable_Click;
            btnInsertKey.Click += btnInsertKey_Click;
            btnRemoveKey.Click += btnRemoveKey_Click;
            btnFindKey.Click += btnFindKey_Click;
            btnClearTable.Click += btnClearTable_Click;
            btnGetLoadFactor.Click += btnGetLoadFactor_Click;
            btnResizeTable.Click += btnResizeTable_Click;
            btnUndo.Click += btnUndo_Click;
            btnRedo.Click += btnRedo_Click;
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

                List<KeyValuePair<int, int>> currentState = null;
                if (hashTable != null && hashTable.Count > 0)
                {
                    currentState = new List<KeyValuePair<int, int>>();
                    var keys = hashTable.GetKeys();
                    var values = hashTable.GetValues();

                    for (int i = 0; i < keys.Count; i++)
                    {
                        currentState.Add(new KeyValuePair<int, int>(keys[i], values[i]));
                    }
                }

                var state = new OperationState
                {
                    TableData = currentState,
                    IsTableCreated = isTableCreated,
                    OperationType = operationType, 
                    OperationResult = string.IsNullOrEmpty(operationResult) ? lastOperationResult : operationResult,
                    ResultColor = resultColor ?? lastResultColor,
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new HashSet<string>(completedOperationTypes),
                    TableSize = currentTableSize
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

                List<KeyValuePair<int, int>> currentState = null;
                if (hashTable != null && hashTable.Count > 0)
                {
                    currentState = new List<KeyValuePair<int, int>>();
                    var keys = hashTable.GetKeys();
                    var values = hashTable.GetValues();

                    for (int i = 0; i < keys.Count; i++)
                    {
                        currentState.Add(new KeyValuePair<int, int>(keys[i], values[i]));
                    }
                }

                var previousState = new
                {
                    TableState = currentState,
                    IsTableCreated = isTableCreated,
                    TableSize = currentTableSize,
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
                    EntityType = "HashTable",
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
                List<KeyValuePair<int, int>> currentState = null;
                if (hashTable != null && hashTable.Count > 0)
                {
                    currentState = new List<KeyValuePair<int, int>>();
                    var keys = hashTable.GetKeys();
                    var values = hashTable.GetValues();

                    for (int i = 0; i < keys.Count; i++)
                    {
                        currentState.Add(new KeyValuePair<int, int>(keys[i], values[i]));
                    }
                }

                var state = new OperationState
                {
                    TableData = currentState,
                    IsTableCreated = isTableCreated,
                    OperationType = lastOperationPerformed,
                    OperationResult = lastOperationResult,
                    ResultColor = lastResultColor,
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new HashSet<string>(completedOperationTypes),
                    TableSize = currentTableSize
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
                List<KeyValuePair<int, int>> currentState = null;
                if (hashTable != null && hashTable.Count > 0)
                {
                    currentState = new List<KeyValuePair<int, int>>();
                    var keys = hashTable.GetKeys();
                    var values = hashTable.GetValues();

                    for (int i = 0; i < keys.Count; i++)
                    {
                        currentState.Add(new KeyValuePair<int, int>(keys[i], values[i]));
                    }
                }

                var state = new OperationState
                {
                    TableData = currentState,
                    IsTableCreated = isTableCreated,
                    OperationType = lastOperationPerformed,
                    OperationResult = lastOperationResult,
                    ResultColor = lastResultColor,
                    CompletedOperations = completedOperations,
                    CompletedOperationTypes = new HashSet<string>(completedOperationTypes),
                    TableSize = currentTableSize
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
                currentTableSize = state.TableSize;

                if (state.IsTableCreated)
                {
                    hashTable = new CustomHashTable<int, int>();

                    if (state.TableData != null && state.TableData.Count > 0)
                    {
                        foreach (var kvp in state.TableData)
                        {
                            hashTable.Add(kvp.Key, kvp.Value);
                        }
                    }

                    isTableCreated = true;
                }
                else
                {
                    hashTable = null;
                    isTableCreated = false;
                }

                completedOperations = state.CompletedOperations;
                completedOperationTypes = state.CompletedOperationTypes;
                progressPercentage = (completedOperations / (float)totalOperations) * 100;

                lastOperationPerformed = state.OperationType;
                lastOperationResult = state.OperationResult;
                lastResultColor = state.ResultColor;

                showHashCalculation = false;
                showInsertion = false;
                currentOperation = "";

                if (!string.IsNullOrEmpty(state.OperationResult))
                {
                    if (lblOperationResult == null)
                    {
                        lblOperationResult = new Label
                        {
                            Location = new Point(20, 70),
                            Size = new Size(750, 25),
                            Font = new Font("Segoe UI", 12, FontStyle.Bold),
                            ForeColor = state.ResultColor,
                            Text = state.OperationResult,
                            BackColor = Color.Transparent
                        };
                        drawingPanel.Controls.Add(lblOperationResult);
                    }
                    else
                    {
                        lblOperationResult.Text = state.OperationResult;
                        lblOperationResult.ForeColor = state.ResultColor;
                        lblOperationResult.Visible = true;
                    }
                }
                else
                {
                    if (lblOperationResult != null)
                    {
                        lblOperationResult.Text = "";
                        lblOperationResult.Visible = false;
                    }
                }

                UpdateUI();

                SaveProgressToDatabase();

                drawingPanel.Invalidate();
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

            if (operationType.StartsWith("Insert value") || operationType.Contains("Insert"))
                return "Insert Value";
            else if (operationType.StartsWith("Remove key") || operationType.Contains("Remove"))
                return "Remove Key";
            else if (operationType.StartsWith("Find key") || operationType.Contains("Find"))
                return "Find Key";
            else if (operationType.StartsWith("Create Hash Table") || operationType.Contains("Create"))
                return "Create Hash Table";
            else if (operationType.StartsWith("Clear Table") || operationType.Contains("Clear"))
                return "Clear Table";
            else if (operationType.StartsWith("Get Load Factor") || operationType.Contains("Load Factor"))
                return "Get Load Factor";
            else if (operationType.StartsWith("Resize Table") || operationType.Contains("Resize"))
                return "Resize Table";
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

            drawingPanel.Invalidate();
        }

        private void btnCreateHashTable_Click(object sender, EventArgs e)
        {
            try
            {
                SaveStateBeforeOperation("Create Hash Table", lastOperationResult, lastResultColor);

                ClearOperationResult();

                hashTable = new CustomHashTable<int, int>();
                isTableCreated = true;
                currentTableSize = 10; 
                maxChainHeight = 0;

                showHashCalculation = false;
                showInsertion = false;

                string resultText = "Hash table created successfully with 10 buckets!";
                Color resultColor = Color.Green;

                DisplayOperationResult(resultText, resultColor);

                SaveStateAfterOperation("Create Hash Table", resultText, resultColor);
                lastOperationPerformed = "Create Hash Table";

                IncrementProgress("Create Hash Table");
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error creating hash table: {ex.Message}", Color.Red);
            }
        }

        private void btnInsertKey_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isTableCreated)
                {
                    DisplayOperationResult("Please create a hash table first!", Color.Orange);
                    return;
                }

                if (!int.TryParse(numericValue.Text, out currentKey))
                {
                    DisplayOperationResult("Please enter a valid integer key!", Color.Orange);
                    return;
                }

                currentValue = currentKey;
                calculatedIndex = HashFunction(currentKey);
                string operationType = $"Insert value {currentValue}";

                SaveStateBeforeOperation(operationType, lastOperationResult, lastResultColor);

                ClearOperationResult();

                currentOperation = "insert";
                showHashCalculation = true;
                showInsertion = true;
                drawingPanel.Invalidate();

                if (hashTable.ContainsKey(currentKey))
                {
                    string resultText = $"Key {currentKey} already exists! Insertion skipped.";
                    Color resultColor = Color.Orange;

                    DisplayOperationResult(resultText, resultColor);
                    SaveStateAfterOperation(operationType, resultText, resultColor);
                }
                else
                {
          
                    hashTable.Add(currentKey, currentValue);

                    string resultText = $"Value {currentValue} inserted into bucket [{calculatedIndex}] (Table Size: {currentTableSize})";
                    Color resultColor = Color.Green;

                    DisplayOperationResult(resultText, resultColor);
                    SaveStateAfterOperation(operationType, resultText, resultColor);
                    lastOperationPerformed = operationType;

                    if (!completedOperationTypes.Contains(NormalizeOperationType(operationType)))
                    {
                        IncrementProgress(operationType);
                    }
                }

                showHashCalculation = false;
                showInsertion = false;
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error inserting value: {ex.Message}", Color.Red);
            }
        }

        private void btnRemoveKey_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isTableCreated)
                {
                    DisplayOperationResult("Please create a hash table first!", Color.Orange);
                    return;
                }

                if (!int.TryParse(numericValue.Text, out currentKey))
                {
                    DisplayOperationResult("Please enter a valid integer key!", Color.Orange);
                    return;
                }

                calculatedIndex = HashFunction(currentKey);
                string operationType = $"Remove key {currentKey}";

                SaveStateBeforeOperation(operationType, lastOperationResult, lastResultColor);

                ClearOperationResult();

                currentOperation = "remove";
                showHashCalculation = true;
                drawingPanel.Invalidate();

                bool removed = hashTable.Remove(currentKey);

                showHashCalculation = false;

                string resultText = "";
                Color resultColor = Color.Black;

                if (removed)
                {
                    resultText = $"Key {currentKey} removed from bucket [{calculatedIndex}] (Table Size: {currentTableSize})";
                    resultColor = Color.Red;
                }
                else
                {
                    resultText = $"Key {currentKey} not found in bucket [{calculatedIndex}] (Table Size: {currentTableSize})";
                    resultColor = Color.Orange;
                }

                DisplayOperationResult(resultText, resultColor);
                SaveStateAfterOperation(operationType, resultText, resultColor);
                lastOperationPerformed = operationType;

                if (removed && !completedOperationTypes.Contains(NormalizeOperationType(operationType)))
                {
                    IncrementProgress(operationType);
                }
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error removing key: {ex.Message}", Color.Red);
            }
        }

        private void btnFindKey_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isTableCreated)
                {
                    DisplayOperationResult("Please create a hash table first!", Color.Orange);
                    return;
                }

                if (!int.TryParse(numericValue.Text, out currentKey))
                {
                    DisplayOperationResult("Please enter a valid integer key!", Color.Orange);
                    return;
                }

                calculatedIndex = HashFunction(currentKey);
                string operationType = $"Find key {currentKey}";

                SaveStateBeforeOperation(operationType, lastOperationResult, lastResultColor);

                ClearOperationResult();

                currentOperation = "find";
                showHashCalculation = true;
                drawingPanel.Invalidate();

                bool found = hashTable.ContainsKey(currentKey);
                int foundValue = 0;

                if (found)
                {
                    hashTable.TryGetValue(currentKey, out foundValue);
                }

                showHashCalculation = false;

                string resultText = "";
                Color resultColor = Color.Black;

                if (found)
                {
                    resultText = $"Found key {currentKey} with value {foundValue} in bucket [{calculatedIndex}] (Table Size: {currentTableSize})";
                    resultColor = Color.Green;
                }
                else
                {
                    resultText = $"Key {currentKey} not found in bucket [{calculatedIndex}] (Table Size: {currentTableSize})";
                    resultColor = Color.Orange;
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
                DisplayOperationResult($"Error finding key: {ex.Message}", Color.Red);
            }
        }

        private void btnClearTable_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isTableCreated)
                {
                    DisplayOperationResult("Please create a hash table first!", Color.Orange);
                    return;
                }

                string operationType = "Clear Table";

                SaveStateBeforeOperation(operationType, lastOperationResult, lastResultColor);

                ClearOperationResult();

                hashTable.Clear();
                currentTableSize = 10; 
                maxChainHeight = 0;

                showHashCalculation = false;
                showInsertion = false;

                string resultText = "Hash table cleared successfully! (Reset to 10 buckets)";
                Color resultColor = Color.Green;

                DisplayOperationResult(resultText, resultColor);
                SaveStateAfterOperation(operationType, resultText, resultColor);
                lastOperationPerformed = operationType;

                if (!completedOperationTypes.Contains("Clear Table"))
                {
                    IncrementProgress("Clear Table");
                }

                UpdateUI();
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error clearing table: {ex.Message}", Color.Red);
            }
        }

        private void btnGetLoadFactor_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isTableCreated)
                {
                    DisplayOperationResult("Please create a hash table first!", Color.Orange);
                    return;
                }

                string operationType = "Get Load Factor";

                
                SaveStateBeforeOperation(operationType, lastOperationResult, lastResultColor);

                ClearOperationResult();

                int totalItems = hashTable.Count;
                double loadFactor = totalItems / (double)currentTableSize;

                string resultText = $"Load Factor: {loadFactor:F2} | Total Items: {totalItems} | Buckets: {currentTableSize}";
                Color resultColor = Color.Blue;

                DisplayOperationResult(resultText, resultColor);
                SaveStateAfterOperation(operationType, resultText, resultColor);
                lastOperationPerformed = operationType;

                if (!completedOperationTypes.Contains("Get Load Factor"))
                {
                    IncrementProgress("Get Load Factor");
                }
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error getting load factor: {ex.Message}", Color.Red);
            }
        }

        private void btnResizeTable_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isTableCreated)
                {
                    DisplayOperationResult("Please create a hash table first!", Color.Orange);
                    return;
                }

                string operationType = "Resize Table";

                SaveStateBeforeOperation(operationType, lastOperationResult, lastResultColor);

                ClearOperationResult();

                List<KeyValuePair<int, int>> currentData = new List<KeyValuePair<int, int>>();
                if (hashTable.Count > 0)
                {
                    var keys = hashTable.GetKeys();
                    var values = hashTable.GetValues();

                    for (int i = 0; i < keys.Count; i++)
                    {
                        currentData.Add(new KeyValuePair<int, int>(keys[i], values[i]));
                    }
                }

                int oldSize = currentTableSize;
                currentTableSize += 3;

                hashTable = new CustomHashTable<int, int>();

                foreach (var kvp in currentData)
                {
                    hashTable.Add(kvp.Key, kvp.Value);
                }

                int tableWidth = currentTableSize * (BUCKET_WIDTH + 20) + 20;
                int visibleWidth = visualizationContainer.Width - 40; 

                if (tableWidth > visibleWidth)
                {
                    drawingPanel.Width = tableWidth + 40;
                }
                else
                {
                    drawingPanel.Width = 800;
                }

                string resultText = $"Table resized: {oldSize} → {currentTableSize} buckets. All data rehashed.";
                Color resultColor = Color.Green;

                DisplayOperationResult(resultText, resultColor);
                SaveStateAfterOperation(operationType, resultText, resultColor);
                lastOperationPerformed = operationType;

                if (!completedOperationTypes.Contains("Resize Table"))
                {
                    IncrementProgress("Resize Table");
                }
            }
            catch (Exception ex)
            {
                DisplayOperationResult($"Error resizing table: {ex.Message}", Color.Red);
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

        private void InitializeDataStructures()
        {
            hashTable = null;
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

                        Console.WriteLine($"Loaded {completedOperationTypes.Count} operation types for Hash Table (dsId: {dsId}):");
                        foreach (var op in completedOperationTypes)
                        {
                            Console.WriteLine($"  - {op}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No completed operations found in database for Hash Table");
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

        private int HashFunction(int key)
        {
            return Math.Abs(key) % currentTableSize;
        }

        private bool IsBucketEmpty(int bucketIndex)
        {
            if (hashTable == null) return true;

            var keys = hashTable.GetKeys();
            foreach (var key in keys)
            {
                if (HashFunction(key) == bucketIndex)
                    return false;
            }
            return true;
        }

        private List<int> GetValuesInBucket(int bucketIndex)
        {
            List<int> values = new List<int>();

            if (hashTable == null) return values;

            var keys = hashTable.GetKeys();
            var allValues = hashTable.GetValues();

            for (int i = 0; i < keys.Count; i++)
            {
                if (HashFunction(keys[i]) == bucketIndex)
                {
                    values.Add(allValues[i]);
                }
            }

            return values;
        }

        private void DrawingPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(240, 245, 249));

            DrawHeader(g);

            if (!isTableCreated)
            {
                DrawEmptyState(g);
                return;
            }

            if (showHashCalculation)
            {
                DrawHashCalculation(g);
            }

            int tableBottom = DrawHashTable(g);

            if (showInsertion && calculatedIndex >= 0)
            {
                DrawInsertionAnimation(g);
            }

            DrawStatistics(g, tableBottom + MIN_STATS_MARGIN);
        }

        private void DrawHeader(Graphics g)
        {
            using (var titleBrush = new SolidBrush(Color.FromArgb(8, 51, 53)))
            {
                g.DrawString("Hash Table Visualization (Chaining)",
                           new Font("Segoe UI", 20, FontStyle.Bold),
                           titleBrush, 20, 20);
            }
        }

        private void DrawEmptyState(Graphics g)
        {
            using (Font emptyFont = new Font("Segoe UI", 12))
            using (Brush emptyBrush = new SolidBrush(Color.Gray))
            {
                g.DrawString("Click 'Create Hash Table' to start.",
                           emptyFont, emptyBrush, 20, 100);
            }
        }

        private void DrawHashCalculation(Graphics g)
        {
            int startX = 20;
            int startY = 100;

            using (var calculationFont = new Font("Segoe UI", 14, FontStyle.Bold))
            using (var normalFont = new Font("Segoe UI", 12))
            using (var highlightBrush = new SolidBrush(Color.Red))
            using (var normalBrush = new SolidBrush(Color.Black))
            {
                string calculation = $"Hash Function: {currentKey} % {currentTableSize} = {calculatedIndex}";
                g.DrawString(calculation, calculationFont, normalBrush, startX, startY);

                if (currentOperation == "insert")
                {
                    g.DrawString($"Inserting value {currentValue} into bucket [{calculatedIndex}]",
                               normalFont, highlightBrush, startX, startY + 35);
                }
                else if (currentOperation == "find")
                {
                    g.DrawString($"Searching for key {currentKey} in bucket [{calculatedIndex}]",
                               normalFont, highlightBrush, startX, startY + 35);
                }
                else if (currentOperation == "remove")
                {
                    g.DrawString($"Removing key {currentKey} from bucket [{calculatedIndex}]",
                               normalFont, highlightBrush, startX, startY + 35);
                }
            }
        }

        private int DrawHashTable(Graphics g)
        {
            int tableWidth = currentTableSize * (BUCKET_WIDTH + 20) + 20;
            int startX = (drawingPanel.Width - tableWidth) / 2;
            if (startX < 20) startX = 20;

            int startY = 100;

            if (showHashCalculation)
            {
                startY = 160;
            }

            if (lblOperationResult != null && lblOperationResult.Visible && !string.IsNullOrEmpty(lblOperationResult.Text))
            {
                startY += 40;
            }

            g.DrawLine(new Pen(Color.Black, 2), startX, startY + INDEX_HEIGHT,
                      startX + tableWidth - 20, startY + INDEX_HEIGHT);

            maxChainHeight = 0;

            for (int i = 0; i < currentTableSize; i++)
            {
                int bucketCenterX = startX + (i * (BUCKET_WIDTH + 20)) + BUCKET_WIDTH / 2;

                DrawIndex(g, bucketCenterX - 15, startY, i);

                DrawBucket(g, bucketCenterX - BUCKET_WIDTH / 2, startY + INDEX_HEIGHT + 10, i);

                int chainHeight = DrawChainForBucket(g, bucketCenterX, startY + INDEX_HEIGHT + BUCKET_HEIGHT + 20, i);

                maxChainHeight = Math.Max(maxChainHeight, chainHeight);
            }

            int tableBottom = startY + INDEX_HEIGHT + BUCKET_HEIGHT + 30 + maxChainHeight;

            return tableBottom;
        }

        private void DrawIndex(Graphics g, int x, int y, int index)
        {
            using (var font = new Font("Segoe UI", 12, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.DarkBlue))
            {
                g.DrawString($"[{index}]", font, brush, x, y);
            }
        }

        private void DrawBucket(Graphics g, int x, int y, int bucketIndex)
        {
            Rectangle rect = new Rectangle(x, y, BUCKET_WIDTH, BUCKET_HEIGHT);

            Color bucketColor = (calculatedIndex == bucketIndex && showInsertion)
                ? Color.FromArgb(255, 255, 200) 
                : Color.FromArgb(220, 230, 240); 

            using (var brush = new SolidBrush(bucketColor))
            {
                g.FillEllipse(brush, rect);
            }

            using (var pen = new Pen(Color.FromArgb(8, 51, 53), 2))
            {
                g.DrawEllipse(pen, rect);
            }

            if (IsBucketEmpty(bucketIndex))
            {
                using (var font = new Font("Segoe UI", 12, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.FromArgb(8, 51, 53)))
                using (var sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    RectangleF textRect = new RectangleF(x, y, BUCKET_WIDTH, BUCKET_HEIGHT);
                    g.DrawString("∅", font, brush, textRect, sf);
                }
            }
        }

        private int DrawChainForBucket(Graphics g, int centerX, int startY, int bucketIndex)
        {
            List<int> valuesInBucket = GetValuesInBucket(bucketIndex);

            if (valuesInBucket.Count == 0)
                return 0;

            int currentY = startY;
            int totalChainHeight = 0;

            for (int i = 0; i < valuesInBucket.Count; i++)
            {
                if (i == 0)
                {
                    using (var pen = new Pen(Color.Gray, 1))
                    {
                        g.DrawLine(pen,
                            centerX, startY - 10,
                            centerX, currentY);
                    }
                }

                DrawValueNode(g, centerX - NODE_WIDTH / 2, currentY, valuesInBucket[i]);

                totalChainHeight += NODE_HEIGHT;

                if (i < valuesInBucket.Count - 1)
                {
                    currentY += NODE_HEIGHT + NODE_SPACING;
                    totalChainHeight += NODE_SPACING;
                    using (var pen = new Pen(Color.Gray, 1))
                    {
                        g.DrawLine(pen,
                            centerX, currentY - NODE_SPACING,
                            centerX, currentY);
                    }
                }
            }

            return totalChainHeight;
        }

        private void DrawValueNode(Graphics g, int x, int y, int value)
        {
            Rectangle nodeRect = new Rectangle(x, y, NODE_WIDTH, NODE_HEIGHT);

            Color nodeColor = (showInsertion && calculatedIndex >= 0 &&
                              GetValuesInBucket(calculatedIndex).Contains(value))
                ? Color.FromArgb(200, 255, 200) 
                : Color.FromArgb(100, 180, 255);

            using (var brush = new SolidBrush(nodeColor))
            {
                g.FillEllipse(brush, nodeRect);
            }

            using (var pen = new Pen(Color.FromArgb(8, 51, 53), 2))
            {
                g.DrawEllipse(pen, nodeRect);
            }
            
            using (var font = new Font("Segoe UI", 10, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.Black))
            using (var sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                RectangleF textRect = new RectangleF(x, y, NODE_WIDTH, NODE_HEIGHT);
                g.DrawString(value.ToString(), font, brush, textRect, sf);
            }
        }

        private void DrawInsertionAnimation(Graphics g)
        {
            if (calculatedIndex < 0 || calculatedIndex >= currentTableSize) return;

            int tableWidth = currentTableSize * (BUCKET_WIDTH + 20) + 20;
            int startX = (drawingPanel.Width - tableWidth) / 2;
            if (startX < 20) startX = 20;
            int startY = 100;

            if (showHashCalculation)
            {
                startY = 160;
            }

            int bucketCenterX = startX + (calculatedIndex * (BUCKET_WIDTH + 20)) + BUCKET_WIDTH / 2;
            int bucketY = startY + INDEX_HEIGHT + 10;

            using (var pen = new Pen(Color.Red, 2))
            {
                g.DrawEllipse(pen,
                    bucketCenterX - BUCKET_WIDTH / 2 - 5, bucketY - 5,
                    BUCKET_WIDTH + 10, BUCKET_HEIGHT + 10);
            }

            int arrowStartY = bucketY - 40;
            int arrowEndY = bucketY;

            using (var pen = new Pen(Color.Green, 3))
            {
                pen.EndCap = LineCap.ArrowAnchor;
                g.DrawLine(pen,
                    bucketCenterX, arrowStartY,
                    bucketCenterX, arrowEndY);
            }

            using (var font = new Font("Segoe UI", 10, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.Green))
            {
                g.DrawString($"Inserting {currentValue}...",
                           font, brush,
                           bucketCenterX - 40, arrowStartY - 25);
            }
        }

        private void DrawStatistics(Graphics g, int statsY)
        {
            int totalItems = hashTable?.Count ?? 0;
            int emptyBuckets = 0;
            int longestChain = 0;

            if (hashTable != null)
            {
                for (int i = 0; i < currentTableSize; i++)
                {
                    var values = GetValuesInBucket(i);
                    if (values.Count == 0)
                    {
                        emptyBuckets++;
                    }
                    longestChain = Math.Max(longestChain, values.Count);
                }
            }

            double loadFactor = totalItems / (double)currentTableSize;

            using (var font1 = new Font("Segoe UI", 11, FontStyle.Bold))
            using (var brush1 = new SolidBrush(Color.DarkGreen))
            {
                string firstLine = $"Items: {totalItems} | Buckets: {currentTableSize} | Load Factor: {loadFactor:F2}";
                g.DrawString(firstLine, font1, brush1, 20, statsY);
            }

            using (var font2 = new Font("Segoe UI", 10, FontStyle.Bold))
            using (var brush2 = new SolidBrush(Color.DarkGreen))
            {
                string secondLine = $"Empty Buckets: {emptyBuckets} | Longest Chain: {longestChain}";
                g.DrawString(secondLine, font2, brush2, 20, statsY + 25);
            }

            using (var font3 = new Font("Segoe UI", 9, FontStyle.Italic))
            using (var brush3 = new SolidBrush(Color.DarkSlateGray))
            {
                string thirdLine = $"Completed Operations: {completedOperations}/{totalOperations}";
                g.DrawString(thirdLine, font3, brush3, 20, statsY + 50);
            }

            int totalHeight = statsY + 75 + 20;

            if (totalHeight > drawingPanel.Height)
            {
                drawingPanel.Height = totalHeight;
            }
            else if (totalHeight < 600 && drawingPanel.Height > 600)
            {
                drawingPanel.Height = 600;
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
                    Color.Orange);
            }
        }

        private void HashTableVisualizer_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveProgressToDatabase();
        }

        private void labelBack_Click(object sender, EventArgs e)
        {
            SaveProgressToDatabase();
            NavigationManager.GoBack(this);
        }

        private void HashTableVisualizer_Load(object sender, EventArgs e)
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