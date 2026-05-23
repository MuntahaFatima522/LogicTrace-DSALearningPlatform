using DSAFinalProject.DataStructures;
using System;
using System.Collections.Generic;

namespace DSAFinalProject.DL
{
    public class RankingCRUD
    {
        private DatabaseHelper dbHelper;
        private CustomHeap<BL.UserRanking> rankingHeap;

        public RankingCRUD()
        {
            dbHelper = DatabaseHelper.Instance;
            rankingHeap = new CustomHeap<BL.UserRanking>(false);
            LoadRankingsFromDatabase();
        }


        private void LoadRankingsFromDatabase()
        {
            if (rankingHeap == null)
                rankingHeap = new CustomHeap<BL.UserRanking>(false);

            rankingHeap.Clear();

            string query = @"
        SELECT 
            u.user_id,
            u.username,
            COALESCE(AVG(up.progress_percentage), 0) as avg_progress,
            COALESCE(MAX(tr.percentage), 0) as best_score,
            COALESCE(AVG(tr.percentage), 0) as avg_score,
            COALESCE((
                SELECT COUNT(*) 
                FROM userprogress up2 
                WHERE up2.user_id = u.user_id 
                AND up2.progress_percentage >= 100
            ), 0) as completed_ds
        FROM users u
        LEFT JOIN userprogress up ON u.user_id = up.user_id
        LEFT JOIN test_results tr ON u.user_id = tr.user_id
        WHERE u.user_type = 'student'
        GROUP BY u.user_id, u.username
        ORDER BY avg_progress DESC, avg_score DESC, best_score DESC, completed_ds DESC";

            try
            {
                using (var reader = dbHelper.getData(query))
                {
                    while (reader.Read())
                    {
                        BL.UserRanking ranking = new BL.UserRanking
                        {
                            UserID = Convert.ToInt32(reader["user_id"]),
                            Username = reader["username"].ToString(),
                            AverageProgress = Convert.ToSingle(reader["avg_progress"]),
                            BestScore = Convert.ToSingle(reader["best_score"]),
                            AverageScore = Convert.ToSingle(reader["avg_score"]),
                            DataStructuresCompleted = Convert.ToInt32(reader["completed_ds"])
                        };

                        rankingHeap.Insert(ranking);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading rankings: {ex.Message}");
            }
        }

        public List<BL.UserRanking> GetAllRankings()
        {
            List<BL.UserRanking> allRankings = new List<BL.UserRanking>();

            if (rankingHeap == null || rankingHeap.IsEmpty)
                return allRankings;

            List<BL.UserRanking> tempList = new List<BL.UserRanking>();

            CustomHeap<BL.UserRanking> tempHeap = new CustomHeap<BL.UserRanking>(false);
            foreach (var item in rankingHeap.ToArray())
            {
                tempHeap.Insert(item);
            }

            while (!tempHeap.IsEmpty)
            {
                allRankings.Add(tempHeap.Extract());
            }

            return allRankings;
        }
        public List<BL.UserRanking> GetTopRankings(int count)
        {
            List<BL.UserRanking> topRankings = new List<BL.UserRanking>();

            if (rankingHeap == null || rankingHeap.IsEmpty)
                return topRankings;

            List<BL.UserRanking> allItems = new List<BL.UserRanking>();

            while (!rankingHeap.IsEmpty)
            {
                allItems.Add(rankingHeap.Extract());
            }

            allItems.Sort();

            for (int i = 0; i < Math.Min(count, allItems.Count); i++)
            {
                topRankings.Add(allItems[i]);
            }

            rankingHeap.Clear();
            foreach (var item in allItems)
            {
                rankingHeap.Insert(item);
            }

            return topRankings;
        }

        public void RefreshRankings()
        {
            LoadRankingsFromDatabase();
        }

       

        public int GetTotalRankedUsers()
        {
            string query = @"
        SELECT COUNT(DISTINCT u.user_id) 
        FROM users u
        WHERE u.user_type = 'student'";

            return dbHelper.GetScalarValueAsInt(query);
        }

    }
}