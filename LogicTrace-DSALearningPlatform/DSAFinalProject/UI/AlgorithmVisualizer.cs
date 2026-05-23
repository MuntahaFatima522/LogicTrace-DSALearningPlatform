using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DSAFinalProject.BL;
using DSAFinalProject.DL;
using DSAFinalProject.DataStructures;

namespace DSAFinalProject.UI
{
    public partial class Algorithm_Visualizer : Form
    {
       
        private const int ARRAY_SIZE = 8;
        private const int TOTAL_ALGORITHMS = 5;
        private const int DEFAULT_DELAY_MS = 1500;
        private const int MIN_VALUE = 1;
        private const int MAX_VALUE = 100;

        private int[] array = null;
        private int[] originalArray = null;
        private int[] currentArray = null;
        private bool isArrayGenerated = false;
        private int userId;
        private int dsId = 12;
        private UserProgressCRUD progressCRUD;
        private DataStructureCRUD dataStructureCRUD;
        private OperationHistoryCRUD operationHistory;
        private CustomArray<int> customArray;

        
        private int completedAlgorithms = 0;
        private float progressPercentage = 0;
        private HashSet<string> completedAlgorithmTypes = new HashSet<string>();
        private string currentAlgorithm = "";
        private int stepCounter = 0;
        private int comparisons = 0;
        private int swaps = 0;
        private int targetValue = 0;
        private string currentStepDescription = "";

        private CancellationTokenSource animationTokenSource = null;
        private bool isPaused = false;
        private bool isAnimating = false;
        private int animationDelay = DEFAULT_DELAY_MS;
        private object animationLock = new object();
        private Task currentAnimationTask = null;

 
        private Panel drawingPanel;
        private Panel visualizationContainer;
        private ProgressBar progressBar;
        private Label lblProgress;
        private Label lblComplexity;
        private Button btnAttemptTest;
        private Panel infoPanel;
        private Label lblAlgorithmInfo;
        private Label lblTargetValue;
        private Label lblVisualizationStep;

        private Color defaultColor = Color.FromArgb(173, 216, 230);
        private Color compareColor = Color.Yellow;
        private Color swapColor = Color.Red;
        private Color foundColor = Color.Green;
        private Color sortedColor = Color.FromArgb(144, 238, 144);
        private Color currentColor = Color.Orange;
        private Color pivotColor = Color.Purple;
        private Color searchAreaColor = Color.LightGray;
        private Color keyColor = Color.Magenta;

        private List<AnimationStep> animationSteps = new List<AnimationStep>();
        private int currentStepIndex = -1;
        private bool[] sortedIndices = new bool[ARRAY_SIZE];
        private int currentIndex = -1;
        private int comparedIndex = -1;
        private int minIndex = -1;
        private int keyIndex = -1;
        private int leftIndex = -1;
        private int rightIndex = -1;
        private int midIndex = -1;

        private class AnimationStep
        {
            public string Description { get; set; }
            public string DetailedDescription { get; set; }
            public int[] ArrayState { get; set; }
            public int Comparisons { get; set; }
            public int Swaps { get; set; }
            public int StepNumber { get; set; }
            public int CurrentIndex { get; set; } = -1;
            public int ComparedIndex { get; set; } = -1;
            public int MinIndex { get; set; } = -1;
            public int KeyIndex { get; set; } = -1;
            public int LeftIndex { get; set; } = -1;
            public int RightIndex { get; set; } = -1;
            public int MidIndex { get; set; } = -1;
            public bool[] SortedIndices { get; set; }
        }

        private bool isOperationInProgress = false;

        public Algorithm_Visualizer()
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
                Size = new Size(850, 500),
                BackColor = Color.FromArgb(240, 245, 249),
                BorderStyle = BorderStyle.FixedSingle
            };
            drawingPanel.Paint += DrawingPanel_Paint;

            visualizationContainer = new Panel
            {
                Location = new Point(291, 37),
                Size = new Size(792, 425),
                BackColor = Color.FromArgb(240, 245, 249),
                AutoScroll = false,
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            visualizationContainer.Controls.Add(drawingPanel);

            infoPanel = new Panel
            {
                Location = new Point(291, 460),
                Size = new Size(792, 150),
                BackColor = Color.FromArgb(240, 245, 249),
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            lblProgress = new Label
            {
                Location = new Point(20, 5),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Text = "Progress: 0/5 (0%)",
                ForeColor = Color.DarkBlue
            };

            progressBar = new ProgressBar
            {
                Location = new Point(20, 35),
                Size = new Size(300, 25),
                Minimum = 0,
                Maximum = TOTAL_ALGORITHMS,
                Value = 0
            };

            lblComplexity = new Label
            {
                Location = new Point(400, 15),
                Size = new Size(320, 100),
                Font = new Font("Segoe UI", 9),
                Text = "Time Complexities:\n" +
                      "Linear Search: O(n)\n" +
                      "Binary Search: O(log n)\n" +
                      "Bubble Sort: O(n²)\n" +
                      "Insertion Sort: O(n²)\n" +
                      "Selection Sort: O(n²)",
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

            lblAlgorithmInfo = new Label
            {
                Location = new Point(20, 70),
                Size = new Size(300, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Text = "Current Algorithm: None",
                ForeColor = Color.DarkBlue,
                BackColor = Color.Transparent
            };
            drawingPanel.Controls.Add(lblAlgorithmInfo);

            lblVisualizationStep = new Label
            {
                Location = new Point(20, 100),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Text = "Step information will appear here",
                ForeColor = Color.DarkSlateGray,
                BackColor = Color.FromArgb(225, 235, 245),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(3),
                TextAlign = ContentAlignment.MiddleLeft
            };
            drawingPanel.Controls.Add(lblVisualizationStep);

           
            lblTargetValue = new Label
            {
                Location = new Point(20, 135),
                Size = new Size(300, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Text = "Searching for: None",
                ForeColor = Color.DarkRed,
                BackColor = Color.Transparent,
                Visible = false
            };
            drawingPanel.Controls.Add(lblTargetValue);

            this.Controls.Remove(panelRight);
            this.Controls.Add(visualizationContainer);
            this.Controls.Add(infoPanel);

            this.Width = 1100;
            this.Height = 650;

            btnGenerateArray.Click += BtnGenerateArray_Click;
            btnLinearSearch.Click += BtnLinearSearch_Click;
            btnBinarySearch.Click += BtnBinarySearch_Click;
            btnBubbleSort.Click += BtnBubbleSort_Click;
            btnInsertionSort.Click += BtnInsertionSort_Click;
            btnSelectionSort.Click += BtnSelectionSort_Click;
            btnPause.Click += BtnPause_Click;
            btnRestart.Click += BtnRestart_Click;
            label6.Click += Label6_Click;

            btnPause.Enabled = false;
            btnRestart.Enabled = false;
        }

        private void InitializeDataStructures()
        {
            array = null;
            originalArray = null;
            currentArray = null;
            progressCRUD = new UserProgressCRUD();
            dataStructureCRUD = new DataStructureCRUD();
            operationHistory = new OperationHistoryCRUD();
            customArray = new CustomArray<int>(ARRAY_SIZE);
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
                    ShowStatusMessage("User not logged in!", Color.Red);
                    return;
                }

                var progress = progressCRUD.GetProgressForDataStructure(userId, dsId);
                if (progress != null && progress.CompletedOperations > 0)
                {
                    completedAlgorithms = Math.Min(progress.CompletedOperations, TOTAL_ALGORITHMS);
                    progressPercentage = progress.ProgressPercentage;

                    var completedOps = operationHistory.GetCompletedOperationsForUser(userId, dsId);
                    if (completedOps != null && completedOps.Count > 0)
                    {
                        completedAlgorithmTypes.Clear();
                        foreach (var op in completedOps)
                        {
                            string normalizedType = NormalizeAlgorithmType(op);
                            if (!completedAlgorithmTypes.Contains(normalizedType))
                            {
                                completedAlgorithmTypes.Add(normalizedType);
                            }
                        }
                    }
                    else
                    {
                        completedAlgorithmTypes.Clear();
                    }

                    completedAlgorithms = completedAlgorithmTypes.Count;
                    progressPercentage = (completedAlgorithms / (float)TOTAL_ALGORITHMS) * 100;

                    label2.Text = $"{completedAlgorithms}/{TOTAL_ALGORITHMS}";
                    lblProgress.Text = $"Progress: {completedAlgorithms}/{TOTAL_ALGORITHMS} ({progressPercentage:F1}%)";
                    progressBar.Value = completedAlgorithms;
                }
                else
                {
                    completedAlgorithms = 0;
                    progressPercentage = 0;
                    completedAlgorithmTypes.Clear();

                    label2.Text = $"0/{TOTAL_ALGORITHMS}";
                    lblProgress.Text = $"Progress: 0/{TOTAL_ALGORITHMS} (0%)";
                    progressBar.Value = 0;
                }
            }
            catch (Exception ex)
            {
                ShowStatusMessage($"Error loading progress: {ex.Message}", Color.Red);
                completedAlgorithms = 0;
                progressPercentage = 0;
                completedAlgorithmTypes.Clear();

                label2.Text = $"0/{TOTAL_ALGORITHMS}";
                lblProgress.Text = $"Progress: 0/{TOTAL_ALGORITHMS} (0%)";
                progressBar.Value = 0;
            }
        }

        private string NormalizeAlgorithmType(string operationType)
        {
            if (string.IsNullOrEmpty(operationType))
                return operationType;

            if (operationType.Contains("Linear Search"))
                return "Linear Search";
            else if (operationType.Contains("Binary Search"))
                return "Binary Search";
            else if (operationType.Contains("Bubble Sort"))
                return "Bubble Sort";
            else if (operationType.Contains("Insertion Sort"))
                return "Insertion Sort";
            else if (operationType.Contains("Selection Sort"))
                return "Selection Sort";
            else
                return operationType;
        }

        private bool IsCoreAlgorithm(string algorithmType)
        {
            return algorithmType == "Linear Search" ||
                   algorithmType == "Binary Search" ||
                   algorithmType == "Bubble Sort" ||
                   algorithmType == "Insertion Sort" ||
                   algorithmType == "Selection Sort";
        }

        private void BtnGenerateArray_Click(object sender, EventArgs e)
        {
            CancelCurrentAnimation();
            ResetAnimationState();

            array = new int[ARRAY_SIZE];
            Random rand = new Random();
            for (int i = 0; i < ARRAY_SIZE; i++)
            {
                array[i] = rand.Next(MIN_VALUE, MAX_VALUE);
            }

            originalArray = (int[])array.Clone();
            currentArray = (int[])array.Clone();
            isArrayGenerated = true;
            sortedIndices = new bool[ARRAY_SIZE];
            animationSteps.Clear();
            currentStepIndex = -1;

            customArray = new CustomArray<int>(ARRAY_SIZE);
            foreach (int value in array)
            {
                customArray.Add(value);
            }

            animationSteps.Add(new AnimationStep
            {
                Description = "Array generated",
                DetailedDescription = $"Random array of size {ARRAY_SIZE} has been generated with values between {MIN_VALUE} and {MAX_VALUE}",
                ArrayState = (int[])array.Clone(),
                Comparisons = 0,
                Swaps = 0,
                StepNumber = 0,
                SortedIndices = new bool[ARRAY_SIZE]
            });

            currentAlgorithm = "";
            stepCounter = 0;
            comparisons = 0;
            swaps = 0;
            currentStepDescription = "";
            lblTargetValue.Visible = false;
            lblAlgorithmInfo.Text = "Current Algorithm: None";
            labelStepCount.Text = "0";

            UpdateStepDisplay(animationSteps[0]);

            ShowStatusMessage($"Generated random array of size {ARRAY_SIZE}", Color.Green);
            drawingPanel.Invalidate();
        }

        private void BtnLinearSearch_Click(object sender, EventArgs e)
        {
            if (!ValidateArray()) return;

            CancelCurrentAnimation();
            ResetAnimationState();
            isAnimating = false;

            currentAlgorithm = "Linear Search";
            lblAlgorithmInfo.Text = $"Current Algorithm: {currentAlgorithm}";
            lblTargetValue.Visible = true;

            Random rand = new Random();
            targetValue = array[rand.Next(array.Length)];
            lblTargetValue.Text = $"Searching for: {targetValue}";

            ShowStatusMessage($"Searching for value {targetValue} using Linear Search", Color.Blue);

            GenerateLinearSearchSteps();

            StartAnimation();

            isOperationInProgress = true;
        }

        private void GenerateLinearSearchSteps()
        {
            animationSteps.Clear();
            currentStepIndex = -1;
            stepCounter = 0;
            comparisons = 0;

            animationSteps.Add(new AnimationStep
            {
                Description = $"Starting Linear Search for value {targetValue}",
                DetailedDescription = $"We will search through each element one by one looking for value {targetValue}",
                ArrayState = (int[])array.Clone(),
                Comparisons = 0,
                Swaps = 0,
                StepNumber = 0,
                CurrentIndex = -1,
                SortedIndices = new bool[ARRAY_SIZE]
            });

            bool found = false;
            int foundIndex = -1;

            for (int i = 0; i < customArray.Count; i++)
            {
                stepCounter++;
                comparisons++;

                animationSteps.Add(new AnimationStep
                {
                    Description = $"Comparing array[{i}] = {customArray.Get(i)} with target {targetValue}",
                    DetailedDescription = $"Now comparing element at index {i} (value {customArray.Get(i)}) with target value {targetValue}",
                    ArrayState = (int[])array.Clone(),
                    Comparisons = comparisons,
                    Swaps = 0,
                    StepNumber = stepCounter,
                    CurrentIndex = i,
                    SortedIndices = new bool[ARRAY_SIZE]
                });

                if (customArray.Get(i) == targetValue)
                {
                    found = true;
                    foundIndex = i;
                    stepCounter++;

                    animationSteps.Add(new AnimationStep
                    {
                        Description = $"Found {targetValue} at index {foundIndex}!",
                        DetailedDescription = $"✓ MATCH FOUND! Element at index {foundIndex} equals target value {targetValue}",
                        ArrayState = (int[])array.Clone(),
                        Comparisons = comparisons,
                        Swaps = 0,
                        StepNumber = stepCounter,
                        CurrentIndex = i,
                        SortedIndices = new bool[ARRAY_SIZE]
                    });
                    break;
                }
            }

            if (!found)
            {
                stepCounter++;
                animationSteps.Add(new AnimationStep
                {
                    Description = $"Value {targetValue} not found in array",
                    DetailedDescription = $"✗ Search completed. Value {targetValue} was not found in the array",
                    ArrayState = (int[])array.Clone(),
                    Comparisons = comparisons,
                    Swaps = 0,
                    StepNumber = stepCounter,
                    CurrentIndex = -1,
                    SortedIndices = new bool[ARRAY_SIZE]
                });
            }
        }

        private void BtnBinarySearch_Click(object sender, EventArgs e)
        {
            if (!ValidateArray()) return;

            CancelCurrentAnimation();
            ResetAnimationState();
            isAnimating = false;

            currentAlgorithm = "Binary Search";
            lblAlgorithmInfo.Text = $"Current Algorithm: {currentAlgorithm}";
            lblTargetValue.Visible = true;

            int[] sortedArray = (int[])array.Clone();
            Array.Sort(sortedArray);
            currentArray = sortedArray;

            Random rand = new Random();
            targetValue = sortedArray[rand.Next(sortedArray.Length)];
            lblTargetValue.Text = $"Searching for: {targetValue} (Array is sorted)";

            ShowStatusMessage($"Searching for value {targetValue} using Binary Search", Color.Blue);

            GenerateBinarySearchSteps();

            StartAnimation();

            isOperationInProgress = true;
        }

        private void GenerateBinarySearchSteps()
        {
            if (currentArray == null || currentArray.Length == 0)
            {
                ShowStatusMessage("Array is empty or not initialized!", Color.Red);
                return;
            }

            animationSteps.Clear();
            currentStepIndex = -1;
            stepCounter = 0;
            comparisons = 0;
            leftIndex = 0;
            rightIndex = currentArray.Length - 1;

            animationSteps.Add(new AnimationStep
            {
                Description = $"Starting Binary Search for value {targetValue}",
                DetailedDescription = $"Array is sorted. Starting search range: left={leftIndex}, right={rightIndex}",
                ArrayState = (int[])currentArray.Clone(),
                Comparisons = 0,
                Swaps = 0,
                StepNumber = 0,
                LeftIndex = leftIndex,
                RightIndex = rightIndex,
                SortedIndices = new bool[currentArray.Length]
            });

            bool found = false;
            int foundIndex = -1;

            while (leftIndex <= rightIndex)
            {
                stepCounter++;
                comparisons++;
                midIndex = (leftIndex + rightIndex) / 2;

                animationSteps.Add(new AnimationStep
                {
                    Description = $"Calculating mid index: ({leftIndex} + {rightIndex}) / 2 = {midIndex}",
                    DetailedDescription = $"Calculating middle index: ({leftIndex} + {rightIndex}) ÷ 2 = {midIndex}",
                    ArrayState = (int[])currentArray.Clone(),
                    Comparisons = comparisons,
                    Swaps = 0,
                    StepNumber = stepCounter,
                    LeftIndex = leftIndex,
                    RightIndex = rightIndex,
                    MidIndex = midIndex,
                    SortedIndices = new bool[currentArray.Length]
                });

                stepCounter++;
                comparisons++;
                animationSteps.Add(new AnimationStep
                {
                    Description = $"Comparing arr[{midIndex}] = {currentArray[midIndex]} with target {targetValue}",
                    DetailedDescription = $"Comparing middle element at index {midIndex} (value {currentArray[midIndex]}) with target {targetValue}",
                    ArrayState = (int[])currentArray.Clone(),
                    Comparisons = comparisons,
                    Swaps = 0,
                    StepNumber = stepCounter,
                    LeftIndex = leftIndex,
                    RightIndex = rightIndex,
                    MidIndex = midIndex,
                    SortedIndices = new bool[currentArray.Length]
                });

                if (currentArray[midIndex] == targetValue)
                {
                    found = true;
                    foundIndex = midIndex;
                    stepCounter++;

                    animationSteps.Add(new AnimationStep
                    {
                        Description = $"Found {targetValue} at index {foundIndex}!",
                        DetailedDescription = $"✓ MATCH FOUND! Element at index {foundIndex} equals target value {targetValue}",
                        ArrayState = (int[])currentArray.Clone(),
                        Comparisons = comparisons,
                        Swaps = 0,
                        StepNumber = stepCounter,
                        LeftIndex = leftIndex,
                        RightIndex = rightIndex,
                        MidIndex = midIndex,
                        SortedIndices = new bool[currentArray.Length]
                    });
                    break;
                }
                else if (currentArray[midIndex] < targetValue)
                {
                    leftIndex = midIndex + 1;
                    stepCounter++;

                    animationSteps.Add(new AnimationStep
                    {
                        Description = $"{currentArray[midIndex]} < {targetValue}, searching right half",
                        DetailedDescription = $"Middle value {currentArray[midIndex]} is less than target {targetValue}, so we search right half (left index becomes {leftIndex})",
                        ArrayState = (int[])currentArray.Clone(),
                        Comparisons = comparisons,
                        Swaps = 0,
                        StepNumber = stepCounter,
                        LeftIndex = leftIndex,
                        RightIndex = rightIndex,
                        MidIndex = midIndex,
                        SortedIndices = new bool[currentArray.Length]
                    });
                }
                else
                {
                    rightIndex = midIndex - 1;
                    stepCounter++;

                    animationSteps.Add(new AnimationStep
                    {
                        Description = $"{currentArray[midIndex]} > {targetValue}, searching left half",
                        DetailedDescription = $"Middle value {currentArray[midIndex]} is greater than target {targetValue}, so we search left half (right index becomes {rightIndex})",
                        ArrayState = (int[])currentArray.Clone(),
                        Comparisons = comparisons,
                        Swaps = 0,
                        StepNumber = stepCounter,
                        LeftIndex = leftIndex,
                        RightIndex = rightIndex,
                        MidIndex = midIndex,
                        SortedIndices = new bool[currentArray.Length]
                    });
                }
            }

            if (!found)
            {
                stepCounter++;
                animationSteps.Add(new AnimationStep
                {
                    Description = $"Value {targetValue} not found in array",
                    DetailedDescription = $"✗ Search completed. Value {targetValue} was not found in the sorted array",
                    ArrayState = (int[])currentArray.Clone(),
                    Comparisons = comparisons,
                    Swaps = 0,
                    StepNumber = stepCounter,
                    LeftIndex = -1,
                    RightIndex = -1,
                    MidIndex = -1,
                    SortedIndices = new bool[currentArray.Length]
                });
            }
        }

        private void BtnBubbleSort_Click(object sender, EventArgs e)
        {
            if (!ValidateArray()) return;

            CancelCurrentAnimation();
            ResetAnimationState();
            isAnimating = false;

            currentAlgorithm = "Bubble Sort";
            lblAlgorithmInfo.Text = $"Current Algorithm: {currentAlgorithm}";
            lblTargetValue.Visible = false;

            ShowStatusMessage("Starting Bubble Sort visualization", Color.Blue);

            GenerateBubbleSortSteps();

            StartAnimation();

            isOperationInProgress = true;
        }

        private void GenerateBubbleSortSteps()
        {
            animationSteps.Clear();
            currentStepIndex = -1;
            stepCounter = 0;
            comparisons = 0;
            swaps = 0;

            currentArray = (int[])array.Clone();

            var sortArray = new CustomArray<int>(ARRAY_SIZE);
            foreach (int value in array)
            {
                sortArray.Add(value);
            }
            animationSteps.Add(new AnimationStep
            {
                Description = "Starting Bubble Sort",
                DetailedDescription = "Bubble Sort works by repeatedly comparing adjacent elements and swapping them if they are in wrong order",
                ArrayState = (int[])currentArray.Clone(),
                Comparisons = 0,
                Swaps = 0,
                StepNumber = 0,
                SortedIndices = new bool[currentArray.Length]
            });

            int n = sortArray.Count;
            bool swapped;

            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;
                stepCounter++;

                animationSteps.Add(new AnimationStep
                {
                    Description = $"Pass {i + 1}: Comparing adjacent elements",
                    DetailedDescription = $"Starting pass {i + 1}. We will compare each adjacent pair in the unsorted portion",
                    ArrayState = sortArray.ToArray(),
                    Comparisons = comparisons,
                    Swaps = swaps,
                    StepNumber = stepCounter,
                    CurrentIndex = i,
                    SortedIndices = sortedIndices.Clone() as bool[]
                });

                for (int j = 0; j < n - i - 1; j++)
                {
                    stepCounter++;
                    comparisons++;

                    animationSteps.Add(new AnimationStep
                    {
                        Description = $"Comparing arr[{j}]={sortArray.Get(j)} and arr[{j + 1}]={sortArray.Get(j + 1)}",
                        DetailedDescription = $"Comparing element at index {j} (value {sortArray.Get(j)}) with element at index {j + 1} (value {sortArray.Get(j + 1)})",
                        ArrayState = sortArray.ToArray(),
                        Comparisons = comparisons,
                        Swaps = swaps,
                        StepNumber = stepCounter,
                        CurrentIndex = j,
                        ComparedIndex = j + 1,
                        SortedIndices = sortedIndices.Clone() as bool[]
                    });

                    if (sortArray.Get(j) > sortArray.Get(j + 1))
                    {
                        stepCounter++;
                        swaps++;

                        int temp = sortArray.Get(j);
                        sortArray.Set(j, sortArray.Get(j + 1));
                        sortArray.Set(j + 1, temp);
                        swapped = true;

                        currentArray = sortArray.ToArray();

                        animationSteps.Add(new AnimationStep
                        {
                            Description = $"Swapping {sortArray.Get(j + 1)} and {sortArray.Get(j)}",
                            DetailedDescription = $"Swapping elements at indices {j} and {j + 1} because {sortArray.Get(j + 1)} > {sortArray.Get(j)}",
                            ArrayState = (int[])currentArray.Clone(),
                            Comparisons = comparisons,
                            Swaps = swaps,
                            StepNumber = stepCounter,
                            CurrentIndex = j,
                            ComparedIndex = j + 1,
                            SortedIndices = sortedIndices.Clone() as bool[]
                        });
                    }
                }

                sortedIndices[n - i - 1] = true;
                stepCounter++;

                animationSteps.Add(new AnimationStep
                {
                    Description = $"Pass {i + 1} complete. Element at index {n - i - 1} is now sorted.",
                    DetailedDescription = $"Pass {i + 1} completed. Element at position {n - i - 1} is now in its correct sorted position.",
                    ArrayState = (int[])currentArray.Clone(),
                    Comparisons = comparisons,
                    Swaps = swaps,
                    StepNumber = stepCounter,
                    SortedIndices = sortedIndices.Clone() as bool[]
                });

                if (!swapped) break;
            }

            for (int i = 0; i < sortedIndices.Length; i++)
                sortedIndices[i] = true;

            stepCounter++;
            animationSteps.Add(new AnimationStep
            {
                Description = $"Bubble Sort complete! Total comparisons: {comparisons}, swaps: {swaps}",
                DetailedDescription = $"✓ Sorting completed! The array is now fully sorted in ascending order.",
                ArrayState = (int[])currentArray.Clone(),
                Comparisons = comparisons,
                Swaps = swaps,
                StepNumber = stepCounter,
                SortedIndices = sortedIndices.Clone() as bool[]
            });
        }

        private void BtnInsertionSort_Click(object sender, EventArgs e)
        {
            if (!ValidateArray()) return;

            CancelCurrentAnimation();
            ResetAnimationState();
            isAnimating = false;

            currentAlgorithm = "Insertion Sort";
            lblAlgorithmInfo.Text = $"Current Algorithm: {currentAlgorithm}";
            lblTargetValue.Visible = false;

            ShowStatusMessage("Starting Insertion Sort visualization", Color.Blue);

            GenerateInsertionSortSteps();

            StartAnimation();

            isOperationInProgress = true;
        }

        private void GenerateInsertionSortSteps()
        {
            animationSteps.Clear();
            currentStepIndex = -1;
            stepCounter = 0;
            comparisons = 0;
            swaps = 0;
            var sortArray = new CustomArray<int>(ARRAY_SIZE);
            foreach (int value in array)
            {
                sortArray.Add(value);
            }
            currentArray = sortArray.ToArray();

            animationSteps.Add(new AnimationStep
            {
                Description = "Starting Insertion Sort",
                DetailedDescription = "Insertion Sort builds the final sorted array one item at a time by inserting each element into its correct position",
                ArrayState = (int[])currentArray.Clone(),
                Comparisons = 0,
                Swaps = 0,
                StepNumber = 0,
                SortedIndices = new bool[currentArray.Length]
            });

            int n = sortArray.Count;

            sortedIndices[0] = true;
            stepCounter++;
            animationSteps.Add(new AnimationStep
            {
                Description = "First element considered sorted",
                DetailedDescription = "Element at index 0 (value " + sortArray.Get(0) + ") is already in sorted position",
                ArrayState = (int[])currentArray.Clone(),
                Comparisons = comparisons,
                Swaps = swaps,
                StepNumber = stepCounter,
                CurrentIndex = 0,
                KeyIndex = 0,
                SortedIndices = sortedIndices.Clone() as bool[]
            });

            for (int i = 1; i < n; i++)
            {
                stepCounter++;

                int key = sortArray.Get(i);
                int j = i - 1;

                animationSteps.Add(new AnimationStep
                {
                    Description = $"Processing element at index {i}: {key}",
                    DetailedDescription = $"Now inserting element at index {i} (value {key}) into sorted portion (indices 0 to {i - 1})",
                    ArrayState = (int[])currentArray.Clone(),
                    Comparisons = comparisons,
                    Swaps = swaps,
                    StepNumber = stepCounter,
                    CurrentIndex = i,
                    KeyIndex = i,
                    SortedIndices = sortedIndices.Clone() as bool[]
                });

                while (j >= 0 && sortArray.Get(j) > key)
                {
                    stepCounter++;
                    comparisons++;
                    swaps++;

                    sortArray.Set(j + 1, sortArray.Get(j));

                    currentArray = sortArray.ToArray();

                    animationSteps.Add(new AnimationStep
                    {
                        Description = $"Shifting {sortArray.Get(j)} from index {j} to index {j + 1}",
                        DetailedDescription = $"Element at index {j} (value {sortArray.Get(j)}) is greater than key {key}, so shifting it right to index {j + 1}",
                        ArrayState = (int[])currentArray.Clone(),
                        Comparisons = comparisons,
                        Swaps = swaps,
                        StepNumber = stepCounter,
                        CurrentIndex = j,
                        ComparedIndex = j + 1,
                        KeyIndex = i,
                        SortedIndices = sortedIndices.Clone() as bool[]
                    });

                    j = j - 1;
                }
                sortArray.Set(j + 1, key);
                stepCounter++;
                swaps++;

                currentArray = sortArray.ToArray();

                animationSteps.Add(new AnimationStep
                {
                    Description = $"Placing {key} at correct position {j + 1}",
                    DetailedDescription = $"Found correct position for {key} at index {j + 1}. Inserting it there.",
                    ArrayState = (int[])currentArray.Clone(),
                    Comparisons = comparisons,
                    Swaps = swaps,
                    StepNumber = stepCounter,
                    CurrentIndex = j + 1,
                    KeyIndex = j + 1,
                    SortedIndices = sortedIndices.Clone() as bool[]
                });

               
                for (int k = 0; k <= i; k++)
                    sortedIndices[k] = true;

                stepCounter++;
                animationSteps.Add(new AnimationStep
                {
                    Description = $"Elements up to index {i} are now sorted",
                    DetailedDescription = $"Sorted portion now includes indices 0 through {i}",
                    ArrayState = (int[])currentArray.Clone(),
                    Comparisons = comparisons,
                    Swaps = swaps,
                    StepNumber = stepCounter,
                    CurrentIndex = i,
                    SortedIndices = sortedIndices.Clone() as bool[]
                });
            }

            for (int i = 0; i < sortedIndices.Length; i++)
                sortedIndices[i] = true;

            stepCounter++;
            animationSteps.Add(new AnimationStep
            {
                Description = $"Insertion Sort complete! Total comparisons: {comparisons}, movements: {swaps}",
                DetailedDescription = $"✓ Sorting completed! The array is now fully sorted in ascending order.",
                ArrayState = (int[])currentArray.Clone(),
                Comparisons = comparisons,
                Swaps = swaps,
                StepNumber = stepCounter,
                SortedIndices = sortedIndices.Clone() as bool[]
            });
        }

        private void BtnSelectionSort_Click(object sender, EventArgs e)
        {
            if (!ValidateArray()) return;

            CancelCurrentAnimation();
            ResetAnimationState();
            isAnimating = false;

            currentAlgorithm = "Selection Sort";
            lblAlgorithmInfo.Text = $"Current Algorithm: {currentAlgorithm}";
            lblTargetValue.Visible = false;

            ShowStatusMessage("Starting Selection Sort visualization", Color.Blue);

            GenerateSelectionSortSteps();

            StartAnimation();

            isOperationInProgress = true;
        }

        private void GenerateSelectionSortSteps()
        {
            animationSteps.Clear();
            currentStepIndex = -1;
            stepCounter = 0;
            comparisons = 0;
            swaps = 0;

            var sortArray = new CustomArray<int>(ARRAY_SIZE);
            foreach (int value in array)
            {
                sortArray.Add(value);
            }
            currentArray = sortArray.ToArray();

            animationSteps.Add(new AnimationStep
            {
                Description = "Starting Selection Sort",
                DetailedDescription = "Selection Sort repeatedly finds the minimum element from unsorted part and puts it at the beginning",
                ArrayState = (int[])currentArray.Clone(),
                Comparisons = 0,
                Swaps = 0,
                StepNumber = 0,
                SortedIndices = new bool[currentArray.Length]
            });

            int n = sortArray.Count;

            for (int i = 0; i < n - 1; i++)
            {
                stepCounter++;

                animationSteps.Add(new AnimationStep
                {
                    Description = $"Iteration {i + 1}: Finding minimum in unsorted portion",
                    DetailedDescription = $"Finding minimum element in unsorted portion (indices {i} to {n - 1})",
                    ArrayState = (int[])currentArray.Clone(),
                    Comparisons = comparisons,
                    Swaps = swaps,
                    StepNumber = stepCounter,
                    CurrentIndex = i,
                    MinIndex = i,
                    SortedIndices = sortedIndices.Clone() as bool[]
                });

                int minIdx = i;

                for (int j = i + 1; j < n; j++)
                {
                    stepCounter++;
                    comparisons++;

                    animationSteps.Add(new AnimationStep
                    {
                        Description = $"Comparing arr[{j}]={sortArray.Get(j)} with current minimum {sortArray.Get(minIdx)}",
                        DetailedDescription = $"Comparing element at index {j} (value {sortArray.Get(j)}) with current minimum at index {minIdx} (value {sortArray.Get(minIdx)})",
                        ArrayState = (int[])currentArray.Clone(),
                        Comparisons = comparisons,
                        Swaps = swaps,
                        StepNumber = stepCounter,
                        CurrentIndex = j,
                        ComparedIndex = minIdx,
                        MinIndex = minIdx,
                        SortedIndices = sortedIndices.Clone() as bool[]
                    });

                    if (sortArray.Get(j) < sortArray.Get(minIdx))
                    {
                        minIdx = j;
                        stepCounter++;

                        animationSteps.Add(new AnimationStep
                        {
                            Description = $"New minimum found at index {minIdx}: {sortArray.Get(minIdx)}",
                            DetailedDescription = $"New minimum found! Element at index {minIdx} (value {sortArray.Get(minIdx)}) is smaller than previous minimum",
                            ArrayState = (int[])currentArray.Clone(),
                            Comparisons = comparisons,
                            Swaps = swaps,
                            StepNumber = stepCounter,
                            CurrentIndex = j,
                            MinIndex = minIdx,
                            SortedIndices = sortedIndices.Clone() as bool[]
                        });
                    }
                }

                if (minIdx != i)
                {
                    stepCounter++;
                    swaps++;

                    int temp = sortArray.Get(minIdx);
                    sortArray.Set(minIdx, sortArray.Get(i));
                    sortArray.Set(i, temp);

                    currentArray = sortArray.ToArray();

                    animationSteps.Add(new AnimationStep
                    {
                        Description = $"Swapping {sortArray.Get(i)} (index {i}) with {sortArray.Get(minIdx)} (index {minIdx})",
                        DetailedDescription = $"Swapping minimum element at index {minIdx} with element at index {i}",
                        ArrayState = (int[])currentArray.Clone(),
                        Comparisons = comparisons,
                        Swaps = swaps,
                        StepNumber = stepCounter,
                        CurrentIndex = i,
                        ComparedIndex = minIdx,
                        MinIndex = i,
                        SortedIndices = sortedIndices.Clone() as bool[]
                    });
                }
                sortedIndices[i] = true;
                stepCounter++;

                animationSteps.Add(new AnimationStep
                {
                    Description = $"Iteration {i + 1} complete. Element at index {i} is now sorted.",
                    DetailedDescription = $"Iteration {i + 1} completed. Element at index {i} is now in its correct sorted position.",
                    ArrayState = (int[])currentArray.Clone(),
                    Comparisons = comparisons,
                    Swaps = swaps,
                    StepNumber = stepCounter,
                    CurrentIndex = i,
                    SortedIndices = sortedIndices.Clone() as bool[]
                });
            }

            sortedIndices[n - 1] = true;

            stepCounter++;
            animationSteps.Add(new AnimationStep
            {
                Description = $"Selection Sort complete! Total comparisons: {comparisons}, swaps: {swaps}",
                DetailedDescription = $"✓ Sorting completed! The array is now fully sorted in ascending order.",
                ArrayState = (int[])currentArray.Clone(),
                Comparisons = comparisons,
                Swaps = swaps,
                StepNumber = stepCounter,
                SortedIndices = sortedIndices.Clone() as bool[]
            });
        }

        private void StartAnimation()
        {
            CancelCurrentAnimation();

            currentStepIndex = -1;
           

         
            animationTokenSource = new CancellationTokenSource();

           
            currentAnimationTask = Task.Run(() => PlayAnimation(animationTokenSource.Token));

        
            btnPause.Enabled = true;
            btnRestart.Enabled = true;
            btnPause.Text = "⏸️ Pause";

            ShowStatusMessage($"{currentAlgorithm} animation started...", Color.Blue);
        }

        private void CancelCurrentAnimation()
        {
            lock (animationLock)
            {
                if (animationTokenSource != null)
                {
                    try
                    {
                        if (!animationTokenSource.IsCancellationRequested)
                        {
                            animationTokenSource.Cancel();
                        }
                        animationTokenSource.Dispose();
                    }
                    catch (ObjectDisposedException)
                    {
                    }
                    catch (AggregateException)
                    {
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error cancelling animation: {ex.Message}");
                    }
                    finally
                    {
                        animationTokenSource = null;
                    }
                }
                isAnimating = false;
                isPaused = false;
                isOperationInProgress = false;
            }

            if (currentAnimationTask != null && !currentAnimationTask.IsCompleted)
            {
                try
                {
                    currentAnimationTask.Wait(1000); 
                }
                catch (AggregateException)
                {
                    
                }
                currentAnimationTask = null;
            }

          
            if (this.IsHandleCreated)
            {
                try
                {
                    Invoke(new Action(() =>
                    {
                        btnPause.Text = "⏸️ Pause";
                        btnPause.Enabled = false;
                        btnRestart.Enabled = animationSteps.Count > 0;
                    }));
                }
                catch (InvalidOperationException)
                {
                    
                }
            }
        }

        private async Task PlayAnimation(CancellationToken token)
        {
            try
            {
                lock (animationLock)
                {
                    if (isAnimating)
                    {
                        return;
                    }
                    isAnimating = true;
                    isPaused = false;
                }

               
                for (currentStepIndex = 0; currentStepIndex < animationSteps.Count; currentStepIndex++)
                {
                    if (token.IsCancellationRequested)
                        return;

                    while (isPaused && !token.IsCancellationRequested)
                    {
                        int elapsed = 0;
                        while (elapsed < animationDelay && !token.IsCancellationRequested)
                        {
                            while (isPaused && !token.IsCancellationRequested)
                                await Task.Delay(100, token);

                            await Task.Delay(100, token);
                            elapsed += 100;
                        }

                    }
                    if (token.IsCancellationRequested)
                        return;

                    var step = animationSteps[currentStepIndex];

                    if (this.IsHandleCreated)
                    {
                        Invoke(new Action(() =>
                        {
                            UpdateStepDisplay(step);
                            drawingPanel.Invalidate();
                        }));
                    }

                    try
                    {
                        await Task.Delay(animationDelay, token);
                    }
                    catch (TaskCanceledException)
                    {
                        return;
                    }

                    if (token.IsCancellationRequested)
                        return;
                }

                lock (animationLock)
                {
                    isAnimating = false;
                    isOperationInProgress = false;
                }

                if (this.IsHandleCreated)
                {
                    Invoke(new Action(() =>
                    {
                        ShowStatusMessage($"✓ {currentAlgorithm} complete!", Color.Green);
                        btnPause.Enabled = false;
                        btnPause.Text = "⏸️ Pause";

                        IncrementProgress();
                    }));
                }
            }
            catch (OperationCanceledException)
            {
                
                lock (animationLock)
                {
                    isAnimating = false;
                    isOperationInProgress = false;
                }

                if (this.IsHandleCreated)
                {
                    Invoke(new Action(() =>
                    {
                        ShowStatusMessage("Animation cancelled", Color.Orange);
                        btnPause.Enabled = false;
                        btnPause.Text = "⏸️ Pause";
                        btnRestart.Enabled = animationSteps.Count > 0;
                    }));
                }
            }
            catch (Exception ex)
            {
                lock (animationLock)
                {
                    isAnimating = false;
                    isOperationInProgress = false;
                }

                if (this.IsHandleCreated)
                {
                    Invoke(new Action(() =>
                    {
                        ShowStatusMessage($"Animation error: {ex.Message}", Color.Red);
                        btnPause.Enabled = false;
                        btnPause.Text = "⏸️ Pause";
                        btnRestart.Enabled = animationSteps.Count > 0;
                    }));
                }
            }
        }

        private void UpdateStepDisplay(AnimationStep step = null)
        {
            try
            {
                if (step == null && currentStepIndex >= 0 && currentStepIndex < animationSteps.Count)
                {
                    step = animationSteps[currentStepIndex];
                }

                if (step != null)
                {
                    comparisons = step.Comparisons;
                    swaps = step.Swaps;
                    stepCounter = step.StepNumber;
                    currentIndex = step.CurrentIndex;
                    comparedIndex = step.ComparedIndex;
                    minIndex = step.MinIndex;
                    keyIndex = step.KeyIndex;
                    leftIndex = step.LeftIndex;
                    rightIndex = step.RightIndex;
                    midIndex = step.MidIndex;
                    currentStepDescription = step.DetailedDescription ?? step.Description;

                    if (step.SortedIndices != null)
                        sortedIndices = step.SortedIndices;
                    if (step.ArrayState != null)
                        currentArray = step.ArrayState;

                    if (labelStepCount != null)
                        labelStepCount.Text = stepCounter.ToString();

                    if (lblVisualizationStep != null)
                    {
                        string cleanDescription = currentStepDescription
                            .Replace("✓", "")
                            .Replace("✗", "")
                            .Trim();

                        string[] lines = cleanDescription.Split(new[] { '.', '!' }, 2);
                        string displayText = lines[0];
                        if (displayText.Length > 50)
                        {
                            displayText = displayText.Substring(0, 47) + "...";
                        }

                        lblVisualizationStep.Text = $"Step {stepCounter}: {displayText}";
                    }

                    UpdateComplexityInfo();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating step display: {ex.Message}");
            }
        }

        private void UpdateComplexityInfo()
        {
            string complexity = "";
            switch (currentAlgorithm)
            {
                case "Linear Search":
                    complexity = "Time: O(n) | Space: O(1)";
                    break;
                case "Binary Search":
                    complexity = "Time: O(log n) | Space: O(1)";
                    break;
                case "Bubble Sort":
                    complexity = "Time: O(n²) | Space: O(1)";
                    break;
                case "Insertion Sort":
                    complexity = "Time: O(n²) | Space: O(1)";
                    break;
                case "Selection Sort":
                    complexity = "Time: O(n²) | Space: O(1)";
                    break;
                default:
                    complexity = "Select an algorithm to see complexity";
                    break;
            }

            lblComplexity.Text = $"Current Complexity:\n{complexity}\n\nComparisons: {comparisons}\nSwaps: {swaps}";
        }

        private void BtnPause_Click(object sender, EventArgs e)
        {
            lock (animationLock)
            {
                if (!isPaused)
                {
                    isPaused = true;
                    btnPause.Text = "▶️ Resume";
                    ShowStatusMessage("Animation paused", Color.Orange);
                }
                else
                {
                    isPaused = false;
                    btnPause.Text = "⏸️ Pause";
                    ShowStatusMessage("Animation resumed", Color.Blue);
                }
            }
        }


        private void BtnRestart_Click(object sender, EventArgs e)
        {
            if (animationSteps.Count > 0)
            {
                StartAnimation();
            }
            else if (currentAlgorithm != "")
            {
                RegenerateAlgorithmSteps();
                StartAnimation();
            }
            else
            {
                ShowStatusMessage("No animation to restart", Color.Red);
            }
        }

        private void RegenerateAlgorithmSteps()
        {
            switch (currentAlgorithm)
            {
                case "Linear Search":
                    GenerateLinearSearchSteps();
                    break;
                case "Binary Search":
                    GenerateBinarySearchSteps();
                    break;
                case "Bubble Sort":
                    GenerateBubbleSortSteps();
                    break;
                case "Insertion Sort":
                    GenerateInsertionSortSteps();
                    break;
                case "Selection Sort":
                    GenerateSelectionSortSteps();
                    break;
            }
        }

        private void ResetAnimationState()
        {
            currentIndex = -1;
            comparedIndex = -1;
            minIndex = -1;
            keyIndex = -1;
            leftIndex = -1;
            rightIndex = -1;
            midIndex = -1;
            sortedIndices = new bool[ARRAY_SIZE];

            if (originalArray != null)
            {
                array = (int[])originalArray.Clone();
                currentArray = (int[])originalArray.Clone();
            }

            stepCounter = 0;
            comparisons = 0;
            swaps = 0;

            if (this.IsHandleCreated)
            {
                Invoke(new Action(() =>
                {
                    UpdateStepDisplay();
                    drawingPanel.Invalidate();
                }));
            }
        }

        private bool ValidateArray()
        {
            if (!isArrayGenerated || array == null || array.Length == 0)
            {
                ShowStatusMessage("Please generate an array first!", Color.Red);
                return false;
            }
            return true;
        }

        private void ShowStatusMessage(string message, Color color)
        {
            try
            {
                if (this.IsHandleCreated)
                {
                    Invoke(new Action(() =>
                    {
                        Console.WriteLine($"Status: {message}");
                    }));
                }
            }
            catch (InvalidOperationException)
            {
               
            }
        }

        private void IncrementProgress()
        {
            if (string.IsNullOrEmpty(currentAlgorithm) || !IsCoreAlgorithm(currentAlgorithm))
                return;

            string normalizedType = NormalizeAlgorithmType(currentAlgorithm);

            if (completedAlgorithmTypes.Contains(normalizedType))
            {
                UpdateUI();
                return;
            }
            if (IsCoreAlgorithm(currentAlgorithm))
            {
                completedAlgorithms++;
                completedAlgorithmTypes.Add(normalizedType);
                progressPercentage = (completedAlgorithms / (float)TOTAL_ALGORITHMS) * 100;

                SaveProgressToDatabase();
                UpdateUI();

                ShowStatusMessage($"✓ {currentAlgorithm} completed! Progress: {completedAlgorithms}/{TOTAL_ALGORITHMS}", Color.Green);
            }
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
                        ShowStatusMessage("User not logged in!", Color.Red);
                        return;
                    }
                }

                var progress = new BL.UserProgress
                {
                    UserID = userId,
                    DS_ID = dsId,
                    CompletedOperations = Math.Min(completedAlgorithms, TOTAL_ALGORITHMS),
                    ProgressPercentage = Math.Min(progressPercentage, 100f)
                };

                bool success = progressCRUD.SaveProgress(progress);
                if (!success)
                {
                    Console.WriteLine("Failed to save progress to database");
                }
                if (!string.IsNullOrEmpty(currentAlgorithm) && IsCoreAlgorithm(currentAlgorithm))
                {
                    SaveOperationToHistory(currentAlgorithm);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving progress: {ex.Message}");
            }
        }

        private void SaveOperationToHistory(string operationType)
        {
            try
            {
                var operation = new Operation
                {
                    UserId = userId,
                    OperationType = operationType,
                    EntityType = "Algorithm",
                    PreviousState = new
                    {
                        Array = array,
                        CurrentAlgorithm = currentAlgorithm,
                        StepCount = stepCounter,
                        Comparisons = comparisons,
                        Swaps = swaps,
                        CompletedAlgorithms = completedAlgorithms
                    },
                    Timestamp = DateTime.Now
                };

                operationHistory.RecordOperation(operation, dsId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving operation: {ex.Message}");
            }
        }

        private void UpdateUI()
        {
            if (this.IsHandleCreated)
            {
                Invoke(new Action(() =>
                {
                    lblProgress.Text = $"Progress: {completedAlgorithms}/{TOTAL_ALGORITHMS} ({progressPercentage:F1}%)";
                    progressBar.Value = completedAlgorithms;
                    label2.Text = $"{completedAlgorithms}/{TOTAL_ALGORITHMS}";

                    bool canTakeTest = completedAlgorithms >= TOTAL_ALGORITHMS;
                    btnAttemptTest.Enabled = canTakeTest;
                    btnAttemptTest.BackColor = canTakeTest ?
                        Color.FromArgb(60, 140, 140) : Color.LightGray;
                    btnAttemptTest.ForeColor = canTakeTest ?
                        Color.White : Color.Gray;

                    drawingPanel.Invalidate();
                }));
            }
        }

        private void DrawingPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.ResetTransform();
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(240, 245, 249));

            g.DrawString("Algorithm Visualization",
                        new Font("Segoe UI", 20, FontStyle.Bold),
                        new SolidBrush(Color.FromArgb(8, 51, 53)), 20, 20);

            if (!isArrayGenerated || (currentArray == null && array == null))
            {
                g.DrawString("Please generate an array first!",
                            new Font("Segoe UI", 12, FontStyle.Bold),
                            Brushes.Red, 50, 100);
                return;
            }

            int cellWidth = 70;
            int cellHeight = 50;
            int spacing = 10;
            int startX = 50;
            int startY = 180;

            int[] displayArray = currentArray ?? array;

            for (int i = 0; i < displayArray.Length; i++)
            {
                int x = startX + i * (cellWidth + spacing);
                int y = startY;
                int value = displayArray[i];

                Color cellColor = defaultColor;

                if (sortedIndices != null && i < sortedIndices.Length && sortedIndices[i])
                {
                    cellColor = sortedColor;
                }

                switch (currentAlgorithm)
                {
                    case "Linear Search":
                        if (i == currentIndex)
                        {
                            cellColor = value == targetValue ? foundColor : compareColor;
                        }
                        else if (i < currentIndex)
                        {
                            cellColor = searchAreaColor;
                        }
                        break;

                    case "Binary Search":
                        if (i == midIndex)
                        {
                            cellColor = compareColor;
                            if (value == targetValue)
                                cellColor = foundColor;
                        }
                        else if (leftIndex >= 0 && rightIndex >= 0 && i >= leftIndex && i <= rightIndex)
                        {
                            cellColor = searchAreaColor;
                        }
                        break;

                    case "Bubble Sort":
                        if (i == currentIndex || i == comparedIndex)
                        {
                            cellColor = compareColor;
                        }
                        if (displayArray != null && comparedIndex >= 0 &&
                            ((i == currentIndex && comparedIndex == i + 1) ||
                             (i == comparedIndex && currentIndex == i - 1)))
                        {
                            cellColor = swapColor;
                        }
                        break;

                    case "Insertion Sort":
                        if (i == keyIndex)
                            cellColor = keyColor;
                        else if (i == currentIndex)
                            cellColor = compareColor;
                        else if (i == comparedIndex)
                            cellColor = swapColor;
                        break;

                    case "Selection Sort":
                        if (i == minIndex)
                            cellColor = currentColor;
                        else if (i == currentIndex)
                            cellColor = compareColor;
                        else if (i == comparedIndex)
                            cellColor = swapColor;
                        break;
                }

                using (var brush = new SolidBrush(cellColor))
                {
                    g.FillRectangle(brush, x, y, cellWidth, cellHeight);
                }
                g.DrawRectangle(Pens.Black, x, y, cellWidth, cellHeight);

                string valueStr = value.ToString();
                SizeF textSize = g.MeasureString(valueStr, new Font("Segoe UI", 10, FontStyle.Bold));
                g.DrawString(valueStr,
                           new Font("Segoe UI", 10, FontStyle.Bold),
                           Brushes.Black,
                           x + (cellWidth - textSize.Width) / 2,
                           y + (cellHeight - textSize.Height) / 2);

                g.DrawString($"[{i}]",
                           new Font("Segoe UI", 8, FontStyle.Bold),
                           Brushes.DarkSlateGray,
                           x + cellWidth / 2 - 8, y + cellHeight + 3);
            }

            DrawLegend(g, 50, startY + 90);

            g.DrawString($"Algorithm: {currentAlgorithm}",
                       new Font("Segoe UI", 12, FontStyle.Bold),
                       Brushes.DarkBlue, startX, startY + 160);

            g.DrawString($"Step: {stepCounter} | Comparisons: {comparisons} | Swaps: {swaps}",
                       new Font("Segoe UI", 10, FontStyle.Regular),
                       Brushes.DarkGreen, startX, startY + 185);

            g.DrawString($"Status: {(isAnimating ? (isPaused ? "⏸️ Paused" : "▶️ Running") : "✓ Ready")}",
                       new Font("Segoe UI", 10, FontStyle.Italic),
                       isPaused ? Brushes.Orange : (isAnimating ? Brushes.Blue : Brushes.Green),
                       startX, startY + 210);

       
        }

        private void DrawLegend(Graphics g, int x, int y)
        {
            g.DrawString("Legend:", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, x, y);

            DrawLegendItem(g, x, y + 20, defaultColor, "Normal");
            DrawLegendItem(g, x + 100, y + 20, compareColor, "Comparing");
            DrawLegendItem(g, x + 200, y + 20, swapColor, "Swapping");
            DrawLegendItem(g, x + 300, y + 20, foundColor, "Found");
            DrawLegendItem(g, x + 400, y + 20, sortedColor, "Sorted");

            if (currentAlgorithm == "Insertion Sort")
                DrawLegendItem(g, x + 500, y + 20, keyColor, "Key");
            if (currentAlgorithm == "Binary Search")
                DrawLegendItem(g, x, y + 45, searchAreaColor, "Search Area");
            if (currentAlgorithm == "Selection Sort")
                DrawLegendItem(g, x, y + 45, currentColor, "MinValue");
        }

        private void DrawLegendItem(Graphics g, int x, int y, Color color, string text)
        {
            g.FillRectangle(new SolidBrush(color), x, y, 12, 12);
            g.DrawRectangle(Pens.Black, x, y, 12, 12);
            g.DrawString(text, new Font("Segoe UI", 8), Brushes.Black, x + 15, y - 2);
        }

        private void Label6_Click(object sender, EventArgs e)
        {
            CancelCurrentAnimation();
            SaveProgressToDatabase();
            NavigationManager.GoBack(this);
        }

        private void Algorithm_Visualizer_Load(object sender, EventArgs e)
        {
            if (LoggedInUser.CurrentUser != null)
            {
                label5.Text = LoggedInUser.CurrentUser.Username;
                userId = LoggedInUser.CurrentUser.UserID;
            }
            UpdateUI();
        }

        private void Algorithm_Visualizer_FormClosing(object sender, FormClosingEventArgs e)
        {
            CancelCurrentAnimation();
            SaveProgressToDatabase();
        }

        private void btnAttemptTest_Click(object sender, EventArgs e)
        {
            if (completedAlgorithms >= TOTAL_ALGORITHMS)
            {
                SaveProgressToDatabase();
                TestForm testForm = new TestForm(userId, dsId);
                testForm.Show();
                this.Hide();
            }
            else
            {
                ShowStatusMessage($"Complete all {TOTAL_ALGORITHMS} algorithms first! Current: {completedAlgorithms}/{TOTAL_ALGORITHMS}",
                    Color.Red);
            }
        }
    }
}