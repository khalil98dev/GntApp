using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;

namespace DAL_Core
{
    static public class clsPackArticlesData
    {
        //static public int AddNewPackArticles(DTO_s.CreatePackArticlesDTO newItem)
        //{
        //    int newID = -1;
        //    string query = "SP_AddNewPackArticles";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@PackID", newItem.PackID);
        //            command.Parameters.AddWithValue("@ArticleID", newItem.ArticleID);
        //            command.Parameters.AddWithValue("@Quantity", newItem.Quantity);
        //            command.Parameters.AddWithValue("@PriceInPack", newItem.PriceInPack);
        //            command.Parameters.AddWithValue("@Discount", newItem.Discount);

        //            try
        //            {
        //                connection.Open();
        //                object result = command.ExecuteScalar();
        //                if (result != null && int.TryParse(result.ToString(), out int id))
        //                    newID = id;
        //            }
        //            catch (Exception ex)
        //            {
        //                // Handle exception
        //            }
        //        }
        //    }
        //    return newID;
        //}

        //static public bool UpdatePackArticles(DTO_s.UpdatePackArticlesDTO updatedItem)
        //{
        //    bool success = false;
        //    string query = "SP_UpdatePackArticles";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@ID", updatedItem.ID);
        //            command.Parameters.AddWithValue("@PackID", updatedItem.PackID);
        //            command.Parameters.AddWithValue("@ArticleID", updatedItem.ArticleID);
        //            command.Parameters.AddWithValue("@Quantity", updatedItem.Quantity);
        //            command.Parameters.AddWithValue("@PriceInPack", updatedItem.PriceInPack);
        //            command.Parameters.AddWithValue("@Discount", updatedItem.Discount);

        //            try
        //            {
        //                connection.Open();
        //                int rows = command.ExecuteNonQuery();
        //                success = rows > 0;
        //            }
        //            catch (Exception ex)
        //            {
        //                // Handle exception
        //            }
        //        }
        //    }
        //    return success;
        //}

        //static public bool DeletePackArticles(int id)
        //{
        //    bool success = false;
        //    string query = "SP_DeletePackArticles";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;
        //            command.Parameters.AddWithValue("@ID", id);

        //            try
        //            {
        //                connection.Open();
        //                int rows = command.ExecuteNonQuery();
        //                success = rows > 0;
        //            }
        //            catch (Exception ex)
        //            {
        //                // Handle exception
        //            }
        //        }
        //    }
        //    return success;
        //}

        //static public DTO_s.PackArticlesDTO GetPackArticlesByID(int id)
        //{
        //    DTO_s.PackArticlesDTO item = null;
        //    string query = "SP_GetPackArticlesById";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;
        //            command.Parameters.AddWithValue("@ID", id);

        //            try
        //            {
        //                connection.Open();
        //                using (SqlDataReader reader = command.ExecuteReader())
        //                {
        //                    if (reader.Read())
        //                    {
        //                        item = new DTO_s.PackArticlesDTO
        //                        (
        //                            reader["PackID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PackID"]),
        //                            reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
        //                            reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"]),
        //                            reader["PriceInPack"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["PriceInPack"]),
        //                            reader["Discount"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Discount"])
        //                        );
        //                    }
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                // Handle exception
        //            }
        //        }
        //    }
        //    return item;
        //}

        //static public List<DTO_s.PackArticlesDTO> GetAllPackArticless()
        //{
        //    List<DTO_s.PackArticlesDTO> list = new List<DTO_s.PackArticlesDTO>();
        //    string query = "SP_GetAllPackArticless";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            try
        //            {
        //                connection.Open();
        //                using (SqlDataReader reader = command.ExecuteReader())
        //                {
        //                    while (reader.Read())
        //                    {
        //                        var item = new DTO_s.PackArticlesDTO
        //                        (
        //                            reader["PackID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PackID"]),
        //                            reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
        //                            reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"]),
        //                            reader["PriceInPack"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["PriceInPack"]),
        //                            reader["Discount"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Discount"])
        //                        );
        //                        list.Add(item);
        //                    }
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                // Handle exception
        //            }
        //        }
        //    }
        //    return list;
        //}


        static public IEnumerable<PackArticlesDTO.PackArticleInfoDTO> GetPackArticlesByPackID(int PackID)
        {


            List<PackArticlesDTO.PackArticleInfoDTO> list = new();
            string query = "SP_GetPackArticlesByID";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@PackID", PackID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {

                                 var item = new PackArticlesDTO.PackArticleInfoDTO
                                (
                                    reader["PackID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PackID"]),
                                    reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
                                    reader["ArticleCode"] == DBNull.Value ? string.Empty : reader["ArticleCode"].ToString(),
                                    reader["FamilyName"] == DBNull.Value ? string.Empty : reader["FamilyName"].ToString(),
                                    reader["ArticleName"] == DBNull.Value ? string.Empty : reader["ArticleName"].ToString(),
                                    reader["PriceInPack"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["PriceInPack"]),
                                    reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"])

                                );

                                list.Add(item);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return list;

        }
    }
}
