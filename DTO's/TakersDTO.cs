using System;

public class TakersDTO
{
    public int TakerID { get; set; }
    public bool? IsDelegate { get; set; }
    public int? EmployeeID { get; set; }

    public TakersDTO() { }

    public TakersDTO(int takerID, bool? isDelegate, int? employeeID)
    {
        this.TakerID = takerID;
        this.IsDelegate = isDelegate;
        this.EmployeeID = employeeID;
    }
}
