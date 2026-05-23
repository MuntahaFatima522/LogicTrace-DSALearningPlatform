using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using DSAFinalProject.DataStructures;

namespace DSAFinalProject.DL
{
    public class OperationHistoryCRUD
    {
        private CustomStack<Operation> undoStack;
        private CustomStack<Operation> redoStack;
        private DatabaseHelper dbHelper;

        public OperationHistoryCRUD()
        {
            undoStack = new CustomStack<Operation>();
            redoStack = new CustomStack<Operation>();
            dbHelper = DatabaseHelper.Instance;
        }

        public void RecordOperation(Operation operation,int ds_id)
        {
            redoStack.Clear();

            undoStack.Push(operation);

            if (!string.IsNullOrEmpty(operation.OperationType) &&
                !operation.OperationType.StartsWith("Before Redo:"))
            {
                MarkOperationAsCompleted(operation.UserId, ds_id, operation.OperationType);
            }
        }

        public List<string> GetCompletedOperationsForUser(int userId, int dsId)
        {
            List<string> completedOperations = new List<string>();

            try
            {
                string query = @"
                    SELECT operation_type 
                    FROM completed_operations 
                    WHERE user_id = @userId AND ds_id = @dsId";

                var parameters = new Dictionary<string, object>
                {
                    { "@userId", userId },
                    { "@dsId", dsId }
                };

                using (var reader = dbHelper.getData(query, parameters))
                {
                    while (reader.Read())
                    {
                        if (!reader.IsDBNull(0))
                        {
                            completedOperations.Add(reader.GetString(0));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting completed operations: {ex.Message}");
            }

            return completedOperations;
        }

        public void MarkOperationAsCompleted(int userId, int dsId, string operationType)
        {
            try
            {
                string normalizedType = NormalizeOperationType(operationType);

                string query = @"
                    INSERT IGNORE INTO completed_operations (user_id, ds_id, operation_type)
                    VALUES (@userId, @dsId, @operationType)";

                var parameters = new Dictionary<string, object>
                {
                    { "@userId", userId },
                    { "@dsId", dsId },
                    { "@operationType", normalizedType }
                };

                dbHelper.Update(query, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error marking operation as completed: {ex.Message}");
            }
        }


        private string NormalizeOperationType(string operationType)
        {
            if (string.IsNullOrEmpty(operationType))
                return operationType;

            if (operationType.StartsWith("Insert at Index"))
                return "Insert at Index";
            else if (operationType.StartsWith("Delete at Index"))
                return "Delete at Index";
            else if (operationType.StartsWith("Search for value"))
                return "Search Element";
            else if (operationType.StartsWith("Resize to"))
                return "Resize Array";
            else if (operationType.StartsWith("Before Redo:"))
                return operationType.Replace("Before Redo: ", "");
            else
                return operationType;
        }
    }

    public class Operation
    {
        public int OperationId { get; set; }
        public int UserId { get; set; }
        public string OperationType { get; set; }
        public string EntityType { get; set; }
        public object PreviousState { get; set; }
        public object NewState { get; set; }
        public DateTime Timestamp { get; set; }

        public Operation()
        {
            Timestamp = DateTime.Now;
        }
    }
}