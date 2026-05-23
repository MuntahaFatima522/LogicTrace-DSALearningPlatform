using System;
using System.Windows.Forms;
using DSAFinalProject.BL;
namespace DSAFinalProject.UI
{
    public static class AdminNavigationManager
    {
        private static AdminNavigationStack<string> navigationStack = new AdminNavigationStack<string>();

        public static void Initialize()
        {
            navigationStack.Clear();
            navigationStack.Push("Dashboard");
        }

        public static void AddNavigation(string navigationPoint)
        {
            if (navigationStack.Count > 0 && navigationStack.Peek() == navigationPoint)
                return;

            navigationStack.Push(navigationPoint);
        }

        public static void NavigateBack(AdminForm adminForm)
        {
            if (navigationStack.Count <= 1)
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to logout?",
                    "Logout Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    LogoutAndReturnToLogin(adminForm);
                }
                else
                {
                    adminForm.LoadDashboard();
                }
            }
            else
            {
                navigationStack.Pop();
                string previousNavigation = navigationStack.Peek();

                switch (previousNavigation)
                {
                    case "Dashboard":
                        adminForm.LoadDashboard();
                        break;
                    case "UsersProgress":
                        adminForm.LoadUsersProgress();
                        break;
                    case "RankingLeaderboard":
                        adminForm.LoadRankingLeaderboard();
                        break;
                    case "FeedbackRating":
                        adminForm.LoadFeedbackRating();
                        break;
                    default:
                        adminForm.LoadDashboard();
                        break;
                }
            }
        }

        public static void LogoutAndReturnToLogin(Form currentForm)
        {
            if (LoggedInUser.CurrentUser != null)
            {
                LoggedInUser.Login(null);
            }

            navigationStack.Clear();

            LoginForm loginForm = new LoginForm();
            loginForm.StartPosition = FormStartPosition.Manual;
            loginForm.Location = currentForm.Location;

            currentForm.Hide();
            loginForm.Show();
        }
    }
}