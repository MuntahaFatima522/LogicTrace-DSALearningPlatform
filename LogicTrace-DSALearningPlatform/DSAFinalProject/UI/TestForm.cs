using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DSAFinalProject.BL;
using DSAFinalProject.DL;
using DSAFinalProject.DataStructures;

namespace DSAFinalProject.UI
{
    public partial class TestForm : Form
    {
        private Panel panelHeader;
        private Label lblTestTitle;
        private Label lblTimer;

        private Panel panelMain;
        private Panel panelQuestionContainer;
        private Label lblQuestionNumber;
        private Label lblQuestionText;
        private RadioButton rbOptionA;
        private RadioButton rbOptionB;
        private RadioButton rbOptionC;
        private RadioButton rbOptionD;
        private Button btnSubmitAnswer;
        private Button btnSkip;

        private Panel panelNavigation;
        private Button btnPrevious;
        private Button btnNext;
        private Button btnSubmitTest;

        private Timer timerTest;

        private CustomLinkedList<Test> questions;
        private Dictionary<int, char> userAnswers = new Dictionary<int, char>();
        private Dictionary<int, bool> answeredStatus = new Dictionary<int, bool>();
        private Dictionary<int, bool> skippedStatus = new Dictionary<int, bool>();
        private Dictionary<int, bool> submittedStatus = new Dictionary<int, bool>();
        private int score = 0;
        private int totalQuestions = 0;
        private int timeRemaining = 1800; 
        private int dsId;
        private int studentId;
        private string difficultyFilter = "all";
        private TestCRUD testCRUD;
        private TestResultCRUD testResultCRUD;
        private DataStructureCRUD dsCRUD;
        private DateTime testStartTime;

        private int currentQuestionIndex = 0;
        private int? existingResultId = null; 

        private void TestForm_Shown(object sender, EventArgs e)
        {
            Console.WriteLine($"=== TestForm Shown ===");
            Console.WriteLine($"Student ID: {studentId}");
            Console.WriteLine($"Data Structure ID: {dsId}");
            Console.WriteLine($"Difficulty Filter: {difficultyFilter}");

            LoadQuestions();

            if (totalQuestions > 0)
            {
                DisplayQuestion(0);
                StartTimer();
                testStartTime = DateTime.Now;
            }
            else
            {
                this.Close();
            }
        }

       private void initializeComponent()
{
    this.SuspendLayout();

    this.Text = "DSA Test";
    this.Size = new Size(1050, 650);
    this.StartPosition = FormStartPosition.CenterScreen;
    this.BackColor = Color.White;
    this.FormBorderStyle = FormBorderStyle.FixedDialog;
    this.MaximizeBox = false;
    this.Font = new Font("Segoe UI", 11);

    panelHeader = new Panel
    {
        Dock = DockStyle.Top,
        Height = 80,
        BackColor = Color.FromArgb(8, 51, 53)
    };

    lblTestTitle = new Label
    {
        Text = "Arrays Test",
        Font = new Font("Segoe UI Semibold", 18, FontStyle.Bold),
        ForeColor = Color.White,
        AutoSize = true,
        Location = new Point(30, 26)
    };

    lblTimer = new Label
    {
        Text = "Time: 30:00",
        Font = new Font("Segoe UI", 14, FontStyle.Bold),
        ForeColor = Color.LightGreen,
        AutoSize = true,
        Location = new Point(870, 28)
    };


    panelHeader.Controls.Add(lblTestTitle);
    panelHeader.Controls.Add(lblTimer);

    panelMain = new Panel
    {
        Dock = DockStyle.Fill,
        AutoScroll = true,
        Padding = new Padding(40, 20, 40, 20),
        BackColor = Color.White
    };

    panelQuestionContainer = new Panel
    {
        Dock = DockStyle.Top,
        AutoSize = true,
        BackColor = Color.White
    };

    Panel questionNumberPanel = new Panel
    {
        Dock = DockStyle.Top,
        Height = 50,
        Padding = new Padding(20, 12, 20, 12),
        BackColor = Color.FromArgb(240, 248, 255),
        BorderStyle = BorderStyle.FixedSingle
    };

    lblQuestionNumber = new Label
    {
        Text = "Question 1 of 10",
        Dock = DockStyle.Fill,
        Font = new Font("Segoe UI Semibold", 14, FontStyle.Bold),
        ForeColor = Color.FromArgb(8, 51, 53)
    };

    questionNumberPanel.Controls.Add(lblQuestionNumber);

    Panel questionPanel = new Panel
    {
        Dock = DockStyle.Top,
        Height = 160,
        Padding = new Padding(20),
        BorderStyle = BorderStyle.FixedSingle,
        BackColor = Color.White
    };

    lblQuestionText = new Label
    {
        Dock = DockStyle.Fill,
        Text = "In memory, how are multidimensional arrays typically stored?",
        Font = new Font("Segoe UI", 12.5f)
    };

    questionPanel.Controls.Add(lblQuestionText);

    Panel optionsPanel = new Panel
    {
        Dock = DockStyle.Top,
        AutoSize = true,
        Padding = new Padding(40, 20, 40, 20)
    };

    rbOptionA = CreateOption("A) Row-major order", 10);
    rbOptionB = CreateOption("B) Column-major order", 60);
    rbOptionC = CreateOption("C) Linked structure", 110);
    rbOptionD = CreateOption("D) Hash table", 160);

    btnSubmitAnswer = new Button
    {
        Text = "Submit Answer",
        Size = new Size(160, 42),
        Location = new Point(30, 220),
        BackColor = Color.FromArgb(8, 51, 53),
        ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        Font = new Font("Segoe UI", 11f, FontStyle.Bold),
        Enabled = false
    };
    btnSubmitAnswer.FlatAppearance.BorderSize = 0;
    btnSubmitAnswer.Click += btnSubmitAnswer_Click;

    btnSkip = new Button
    {
        Text = "Skip",
        Size = new Size(120, 42),
        Location = new Point(210, 220),
        BackColor = Color.FromArgb(108, 117, 125),
        ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        Font = new Font("Segoe UI", 11f, FontStyle.Bold)
    };
    btnSkip.FlatAppearance.BorderSize = 0;
    btnSkip.Click += btnSkip_Click;

    optionsPanel.Controls.AddRange(new Control[]
    {
        rbOptionA, rbOptionB, rbOptionC, rbOptionD,
        btnSubmitAnswer, btnSkip
    });

    panelNavigation = new Panel
    {
        Dock = DockStyle.Bottom,
        Height = 75,
        Padding = new Padding(20),
        BorderStyle = BorderStyle.FixedSingle,
        BackColor = Color.FromArgb(245, 245, 245)
    };

    btnPrevious = CreateNavButton("← Previous", 50);
    btnPrevious.Click += btnPrevious_Click;
    btnNext = CreateNavButton("Next →", 190);
    btnNext.Click += btnNext_Click;
    btnSubmitTest = new Button
    {
        Text = "Submit Test",
        Size = new Size(150, 38),
        Location = new Point(820, 20),
        BackColor = Color.FromArgb(220, 53, 69),
        ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
    };
    btnSubmitTest.FlatAppearance.BorderSize = 0;
    btnSubmitTest.Click += btnSubmitTest_Click;

    panelNavigation.Controls.AddRange(new Control[]
    {
        btnPrevious, btnNext, btnSubmitTest
    });

    panelQuestionContainer.Controls.Add(optionsPanel);
    panelQuestionContainer.Controls.Add(questionPanel);
    panelQuestionContainer.Controls.Add(questionNumberPanel);

    panelMain.Controls.Add(panelQuestionContainer);
    this.Controls.Add(panelMain);
    this.Controls.Add(panelNavigation);
    this.Controls.Add(panelHeader);

    timerTest = new Timer { Interval = 1000 };
    timerTest.Tick += timerTest_Tick;

    this.ResumeLayout(false);
}
        private RadioButton CreateOption(string text, int top)
        {
            RadioButton rb = new RadioButton
            {
                Text = text,
                Location = new Point(30, top),
                Size = new Size(900, 40),
                Font = new Font("Segoe UI", 11.5f)
            };
            rb.CheckedChanged += RadioButton_CheckedChanged;
            return rb;
        }

        private Button CreateNavButton(string text, int left)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(130, 38),
                Location = new Point(left, 20),
                BackColor = Color.FromArgb(8, 51, 53),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }


        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rb && rb.Checked)
            {
                if (!submittedStatus.ContainsKey(currentQuestionIndex) || !submittedStatus[currentQuestionIndex])
                {
                    btnSubmitAnswer.Enabled = true;
                }
            }
        }

        public TestForm(int studentId, int dsId, string difficulty = "all")
        {
            this.studentId = studentId;
            this.dsId = dsId;
            this.difficultyFilter = difficulty;

            Console.WriteLine($"=== TestForm Created ===");
            Console.WriteLine($"Student ID: {studentId}");
            Console.WriteLine($"Requested DS ID: {dsId}");
            Console.WriteLine($"Difficulty: {difficulty}");

            // Validate DS ID
            if (dsId < 1 || dsId > 11)
            {
                MessageBox.Show($"Invalid Data Structure ID: {dsId}\n\n" +
                              $"Please select from available Data Structures (IDs 1-11):\n" +
                              $"1. Arrays\n2. Linked Lists\n3. Doubly Linked Lists\n" +
                              $"4. Circular Linked Lists\n5. Stacks\n6. Queues\n" +
                              $"7. Binary Tree\n8. Binary Search Tree\n9. Heap\n" +
                              $"10. Hash Tables\n11. Graphs",
                              "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Error);

                this.dsId = 1;
            }

            initializeComponent();
            this.Shown += TestForm_Shown;
        }

        private string GetDataStructureName(int dsId)
        {
            try
            {
                if (dsCRUD == null)
                    dsCRUD = new DataStructureCRUD();

                var dataStructure = dsCRUD.GetDataStructure(dsId);
                if (dataStructure != null)
                {
                    return dataStructure.DsName;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting data structure name: {ex.Message}");
            }

            Dictionary<int, string> dsNames = new Dictionary<int, string>
            {
                {1, "Arrays"},
                {2, "Linked Lists"},
                {3, "Doubly Linked Lists"},
                {4, "Circular Linked Lists"},
                {5, "Stacks"},
                {6, "Queues"},
                {7, "Binary Tree"},
                {8, "Binary Search Tree"},
                {9, "Heap"},
                {10, "Hash Tables"},
                {11, "Graphs"}
            };

            if (dsNames.ContainsKey(dsId))
            {
                return dsNames[dsId];
            }
            else
            {
                return $"Unknown Data Structure (ID: {dsId})";
            }
        }

        private void LoadQuestions()
        {
            try
            {
                if (testCRUD == null)
                    testCRUD = new TestCRUD();

                Console.WriteLine($"=== LOADING QUESTIONS ===");
                Console.WriteLine($"Data Structure ID: {dsId}");
                Console.WriteLine($"Difficulty Filter: {difficultyFilter}");

                Test[] allTests = testCRUD.GetTestsByDataStructure(dsId);

                if (allTests == null)
                {
                    Console.WriteLine("GetTestsByDataStructure returned NULL");
                }
                else
                {
                    Console.WriteLine($"Found {allTests.Length} total questions for DS ID {dsId}");

                    for (int i = 0; i < Math.Min(3, allTests.Length); i++)
                    {
                        Console.WriteLine($"  Q{i + 1}: {allTests[i].Question.Substring(0, Math.Min(50, allTests[i].Question.Length))}...");
                    }
                }

                questions = new CustomLinkedList<Test>();

                if (allTests != null && allTests.Length > 0)
                {
                    int easyCount = 0, mediumCount = 0, hardCount = 0;
                    int totalAdded = 0;

                    foreach (var test in allTests)
                    {
                        if (difficultyFilter == "all" ||
                            test.Difficulty.Equals(difficultyFilter, StringComparison.OrdinalIgnoreCase))
                        {
                            questions.AddLast(test);
                            totalAdded++;

                            switch (test.Difficulty.ToLower())
                            {
                                case "easy": easyCount++; break;
                                case "medium": mediumCount++; break;
                                case "hard": hardCount++; break;
                            }
                        }
                    }

                    Console.WriteLine($"Questions after filtering:");
                    Console.WriteLine($"  Easy: {easyCount}, Medium: {mediumCount}, Hard: {hardCount}");
                    Console.WriteLine($"  Total: {questions.Count}");
                }
                else
                {
                    Console.WriteLine("No tests returned from database or array is empty");
                }

                if (questions.Count == 0)
                {
                    string message = $"No questions found for {GetDataStructureName(dsId)}!\n\n" +
                                   $"Details:\n" +
                                   $"• Data Structure: {GetDataStructureName(dsId)}\n" +
                                   $"• Data Structure ID: {dsId}\n" +
                                   $"• Difficulty Filter: {difficultyFilter}\n\n" +
                                   $"Available Data Structures (IDs 1-11):\n" +
                                   $"1. Arrays\n2. Linked Lists\n3. Doubly Linked Lists\n" +
                                   $"4. Circular Linked Lists\n5. Stacks\n6. Queues\n" +
                                   $"7. Binary Tree\n8. Binary Search Tree\n9. Heap\n" +
                                   $"10. Hash Tables\n11. Graphs\n\n" +
                                   $"Please select a valid Data Structure ID (1-11).";

                    MessageBox.Show(message, "No Questions Available",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    totalQuestions = 0;
                    return;
                }

                if (questions.Count > 0)
                {
                    questions = ShuffleLinkedList(questions);
                }

                if (questions.Count > 10)
                {
                    var limitedList = new CustomLinkedList<Test>();
                    for (int i = 0; i < 10; i++)
                    {
                        limitedList.AddLast(questions.Get(i));
                    }
                    questions = limitedList;
                }
                else if (questions.Count < 10)
                {
                    var limitedList = new CustomLinkedList<Test>();
                    int questionCount = questions.Count;
                    for (int i = 0; i < 10; i++)
                    {
                        limitedList.AddLast(questions.Get(i % questionCount));
                    }
                    questions = limitedList;
                }

                totalQuestions = 10; 
                lblTestTitle.Text = $"{GetDataStructureName(dsId)} Test";

                Console.WriteLine($"Test loaded successfully: {totalQuestions} questions");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading questions: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                totalQuestions = 0;
            }
        }

        private CustomLinkedList<Test> ShuffleLinkedList(CustomLinkedList<Test> list)
        {
            if (list.Count <= 1) return list;

            Test[] array = list.ToArray();
            Random rng = new Random();
            int n = array.Length;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                Test value = array[k];
                array[k] = array[n];
                array[n] = value;
            }

            var shuffledList = new CustomLinkedList<Test>();
            foreach (var item in array)
            {
                shuffledList.AddLast(item);
            }

            return shuffledList;
        }

        private void DisplayQuestion(int index)
        {
            if (questions == null || index < 0 || index >= questions.Count)
            {
                Console.WriteLine($"DisplayQuestion: Invalid index {index}, questions count: {questions?.Count ?? 0}");
                return;
            }

            try
            {
                currentQuestionIndex = index;
                Test q = questions.Get(index);

                lblQuestionNumber.Text = $"Question {index + 1} of {totalQuestions}";
                lblQuestionText.Text = q.Question;

                rbOptionA.Text = $"A) {q.OptionA}";
                rbOptionB.Text = $"B) {q.OptionB}";
                rbOptionC.Text = $"C) {q.OptionC}";
                rbOptionD.Text = $"D) {q.OptionD}";

                rbOptionA.Checked = false;
                rbOptionB.Checked = false;
                rbOptionC.Checked = false;
                rbOptionD.Checked = false;
                btnSubmitAnswer.Enabled = false;

                bool isSubmitted = submittedStatus.ContainsKey(index) && submittedStatus[index];

                rbOptionA.Enabled = !isSubmitted;
                rbOptionB.Enabled = !isSubmitted;
                rbOptionC.Enabled = !isSubmitted;
                rbOptionD.Enabled = !isSubmitted;

                if (userAnswers.ContainsKey(index))
                {
                    char answer = userAnswers[index];
                    switch (answer)
                    {
                        case 'A': rbOptionA.Checked = true; break;
                        case 'B': rbOptionB.Checked = true; break;
                        case 'C': rbOptionC.Checked = true; break;
                        case 'D': rbOptionD.Checked = true; break;
                    }

                    if (!isSubmitted)
                    {
                        btnSubmitAnswer.Enabled = true;
                    }
                }

                btnPrevious.Enabled = (index > 0);
                btnNext.Enabled = (index < totalQuestions - 1);

                btnSkip.Enabled = !isSubmitted && (!answeredStatus.ContainsKey(index) || !answeredStatus[index]);

                if (isSubmitted)
                {
                    lblQuestionNumber.Text += " (Submitted)";
                    lblQuestionNumber.ForeColor = Color.Green;
                }
                else if (answeredStatus.ContainsKey(index) && answeredStatus[index])
                {
                    lblQuestionNumber.Text += " (Answered)";
                    lblQuestionNumber.ForeColor = Color.Blue;
                }
                else if (skippedStatus.ContainsKey(index) && skippedStatus[index])
                {
                    lblQuestionNumber.Text += " (Skipped)";
                    lblQuestionNumber.ForeColor = Color.Orange;
                }
                else
                {
                    lblQuestionNumber.ForeColor = Color.FromArgb(8, 51, 53);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error displaying question: {ex.Message}");
                MessageBox.Show($"Error displaying question: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSubmitAnswer_Click(object sender, EventArgs e)
        {
            if (currentQuestionIndex >= questions.Count) return;

            Test q = questions.Get(currentQuestionIndex);
            char selectedAnswer = GetSelectedAnswer();

            if (selectedAnswer == '\0')
            {
                MessageBox.Show("Please select an answer!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            userAnswers[currentQuestionIndex] = selectedAnswer;
            answeredStatus[currentQuestionIndex] = true;
            submittedStatus[currentQuestionIndex] = true;
            skippedStatus[currentQuestionIndex] = false;

            bool isCorrect = (selectedAnswer == q.CorrectAnswer);

            Console.WriteLine($"Question {currentQuestionIndex + 1}: Answer '{selectedAnswer}' submitted. Correct: {isCorrect}");

            if (currentQuestionIndex < totalQuestions - 1)
            {
                DisplayQuestion(currentQuestionIndex + 1);
            }
            else
            {
                DisplayQuestion(currentQuestionIndex);
                CheckIfAllAnswered();
            }
        }

        private void CheckIfAllAnswered()
        {
            int submittedCount = 0;
            for (int i = 0; i < totalQuestions; i++)
            {
                if (submittedStatus.ContainsKey(i) && submittedStatus[i])
                {
                    submittedCount++;
                }
            }

            if (submittedCount >= totalQuestions)
            {
                btnSubmitTest.Enabled = true;
                MessageBox.Show("All questions submitted! You can submit the test now.",
                    "Ready to Submit", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSkip_Click(object sender, EventArgs e)
        {
            if (currentQuestionIndex >= questions.Count) return;

            skippedStatus[currentQuestionIndex] = true;
            answeredStatus[currentQuestionIndex] = false;
            submittedStatus[currentQuestionIndex] = true;

            if (userAnswers.ContainsKey(currentQuestionIndex))
                userAnswers.Remove(currentQuestionIndex);

            if (currentQuestionIndex < totalQuestions - 1)
            {
                DisplayQuestion(currentQuestionIndex + 1);
            }
            else
            {
                DisplayQuestion(currentQuestionIndex);
                CheckIfAllAnswered();
            }
        }

        private char GetSelectedAnswer()
        {
            if (rbOptionA.Checked) return 'A';
            if (rbOptionB.Checked) return 'B';
            if (rbOptionC.Checked) return 'C';
            if (rbOptionD.Checked) return 'D';
            return '\0';
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentQuestionIndex > 0)
                DisplayQuestion(currentQuestionIndex - 1);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentQuestionIndex < totalQuestions - 1)
                DisplayQuestion(currentQuestionIndex + 1);
        }

        private void btnSubmitTest_Click(object sender, EventArgs e)
        {
            int unanswered = totalQuestions - answeredStatus.Count;

            if (unanswered > 0)
            {
                var result = MessageBox.Show($"{unanswered} question(s) unanswered. Submit test anyway?",
                    "Confirm Submission", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No) return;
            }

            timerTest.Stop();

            CalculateFinalScore();

            SaveTestResult();
            ShowTestResult();

            float percentage = totalQuestions > 0 ? (score * 100.0f / totalQuestions) : 0;
            if (percentage >= 50)
            {
                RefreshUserMenu();
            }

            this.Close();
        }

        private void CalculateFinalScore()
        {
            score = 0;

            for (int i = 0; i < totalQuestions; i++)
            {
                if (userAnswers.ContainsKey(i) && questions != null && i < questions.Count)
                {
                    Test q = questions.Get(i);
                    if (userAnswers[i] == q.CorrectAnswer)
                    {
                        score++;
                    }
                }
            }

            Console.WriteLine($"Final Score: {score}/{totalQuestions}");
        }

        private void SaveTestResult()
        {
            try
            {
                if (testResultCRUD == null)
                    testResultCRUD = new TestResultCRUD();

                TimeSpan timeTaken = DateTime.Now - testStartTime;
                int timeTakenMinutes = (int)timeTaken.TotalMinutes;

                float percentage = totalQuestions > 0 ? (score * 100.0f / totalQuestions) : 0;

                string status = percentage >= 50 ? "passed" : "failed";

                Console.WriteLine($"Saving test result:");
                Console.WriteLine($"  Student ID: {studentId}");
                Console.WriteLine($"  DS ID: {dsId}");
                Console.WriteLine($"  Score: {score}/{totalQuestions}");
                Console.WriteLine($"  Percentage: {percentage}%");
                Console.WriteLine($"  Status: {status}");
                Console.WriteLine($"  Time taken: {timeTakenMinutes} minutes");

                var existingResult = testResultCRUD.GetTestResultByUserAndDs(studentId, dsId);

                if (existingResult != null)
                {
                    existingResult.Score = score;
                    existingResult.TotalQuestions = totalQuestions;
                    existingResult.Percentage = percentage;
                    existingResult.Status = status;
                    existingResult.TimeTakenMinutes = timeTakenMinutes;
                    existingResult.TestDate = DateTime.Now;

                    bool success = testResultCRUD.UpdateTestResult(existingResult);

                    if (!success)
                    {
                        MessageBox.Show("Error updating test result in database.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        Console.WriteLine("Test result updated successfully");
                    }
                }
                else
                {
                    TestResult result = new TestResult(
                        userId: studentId,
                        dsId: dsId,
                        score: score,
                        totalQuestions: totalQuestions,
                        percentage: percentage,
                        status: status,
                        timeTakenMinutes: timeTakenMinutes
                    );

                    bool success = testResultCRUD.AddTestResult(result);

                    if (!success)
                    {
                        MessageBox.Show("Error saving test result to database.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        Console.WriteLine("Test result saved successfully");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving result: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"Error saving result: {ex.Message}");
            }
        }

        private void ShowTestResult()
        {
            float percentage = totalQuestions > 0 ? (score * 100.0f / totalQuestions) : 0;
            TimeSpan timeTaken = DateTime.Now - testStartTime;

            ResultForm resultForm = new ResultForm(
                score: score,
                totalQuestions: totalQuestions,
                percentage: percentage,
                status: percentage >= 50 ? "passed" : "failed",
                dataStructureName: GetDataStructureName(dsId),
                timeTaken: timeTaken,
                userAnswers: userAnswers,
                questions: questions,
                studentId: studentId,
                dsId: dsId
            );

            resultForm.ShowDialog();
        }


        private void RefreshUserMenu()
        {
            foreach (Form form in Application.OpenForms)
            {
                if (form is UserMenu userMenu)
                {
                    userMenu.RefreshModuleStatus();
                    Console.WriteLine("UserMenu refreshed");
                    break;
                }
            }
        }

        private void StartTimer()
        {
            timerTest.Start();
        }

        private void timerTest_Tick(object sender, EventArgs e)
        {
            timeRemaining--;

            if (timeRemaining <= 0)
            {
                timerTest.Stop();
                MessageBox.Show("Time's up! The test will be automatically submitted.", "Time Over",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                CalculateFinalScore();

                SaveTestResult();
                ShowTestResult();

                float percentage = totalQuestions > 0 ? (score * 100.0f / totalQuestions) : 0;
                if (percentage >= 50)
                {
                    RefreshUserMenu();
                }

                this.Close();
                return;
            }

            int minutes = timeRemaining / 60;
            int seconds = timeRemaining % 60;
            lblTimer.Text = $"Time: {minutes:00}:{seconds:00}";

            if (timeRemaining <= 300) 
                lblTimer.ForeColor = Color.Red;
            else if (timeRemaining <= 600) 
                lblTimer.ForeColor = Color.Orange;
            else
                lblTimer.ForeColor = Color.LightGreen;
        }
        private void TestForm_Load(object sender, EventArgs e)
        {
            if (testCRUD == null)
                testCRUD = new TestCRUD();

            if (testResultCRUD == null)
                testResultCRUD = new TestResultCRUD();

            if (dsCRUD == null)
                dsCRUD = new DataStructureCRUD();
        }
    }
}


        