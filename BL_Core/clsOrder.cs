using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_Core;

namespace BL_Core
{
    public class clsOrder
    {
        public int OrderID { get; set; }
        public int ClientID { get; set; }
        public int DelegateID { get; set; }
        public int StoreID { get; set; }
        public DateTime OrderDate { get; set; }
        public bool Status { get; set; }
        public string Notes { get; set; }
        public bool IsShiped { get; set; }
        public int DriverID { get; set; }
        public int VehicleID { get; set; }
        public int CreatedByUserID { get; set; }
        public int UpdatedByUserID { get; set; }
        public bool IsDeleted { get; set; }

      

        public clsOrder(int orderID, int clientID, int delegateID, int storeID, DateTime
            orderDate, bool status, string notes, bool isShiped,
            int driverID, int vehicleID, int createdByUserID, int updatedByUserID, bool isDeleted)
        {
            this.OrderID = orderID;
            this.ClientID = clientID;
            this.DelegateID = delegateID;
            this.StoreID = storeID;
            this.OrderDate = orderDate;
            this.Status = status;
            this.Notes = notes;
            this.IsShiped = isShiped;
            this.DriverID = driverID;
            this.VehicleID = vehicleID;
            this.CreatedByUserID = createdByUserID;
            this.UpdatedByUserID = updatedByUserID;
            this.IsDeleted = isDeleted;
        }


        static public clsOrder Find(int OrderID)
        {
            var DTO = clsOrdersData.GetOrdersByID(OrderID);

            if (DTO != null)
            {
                return new clsOrder(DTO.OrderID,DTO.ClientID, DTO.DelegateID, DTO.StoreID, DTO.OrderDate, DTO.Status,
                    DTO.Notes, DTO.IsShiped, DTO.DriverID, DTO.VehicleID, DTO.CreatedByUserID, DTO.UpdatedByUserID, DTO.IsDeleted);


            }
            else return null; 
        }





    }
}
