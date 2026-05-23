using System;
using System.Collections.Generic;

namespace DSAFinalProject.DL
{
    public class TestCRUD
    {
        private DataStructures.CustomArray<BL.Test> testArray;
        private DatabaseHelper dbHelper;

        public TestCRUD()
        {
            testArray = new DataStructures.CustomArray<BL.Test>(120);
            dbHelper = DatabaseHelper.Instance;
            LoadFromDatabase();
        }

        private void LoadFromDatabase()
        {
            string query = "SELECT * FROM tests";
            using (var reader = dbHelper.getData(query))
            {
                while (reader.Read())
                {
                    var test = new BL.Test
                    {
                        TestID = reader.GetInt32("test_id"),
                        DS_ID = reader.GetInt32("ds_id"),
                        Question = reader["question"].ToString(),
                        OptionA = reader["option_a"]?.ToString(),
                        OptionB = reader["option_b"]?.ToString(),
                        OptionC = reader["option_c"]?.ToString(),
                        OptionD = reader["option_d"]?.ToString(),
                        CorrectAnswer = reader["correct_answer"]?.ToString()[0] ?? 'A',
                        Difficulty = reader["difficulty"]?.ToString() ?? "medium"
                    };
                    testArray.Add(test);
                }
            }
        }


        public BL.Test[] GetTestsByDataStructure(int dsId)
        {
            var result = new List<BL.Test>();

            for (int i = 0; i < testArray.Count; i++)
            {
                var test = testArray.Get(i);
                if (test != null && test.DS_ID == dsId)
                {
                    result.Add(test);
                }
            }

            if (result.Count == 0)
            {
                string query = "SELECT * FROM tests WHERE ds_id = @DS_ID";
                var parameters = new Dictionary<string, object> { { "@DS_ID", dsId } };

                using (var reader = dbHelper.getData(query, parameters))
                {
                    while (reader.Read())
                    {
                        var test = new BL.Test
                        {
                            TestID = reader.GetInt32("test_id"),
                            DS_ID = reader.GetInt32("ds_id"),
                            Question = reader["question"].ToString(),
                            OptionA = reader["option_a"]?.ToString(),
                            OptionB = reader["option_b"]?.ToString(),
                            OptionC = reader["option_c"]?.ToString(),
                            OptionD = reader["option_d"]?.ToString(),
                            CorrectAnswer = reader["correct_answer"]?.ToString()[0] ?? 'A',
                            Difficulty = reader["difficulty"]?.ToString() ?? "medium"
                        };
                        result.Add(test);
                        testArray.Add(test);
                    }
                }
            }

            return result.ToArray();
        }

    }
}