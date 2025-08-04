using System;

public class StockLocationsDTO
{
    public int LocationID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public byte LocationType { get; set; }
    public int? CreatedByUserID { get; set; }
    public int? UpdatedByUserID { get; set; }
    public bool? IsActive { get; set; }
    public bool? IsDeleted { get; set; }

    public StockLocationsDTO() { }

    public StockLocationsDTO(int locationID, string name, string description, byte locationType, int? createdByUserID, int? updatedByUserID, bool? isActive, bool? isDeleted)
    {
        this.LocationID = locationID;
        this.Name = name;
        this.Description = description;
        this.LocationType = locationType;
        this.CreatedByUserID = createdByUserID;
        this.UpdatedByUserID = updatedByUserID;
        this.IsActive = isActive;
        this.IsDeleted = isDeleted;
    }

    public record Add(string name, string description, byte locationType, int? createdByUserID);
    public record Update(int locationID, string name, string description, byte locationType, int? updatedByUserID);



}
