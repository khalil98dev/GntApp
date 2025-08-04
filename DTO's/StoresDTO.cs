using System;

public class StoresDTO
{
    public int StoreID { get; set; }
    public string StoreName { get; set; }
    public int? CityID { get; set; }
    public string Address { get; set; }
    public string GpsPoint { get; set; }
    public TimeSpan? OpeningTime { get; set; }
    public TimeSpan? CloseTime { get; set; }
    public int? CreatedByUserID { get; set; }
    public int? UpdatedByUserID { get; set; }
    public bool? IsActive { get; set; }
    public bool? IsDeleted { get; set; }

    public StoresDTO() { }

    public StoresDTO(int storeID, string storeName, int? cityID, string address, string gpsPoint, TimeSpan? openingTime, TimeSpan? closeTime, int? createdByUserID, int? updatedByUserID, bool? isActive, bool? isDeleted)
    {
        this.StoreID = storeID;
        this.StoreName = storeName;
        this.CityID = cityID;
        this.Address = address;
        this.GpsPoint = gpsPoint;
        this.OpeningTime = openingTime;
        this.CloseTime = closeTime;
        this.CreatedByUserID = createdByUserID;
        this.UpdatedByUserID = updatedByUserID;
        this.IsActive = isActive;
        this.IsDeleted = isDeleted;
    }
}
