using System;

public class OrderArticlesDTO
{
    public int OrderID { get; set; }
    public int ArticleID { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }

    public OrderArticlesDTO() { }

    public OrderArticlesDTO(int orderID, int articleID, int quantity, decimal unitPrice, decimal discount)
    {
        this.OrderID = orderID;
        this.ArticleID = articleID;
        this.Quantity = quantity;
        this.UnitPrice = unitPrice;
        this.Discount = discount;
    }

    public record OrderArticleType(int ArticleID, int Quantity, double unitPrice,
         decimal Discount, decimal TTCPrice);
}
