using System;

public class ClientStoresDTO
{
    public int ClientStoreID { get; set; }
    public int ClientID { get; set; }
    public int StoreID { get; set; }
    public string Note { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? CreatedByUserID { get; set; }
    public int? UpdatedByUserID { get; set; }
    public bool? IsDeleted { get; set; }

    public ClientStoresDTO() { }

    public ClientStoresDTO(int clientStoreID, int clientID, int storeID, string note, DateTime? createDate, int? createdByUserID, int? updatedByUserID, bool? isDeleted)
    {
        this.ClientStoreID = clientStoreID;
        this.ClientID = clientID;
        this.StoreID = storeID;
        this.Note = note;
        this.CreateDate = createDate;
        this.CreatedByUserID = createdByUserID;
        this.UpdatedByUserID = updatedByUserID;
        this.IsDeleted = isDeleted;
    }
}
