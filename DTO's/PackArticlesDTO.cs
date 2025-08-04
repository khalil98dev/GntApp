using System;

public class PackArticlesDTO
{
    public int PackID { get; set; }
    public int ArticleID { get; set; }
    public int? Quantity { get; set; }
    public decimal? PriceInPack { get; set; }
    public decimal? Discount { get; set; }

    public PackArticlesDTO() { }

    public PackArticlesDTO(int packID, int articleID, int? quantity, decimal? priceInPack, decimal? discount)
    {
        this.PackID = packID;
        this.ArticleID = articleID;
        this.Quantity = quantity;
        this.PriceInPack = priceInPack;
        this.Discount = discount;
    }

    /*
     * PA.PackID,
			A.ArticleID,
			A.ArticleCode,
			F.Name as FamilyName,
			A.Name as ArticleName,
			PA.PriceInPack,
			PA.Quantity*/


    public record PackArticleInfoDTO(int PackID,int ArticleID,string ArticleCode,string FamilyName,string ArticleName,decimal Price,int Quantity);
}
