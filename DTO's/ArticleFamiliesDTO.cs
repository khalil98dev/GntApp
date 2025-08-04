using System;

public class ArticleFamiliesDTO
{
    public int FamilyID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int CreatedByUserID { get; set; }
    public int UpdatedByUserID { get; set; }
    public bool IsDeleted { get; set; }

    public ArticleFamiliesDTO() { }

    public ArticleFamiliesDTO(int familyID, string name, string description, int createdByUserID, 
        int updatedByUserID, bool isDeleted)
    {
        this.FamilyID = familyID;
        this.Name = name;
        this.Description = description;
        this.CreatedByUserID = createdByUserID;
        this.UpdatedByUserID = updatedByUserID;
        this.IsDeleted = isDeleted;
    }

   

}
