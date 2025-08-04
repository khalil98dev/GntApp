using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;

namespace DAL_Core
{
    static public class clsPacksData
    {
        //static public int AddNewPacks(DTO_s.CreatePacksDTO newItem)
        //{
        //    int newID = -1;
        //    string query = "SP_AddNewPacks";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@PackID", newItem.PackID);
        //            command.Parameters.AddWithValue("@Name", newItem.Name);
        //            command.Parameters.AddWithValue("@CtreatedDate", newItem.CtreatedDate);
        //            command.Parameters.AddWithValue("@CreatedByUserID", newItem.CreatedByUserID);
        //            command.Parameters.AddWithValue("@UpdatedByUserID", newItem.UpdatedByUserID);
        //            command.Parameters.AddWithValue("@TotalPrice", newItem.TotalPrice);
        //            command.Parameters.AddWithValue("@IsActive", newItem.IsActive);
        //            command.Parameters.AddWithValue("@IsDeleted", newItem.IsDeleted);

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

        //static public bool UpdatePacks(DTO_s.UpdatePacksDTO updatedItem)
        //{
        //    bool success = false;
        //    string query = "SP_UpdatePacks";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@ID", updatedItem.ID);
        //            command.Parameters.AddWithValue("@PackID", updatedItem.PackID);
        //            command.Parameters.AddWithValue("@Name", updatedItem.Name);
        //            command.Parameters.AddWithValue("@CtreatedDate", updatedItem.CtreatedDate);
        //            command.Parameters.AddWithValue("@CreatedByUserID", updatedItem.CreatedByUserID);
        //            command.Parameters.AddWithValue("@UpdatedByUserID", updatedItem.UpdatedByUserID);
        //            command.Parameters.AddWithValue("@TotalPrice", updatedItem.TotalPrice);
        //            command.Parameters.AddWithValue("@IsActive", updatedItem.IsActive);
        //            command.Parameters.AddWithValue("@IsDeleted", updatedItem.IsDeleted);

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

        //static public bool DeletePacks(int id)
        //{
        //    bool success = false;
        //    string query = "SP_DeletePacks";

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

        //static public DTO_s.PacksDTO GetPacksByID(int id)
        //{
        //    DTO_s.PacksDTO item = null;
        //    string query = "SP_GetPacksById";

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
        //                        item = new DTO_s.PacksDTO
        //                        (
        //                            reader["PackID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PackID"]),
        //                            reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
        //                            reader["CtreatedDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["CtreatedDate"]),
        //                            reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
        //                            reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
        //                            reader["TotalPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["TotalPrice"]),
        //                            reader["IsActive"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsActive"]),
        //                            reader["IsDeleted"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsDeleted"])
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

        //static public List<DTO_s.PacksDTO> GetAllPackss()
        //{
        //    List<DTO_s.PacksDTO> list = new List<DTO_s.PacksDTO>();
        //    string query = "SP_GetAllPackss";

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
        //                        var item = new DTO_s.PacksDTO
        //                        (
        //                            reader["PackID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PackID"]),
        //                            reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
        //                            reader["CtreatedDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["CtreatedDate"]),
        //                            reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
        //                            reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
        //                            reader["TotalPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["TotalPrice"]),
        //                            reader["IsActive"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsActive"]),
        //                            reader["IsDeleted"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsDeleted"])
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


        static public IEnumerable<PackDTO> GetAllPacks()
        {


            List<PackDTO> list = new List<PackDTO>();
            string query = "SP_GetPacks";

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
                                
                                var item = new PackDTO
                                (
                                    reader["PackID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PackID"]),
                                    reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
                                    reader["CtreatedDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["CtreatedDate"]),
                                    reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
                                    reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
                                    reader["TotalPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["TotalPrice"]),
                                    reader["IsActive"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsActive"]),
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

        static public PackDTO GetAllPackByID(int PackID)
        {
            PackDTO Pack = null;

            string query = "SP_GetPacksByID";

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

                                 Pack = new PackDTO
                                (
                                    reader["PackID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PackID"]),
                                    reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
                                    reader["CtreatedDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["CtreatedDate"]),
                                    reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
                                    reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
                                    reader["TotalPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["TotalPrice"]),
                                    reader["IsActive"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsActive"]),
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
            return Pack;

        }



    }
}
