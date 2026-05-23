using System;

namespace DSAFinalProject.BL
{
    public class DataStructure
    {
        public int DsId { get; set; }
        public string DsName { get; set; }
        public int TotalOperations { get; set; }
        public int? Prerequisite { get; set; } 

        public DataStructure()
        {
            DsId = 0;
            DsName = "";
            TotalOperations = 0;
            Prerequisite = null;
        }

    }
}