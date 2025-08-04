using System;

public class PackDTO
{
    public int PackID { get; set; }
    public string Name { get; set; }
    public DateTime CtreatedDate { get; set; }
    public int CreatedByUserID { get; set; }
    public int UpdatedByUserID { get; set; }
    public decimal TotalPrice { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }

    public PackDTO() { }

    public PackDTO(int packID, string name, DateTime ctreatedDate, int createdByUserID, int updatedByUserID, decimal totalPrice, bool isActive, bool isDeleted)
    {
        this.PackID = packID;
        this.Name = name;
        this.CtreatedDate = ctreatedDate;
        this.CreatedByUserID = createdByUserID;
        this.UpdatedByUserID = updatedByUserID;
        this.TotalPrice = totalPrice;
        this.IsActive = isActive;
        this.IsDeleted = isDeleted;
    }
}
