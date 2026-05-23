using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using DSAFinalProject.BL;
using DSAFinalProject.DataStructures;
using DSAFinalProject.DL;

namespace DSAFinalProject.UI
{
    public partial class LinkedListVisualizer : Form
    {
        private CustomLinkedList<int> linkedList;
        private bool isListCreated = false;
        private int userId;
        private int dsId = 2;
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

        private string lastOperationPerformed = "";
        private string lastOperationResult = "";
        private Color lastResultColor = Color.Black;

        private Stack<OperationState> undoStack = new Stack<OperationState>();
        private Stack<OperationState> redoStack = new Stack<OperationState>();

        private class OperationState
        {
            public int[] ListData { get; set; }
            public string OperationType { get; set; }
            public string OperationResult { get; set; }
            public Color ResultColor { get; set; }
            public int CompletedOperations { get; set; }
            public HashSet<string> CompletedOperationTypes { get; set; }
        }

        public LinkedListVisualizer()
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
                      "Delete Head: O(1) | Delete Tail: O(n)\n" +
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
            btnAttemptTest.Click += btnAttemptTest_Click;

            
            infoPanel.Controls.Add(lblProgress);
            infoPanel.Controls.Add(progressBar);
            infoPanel.Controls.Add(lblComplexity);
            infoPanel.Controls.Add(btnAttemptTest);

            
            this.Controls.Remove(panelRight);
            this.Controls.Add(visualizationContainer);
            this.Controls.Add(infoPanel);

            
            if (LoggedInUser.CurrentUser != null)
            {
                labelUserName.Text = LoggedInUser.CurrentUser.Username;
            }

            
            this.Height = 650;
        }

        private void SetupEventHandlers()
        {
            btnCreateList.Click += btnCreateList_Click;
            btnInsertHead.Click += btnInsertHead_Click;
            btnInsertTail.Click += btnInsertTail_Click;
            btnInsertAtPosition.Click += btnInsertAtPosition_Click;
            btnDeleteHead.Click += btnDeleteHead_Click;
            btnDeleteTail.Click += btnDeleteTail_Click;
            btnDeleteAtPosition.Click += btnDeleteAtPosition_Click;
            btnSearchNode.Click += btnSearchNode_Click;
            btnFindMin.Click += btnFindMin_Click;
            btnFindMax.Click += btnFindMax_Click;
            btnSortAsc.Click += btnSortAsc_Click;
            btnSortDesc.Click += btnSortDesc_Click;
            btnReverseList.Click += btnReverseList_Click;
            btnCountNodes.Click += btnCountNodes_Click;
            btnClearList.Click += btnClearList_Click;
            btnFindMiddle.Click += btnFindMiddle_Click;
            btnDetectCycle.Click += btnDetectCycle_Click;
            btnRemoveDuplicates.Click += btnRemoveDuplicates_Click;
            btnUndo.Click += btnUndo_Click;
            btnRedo.Click += btnRedo_Click;

            this.FormClosing += LinkedListVisualizer_FormClosing;
            this.Load += LinkedListVisualizer_Load;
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
                            if (!completedOperationTypes.Contains(normalizedType))
                            {
                                completedOperationTypes.Add(normalizedType);
                            }
                        }

                        Console.WriteLine($"Loaded {completedOperationTypes.Count} operation types:");
                        foreach (var op in completedOperationTypes)
                        {
                            Console.WriteLine($"  - {op}");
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
            lastResultColor = Color.Black;

            if (lblOperationResult != null)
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

                int[] currentState = null;
                if (linkedList != null && linkedList.Count > 0)
                {
                    currentState = linkedList.ToArray();
                }
                else
                {
                    currentState = new int[0];
                }

                var state = new OperationState
                {
                    ListData = currentState,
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
                Console.WriteLine($"Error saving state: {ex.Message}");
            }
        }

        private void SaveStateAfterOperation(string operationType, string operationResult, Color resultColor)
        {
            try
            {
                // Update last operation info
                lastOperationPerformed = operationType;
                lastOperationResult = operationResult;
                lastResultColor = resultColor;

                // Save to operation history database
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
                if (linkedList != null && linkedList.Count > 0)
                {
                    currentState = linkedList.ToArray();
                }
                else
                {
                    currentState = new int[0];
                }

                var previousState = new
                {
                    ListState = currentState,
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
                    EntityType = "LinkedList",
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
                if (linkedList != null && linkedList.Count > 0)
                {
                    currentState = linkedList.ToArray();
                }
                else
                {
                    currentState = new int[0];
                }

                var state = new OperationState
                {
                    ListData = currentState,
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
                if (linkedList != null && linkedList.Count > 0)
                {
                    currentState = linkedList.ToArray();
                }
                else
                {
                    currentState = new int[0];
                }

                var state = new OperationState
                {
                    ListData = currentState,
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
                
                if (state.ListData != null && state.ListData.Length > 0)
                {
                    linkedList = new CustomLinkedList<int>();
                    foreach (int value in state.ListData)
                    {
                        linkedList.AddLast(value);
                    }
                    isListCreated = true;
                }
                else
                {
                    linkedList = null;
                    isListCreated = false;
                }

                
                completedOperations = state.CompletedOperations;
                completedOperationTypes = state.CompletedOperationTypes ?? new HashSet<string>();
                progressPercentage = (completedOperations / (float)totalOperations) * 100;

                
                lastOperationPerformed = state.OperationType;
                lastOperationResult = state.OperationResult;
                lastResultColor = state.ResultColor;

              
                if (!string.IsNullOrEmpty(state.OperationResult))
                {
                    DisplayOperationResult(state.OperationResult, state.ResultColor);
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

            if (operationType.StartsWith("Insert at Position"))
                return "Insert at Position";
            else if (operationType.StartsWith("Delete at Position"))
                return "Delete at Position";
            else if (operationType.StartsWith("Search for value"))
                return "Search Node";
            else if (operationType.Contains("Head"))
                return operationType.Contains("Insert") ? "Insert at Head" : "Delete Head";
            else if (operationType.Contains("Tail"))
                return operationType.Contains("Insert") ? "Insert at Tail" : "Delete Tail";
            else if (operationType.Contains("Linked List") && operationType.Contains("Create"))
                return "Create Linked List";
            else if (operationType.Contains("Sort"))
                return operationType.Contains("Ascending") ? "Sort Ascending" : "Sort Descending";
            else if (operationType.Contains("Reverse"))
                return "Reverse List";
            else if (operationType.Contains("Count"))
                return "Count Nodes";
            else if (operationType.Contains("Clear"))
                return "Clear List";
            else if (operationType.Contains("Middle"))
                return "Find Middle";
            else if (operationType.Contains("Cycle"))
                return "Detect Cycle";
            else if (operationType.Contains("Duplicate"))
                return "Remove Duplicates";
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
            if (linkedList == null || linkedList.Count == 0)
            {
                drawingPanel.Size = new Size(800, 400);
                return;
            }

            int dataWidth = 50;
            int pointerWidth = 30;
            int totalNodeWidth = dataWidth + pointerWidth + 2;
            int nodeHeight = 60;
            int spacing = 30;
            int nodesPerRow = 6;

            int rows = (int)Math.Ceiling((double)linkedList.Count / nodesPerRow);
            int requiredWidth = nodesPerRow * (totalNodeWidth + spacing) + 100;
            int requiredHeight = rows * (nodeHeight + spacing + 25) + 200;

            drawingPanel.Size = new Size(
                Math.Max(requiredWidth, visualizationContainer.ClientSize.Width),
                Math.Max(requiredHeight, visualizationContainer.ClientSize.Height)
            );
        }

        
        private void btnCreateList_Click(object sender, EventArgs e)
        {
            int listSize = (int)numericListSize.Value;

            if (listSize <= 0)
            {
                DisplayOperationResult("List size must be greater than 0!", Color.Red);
                return;
            }

            
            SaveStateBeforeOperation("Create Linked List");

            
            ClearOperationResult();

            linkedList = new CustomLinkedList<int>();
            isListCreated = true;

            Random rand = new Random();
            for (int i = 0; i < listSize; i++)
            {
                linkedList.AddLast(rand.Next(1, 100));
            }

            string resultText = $"Linked list created with {listSize} random elements";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            
            SaveStateAfterOperation("Create Linked List", resultText, resultColor);
            lastOperationPerformed = "Create Linked List";

            IncrementProgress("Create Linked List");
        }

        private void btnInsertHead_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
                return;
            }

            int value = (int)numericNodeValue.Value;

        
            SaveStateBeforeOperation("Insert at Head");

            
            ClearOperationResult();

            linkedList.AddFirst(value);

            string resultText = $"Inserted {value} at head";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            
            SaveStateAfterOperation("Insert at Head", resultText, resultColor);
            lastOperationPerformed = "Insert at Head";

            IncrementProgress("Insert at Head");
        }

        private void btnInsertTail_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
                return;
            }

            int value = (int)numericNodeValue.Value;

            
            SaveStateBeforeOperation("Insert at Tail");

            
            ClearOperationResult();

            linkedList.AddLast(value);

            string resultText = $"Inserted {value} at tail";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

           
            SaveStateAfterOperation("Insert at Tail", resultText, resultColor);
            lastOperationPerformed = "Insert at Tail";

            IncrementProgress("Insert at Tail");
        }

        private void btnInsertAtPosition_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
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

            linkedList.Insert(position, value);

            string resultText = $"Inserted {value} at position {position}";
            Color resultColor = Color.Green;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation(operationType, resultText, resultColor);
            lastOperationPerformed = operationType;

            IncrementProgress(operationType);
        }

        private void btnDeleteHead_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
                return;
            }

            if (linkedList.IsEmpty)
            {
                DisplayOperationResult("Linked list is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Delete Head");

            ClearOperationResult();

            int removedValue = linkedList.RemoveFirst();

            string resultText = $"Deleted {removedValue} from head";
            Color resultColor = Color.Red;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Delete Head", resultText, resultColor);
            lastOperationPerformed = "Delete Head";

            IncrementProgress("Delete Head");
        }

        private void btnDeleteTail_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
                return;
            }

            if (linkedList.IsEmpty)
            {
                DisplayOperationResult("Linked list is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Delete Tail");

            ClearOperationResult();

            int removedValue = linkedList.RemoveLast();

            string resultText = $"Deleted {removedValue} from tail";
            Color resultColor = Color.Red;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Delete Tail", resultText, resultColor);
            lastOperationPerformed = "Delete Tail";

            IncrementProgress("Delete Tail");
        }

        private void btnDeleteAtPosition_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
                return;
            }

            if (linkedList.IsEmpty)
            {
                DisplayOperationResult("Linked list is empty!", Color.Red);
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

            int removedValue = linkedList.RemoveAt(position);

            string resultText = $"Deleted {removedValue} from position {position}";
            Color resultColor = Color.Red;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation(operationType, resultText, resultColor);
            lastOperationPerformed = operationType;

            IncrementProgress(operationType);
        }

        private void btnSearchNode_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
                return;
            }

            if (linkedList.IsEmpty)
            {
                DisplayOperationResult("Linked list is empty!", Color.Red);
                return;
            }

            int value = (int)numericSearchValue.Value;

            string operationType = $"Search for value {value}";

            SaveStateBeforeOperation(operationType);

            ClearOperationResult();

            int position = -1;
            var current = linkedList.Head;
            int index = 0;
            while (current != null)
            {
                if (current.Data.Equals(value))
                {
                    position = index;
                    break;
                }
                current = current.Next;
                index++;
            }

            string resultText = "";
            Color resultColor = Color.Black;

            if (position != -1)
            {
                resultText = $"Found {value} at position {position}";
                resultColor = Color.Green;
            }
            else
            {
                resultText = $"{value} not found in linked list";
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
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
                return;
            }

            if (linkedList.IsEmpty)
            {
                DisplayOperationResult("Linked list is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Find Minimum");

            ClearOperationResult();

            int min = int.MaxValue;
            int minPosition = -1;

            var current = linkedList.Head;
            int index = 0;
            while (current != null)
            {
                if (current.Data < min)
                {
                    min = current.Data;
                    minPosition = index;
                }
                current = current.Next;
                index++;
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

        private void btnFindMax_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
                return;
            }

            if (linkedList.IsEmpty)
            {
                DisplayOperationResult("Linked list is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Find Maximum");

            ClearOperationResult();

            int max = int.MinValue;
            int maxPosition = -1;

            var current = linkedList.Head;
            int index = 0;
            while (current != null)
            {
                if (current.Data > max)
                {
                    max = current.Data;
                    maxPosition = index;
                }
                current = current.Next;
                index++;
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

        private void btnSortAsc_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
                return;
            }

            if (linkedList.Count < 2)
            {
                DisplayOperationResult("Linked list needs at least 2 elements!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Sort Ascending");

            ClearOperationResult();

            int[] tempArray = linkedList.ToArray();

            bool swapped;
            do
            {
                swapped = false;
                for (int i = 0; i < tempArray.Length - 1; i++)
                {
                    if (tempArray[i] > tempArray[i + 1])
                    {
                        int temp = tempArray[i];
                        tempArray[i] = tempArray[i + 1];
                        tempArray[i + 1] = temp;
                        swapped = true;
                    }
                }
            } while (swapped);

            linkedList.Clear();
            foreach (int value in tempArray)
            {
                linkedList.AddLast(value);
            }

            string resultText = "Linked list sorted in ascending order";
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

        private void btnSortDesc_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
                return;
            }

            if (linkedList.Count < 2)
            {
                DisplayOperationResult("Linked list needs at least 2 elements!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Sort Descending");

            ClearOperationResult();

            int[] tempArray = linkedList.ToArray();

            bool swapped;
            do
            {
                swapped = false;
                for (int i = 0; i < tempArray.Length - 1; i++)
                {
                    if (tempArray[i] < tempArray[i + 1])
                    {
                        int temp = tempArray[i];
                        tempArray[i] = tempArray[i + 1];
                        tempArray[i + 1] = temp;
                        swapped = true;
                    }
                }
            } while (swapped);

            linkedList.Clear();
            foreach (int value in tempArray)
            {
                linkedList.AddLast(value);
            }

            string resultText = "Linked list sorted in descending order";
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

        private void btnReverseList_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
                return;
            }

            if (linkedList.Count < 2)
            {
                DisplayOperationResult("Linked list needs at least 2 elements!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Reverse List");

            ClearOperationResult();

            linkedList.Reverse();

            string resultText = "Linked list has been reversed";
            Color resultColor = Color.DarkGreen;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Reverse List", resultText, resultColor);
            lastOperationPerformed = "Reverse List";

            if (!completedOperationTypes.Contains("Reverse List"))
            {
                IncrementProgress("Reverse List");
            }

            UpdateUI();
        }

        private void btnCountNodes_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Count Nodes");

            ClearOperationResult();

            string resultText = $"Linked list has {linkedList.Count} nodes";
            Color resultColor = Color.Blue;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Count Nodes", resultText, resultColor);
            lastOperationPerformed = "Count Nodes";

            if (!completedOperationTypes.Contains("Count Nodes"))
            {
                IncrementProgress("Count Nodes");
            }
        }

        private void btnClearList_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Clear List");

            ClearOperationResult();

            linkedList.Clear();

            string resultText = "Linked list cleared";
            Color resultColor = Color.Orange;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Clear List", resultText, resultColor);
            lastOperationPerformed = "Clear List";

            if (!completedOperationTypes.Contains("Clear List"))
            {
                IncrementProgress("Clear List");
            }

            UpdateUI();
        }

        private void btnFindMiddle_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
                return;
            }

            if (linkedList.IsEmpty)
            {
                DisplayOperationResult("Linked list is empty!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Find Middle");

            ClearOperationResult();

            int middleValue = linkedList.FindMiddle();

            string resultText = $"Middle value is {middleValue}";
            Color resultColor = Color.Blue;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Find Middle", resultText, resultColor);
            lastOperationPerformed = "Find Middle";

            if (!completedOperationTypes.Contains("Find Middle"))
            {
                IncrementProgress("Find Middle");
            }
        }

        private void btnDetectCycle_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Detect Cycle");

            ClearOperationResult();

            bool hasCycle = false; 

            string resultText = $"Cycle detected: {hasCycle}";
            Color resultColor = Color.Blue;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Detect Cycle", resultText, resultColor);
            lastOperationPerformed = "Detect Cycle";

            if (!completedOperationTypes.Contains("Detect Cycle"))
            {
                IncrementProgress("Detect Cycle");
            }
        }

        private void btnRemoveDuplicates_Click(object sender, EventArgs e)
        {
            if (!isListCreated)
            {
                DisplayOperationResult("Please create a linked list first!", Color.Red);
                return;
            }

            if (linkedList.Count < 2)
            {
                DisplayOperationResult("Linked list needs at least 2 elements!", Color.Red);
                return;
            }

            SaveStateBeforeOperation("Remove Duplicates");

            ClearOperationResult();

            HashSet<int> uniqueValues = new HashSet<int>();
            CustomLinkedList<int> newList = new CustomLinkedList<int>();

            var current = linkedList.Head;
            while (current != null)
            {
                if (!uniqueValues.Contains(current.Data))
                {
                    uniqueValues.Add(current.Data);
                    newList.AddLast(current.Data);
                }
                current = current.Next;
            }

            linkedList = newList;

            string resultText = $"Removed duplicates. New count: {linkedList.Count}";
            Color resultColor = Color.DarkGreen;

            DisplayOperationResult(resultText, resultColor);

            SaveStateAfterOperation("Remove Duplicates", resultText, resultColor);
            lastOperationPerformed = "Remove Duplicates";

            if (!completedOperationTypes.Contains("Remove Duplicates"))
            {
                IncrementProgress("Remove Duplicates");
            }

            UpdateUI();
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
            g.ResetTransform();
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(240, 245, 249));

            g.DrawString("Linked List Visualization",
                        new Font("Segoe UI", 20, FontStyle.Bold),
                        new SolidBrush(Color.FromArgb(8, 51, 53)), 20, 20);

            if (linkedList == null || linkedList.IsEmpty)
            {
                g.DrawString(isListCreated ?
                           "Linked list is empty. Use operations to add nodes." :
                           "Click 'Create Linked List' to start.",
                           new Font("Segoe UI", 12),
                           Brushes.Gray, 20, 100);
                return;
            }

            int[] array = linkedList.ToArray();

            int dataWidth = 50;
            int pointerWidth = 30;
            int totalNodeWidth = dataWidth + pointerWidth + 2;
            int nodeHeight = 60;
            int spacing = 30;
            int nodesPerRow = 6;

            int rows = (int)Math.Ceiling((double)array.Length / nodesPerRow);
            int startX = 20;
            int startY = 100;

            if (lblOperationResult != null && lblOperationResult.Visible && !string.IsNullOrEmpty(lblOperationResult.Text))
            {
                startY += 40;
            }

            Rectangle[] nodeRects = new Rectangle[array.Length];
            Point[] arrowStartPoints = new Point[array.Length];
            Point[] arrowEndPoints = new Point[array.Length];

            for (int i = 0; i < array.Length; i++)
            {
                int row = i / nodesPerRow;
                int col = i % nodesPerRow;

                int x = startX + col * (totalNodeWidth + spacing);
                int y = startY + row * (nodeHeight + spacing + 25);

                nodeRects[i] = new Rectangle(x, y, totalNodeWidth, nodeHeight);
                arrowStartPoints[i] = new Point(x + dataWidth + pointerWidth, y + nodeHeight / 2);

                if (i < array.Length - 1)
                {
                    int nextRow = (i + 1) / nodesPerRow;
                    int nextCol = (i + 1) % nodesPerRow;
                    int nextX = startX + nextCol * (totalNodeWidth + spacing);
                    int nextY = startY + nextRow * (nodeHeight + spacing + 25);
                    arrowEndPoints[i] = new Point(nextX, nextY + nodeHeight / 2);
                }

                DrawListNode(g, x, y, dataWidth, pointerWidth, nodeHeight, array[i], i, array.Length);
            }

            for (int i = 0; i < array.Length - 1; i++)
            {
                Point startPoint = arrowStartPoints[i];
                Point endPoint = arrowEndPoints[i];

                int currentRow = i / nodesPerRow;
                int nextRow = (i + 1) / nodesPerRow;

                if (currentRow == nextRow)
                {
                    DrawStraightHorizontalArrow(g, startPoint.X, startPoint.Y, endPoint.X, endPoint.Y);
                }
                else
                {
                    DrawWrappedArrow(g, startPoint.X, startPoint.Y, endPoint.X, endPoint.Y,
                                   nodeRects[i].Bottom, nodeRects[i + 1].Top, totalNodeWidth);
                }
            }

            if (array.Length > 0)
            {
                Rectangle lastRect = nodeRects[array.Length - 1];
                int nullX = lastRect.X + dataWidth + pointerWidth + 10;
                int nullY = lastRect.Y + nodeHeight / 2;
                DrawNullPointer(g, nullX, nullY);
            }

            if (array.Length > 0)
            {
                Rectangle firstRect = nodeRects[0];
                DrawHeadLabel(g, firstRect.X + totalNodeWidth / 2, firstRect.Y - 20);
            }

            if (array.Length > 0)
            {
                Rectangle lastRect = nodeRects[array.Length - 1];
                DrawTailLabel(g, lastRect.X + totalNodeWidth / 2, lastRect.Bottom + 5);
            }

            int bottomY = startY + rows * (nodeHeight + spacing + 25) - 8;

            g.DrawString($"Nodes: {linkedList.Count} | Head: {array[0]} | Tail: {array[array.Length - 1]}",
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

        private void DrawListNode(Graphics g, int x, int y, int dataWidth, int pointerWidth, int height, int value, int index, int totalNodes)
        {
            int totalWidth = dataWidth + pointerWidth;

            g.DrawRectangle(Pens.Black, x, y, totalWidth, height);
            g.DrawLine(Pens.Black, x + dataWidth, y, x + dataWidth, y + height);

            using (var dataBrush = new SolidBrush(Color.LightBlue))
            {
                g.FillRectangle(dataBrush, x + 1, y + 1, dataWidth - 1, height - 1);
            }

            using (var pointerBrush = new SolidBrush(Color.LightGreen))
            {
                g.FillRectangle(pointerBrush, x + dataWidth + 1, y + 1, pointerWidth - 1, height - 1);
            }

            g.DrawString($"[{index}]",
                       new Font("Segoe UI", 8, FontStyle.Bold),
                       Brushes.DarkSlateGray, x + totalWidth / 2 - 12, y - 15);

            string valueStr = value.ToString();
            SizeF textSize = g.MeasureString(valueStr, new Font("Segoe UI", 11, FontStyle.Bold));
            g.DrawString(valueStr,
                       new Font("Segoe UI", 11, FontStyle.Bold),
                       Brushes.Black,
                       x + (dataWidth - textSize.Width) / 2,
                       y + (height - textSize.Height) / 2 - 3);

            g.DrawString("Data",
                       new Font("Segoe UI", 7, FontStyle.Italic),
                       Brushes.DarkGray,
                       x + (dataWidth - 20) / 2,
                       y + height - 15);

            g.DrawString("Next",
                       new Font("Segoe UI", 7, FontStyle.Italic),
                       Brushes.DarkGray,
                       x + dataWidth + (pointerWidth - 20) / 2,
                       y + height - 15);

            if (index != totalNodes - 1)
            {
                g.DrawString("→",
                           new Font("Segoe UI", 12, FontStyle.Bold),
                           Brushes.DarkBlue,
                           x + dataWidth + (pointerWidth - 12) / 2,
                           y + (height - 15) / 2);
            }
            else
            {
                g.DrawString("NULL",
                           new Font("Segoe UI", 7, FontStyle.Bold),
                           Brushes.DarkRed,
                           x + dataWidth + (pointerWidth - 25) / 2,
                           y + (height - 10) / 2);
            }
        }

        private void DrawStraightHorizontalArrow(Graphics g, int startX, int startY, int endX, int endY)
        {
            using (Pen arrowPen = new Pen(Color.Black, 2))
            {
                g.DrawLine(arrowPen, startX, startY, endX, endY);
                DrawArrowHead(g, endX, endY, 180);
            }
        }

        private void DrawWrappedArrow(
            Graphics g,
            int startX,
            int startY,
            int endX,
            int endY,
            int startBottom,
            int endTop,
            int nodeWidth)
        {
            using (Pen arrowPen = new Pen(Color.Black, 2))
            {
                int rightX = startX + 15;
                int rightY = startY;
                int downX = rightX;
                int downY = startBottom + 30;
                int leftX = endX - 15;
                int leftY = downY;
                int downAgainX = leftX;
                int downAgainY = endY;
                int finalX = endX - 2;
                int finalY = endY;

                g.DrawLine(arrowPen, startX, startY, rightX, rightY);
                g.DrawLine(arrowPen, rightX, rightY, downX, downY);
                g.DrawLine(arrowPen, downX, downY, leftX, leftY);
                g.DrawLine(arrowPen, leftX, leftY, downAgainX, downAgainY);
                g.DrawLine(arrowPen, downAgainX, downAgainY, finalX, finalY);

                DrawArrowHead(g, finalX, finalY, 180);
            }
        }

        private void DrawArrowHead(Graphics g, int x, int y, float degrees)
        {
            float angle = degrees * (float)Math.PI / 180f;
            PointF[] arrowHead = new PointF[3];

            arrowHead[0] = new PointF(x, y);
            arrowHead[1] = new PointF(
                x + 8 * (float)Math.Cos(angle + Math.PI / 6),
                y + 8 * (float)Math.Sin(angle + Math.PI / 6));
            arrowHead[2] = new PointF(
                x + 8 * (float)Math.Cos(angle - Math.PI / 6),
                y + 8 * (float)Math.Sin(angle - Math.PI / 6));

            g.FillPolygon(Brushes.Black, arrowHead);
        }

        private void DrawHeadLabel(Graphics g, int x, int y)
        {
            using (var headFont = new Font("Segoe UI", 10, FontStyle.Bold))
            {
                string headText = "HEAD";
                SizeF textSize = g.MeasureString(headText, headFont);
                g.DrawString(headText, headFont, Brushes.Red,
                            x - textSize.Width / 2, y - 10);
            }
        }

        private void DrawTailLabel(Graphics g, int x, int y)
        {
            using (var tailFont = new Font("Segoe UI", 10, FontStyle.Bold))
            {
                string tailText = "TAIL";
                SizeF textSize = g.MeasureString(tailText, tailFont);
                g.DrawString(tailText, tailFont, Brushes.Red,
                            x - textSize.Width / 2, y);
            }
        }

        private void DrawNullPointer(Graphics g, int x, int y)
        {
            using (var nullFont = new Font("Segoe UI", 10, FontStyle.Bold))
            {
                string nullText = "NULL";
                SizeF textSize = g.MeasureString(nullText, nullFont);
                g.DrawString(nullText, nullFont, Brushes.DarkRed, x, y - textSize.Height / 2);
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

        private void LinkedListVisualizer_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveProgressToDatabase();
        }

        private void labelBackButton_Click(object sender, EventArgs e)
        {
            SaveProgressToDatabase();
            NavigationManager.GoBack(this);
        }

        private void LinkedListVisualizer_Load(object sender, EventArgs e)
        {
            labelUserName.Text = LoggedInUser.CurrentUser.Username;
            userId = LoggedInUser.CurrentUser.UserID;
            UpdateUI();
        }

        
    }
}