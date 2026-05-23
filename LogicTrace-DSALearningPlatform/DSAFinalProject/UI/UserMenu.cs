using System;
using System.Drawing;
using System.Windows.Forms;
using DSAFinalProject.BL;

namespace DSAFinalProject.UI
{
    public partial class UserMenu : Form
    {
        public UserMenu()
        {
            InitializeComponent();

            if (LoggedInUser.CurrentUser != null)
            {
                label5.Text = LoggedInUser.CurrentUser.Username;
            }

            LoadModuleStatus();
        }

        private void LoadModuleStatus()
        {
            if (LoggedInUser.CurrentUser == null)
            {
                MessageBox.Show("User not logged in!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int userId = LoggedInUser.CurrentUser.UserID;

            ModuleUnlockHelper.Initialize();

            SetupPanel(panelArrays, lockIconArrays, labelArrays, 1, userId);
            SetupPanel(panelLinkedList, lockIconLinkedList, labelLinkedList, 2, userId);
            SetupPanel(panelDoublyLinkedList, lockIconDoublyLinkedList, labelDoublyLinkedList, 3, userId);
            SetupPanel(panelCircularLinkedList, lockIconCircularLinkedList, labelCircularLinkedList, 4, userId);
            SetupPanel(panelStack, lockIconStack, labelStack, 5, userId);
            SetupPanel(panelQueue, lockIconQueue, labelQueue, 6, userId);
            SetupPanel(panelBinaryTree, lockIconBinaryTree, labelBinaryTree, 7, userId);
            SetupPanel(panelBinarySearchTree, lockIconBinarySearchTree, labelBinarySearchTree, 8, userId);
            SetupPanel(panelHeap, lockIconHeap, labelHeap, 9, userId);
            SetupPanel(panelHashTable, lockIconHashTable, labelHashTable, 10, userId);
            SetupPanel(panelGraph, lockIconGraph, labelGraph, 11, userId);
            SetupPanel(panelAlgorithms, lockIconAlgorithms, labelAlgorithms, 12, userId);

            
            AddTooltips();
        }

        private void SetupPanel(Panel panel, Label lockIcon, Label titleLabel, int dsId, int userId)
        {
            bool isUnlocked = ModuleUnlockHelper.IsModuleUnlocked(userId, dsId);

            if (isUnlocked)
            {
                panel.BackColor = Color.FromArgb(8, 51, 53);
                panel.Enabled = true; 
                panel.Cursor = Cursors.Hand;
                lockIcon.Text = "🔓";
                lockIcon.ForeColor = Color.White;
                titleLabel.ForeColor = Color.White;
            }
            else
            {
                panel.BackColor = Color.FromArgb(220, 220, 220);
                panel.Enabled = true; 
                panel.Cursor = Cursors.No;
                lockIcon.Text = "🔒";
                lockIcon.ForeColor = Color.FromArgb(80, 80, 80);
                titleLabel.ForeColor = Color.FromArgb(80, 80, 80);
            }
        }

        private void AddTooltips()
        {
            if (LoggedInUser.CurrentUser == null) return;

            int userId = LoggedInUser.CurrentUser.UserID;
            ToolTip toolTip = new ToolTip();
            toolTip.AutoPopDelay = 5000;
            toolTip.InitialDelay = 1000;
            toolTip.ReshowDelay = 500;

            AddTooltipForPanel(panelLinkedList, 2, userId, toolTip);
            AddTooltipForPanel(panelDoublyLinkedList, 3, userId, toolTip);
            AddTooltipForPanel(panelCircularLinkedList, 4, userId, toolTip);
            AddTooltipForPanel(panelStack, 5, userId, toolTip);
            AddTooltipForPanel(panelQueue, 6, userId, toolTip);
            AddTooltipForPanel(panelBinaryTree, 7, userId, toolTip);
            AddTooltipForPanel(panelBinarySearchTree, 8, userId, toolTip);
            AddTooltipForPanel(panelHeap, 9, userId, toolTip);
            AddTooltipForPanel(panelHashTable, 10, userId, toolTip);
            AddTooltipForPanel(panelGraph, 11, userId, toolTip);
            AddTooltipForPanel(panelAlgorithms, 12, userId, toolTip);

        }

        private void AddTooltipForPanel(Panel panel, int dsId, int userId, ToolTip toolTip)
        {
            string prerequisiteName = ModuleUnlockHelper.GetPrerequisiteName(dsId);
            toolTip.SetToolTip(panel, $"Complete the '{prerequisiteName}' to unlock this module");
        }

        private bool IsModuleAccessible(Panel panel, int dsId)
        {
            if (LoggedInUser.CurrentUser == null) return false;

            return ModuleUnlockHelper.IsModuleUnlocked(LoggedInUser.CurrentUser.UserID, dsId);
        }

        private void ShowLockedMessage(int dsId)
        {
            string prerequisiteName = ModuleUnlockHelper.GetPrerequisiteName(dsId);
            MessageBox.Show($"Complete the '{prerequisiteName}' to unlock this module!",
                           "Module Locked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public void RefreshModuleStatus()
        {
            LoadModuleStatus();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
       "Are you sure you want to log out?",
       "Confirm Logout",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();

                LoginForm loginForm = new LoginForm();
                loginForm.Show();

               
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {
            FullRankingForm other = new FullRankingForm();
            NavigationManager.NavigateTo(other, this);
        }


        private void label8_Click(object sender, EventArgs e)
        {
            ProfileForm other = new ProfileForm();
            NavigationManager.NavigateTo(other, this);
        }

        private void arrayPanel_Click(object sender, EventArgs e)
        {
            ArrayVisualizer other = new ArrayVisualizer();
            NavigationManager.NavigateTo(other, this);
        }

        private void linkedListPanel_Click(object sender, EventArgs e)
        {
            if (!IsModuleAccessible(panelLinkedList, 2))
            {
                ShowLockedMessage(2);
                return;
            }
            LinkedListVisualizer other = new LinkedListVisualizer();
            NavigationManager.NavigateTo(other, this);
        }

        private void circularLinkedListPanel_Click(object sender, EventArgs e)
        {
            if (!IsModuleAccessible(panelCircularLinkedList, 4))
            {
                ShowLockedMessage(4);
                return;
            }
            CircularLinkedListVisualizer other = new CircularLinkedListVisualizer();
            NavigationManager.NavigateTo(other, this);
        }

        private void doublyLinkedListPanel_Click(object sender, EventArgs e)
        {
            if (!IsModuleAccessible(panelDoublyLinkedList, 3))
            {
                ShowLockedMessage(3);
                return;
            }
            DoublyLinkedListVisualizer other = new DoublyLinkedListVisualizer();
            NavigationManager.NavigateTo(other, this);
        }

        private void queuePanel_Click(object sender, EventArgs e)
        {
            if (!IsModuleAccessible(panelQueue, 6))
            {
                ShowLockedMessage(6);
                return;
            }
            QueueVisualizer other = new QueueVisualizer();
            NavigationManager.NavigateTo(other, this);
        }

        private void stackPanel_Click(object sender, EventArgs e)
        {
            if (!IsModuleAccessible(panelStack, 5))
            {
                ShowLockedMessage(5);
                return;
            }
            StackVisualizer other = new StackVisualizer();
            NavigationManager.NavigateTo(other, this);
        }

        private void panelBinaryTree_Click(object sender, EventArgs e)
        {
            if (!IsModuleAccessible(panelBinaryTree, 7))
            {
                ShowLockedMessage(7);
                return;
            }
            BinaryTreeVisualizer other = new BinaryTreeVisualizer();
            NavigationManager.NavigateTo(other, this);
        }

        private void panelBinarySearchTree_Click(object sender, EventArgs e)
        {
            if (!IsModuleAccessible(panelBinarySearchTree, 8))
            {
                ShowLockedMessage(8);
                return;
            }
            BinarySearchTreeVisualizer other = new BinarySearchTreeVisualizer();
            NavigationManager.NavigateTo(other, this);
        }

        private void panelHeap_Click(object sender, EventArgs e)
        {
            if (!IsModuleAccessible(panelHeap, 9))
            {
                ShowLockedMessage(9);
                return;
            }
            HeapVisualizer other = new HeapVisualizer();
            NavigationManager.NavigateTo(other, this);
        }

        private void panelHashTable_Click(object sender, EventArgs e)
        {
            if (!IsModuleAccessible(panelHashTable, 10))
            {
                ShowLockedMessage(10);
                return;
            }
            HashTableVisualizer other = new HashTableVisualizer();
            NavigationManager.NavigateTo(other, this);
        }

        private void panelGraph_Click(object sender, EventArgs e)
        {
            if (!IsModuleAccessible(panelGraph, 11))
            {
                ShowLockedMessage(11);
                return;
            }
            GraphVisualizer other = new GraphVisualizer();
            NavigationManager.NavigateTo(other, this);
        }
        private void panelAlgorithm_Click(object sender, EventArgs e)
        {
            if (!IsModuleAccessible(panelAlgorithms, 12))
            {
                ShowLockedMessage(12);
                return;
            }
            Algorithm_Visualizer other = new Algorithm_Visualizer();
            NavigationManager.NavigateTo(other, this);
        }

        private void label1_Click(object sender, EventArgs e)
        {
            ViewMyFeedbacksForm feedbackForm = new ViewMyFeedbacksForm();
            NavigationManager.NavigateTo(feedbackForm, this);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RefreshModuleStatus();
        }

        private void UserMenu_Load(object sender, EventArgs e)
        {
            LoadModuleStatus();
        }

      
    }
}