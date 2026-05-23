using System;
using System.Collections.Generic;
using DSAFinalProject.DataStructures;
using MySql.Data.MySqlClient;

namespace DSAFinalProject.DL
{
    public class UserProgressCRUD
    {
        private DataStructureCRUD dataStructureCRUD;
        private DatabaseHelper dbHelper;
        private CustomLinkedList<BL.UserProgress> userProgressList;

        public UserProgressCRUD()
        {
            dataStructureCRUD = new DataStructureCRUD();
            dbHelper = DatabaseHelper.Instance;
            userProgressList = new CustomLinkedList<BL.UserProgress>();

            LoadAllUserProgress();
        }

        private void LoadAllUserProgress()
        {
            userProgressList.Clear();

            try
            {
                string query = "SELECT * FROM userprogress";

                using (var reader = dbHelper.getData(query))
                {
                    while (reader.Read())
                    {
                        BL.UserProgress progress = new BL.UserProgress
                        {
                            ProgressID = Convert.ToInt32(reader["progress_id"]),
                            UserID = Convert.ToInt32(reader["user_id"]),
                            DS_ID = Convert.ToInt32(reader["ds_id"]),
                            CompletedOperations = Convert.ToInt32(reader["completed_operations"]),
                            ProgressPercentage = Convert.ToSingle(reader["progress_percentage"]),
                            LastUpdated = reader["last_updated"] != DBNull.Value ?
                                         Convert.ToDateTime(reader["last_updated"]) :
                                         DateTime.Now
                        };

                        userProgressList.AddLast(progress);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading user progress: {ex.Message}");
            }
        }

        public BL.UserProgress GetProgressForDataStructure(int userId, int dsId)
        {
            for (int i = 0; i < userProgressList.Count; i++)
            {
                BL.UserProgress progress = userProgressList.Get(i);
                if (progress.UserID == userId && progress.DS_ID == dsId)
                {
                    return progress;
                }
            }

            return null; 
        }


        public CustomArray<BL.UserProgress> GetProgressForUser(int userId)
        {
            CustomArray<BL.UserProgress> userProgresses = new CustomArray<BL.UserProgress>(12);

            for (int i = 0; i < userProgressList.Count; i++)
            {
                BL.UserProgress progress = userProgressList.Get(i);
                if (progress.UserID == userId)
                {
                    userProgresses.Add(progress);
                }
            }

            return userProgresses;
        }


        public bool AddProgress(BL.UserProgress progress)
        {
            try
            {
                int existingIndex = FindProgressIndex(progress.UserID, progress.DS_ID);
                if (existingIndex != -1)
                {
                    return UpdateProgressInList(existingIndex, progress);
                }

                string query = $@"
                    INSERT INTO userprogress (user_id, ds_id, completed_operations, progress_percentage, last_updated) 
                    VALUES (@userId, @dsId, @completedOps, @progressPercent, @lastUpdated)";

                var parameters = new Dictionary<string, object>
                {
                    { "@userId", progress.UserID },
                    { "@dsId", progress.DS_ID },
                    { "@completedOps", progress.CompletedOperations },
                    { "@progressPercent", progress.ProgressPercentage },
                    { "@lastUpdated", progress.LastUpdated }
                };

                int rows = dbHelper.Update(query, parameters);

                if (rows > 0)
                {
                    query = "SELECT LAST_INSERT_ID()";
                    object result = dbHelper.GetScalarValue(query);
                    if (result != null)
                    {
                        progress.ProgressID = Convert.ToInt32(result);
                        userProgressList.AddLast(progress);
                    }

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding progress: {ex.Message}");
                return false;
            }
        }

        public bool UpdateProgress(int progressId, BL.UserProgress progress)
        {
            try
            {
                int index = FindProgressIndex(progressId);
                if (index == -1)
                    return false;

                progress.LastUpdated = DateTime.Now;

                string query = $@"
                    UPDATE userprogress 
                    SET completed_operations = @completedOps, 
                        progress_percentage = @progressPercent,
                        last_updated = @lastUpdated
                    WHERE progress_id = @progressId";

                var parameters = new Dictionary<string, object>
                {
                    { "@completedOps", progress.CompletedOperations },
                    { "@progressPercent", progress.ProgressPercentage },
                    { "@lastUpdated", progress.LastUpdated },
                    { "@progressId", progressId }
                };

                int rows = dbHelper.Update(query, parameters);

                if (rows > 0)
                {
                    return UpdateProgressInList(index, progress);
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating progress: {ex.Message}");
                return false;
            }
        }

        public bool SaveProgress(BL.UserProgress progress)
        {
            progress.LastUpdated = DateTime.Now;

            int index = FindProgressIndex(progress.UserID, progress.DS_ID);

            if (index != -1)
            {
                BL.UserProgress existing = userProgressList.Get(index);
                existing.CompletedOperations = progress.CompletedOperations;
                existing.ProgressPercentage = progress.ProgressPercentage;
                existing.LastUpdated = progress.LastUpdated;

                return UpdateProgress(existing.ProgressID, existing);
            }
            else
            {
                return AddProgress(progress);
            }
        }

        private int FindProgressIndex(int userId, int dsId)
        {
            for (int i = 0; i < userProgressList.Count; i++)
            {
                BL.UserProgress progress = userProgressList.Get(i);
                if (progress.UserID == userId && progress.DS_ID == dsId)
                {
                    return i;
                }
            }

            return -1;
        }

        private int FindProgressIndex(int progressId)
        {
            for (int i = 0; i < userProgressList.Count; i++)
            {
                BL.UserProgress progress = userProgressList.Get(i);
                if (progress.ProgressID == progressId)
                {
                    return i;
                }
            }

            return -1;
        }

        private bool UpdateProgressInList(int index, BL.UserProgress updatedProgress)
        {
            BL.UserProgress existing = userProgressList.Get(index);

            updatedProgress.ProgressID = existing.ProgressID;

            return userProgressList.Set(index, updatedProgress);
        }


    }
}