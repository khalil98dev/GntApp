using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;

namespace DAL_Core
{
    static public class clsVehiclesData
    {
        //static public int AddNewVehicles(DTO_s.CreateVehiclesDTO newItem)
        //{
        //    int newID = -1;
        //    string query = "SP_AddNewVehicles";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@VehicleID", newItem.VehicleID);
        //            command.Parameters.AddWithValue("@DriverID", newItem.DriverID);
        //            command.Parameters.AddWithValue("@Model", newItem.Model);
        //            command.Parameters.AddWithValue("@Plate", newItem.Plate);
        //            command.Parameters.AddWithValue("@Reference", newItem.Reference);
        //            command.Parameters.AddWithValue("@IsAvailable", newItem.IsAvailable);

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

        //static public bool UpdateVehicles(DTO_s.UpdateVehiclesDTO updatedItem)
        //{
        //    bool success = false;
        //    string query = "SP_UpdateVehicles";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@ID", updatedItem.ID);
        //            command.Parameters.AddWithValue("@VehicleID", updatedItem.VehicleID);
        //            command.Parameters.AddWithValue("@DriverID", updatedItem.DriverID);
        //            command.Parameters.AddWithValue("@Model", updatedItem.Model);
        //            command.Parameters.AddWithValue("@Plate", updatedItem.Plate);
        //            command.Parameters.AddWithValue("@Reference", updatedItem.Reference);
        //            command.Parameters.AddWithValue("@IsAvailable", updatedItem.IsAvailable);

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

        //static public bool DeleteVehicles(int id)
        //{
        //    bool success = false;
        //    string query = "SP_DeleteVehicles";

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

        //static public DTO_s.VehiclesDTO GetVehiclesByID(int id)
        //{
        //    DTO_s.VehiclesDTO item = null;
        //    string query = "SP_GetVehiclesById";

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
        //                        item = new DTO_s.VehiclesDTO
        //                        (
        //                            reader["VehicleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["VehicleID"]),
        //                            reader["DriverID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DriverID"]),
        //                            reader["Model"] == DBNull.Value ? string.Empty : reader["Model"].ToString(),
        //                            reader["Plate"] == DBNull.Value ? string.Empty : reader["Plate"].ToString(),
        //                            reader["Reference"] == DBNull.Value ? string.Empty : reader["Reference"].ToString(),
        //                            reader["IsAvailable"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsAvailable"])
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

        //static public List<DTO_s.VehiclesDTO> GetAllVehicless()
        //{
        //    List<DTO_s.VehiclesDTO> list = new List<DTO_s.VehiclesDTO>();
        //    string query = "SP_GetAllVehicless";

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
        //                        var item = new DTO_s.VehiclesDTO
        //                        (
        //                            reader["VehicleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["VehicleID"]),
        //                            reader["DriverID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DriverID"]),
        //                            reader["Model"] == DBNull.Value ? string.Empty : reader["Model"].ToString(),
        //                            reader["Plate"] == DBNull.Value ? string.Empty : reader["Plate"].ToString(),
        //                            reader["Reference"] == DBNull.Value ? string.Empty : reader["Reference"].ToString(),
        //                            reader["IsAvailable"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsAvailable"])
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
