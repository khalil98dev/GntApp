using System;

public class DriversDTO
{
    public int DriverID { get; set; }
    public string LicenseDriverNumber { get; set; }
    public int? EmployeeID { get; set; }
    public bool? DriverRole { get; set; }
    public int? CreatedByUserID { get; set; }
    public int? UpdatedByUserID { get; set; }
    public bool? IsActive { get; set; }


    public DriversDTO() { }

    public DriversDTO(int driverID, string licenseDriverNumber, int? employeeID, bool? driverRole, int? createdByUserID, int? updatedByUserID, bool? isActive)
    {
        this.DriverID = driverID;
        this.LicenseDriverNumber = licenseDriverNumber;
        this.EmployeeID = employeeID;
        this.DriverRole = driverRole;
        this.CreatedByUserID = createdByUserID;
        this.UpdatedByUserID = updatedByUserID;
        this.IsActive = isActive;

    }
}
