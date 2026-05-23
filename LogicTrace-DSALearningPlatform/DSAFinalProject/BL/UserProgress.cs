using System;

namespace DSAFinalProject.BL
{
    public class UserProgress
    {
        public int ProgressID { get; set; }
        public int UserID { get; set; }
        public int DS_ID { get; set; }
        public int CompletedOperations { get; set; }
        public float ProgressPercentage { get; set; }
        public DateTime LastUpdated { get; set; }

        public UserProgress()
        {
            LastUpdated = DateTime.Now;
        }

        public bool IsCompleted => ProgressPercentage >= 100.0f;
    }
}