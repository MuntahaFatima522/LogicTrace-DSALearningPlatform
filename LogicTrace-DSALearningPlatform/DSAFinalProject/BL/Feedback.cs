using System;

namespace DSAFinalProject.BL
{
    public class Feedback
    {
        public int FeedbackID { get; set; }
        public int UserID { get; set; }
        public int Rating { get; set; }
        public string Message { get; set; }
        public DateTime SubmittedAt { get; set; }

        public Feedback() { }

       
    }
}