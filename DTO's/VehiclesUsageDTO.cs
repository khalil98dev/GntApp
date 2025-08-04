using System;

public class VehiclesUsageDTO
{
    public int ID { get; set; }
    public int? VehicleID { get; set; }
    public DateTime Date { get; set; }
    public int? EmployeeID { get; set; }
    public bool? DriverType { get; set; }

    public VehiclesUsageDTO() { }

    public VehiclesUsageDTO(int iD, int? vehicleID, DateTime date, int? employeeID, bool? driverType)
    {
        this.ID = iD;
        this.VehicleID = vehicleID;
        this.Date = date;
        this.EmployeeID = employeeID;
        this.DriverType = driverType;
    }
}
