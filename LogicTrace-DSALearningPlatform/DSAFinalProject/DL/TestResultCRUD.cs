using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using DSAFinalProject.BL;
using DSAFinalProject.DataStructures;

namespace DSAFinalProject.DL
{
    public class TestResultCRUD
    {
        private CustomLinkedList<TestResult> testResults;
        private DatabaseHelper dbHelper;

        public TestResultCRUD()
        {
            testResults = new CustomLinkedList<TestResult>();
            dbHelper = DatabaseHelper.Instance;
        }

      
        public bool AddTestResult(TestResult result)
        {
            try
            {
                string query = @"INSERT INTO test_results 
                               (user_id, ds_id, test_date, score, total_questions, 
                                percentage, status, time_taken_minutes)
                               VALUES (@UserId, @DsId, @TestDate, @Score, @TotalQuestions,
                                       @Percentage, @Status, @TimeTakenMinutes)";

                Dictionary<string, object> parameters = new Dictionary<string, object>
                {
                    { "@UserId", result.UserId },
                    { "@DsId", result.DsId },
                    { "@TestDate", result.TestDate },
                    { "@Score", result.Score },
                    { "@TotalQuestions", result.TotalQuestions },
                    { "@Percentage", result.Percentage },
                    { "@Status", result.Status },
                    { "@TimeTakenMinutes", result.TimeTakenMinutes }
                };

                int rows = DatabaseHelper.Instance.Update(query, parameters);
                if (rows <= 0)
                    return false;

                object id = DatabaseHelper.Instance.GetScalarValue("SELECT LAST_INSERT_ID()");
                if (id != null)
                    result.ResultId = Convert.ToInt32(id);

                testResults.AddLast(result);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding test result: {ex.Message}");
                return false;
            }
        }

        public bool HasPassedModule(int userId, int dsId)
        {
            var node = testResults.Head;
            while (node != null)
            {
                TestResult result = node.Data;
                if (result != null && result.UserId == userId && result.DsId == dsId
                    && result.Status.Equals("passed", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
                node = node.Next;
            }

            string query = @"SELECT COUNT(*) FROM test_results 
                           WHERE user_id = @UserId AND ds_id = @DsId 
                           AND LOWER(status) = 'passed'";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@UserId", userId },
                { "@DsId", dsId }
            };

            object count = DatabaseHelper.Instance.GetScalarValue(query, parameters);
            return Convert.ToInt32(count) > 0;
        }
       
        public TestResult[] GetTestResultsForUser(int userId)
        {
            List<TestResult> results = new List<TestResult>();

            try
            {
                string query = @"
                    SELECT * FROM test_results 
                    WHERE user_id = @UserId 
                    ORDER BY test_date DESC";

                var parameters = new Dictionary<string, object>
                {
                    { "@UserId", userId }
                };

                using (var reader = dbHelper.getData(query, parameters))
                {
                    while (reader.Read())
                    {
                        results.Add(new TestResult(
                            userId: Convert.ToInt32(reader["user_id"]),
                            dsId: Convert.ToInt32(reader["ds_id"]),
                            score: Convert.ToInt32(reader["score"]),
                            totalQuestions: Convert.ToInt32(reader["total_questions"]),
                            percentage: Convert.ToSingle(reader["percentage"]),
                            status: reader["status"].ToString(),
                            timeTakenMinutes: reader["time_taken_minutes"] != DBNull.Value ?
                                Convert.ToInt32(reader["time_taken_minutes"]) : 0
                        ));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting test results: {ex.Message}");
            }

            return results.ToArray();
        }


        public TestResult GetTestResultByUserAndDs(int userId, int dsId)
        {
            try
            {
                string query = @"
                SELECT * FROM test_results 
                WHERE user_id = @UserId 
                AND ds_id = @DsId 
                ORDER BY test_date DESC 
                LIMIT 1";

                var parameters = new Dictionary<string, object>
            {
                { "@UserId", userId },
                { "@DsId", dsId }
            };

                using (var reader = dbHelper.getData(query, parameters))
                {
                    if (reader.Read())
                    {
                        return new TestResult(
                            userId: Convert.ToInt32(reader["user_id"]),
                            dsId: Convert.ToInt32(reader["ds_id"]),
                            score: Convert.ToInt32(reader["score"]),
                            totalQuestions: Convert.ToInt32(reader["total_questions"]),
                            percentage: Convert.ToSingle(reader["percentage"]),
                            status: reader["status"].ToString(),
                            timeTakenMinutes: reader["time_taken_minutes"] != DBNull.Value ?
                                Convert.ToInt32(reader["time_taken_minutes"]) : 0
                        )
                        {
                            ResultId = Convert.ToInt32(reader["result_id"]),
                            TestDate = Convert.ToDateTime(reader["test_date"])
                        };
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting test result by user and DS: {ex.Message}");
                return null;
            }
        }

        public bool UpdateTestResult(TestResult result)
        {
            try
            {
                string query = @"
                UPDATE test_results 
                SET score = @Score,
                    total_questions = @TotalQuestions,
                    percentage = @Percentage,
                    status = @Status,
                    time_taken_minutes = @TimeTakenMinutes,
                    test_date = @TestDate
                WHERE result_id = @ResultId";

                var parameters = new Dictionary<string, object>
            {
                { "@ResultId", result.ResultId },
                { "@Score", result.Score },
                { "@TotalQuestions", result.TotalQuestions },
                { "@Percentage", result.Percentage },
                { "@Status", result.Status },
                { "@TimeTakenMinutes", result.TimeTakenMinutes },
                { "@TestDate", result.TestDate }
            };

                int rowsAffected = dbHelper.Update(query, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating test result: {ex.Message}");
                return false;
            }
        }
    }
}