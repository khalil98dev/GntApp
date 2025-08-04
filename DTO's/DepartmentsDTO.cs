using System;

public class DepartmentsDTO
{
    public int DepartementID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int? CreatedByUserID { get; set; }
    public int? UpdatedByUserID { get; set; }
    public bool? IsDeleted { get; set; }

    public DepartmentsDTO() { }

    public DepartmentsDTO(int departementID, string name, string description, int? createdByUserID, int? updatedByUserID, bool? isDeleted)
    {
        this.DepartementID = departementID;
        this.Name = name;
        this.Description = description;
        this.CreatedByUserID = createdByUserID;
        this.UpdatedByUserID = updatedByUserID;
        this.IsDeleted = isDeleted;
    }
}
