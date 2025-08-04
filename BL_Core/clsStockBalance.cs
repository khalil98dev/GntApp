using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_Core;
using DTO_s;

namespace BL_Core
{
    public class clsStockBalance
    {
        public enum eMode { eAddNew=0,eUpdate=1}
        public eMode Mode { get; set; }
        public int ArticleID { get; set; }
        public int LocationID { get; set; }
        public int Quantity { get; set; }

       
        public clsStockBalance()
        {
            Mode = eMode.eAddNew;
            ArticleID = 0;
            LocationID = 0;
            Quantity = 0;
        }

        public clsStockBalance(int ArticleID, int LocationID,int Quantity)
        {
            Mode = eMode.eUpdate;
            this.ArticleID = ArticleID;
            this.LocationID = LocationID;
            this.Quantity = Quantity;
        }

        private bool _AddNew()
        {

            return clsStockBalanceData.AddNewStockBalance(new StockBalanceDTO(ArticleID,LocationID,Quantity)); 

        }

        private bool _Update()
        {
            return clsStockBalanceData.UpdateStockBalance(new StockBalanceDTO(ArticleID, LocationID, Quantity));
        }

        public bool Save()
        {
            switch (Mode)
            {
                case eMode.eAddNew:
                    if (_AddNew())
                    {
                        this.Mode = eMode.eUpdate;
                        return true;
                    }
                    else
                        return false;

                case eMode.eUpdate:
                    return _Update();
                default:
                    break;
            }
            return false;
        }

        
        static public List<ArticlesDTO.ArticlesListDTO> GetStockBalanceByDelegateID(int DelegateID)
        {
            return clsStockBalanceData.GetStockBalancesByDelegateID(DelegateID);
        }
        
        static public bool IsStockEmpty(int DelegatID)
        {
            return GetStockBalanceByDelegateID(DelegatID).Count<1;
        }
        

        public bool AddToStock(SortedList<int,int> Articles)
        {
          return  clsStockBalanceData.InsertDataToStock(LocationID, Articles);  
        }

        public static  bool AddToStock(int LocationID,SortedList<int, int> Articles)
        {
            return clsStockBalanceData.InsertDataToStock(LocationID, Articles);
        }


    }
}
