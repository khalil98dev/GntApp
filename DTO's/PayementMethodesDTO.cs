using System;

public class PayementMethodesDTO
{
    public int PayementMethodeID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int? CreatedByUserID { get; set; }
    public int? UpdatedByUserID { get; set; }
    public bool? IsDeleted { get; set; }

    public PayementMethodesDTO() { }

    public PayementMethodesDTO(int payementMethodeID, string name, string description, int? createdByUserID, int? updatedByUserID, bool? isDeleted)
    {
        this.PayementMethodeID = payementMethodeID;
        this.Name = name;
        this.Description = description;
        this.CreatedByUserID = createdByUserID;
        this.UpdatedByUserID = updatedByUserID;
        this.IsDeleted = isDeleted;
    }
}
