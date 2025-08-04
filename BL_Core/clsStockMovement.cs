using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_Core;
using Microsoft.Extensions.Options;

namespace BL_Core
{
    public class clsStockMovement
    {
        public enum eMode { eAddNew=0,eUpdate=1}

        public eMode Mode { get; set; } 
        public int MovementID { get; set; }
        public int SourceLocationID { get; set; }
        public int DestinationLocationID { get; set; }
        public byte MovementType { get; set; }
        public DateTime MovementDate { get; set; }
        public string Note { get; set; }
        public int PerformedByUserID { get; set; }
        public int UpdatedByUserID { get; set; }

        public clsStockMovement(int movementID, int sourceLocationID, int destinationLocationID,
            byte movementType, DateTime movementDate, string note, int performedByUserID, int updatedByUserID)
        {
            Mode = eMode.eUpdate;
            MovementID = movementID;
            SourceLocationID = sourceLocationID;
            DestinationLocationID = destinationLocationID;
            MovementType = movementType;
            MovementDate = movementDate;
            Note = note;
            PerformedByUserID = performedByUserID;
            UpdatedByUserID = updatedByUserID;
        }

        public clsStockMovement()
        {
            Mode = eMode.eAddNew;
            MovementID = -1;
            SourceLocationID = -1;
            DestinationLocationID = -1;
            MovementType = 0;
            MovementDate = DateTime.Now;
            Note = string.Empty;
            PerformedByUserID = -1;
            UpdatedByUserID = -1;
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
            int StockMovementID = -1;

            StockMovementID = clsStockMovementData.AddNewStockMovement(new StockMovementDTO.Add(SourceLocationID,DestinationLocationID,MovementType
                ,MovementDate,Note,PerformedByUserID));

            return StockMovementID != -1;

        }

        private bool _Update()
        {
            return clsStockMovementData.UpdateStockMovement(new StockMovementDTO.update(MovementID,SourceLocationID, DestinationLocationID, MovementType
                , MovementDate, Note, UpdatedByUserID));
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

        public bool Delete()
        {
            return Delete(MovementID);
        }

        static public bool Delete(int MovementID)
        {
            return clsStockMovementData.DeleteStockMovement(MovementID);
        }



    }
}