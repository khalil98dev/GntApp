using System;

public class StockBalanceDTO
{
    public int ArticleID { get; set; }
    public int LocationID { get; set; }
    public int Quantity { get; set; }

    public StockBalanceDTO() { }

    public StockBalanceDTO(int articleID, int locationID, int quantity)
    {
        this.ArticleID = articleID;
        this.LocationID = locationID;
        this.Quantity = quantity;
    }
}
