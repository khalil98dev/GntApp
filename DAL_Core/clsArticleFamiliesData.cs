using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;

namespace DAL_Core
{
    static public class clsArticleFamiliesData
    {
        static public int AddNewArticleFamilies(ArticleFamiliesDTO newItem)
        {
            int newID = -1;
            string query = "SP_AddNewArticleFamilies";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Name", newItem.Name);
                    command.Parameters.AddWithValue("@Description", newItem.Description);
                    command.Parameters.AddWithValue("@CreatedByUserID", newItem.CreatedByUserID);
                    command.Parameters.AddWithValue("@UpdatedByUserID", newItem.UpdatedByUserID);
                    command.Parameters.AddWithValue("@IsDeleted", newItem.IsDeleted);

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

        static public bool UpdateArticleFamilies(ArticleFamiliesDTO updatedItem)
        {
            bool success = false;
            string query = "SP_UpdateArticleFamilies";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@FamilyID", updatedItem.FamilyID);
                    command.Parameters.AddWithValue("@Name", updatedItem.Name);
                    command.Parameters.AddWithValue("@Description", updatedItem.Description);
                    command.Parameters.AddWithValue("@CreatedByUserID", updatedItem.CreatedByUserID);
                    command.Parameters.AddWithValue("@UpdatedByUserID", updatedItem.UpdatedByUserID);
                    command.Parameters.AddWithValue("@IsDeleted", updatedItem.IsDeleted);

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

        static public bool DeleteArticleFamily(int id)
        {
            bool success = false;
            string query = "SP_DeleteArticleFamilies";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@FamilyID", id);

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

        static public ArticleFamiliesDTO GetArticleFamilyByID(int id)
        {
            ArticleFamiliesDTO item = null;
            string query = "SP_GetArticleFamiliesByID";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@FamilyID", id);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                item = new ArticleFamiliesDTO
                                (
                                    reader["FamilyID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["FamilyID"]),
                                    reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
                                    reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString(),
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

        static public List<ArticleFamiliesDTO> GetAllArticleFamiliess()
        {
            List<ArticleFamiliesDTO> list = new List<ArticleFamiliesDTO>();
            string query = "SP_GetAllArticleFamiliess";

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
                                var item = new ArticleFamiliesDTO
                                (
                                    reader["FamilyID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["FamilyID"]),
                                    reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
                                    reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString(),
                                    reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
                                    reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
                                    reader["IsDeleted"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsDeleted"])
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
