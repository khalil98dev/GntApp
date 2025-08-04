using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;
using static DTO_s.ArticlesDTO;
using System.Collections;
using System.Runtime.Intrinsics.Arm;

namespace DAL_Core
{
    static public class clsArticlesData
    {
        static public int AddNewArticles(ArticlesDTO.AddArticleDTO newItem)
        {
            int newID = -1;
            string query = "SP_AddNewArticles";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ArticleCode", newItem.ArticleCode);
                    command.Parameters.AddWithValue("@Name", newItem.Name);
                    command.Parameters.AddWithValue("@Description", newItem.Description);
                    command.Parameters.AddWithValue("@PurchasingPrice", newItem.PurchasingPrice);
                    command.Parameters.AddWithValue("@Price", newItem.Price);
                    command.Parameters.AddWithValue("@Quantity", newItem.Quantity);
                    command.Parameters.AddWithValue("@FamilyID", newItem.FamiliID);
                    command.Parameters.AddWithValue("@CreatedByUserID", newItem.CraetedByUserID);
                   

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int id))
                            newID = id;
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return newID;
        }

        static public bool UpdateArticles(ArticlesDTO.UpdateArticleDTO updatedItem)
        {
            bool success = false;
            string query = "SP_UpdateArticles";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ArticleID", updatedItem.ArticleID);
                    command.Parameters.AddWithValue("@ArticleCode", updatedItem.ArticleCode);
                    command.Parameters.AddWithValue("@Name", updatedItem.Name);
                    command.Parameters.AddWithValue("@Description", updatedItem.Description);
                    command.Parameters.AddWithValue("@PurchasingPrice", updatedItem.PurchasingPrice);
                    command.Parameters.AddWithValue("@Price", updatedItem.Price);
                    command.Parameters.AddWithValue("@Quantity", updatedItem.Quantity);
                    command.Parameters.AddWithValue("@FamilyID", updatedItem.FamiliID);
                    command.Parameters.AddWithValue("@UpdatedByUserID", updatedItem.UpdatedByUserID);


                    try
                    {
                        connection.Open();
                        int rows = command.ExecuteNonQuery();
                        success = rows > 0;
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return success;
        }

        static public bool DeleteArticles(int id)
        {
            bool success = false;
            string query = "SP_DeleteArticles";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ArticleID", id);

                    try
                    {
                        connection.Open();
                        int rows = command.ExecuteNonQuery();
                        success = rows > 0;
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return success;
        }

        static public ArticlesListDTO GetArticleByID(int id)
        {
            ArticlesListDTO item=null;
            string query = "SP_GetArticlesByID";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ArticleID", id);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                //
                                item = new ArticlesListDTO
                                (
                                    reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
                                    reader["FamilyName"] == DBNull.Value ? string.Empty : reader["FamilyName"].ToString(),
                                    reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
                                    reader["ArticleCode"] == DBNull.Value ? string.Empty : reader["ArticleCode"].ToString(),
                                    reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString(),
                                    reader["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Price"]),
                                    reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"])
                                );
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return item;
        }

        static public ArticlesDTO GetArticleById(int ArticleID)
        {
            
            ArticlesDTO item = null;
            string query = "FindArticleByID";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ArticleID", ArticleID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                              
                                item = new ArticlesDTO
                                (
                                    reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
                                    reader["ArticleCode"] == DBNull.Value ? string.Empty : reader["ArticleCode"].ToString(),
                                    reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
                                    reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString(),
                                    reader["PurchasingPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["PurchasingPrice"]),
                                    reader["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Price"]),
                                    reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"]),
                                    reader["FamilyID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["FamilyID"]),
                                    reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
                                    reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
                                    reader["IsDeleted"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsDeleted"])
                                );
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return item;

        }


        static public ArticlesDTO GetArticleByArticleCode(string ArticleCode)
        {

            ArticlesDTO item = null;
            string query = "FindArticleByArticleCode";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ArticleCode", ArticleCode);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {

                                item = new ArticlesDTO
                                (
                                    reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
                                    reader["ArticleCode"] == DBNull.Value ? string.Empty : reader["ArticleCode"].ToString(),
                                    reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
                                    reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString(),
                                    reader["PurchasingPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["PurchasingPrice"]),
                                    reader["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Price"]),
                                    reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"]),
                                    reader["FamilyID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["FamilyID"]),
                                    reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
                                    reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
                                    reader["IsDeleted"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsDeleted"])
                                );
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return item;

        }

        static public List<ArticlesListDTO> GetAllArticles()
        {
            List<ArticlesListDTO> items = new List<ArticlesListDTO>();
            string query = "GetAllArticles";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var item = new ArticlesListDTO
                                (
                                    reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
                                    reader["FamilyName"] == DBNull.Value ? string.Empty : reader["FamilyName"].ToString(),
                                    reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
                                    reader["ArticleCode"] == DBNull.Value ? string.Empty : reader["ArticleCode"].ToString(),
                                    reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString(),
                                    reader["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Price"]),
                                    reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"])
                                );

                                items.Add(item);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return items;
        }


      

        static public List<ArticlesListDTO> GetArticlesByFamilyID(int FamilyID)
        {
            List<ArticlesListDTO> items = null;
            string query = "SP_GetArticlesByFamilyID";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@FamilyID", FamilyID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var item = new ArticlesListDTO
                                (
                                    reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
                                    reader["FamilyName"] == DBNull.Value ? string.Empty : reader["FamilyName"].ToString(),
                                    reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
                                    reader["ArticleCode"] == DBNull.Value ? string.Empty : reader["ArticleCode"].ToString(),
                                    reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString(),
                                    reader["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Price"]),
                                    reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"])
                                );

                                items.Add(item);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return items;
        }

        static public List<ArticlesListDTO> GetArticlesByFamilyName(string FamilyName)
        {
            List<ArticlesListDTO> items = new List<ArticlesListDTO> ();
            string query = "SP_GetArticlesByFamilyName";


            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@FamilyName", FamilyName);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                               
                                var item = new ArticlesListDTO
                                (
                                   reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
                                    reader["FamilyName"] == DBNull.Value ? string.Empty : reader["FamilyName"].ToString(),
                                    reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
                                    reader["ArticleCode"] == DBNull.Value ? string.Empty : reader["ArticleCode"].ToString(),
                                    reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString(),
                                    reader["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Price"]),
                                    reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"])
                                );

                                items.Add(item); 
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return items;
        }

        static public List<ArticlesListDTO> GetArticlesByBillID(int BillID)
        {
            List<ArticlesListDTO> items = new List<ArticlesListDTO>();
            string query = "SP_GetArticlesByBillID";


            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@BillID", BillID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                //BillID	ArticleID	ArticleCode	Name	
                                //Description	PurchasingPrice	Price	
                                //Quantity	FamilyName	CreatedByUserID	UpdatedByUserID
                              
                               var item = new ArticlesListDTO
                                (
                                   reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
                                    reader["FamilyName"] == DBNull.Value ? string.Empty : reader["FamilyName"].ToString(),
                                    reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
                                    reader["ArticleCode"] == DBNull.Value ? string.Empty : reader["ArticleCode"].ToString(),
                                    reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString(),
                                    reader["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Price"]),
                                    reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"])
                                );

                                items.Add(item);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return items;
        }


    }
}
