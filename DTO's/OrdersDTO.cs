using System;

public class OrdersDTO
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

    public OrdersDTO() { }

    public OrdersDTO(int orderID, int clientID, int delegateID, int storeID, DateTime orderDate, bool status, string notes, bool isShiped, 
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
}
