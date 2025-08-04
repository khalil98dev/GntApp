using System;
namespace DTO_s
{
    public class ArticlesDTO
    {
        public int ArticleID { get; set; }
        public string ArticleCode { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal PurchasingPrice { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int FamilyID { get; set; }
        public int CreatedByUserID { get; set; }
        public int UpdatedByUserID { get; set; }
        public bool IsDeleted { get; set; }

        public ArticlesDTO() { }

        public ArticlesDTO(int articleID, string articleCode, string name, string description, 
            decimal purchasingPrice, decimal price, int quantity, int familyID,
            int createdByUserID, int updatedByUserID, bool isDeleted)
        {
            this.ArticleID = articleID;
            this.ArticleCode = articleCode;
            this.Name = name;
            this.Description = description;
            this.PurchasingPrice = purchasingPrice;
            this.Price = price;
            this.Quantity = quantity;
            this.FamilyID = familyID;
            this.CreatedByUserID = createdByUserID;
            this.UpdatedByUserID = updatedByUserID;
            this.IsDeleted = isDeleted;
        }

        public record ArticlesDTOResponse(int ArticleID, int ArticleCode, string Name, decimal Price, int RestQuantity);

        public record AddArticleDTO(string ArticleCode, string Name,decimal PurchasingPrice ,decimal Price,int Quantity,
            int FamiliID,string Description,int CraetedByUserID
            ); 
        public record UpdateArticleDTO(int ArticleID, string ArticleCode, string Name, decimal PurchasingPrice, decimal Price, int Quantity,
            int FamiliID,string Description, int UpdatedByUserID);


        /*
             
                 ArticleID	ArticleCode	Name	Description	PurchasingPrice	Price	Quantity	FamilyName	


                 CreatedByUserID	UpdatedByUserID

            */
        public record ArticlesListDTO(int ArticleID,string FamilyName,string ArticleName,
            string ArticleCode,string Description,decimal Price,
            int Quantity
            );


      
    }

}
