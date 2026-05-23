using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSAFinalProject.BL
{
    public class UserRanking : IComparable<UserRanking>
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public float AverageProgress { get; set; }
        public float BestScore { get; set; }
        public float AverageScore { get; set; } 
        public int DataStructuresCompleted { get; set; } 

        public int CompareTo(UserRanking other)
        {
            if (other == null) return 1;

            int progressComparison = other.AverageProgress.CompareTo(this.AverageProgress);
            if (progressComparison != 0) return progressComparison;

            int avgScoreComparison = other.AverageScore.CompareTo(this.AverageScore);
            if (avgScoreComparison != 0) return avgScoreComparison;

            int bestScoreComparison = other.BestScore.CompareTo(this.BestScore);
            if (bestScoreComparison != 0) return bestScoreComparison;

            return other.DataStructuresCompleted.CompareTo(this.DataStructuresCompleted);
        }

      
    }
}