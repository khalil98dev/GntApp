using System;

public class VehiclesDTO
{
    public int VehicleID { get; set; }
    public int? DriverID { get; set; }
    public string Model { get; set; }
    public string Plate { get; set; }
    public string Reference { get; set; }
    public bool? IsAvailable { get; set; }

    public VehiclesDTO() { }

    public VehiclesDTO(int vehicleID, int? driverID, string model, string plate, string reference, bool? isAvailable)
    {
        this.VehicleID = vehicleID;
        this.DriverID = driverID;
        this.Model = model;
        this.Plate = plate;
        this.Reference = reference;
        this.IsAvailable = isAvailable;
    }
}
