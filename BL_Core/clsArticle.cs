using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_Core;
using DTO_s;

namespace BL_Core
{
    public class clsArticle :INotifyPropertyChanged
    {
        public enum eMode { eAddnew=0,eUpdate=1}

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private int _quantity { get; set; } 
        public eMode Mode { get; set; } 
        public int ArticleID { get; set; }
        public string ArticleCode { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal PurchasingPrice { get; set; }
        public decimal Price { get; set; }
        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged(nameof(Quantity));
            }
        }
        public int FamilyID { get; set; }
        public int CreatedByUserID { get; set; }
        public int UpdatedByUserID { get; set; }
        public bool IsDeleted { get; set; }
        public string FamilyName
        {
            get
            {
                return FamilyInfo.FamilyName;
            }
        }
        public clsArticleFamilie FamilyInfo
        {
            get
            {
                return clsArticleFamilie.Find(FamilyID);    
            }
        }
        


        public clsArticle()
        {
            this.ArticleID = -1;
            this.ArticleCode = string.Empty;
            this.Name = string.Empty;
            this.Description = string.Empty;
            this.PurchasingPrice = -1;
            this.Price = -1;
            this.Quantity = 0;
            this.FamilyID = -1;
            this.CreatedByUserID = -1;
            this.UpdatedByUserID = -1;
            this.IsDeleted = false;
        }

        public clsArticle(int articleID, string articleCode, string name, string description,
            decimal purchasingPrice, decimal price, int quantity, int familyID,
            int createdByUserID, int updatedByUserID, bool isDeleted)
        {
            this.ArticleID = articleID;
            this.ArticleCode = articleCode;
            this.Name = name;
            this.Description = description;
            this.PurchasingPrice = purchasingPrice;
            this.Price = price;
            this.Quantity = quantity;
            this.FamilyID = familyID;
            this.CreatedByUserID = createdByUserID;
            this.UpdatedByUserID = updatedByUserID;
            this.IsDeleted = isDeleted;
        }


        private bool _AddNewArticle()
        {
            return (this.ArticleID = clsArticlesData.AddNewArticles(new DTO_s.ArticlesDTO.AddArticleDTO(ArticleCode, 
                Name, PurchasingPrice,
                Price, Quantity , FamilyID,Description,CreatedByUserID)))!=-1;
        }

        private bool _UpdateArticle()
        {
            return clsArticlesData.UpdateArticles(new DTO_s.ArticlesDTO.UpdateArticleDTO(ArticleID,
                ArticleCode, Name, PurchasingPrice, Price, Quantity , FamilyID, Description, UpdatedByUserID)
                );
        }


        static public bool DeleteArticle(int ArticleID)
        {
            return clsArticlesData.DeleteArticles(ArticleID);
        }

        public bool Delete()
        {
            return DeleteArticle(this.ArticleID);
        }


        public bool Save()
        {
            switch (Mode)
            {
                case eMode.eAddnew:
                    if (_AddNewArticle())
                    {
                        Mode = eMode.eUpdate;
                        return true;
                    }
                    else return false; 
                case eMode.eUpdate: 
                    return _UpdateArticle();    
            }

            return false; 
        }


        static public List<ArticlesDTO.ArticlesListDTO> GetArticlesByFamilyName(string FamillyName)
        {
            return clsArticlesData.GetArticlesByFamilyName(FamillyName);
        }

        static public List<ArticlesDTO.ArticlesListDTO> GetArticlesByFamillyID(int FamillyID)
        {
            return clsArticlesData.GetArticlesByFamilyID(FamillyID);    
        }

        static public List<ArticlesDTO.ArticlesListDTO> GetAllArticles()
        {
            return clsArticlesData.GetAllArticles();
        }

        static public List<ArticlesDTO.ArticlesListDTO> GetAllArticlesOrderList()
        {
            return clsArticlesData.GetAllArticles();
        }
        static public ArticlesDTO.ArticlesListDTO GetArticleByID(int ArticleID)
        {
            return clsArticlesData.GetArticleByID(ArticleID);
        }

        static public List<ArticlesDTO.ArticlesListDTO> GetArticlesByBillID(int BillID)
        {
            return clsArticlesData.GetArticlesByBillID(BillID);
        }



        static public clsArticle Find(int ArticleID)
        {
            var ArticleDTo = clsArticlesData.GetArticleById(ArticleID); // ArticlesDTO 

            if (ArticleDTo == null) return null;

            return new clsArticle(ArticleID, ArticleDTo.ArticleCode, ArticleDTo.Name, ArticleDTo.Description,
                ArticleDTo.PurchasingPrice, ArticleDTo.Price, ArticleDTo.Quantity, ArticleDTo.FamilyID,
                ArticleDTo.CreatedByUserID, ArticleDTo.UpdatedByUserID, ArticleDTo.IsDeleted
                );
        }

        static public clsArticle Find(string ArticleCode)
        {
            var ArticleDTo = clsArticlesData.GetArticleByArticleCode(ArticleCode); // ArticlesDTO 

            if (ArticleDTo == null) return null;

            return new clsArticle(ArticleDTo.ArticleID, ArticleCode, ArticleDTo.Name, ArticleDTo.Description,
                ArticleDTo.PurchasingPrice, ArticleDTo.Price, ArticleDTo.Quantity, ArticleDTo.FamilyID,
                ArticleDTo.CreatedByUserID, ArticleDTo.UpdatedByUserID, ArticleDTo.IsDeleted
                );
        }

    }
}
