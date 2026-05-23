using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using DSAFinalProject.BL;
using DSAFinalProject.DataStructures;

namespace DSAFinalProject.DL
{
    public class DataStructureCRUD
    {
        private CustomArray<DataStructure> dataStructureArray;
        private DatabaseHelper dbHelper;

        public DataStructureCRUD()
        {
            dataStructureArray = new CustomArray<DataStructure>(12);
            dbHelper = DatabaseHelper.Instance;
            LoadFromDatabase();
        }

        public void LoadFromDatabase()
        {
            try
            {
                dataStructureArray.Clear();
                string query = "SELECT * FROM datastructures ORDER BY ds_id";
                using (var reader = dbHelper.getData(query))
                {
                    while (reader.Read())
                    {
                        var ds = new DataStructure
                        {
                            DsId = Convert.ToInt32(reader["ds_id"]),
                            DsName = reader["ds_name"].ToString(),
                            TotalOperations = Convert.ToInt32(reader["total_operations"])
                        };

                        if (!reader.IsDBNull(reader.GetOrdinal("prerequisite")))
                            ds.Prerequisite = Convert.ToInt32(reader["prerequisite"]);
                        else
                            ds.Prerequisite = null;

                        dataStructureArray.Add(ds);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data structures: {ex.Message}");
            }
        }


        public DataStructure GetDataStructure(int dsId)
        {
            for (int i = 0; i < dataStructureArray.Count; i++)
            {
                var ds = dataStructureArray.Get(i);
                if (ds != null && ds.DsId == dsId)
                {
                    return ds;
                }
            }

            try
            {
                string query = "SELECT * FROM datastructures WHERE ds_id = @DsId";
                var parameters = new Dictionary<string, object> { { "@DsId", dsId } };

                using (var reader = dbHelper.getData(query, parameters))
                {
                    if (reader.Read())
                    {
                        var ds = new DataStructure
                        {
                            DsId = Convert.ToInt32(reader["ds_id"]),
                            DsName = reader["ds_name"].ToString(),
                            TotalOperations = Convert.ToInt32(reader["total_operations"])
                        };

                        if (!reader.IsDBNull(reader.GetOrdinal("prerequisite")))
                            ds.Prerequisite = Convert.ToInt32(reader["prerequisite"]);
                        else
                            ds.Prerequisite = null;

                        dataStructureArray.Add(ds);
                        return ds;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting data structure by ID: {ex.Message}");
            }

            return null;
        }

       
        public DataStructure[] GetAllDataStructures()
        {
            DataStructure[] result = new DataStructure[dataStructureArray.Count];
            for (int i = 0; i < dataStructureArray.Count; i++)
            {
                result[i] = dataStructureArray.Get(i);
            }
            return result;
        }

       
    }
}