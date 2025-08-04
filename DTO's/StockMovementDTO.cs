using System;

public class StockMovementDTO
{
    public int MovementID { get; set; }
    public int SourceLocationID { get; set; }
    public int DestinationLocationID { get; set; }
    public byte MovementType { get; set; }
    public DateTime MovementDate { get; set; }
    public string Note { get; set; }
    public int PerformedByUserID { get; set; }
    public int UpdatedByUserID { get; set; }

    public StockMovementDTO() { }

    public StockMovementDTO(int movementID, int sourceLocationID, int destinationLocationID, byte movementType, DateTime movementDate, string note, int performedByUserID, int updatedByUserID)
    {
        this.MovementID = movementID;
        this.SourceLocationID = sourceLocationID;
        this.DestinationLocationID = destinationLocationID;
        this.MovementType = movementType;
        this.MovementDate = movementDate;
        this.Note = note;
        this.PerformedByUserID = performedByUserID;
        this.UpdatedByUserID = updatedByUserID;
    }


    public record Add(int sourceLocationID, int destinationLocationID, byte movementType, DateTime movementDate, string note, int performedByUserID); 
    public record update(int movementID, int sourceLocationID, int destinationLocationID, byte movementType, DateTime movementDate, string note, int updatedByUserID); 


}
