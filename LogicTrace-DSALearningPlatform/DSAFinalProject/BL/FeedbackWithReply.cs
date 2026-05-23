using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSAFinalProject.BL
{
    public class FeedbackWithReply
    {
        public int FeedbackID { get; set; }
        public int UserID { get; set; }
        public int Rating { get; set; }
        public string Message { get; set; }
        public string AdminReply { get; set; }
        public DateTime SubmittedAt { get; set; }
        public DateTime? RepliedAt { get; set; }

        public bool HasReply => !string.IsNullOrEmpty(AdminReply);


        public FeedbackWithReply() { }

       
    }
}
