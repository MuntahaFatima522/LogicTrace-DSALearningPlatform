using System;
using System.Collections.Generic;

namespace DSAFinalProject.DL
{
    public class FeedbackCRUD
    {
        private DataStructures.CustomQueue<BL.Feedback> feedbackQueue;
        private DatabaseHelper dbHelper;

        public FeedbackCRUD()
        {
            feedbackQueue = new DataStructures.CustomQueue<BL.Feedback>();
            dbHelper = DatabaseHelper.Instance;
            LoadFromDatabase();
        }

        private void LoadFromDatabase()
        {
            string query = "SELECT * FROM feedback ORDER BY submitted_at ASC, feedback_id ASC";
            using (var reader = dbHelper.getData(query))
            {
                while (reader.Read())
                {
                    var feedback = new BL.Feedback
                    {
                        FeedbackID = reader.GetInt32("feedback_id"),
                        UserID = reader.GetInt32("user_id"),
                        Rating = reader.GetInt32("rating"),
                        Message = reader["message"].ToString(),
                        SubmittedAt = reader.GetDateTime("submitted_at")
                    };
                    feedbackQueue.Enqueue(feedback);
                }
            }
        }

        public bool SubmitFeedback(BL.Feedback feedback)
        {
            feedbackQueue.Enqueue(feedback);

            string query = @"
                INSERT INTO feedback (user_id, rating, message, submitted_at)
                VALUES (@UserID, @Rating, @Message, @SubmittedAt)";

            var parameters = new Dictionary<string, object>
            {
                { "@UserID", feedback.UserID },
                { "@Rating", feedback.Rating },
                { "@Message", feedback.Message },
                { "@SubmittedAt", feedback.SubmittedAt }
            };

            int dbResult = dbHelper.Update(query, parameters);
            if (dbResult > 0)
            {
                object id = dbHelper.GetScalarValue("SELECT LAST_INSERT_ID()");
                if (id != null)
                    feedback.FeedbackID = Convert.ToInt32(id);
            }

            return dbResult > 0;
        }


        public BL.FeedbackWithReply[] GetUserFeedbacks(int userId)
        {
            var result = new List<BL.FeedbackWithReply>();
            string query = @"
                SELECT * FROM feedback 
                WHERE user_id = @UserID 
                ORDER BY submitted_at ASC";

            var parameters = new Dictionary<string, object>
            {
                { "@UserID", userId }
            };

            using (var reader = dbHelper.getData(query, parameters))
            {
                while (reader.Read())
                {
                    var feedback = new BL.FeedbackWithReply
                    {
                        FeedbackID = reader.GetInt32("feedback_id"),
                        UserID = reader.GetInt32("user_id"),
                        Rating = reader.GetInt32("rating"),
                        Message = reader["message"].ToString(),
                        AdminReply = reader["admin_reply"]?.ToString() ?? string.Empty,
                        SubmittedAt = reader.GetDateTime("submitted_at"),
                        RepliedAt = reader["replied_at"] as DateTime?
                    };
                    result.Add(feedback);
                }
            }

            return result.ToArray();
        }

      

    }
}