using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_Core;

namespace BL_Core
{
    public class clsStockMovementLines
    {
        public int MovementLineID { get; set; }
        public int StockMovementID { get; set; }
        public int ArticleID { get; set; }
        public int Quantity { get; set; }

        public enum eMode { eAddnew=0,eUpdate=1 }   

        public eMode Mode { get; set; } 
        public clsStockMovementLines(int movementLineID, int stockMovementID, int articleID, int quantity)
        {
            MovementLineID = movementLineID;
            StockMovementID = stockMovementID;
            ArticleID = articleID;
            Quantity = quantity;
            Mode = eMode.eUpdate;
        }

        public clsStockMovementLines() 
        {
            MovementLineID = -1;
            StockMovementID = -1;
            ArticleID = -1;
            Quantity = -1;
            Mode = eMode.eAddnew;
        }

        public static clsStockMovement Find(int StockMovementID)
        {
            var stkm = clsStockMovementData.GetStockMovementByID(StockMovementID);

            if (stkm == null)
                return null;

            return new clsStockMovement(stkm.MovementID, stkm.SourceLocationID, stkm.DestinationLocationID,
                stkm.MovementType, stkm.MovementDate, stkm.Note, stkm.PerformedByUserID, stkm.UpdatedByUserID
                );
        }

        private bool _AddNew()
        {
            int MovementLineID = -1;

            MovementLineID = clsMovementLinesData.AddNewMovementLines(new MovementLinesDTO(StockMovementID,-1,ArticleID,Quantity));

            return MovementLineID != -1;

        }

        private bool _Update()
        {
            return clsMovementLinesData.UpdateMovementLines(new MovementLinesDTO(StockMovementID, MovementLineID, ArticleID, Quantity));
        }

        public bool Save()
        {
            switch (Mode)
            {
                case eMode.eAddnew:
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

        public bool Delete()
        {
            return Delete(MovementLineID);
        }

        static public bool Delete(int MovementLineID)
        {
            return clsMovementLinesData.DeleteMovementLines(MovementLineID);
        }
    }
}
