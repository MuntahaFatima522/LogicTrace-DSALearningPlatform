using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using DSAFinalProject.BL;
using DSAFinalProject.UI;

namespace DSAFinalProject
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Create and show the main form as a splash screen
            MainForm mainForm = new MainForm();

            // Initialize NavigationManager with main form
            NavigationManager.Initialize(mainForm);

            // Show the main form
            mainForm.Show();

            // Force the form to display immediately
            Application.DoEvents();

            // Wait for 5 seconds
            Thread.Sleep(3000);

            // Close the main form and open SignupForm
            mainForm.Hide();

            // Create and show the SignupForm
            SignupForm signupForm = new SignupForm();

            // Run the application with SignupForm
            Application.Run(signupForm);
        }
    }
}