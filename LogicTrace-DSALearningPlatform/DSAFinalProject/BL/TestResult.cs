using System;

namespace DSAFinalProject.BL
{
    public class TestResult
    {
        public int ResultId { get; set; }
        public int UserId { get; set; }
        public int DsId { get; set; }
        public DateTime TestDate { get; set; }
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public float Percentage { get; set; }
        public string Status { get; set; }
        public int TimeTakenMinutes { get; set; }

        public TestResult() { }

        public TestResult(int userId, int dsId, int score, int totalQuestions,
                         float percentage, string status, int timeTakenMinutes)
        {
            UserId = userId;
            DsId = dsId;
            Score = score;
            TotalQuestions = totalQuestions;
            Percentage = percentage;
            Status = status;
            TimeTakenMinutes = timeTakenMinutes;
            TestDate = DateTime.Now;
        }
    }
}