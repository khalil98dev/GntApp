using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using DAL_Core;

namespace BL_Core
{
    public class clsPack
    {
        public enum eMode { eAddNew=0,eUpdate=1}

        public eMode Mode { get; set; } 
        public int PackID { get; set; }
        public string Name { get; set; }
        public DateTime CtreatedDate { get; set; }
        public int CreatedByUserID { get; set; }
        public int UpdatedByUserID { get; set; }
        public decimal TotalPrice { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        public List<PackArticlesDTO.PackArticleInfoDTO> PackArticles
        {
            get
            {
                return clsPackArticle.GetPackArticlesByID(PackID).ToList();
            }
        }

        //CRUD PACK after .... 


        public clsPack()
        {
            PackID = -1; 
            Name =string.Empty;
            CtreatedDate = DateTime.MinValue;
            CreatedByUserID = -1;
            UpdatedByUserID = -1;
            TotalPrice = 0;
            IsActive = false;
            IsDeleted = false;
            this.Mode = eMode.eAddNew;
        }

        public clsPack(int packID, string name, DateTime ctreatedDate, int createdByUserID, 
            int updatedByUserID, decimal totalPrice, bool isActive, bool isDeleted)
        {
            PackID = packID;
            Name = name;
            CtreatedDate = ctreatedDate;
            CreatedByUserID = createdByUserID;
            UpdatedByUserID = updatedByUserID;
            TotalPrice = totalPrice;
            IsActive = isActive;
            IsDeleted = isDeleted;
            this.Mode = eMode.eUpdate;
        }


        static public clsPack Find(int packID)
        { 
            var PackData = clsPacksData.GetAllPackByID(packID);

            if (PackData == null) { return null;  }

            return new clsPack(packID, PackData.Name,
            PackData.CtreatedDate, PackData.CreatedByUserID,
            PackData.UpdatedByUserID,
            PackData.TotalPrice, PackData.IsActive, PackData.IsDeleted);

        }

        static public IEnumerable<PackDTO> GetAllPacks() { 

            return clsPacksData.GetAllPacks();
        }



    }
}
