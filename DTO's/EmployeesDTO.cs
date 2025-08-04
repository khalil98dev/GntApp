using System;

public class EmployeesDTO
{
    public int EmployeeID { get; set; }
    public int PersonID { get; set; }
    public int DepartementID { get; set; }
    public DateTime? HiringDate { get; set; }
    public int? ManagerID { get; set; }
    public decimal? Salary { get; set; }
    public string JobTitle { get; set; }
    public string EmergencyContact { get; set; }
    public bool? Status { get; set; }
    public DateTime? CreatedAt { get; set; }
    public int? CreatedByUserID { get; set; }
    public int? UpdatedByUserID { get; set; }
    public bool? IsDeleted { get; set; }

    public EmployeesDTO() { }

    public EmployeesDTO(int employeeID, int personID, int departementID, DateTime? hiringDate, int? managerID, decimal? salary, string jobTitle, string emergencyContact, bool? status, DateTime? createdAt, int? createdByUserID, int? updatedByUserID, bool? isDeleted)
    {
        this.EmployeeID = employeeID;
        this.PersonID = personID;
        this.DepartementID = departementID;
        this.HiringDate = hiringDate;
        this.ManagerID = managerID;
        this.Salary = salary;
        this.JobTitle = jobTitle;
        this.EmergencyContact = emergencyContact;
        this.Status = status;
        this.CreatedAt = createdAt;
        this.CreatedByUserID = createdByUserID;
        this.UpdatedByUserID = updatedByUserID;
        this.IsDeleted = isDeleted;
    }

    public record AddEmployeeDTO(int PersonID,string JobTitle,DateTime CreatedAt,decimal Salary,
        int CreatedByUserID,int DepartementID,DateTime HiringDate,int ManagerID
        
        ); 
}
