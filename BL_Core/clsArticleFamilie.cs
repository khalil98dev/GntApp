using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_Core;

namespace BL_Core
{
    public class clsArticleFamilie
    {
        public int FamilyID { get; set; }
        public string FamilyName { get; set; }
        public string Description { get; set; }
        public int CreatedByUserID { get; set; }
        public int UpdatedByUserID { get; set; }
        public bool IsDeleted { get; set; }

        public clsArticleFamilie(int familyID, string familyName, string description, int createdByUserID, int updatedByUserID, bool isDeleted)
        {
            FamilyID = familyID;
            FamilyName = familyName;
            Description = description;
            CreatedByUserID = createdByUserID;
            UpdatedByUserID = updatedByUserID;
            IsDeleted = isDeleted;
        }


        static public clsArticleFamilie Find(int FamilyID)
        {
            var Fam = clsArticleFamiliesData.GetArticleFamilyByID(FamilyID);

            if (Fam == null)
                return null;

            return new clsArticleFamilie(Fam.FamilyID, Fam.Name, Fam.Description, 
                Fam.CreatedByUserID, Fam.UpdatedByUserID, Fam.IsDeleted);

        }



    }
}
