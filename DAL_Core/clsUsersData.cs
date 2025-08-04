using System;
using System.Collections.Generic;
using System.Data;
using DTO_s.User;
using Microsoft.Data.SqlClient;
using static DTO_s.User.UsersDTO;
namespace DAL_Core
{
    static public class clsUsersData
    {
        static public int AddNewUser(CreateDTO newItem)
        {
            int newID = -1;
            string query = "SP_AddNewUsers";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    
                    command.Parameters.AddWithValue("@PersonID", newItem.PersonID);
                    command.Parameters.AddWithValue("@UserName", newItem.UserName);
                    command.Parameters.AddWithValue("@Password", newItem.Password);
                    if (newItem.CreatedByUserID == 0)
                    {
                        command.Parameters.AddWithValue("@CreatedByUserID", DBNull.Value);
                    }
                    else
                        command.Parameters.AddWithValue("@CreatedByUserID", newItem.CreatedByUserID);

                    command.Parameters.AddWithValue("@Permissions", newItem.Persmissions);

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

        //static public bool UpdateUsers(UpdateDTO updatedItem)
        //{
        //    bool success = false;
        //    string query = "SP_UpdateUsers";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@ID", updatedItem.ID);
        //            command.Parameters.AddWithValue("@UserID", updatedItem.UserID);
        //            command.Parameters.AddWithValue("@PersonID", updatedItem.PersonID);
        //            command.Parameters.AddWithValue("@UserName", updatedItem.UserName);
        //            command.Parameters.AddWithValue("@Password", updatedItem.Password);
        //            command.Parameters.AddWithValue("@CreatedByUserID", updatedItem.CreatedByUserID);
        //            command.Parameters.AddWithValue("@UpdatedByUserID", updatedItem.UpdatedByUserID);
        //            command.Parameters.AddWithValue("@IsActive", updatedItem.IsActive);
        //            command.Parameters.AddWithValue("@IsDeleted", updatedItem.IsDeleted);
        //            command.Parameters.AddWithValue("@Permissions", updatedItem.Permissions);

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

        static public bool DeleteUser(int id)
        {
            bool success = false;
            string query = "SP_DeleteUsers";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", id);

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

        static public UsersDTO GetUserByID(int id)
        {
            UsersDTO item = new();
            string query = "SP_GetUsersByID";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", id);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            /*
                             UserID	PersonID	UserName	Password	CreatedByUserID	UpdatedByUserID	IsActive	IsDeleted	Permissions
1	                            1	dev	1234	NULL	NULL	1	0	1
                             
                             */

                            if (reader.Read())
                            {
                                item = new UsersDTO
                                (
                                    reader["UserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UserID"]),
                                    reader["PersonID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PersonID"]),
                                    reader["UserName"] == DBNull.Value ? string.Empty : reader["UserName"].ToString(),
                                    reader["Password"] == DBNull.Value ? string.Empty : reader["Password"].ToString(),
                                    reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
                                    reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
                                    reader["IsActive"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsActive"]),
                                    reader["IsDeleted"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsDeleted"]),
                                    reader["Permissions"] == DBNull.Value ? false : Convert.ToBoolean(reader["Permissions"])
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

        static public async Task<UsersDTO> GetUserByUserName(string userName)
        {
            UsersDTO item = new();
            string query = "SP_GetUserByUserName";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Username", userName);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            /*
                             UserID	PersonID	UserName	Password	CreatedByUserID	UpdatedByUserID	IsActive	IsDeleted	Permissions
1	                            1	dev	1234	NULL	NULL	1	0	1
                             
                             */

                            if (reader.Read())
                            {
                                item = new UsersDTO
                                (
                                    reader["UserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UserID"]),
                                    reader["PersonID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PersonID"]),
                                    reader["UserName"] == DBNull.Value ? string.Empty : reader["UserName"].ToString(),
                                    reader["Password"] == DBNull.Value ? string.Empty : reader["Password"].ToString(),
                                    reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
                                    reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
                                    reader["IsActive"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsActive"]),
                                    reader["IsDeleted"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsDeleted"]),
                                    reader["Permissions"] == DBNull.Value ? false : Convert.ToBoolean(reader["Permissions"])
                                );
                            }
                            else
                                item = null;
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

        //static public List<DTO_s.UsersDTO> GetAllUserss()
        //{
        //    List<DTO_s.UsersDTO> list = new List<DTO_s.UsersDTO>();
        //    string query = "SP_GetAllUserss";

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
        //                        var item = new DTO_s.UsersDTO
        //                        (
        //                            reader["UserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UserID"]),
        //                            reader["PersonID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PersonID"]),
        //                            reader["UserName"] == DBNull.Value ? string.Empty : reader["UserName"].ToString(),
        //                            reader["Password"] == DBNull.Value ? string.Empty : reader["Password"].ToString(),
        //                            reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
        //                            reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
        //                            reader["IsActive"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsActive"]),
        //                            reader["IsDeleted"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsDeleted"]),
        //                            reader["Permissions"] == DBNull.Value ? false : Convert.ToBoolean(reader["Permissions"])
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



    }
}
