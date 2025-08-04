using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using DAL_Core;

namespace BL_Core
{
    public class clsOrderArticle :  INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
       => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));


        private int _quantity;
        private decimal _unitPrice;
        private decimal _discount;

        public decimal UnitPrice
        {
            get => _unitPrice;
            set
            {
                _unitPrice = value;
                OnPropertyChanged(nameof(UnitPrice));
                OnPropertyChanged(nameof(TTC)); // update TTC when price changes
            }
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged(nameof(Quantity));
                OnPropertyChanged(nameof(TTC)); // update TTC when quantity changes
            }
        }

        public decimal Discount
        {
            get => _discount;
            set
            {
                _discount = value;
                OnPropertyChanged(nameof(Discount));
                OnPropertyChanged(nameof(TTC)); // update TTC when price changes
            }
        }
        public enum eMode { eAddNew=0, eUpdate=1}    
        public eMode Mode { get; set; } 
        public int OrderID { get; set; }
        public int ArticleID { get; set; }

   
        public string FamilyName
        {
            get
            {
                return ArticleInfo.FamilyInfo.FamilyName;
            }
        }

        public string ArticleCode
        {
            get
            {
                return ArticleInfo.ArticleCode;
            }
        }

        public string ArticleName
        {
            get
            {
                return ArticleInfo.Name;
            }
        }
        public clsArticle ArticleInfo
        {
            get
            {
                return clsArticle.Find(ArticleID);
            }
        }

        public decimal TTC => ((this.Quantity * this.UnitPrice)*(1-Discount));



        public clsOrderArticle(int orderID, int articleID, int quantity, decimal unitPrice, decimal discount)
        {
            OrderID = orderID;
            ArticleID = articleID;
            Quantity = quantity;
            UnitPrice = unitPrice;
            Discount = discount;
            this.Mode = eMode.eUpdate; 
        }

        public clsOrderArticle() 
        {
            OrderID = -1;
            ArticleID = -1;
            Quantity = 0;
            UnitPrice = 0;
            Discount = 0;
            this.Mode = eMode.eAddNew;
        }

        private bool _AddNew()
        {
            return clsOrderArticlesData.AddNewOrderArticles(new OrderArticlesDTO(OrderID, ArticleID, Quantity, UnitPrice,
                Discount)); 

        }

        private bool _Update()
        {
            return clsOrderArticlesData.UpdateOrderArticles(new OrderArticlesDTO(OrderID, ArticleID, Quantity, UnitPrice,
                Discount));
        }

        static public clsOrderArticle Find(int OrderID,int ArticleID)
        {
            var OA = clsOrderArticlesData.GetOrderArticlesByID(ArticleID, OrderID);
            if (OA == null) return null;

            return new clsOrderArticle(OrderID, ArticleID, OA.Quantity, OA.UnitPrice, OA.Discount); 
        }


        public bool Save()
        {
            switch (Mode) { 
                    case eMode.eUpdate:
                        return _Update();   
                    case eMode.eAddNew:
                    
                        if (_AddNew())
                        {
                            Mode = eMode.eUpdate;
                            return true;
                        }
                        else return false;
            
            }
                    return false;
        }

        public static List<clsOrderArticle> GetArticlesByOrderID(int OrderID) 
        { 
            var art = clsOrderArticlesData.GetAllOrderArticlesByOrderID(OrderID);

            List <clsOrderArticle> Articles = new List<clsOrderArticle>();

            art.ForEach(A =>
            {
                Articles.Add(new clsOrderArticle(OrderID, A.ArticleID, A.Quantity, A.UnitPrice, A.Discount));

            });

            return Articles;            
        }


        public static List<clsOrderArticle> GetAllArticles()
        {
            var art = clsOrderArticlesData.GetAllOrderArticles();

          
            
            List<clsOrderArticle> Articles = new List<clsOrderArticle>();

            art.ForEach(A =>
            {
                Articles.Add(new clsOrderArticle(A.ArticleID, A.ArticleID, A.Quantity, A.UnitPrice, A.Discount));

            });

            return Articles;
        }
    }
}
