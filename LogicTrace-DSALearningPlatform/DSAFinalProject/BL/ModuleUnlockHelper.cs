using DSAFinalProject.DL;
using DSAFinalProject.BL;
using System;

namespace DSAFinalProject.BL
{
    public static class ModuleUnlockHelper
    {
        private static DataStructureCRUD dsCrud = null;
        private static TestResultCRUD testResultCrud = null;

        public static void Initialize()
        {
            if (dsCrud == null)
                dsCrud = new DataStructureCRUD();

            if (testResultCrud == null)
                testResultCrud = new TestResultCRUD();
        }

        public static bool IsModuleUnlocked(int userId, int dsId)
        {
            Initialize();

            if (dsId == 1)
                return true;

            try
            {
                var dataStructure = dsCrud.GetDataStructure(dsId);
                if (dataStructure == null)
                    return false;

                if (!dataStructure.Prerequisite.HasValue || dataStructure.Prerequisite.Value == 0)
                    return true;

                return testResultCrud.HasPassedModule(userId, dataStructure.Prerequisite.Value);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking module unlock: {ex.Message}");
                return false;
            }
        }

        public static string GetPrerequisiteName(int dsId)
        {
            Initialize();

            try
            {
                var dataStructure = dsCrud.GetDataStructure(dsId);
                if (dataStructure != null && dataStructure.Prerequisite.HasValue && dataStructure.Prerequisite > 0)
                {
                    var prerequisite = dsCrud.GetDataStructure(dataStructure.Prerequisite.Value);
                    return prerequisite?.DsName ?? "previous module";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting prerequisite name: {ex.Message}");
            }

            return "previous module";
        }
    }
}