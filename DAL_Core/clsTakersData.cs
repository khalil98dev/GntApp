using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;

namespace DAL_Core
{
    static public class clsTakersData
    {
        //static public int AddNewTakers(DTO_s.CreateTakersDTO newItem)
        //{
        //    int newID = -1;
        //    string query = "SP_AddNewTakers";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@TakerID", newItem.TakerID);
        //            command.Parameters.AddWithValue("@IsDelegate", newItem.IsDelegate);
        //            command.Parameters.AddWithValue("@EmployeeID", newItem.EmployeeID);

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

        //static public bool UpdateTakers(DTO_s.UpdateTakersDTO updatedItem)
        //{
        //    bool success = false;
        //    string query = "SP_UpdateTakers";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@ID", updatedItem.ID);
        //            command.Parameters.AddWithValue("@TakerID", updatedItem.TakerID);
        //            command.Parameters.AddWithValue("@IsDelegate", updatedItem.IsDelegate);
        //            command.Parameters.AddWithValue("@EmployeeID", updatedItem.EmployeeID);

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

        //static public bool DeleteTakers(int id)
        //{
        //    bool success = false;
        //    string query = "SP_DeleteTakers";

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

        //static public DTO_s.TakersDTO GetTakersByID(int id)
        //{
        //    DTO_s.TakersDTO item = null;
        //    string query = "SP_GetTakersById";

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
        //                        item = new DTO_s.TakersDTO
        //                        (
        //                            reader["TakerID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TakerID"]),
        //                            reader["IsDelegate"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsDelegate"]),
        //                            reader["EmployeeID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["EmployeeID"])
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

        //static public List<DTO_s.TakersDTO> GetAllTakerss()
        //{
        //    List<DTO_s.TakersDTO> list = new List<DTO_s.TakersDTO>();
        //    string query = "SP_GetAllTakerss";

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
        //                        var item = new DTO_s.TakersDTO
        //                        (
        //                            reader["TakerID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TakerID"]),
        //                            reader["IsDelegate"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsDelegate"]),
        //                            reader["EmployeeID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["EmployeeID"])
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
