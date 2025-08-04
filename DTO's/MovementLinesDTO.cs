using System;

public class MovementLinesDTO
{
    public int MovementLineID { get; set; }
    public int StockMovementID { get; set; }
    public int ArticleID { get; set; }
    public int Quantity { get; set; }

    public MovementLinesDTO() { }

    public MovementLinesDTO(int StockMovementID,int movementLineID, int articleID, int quantity)
    {
        this.MovementLineID = movementLineID;
        this.StockMovementID = movementLineID;
        this.ArticleID = articleID;
        this.Quantity = quantity;
    }

   

}
