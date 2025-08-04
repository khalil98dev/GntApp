using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;

namespace DAL_Core
{
    static public class clsVehiclesUsageData
    {
        //static public int AddNewVehiclesUsage(DTO_s.CreateVehiclesUsageDTO newItem)
        //{
        //    int newID = -1;
        //    string query = "SP_AddNewVehiclesUsage";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@VehicleID", newItem.VehicleID);
        //            command.Parameters.AddWithValue("@Date", newItem.Date);
        //            command.Parameters.AddWithValue("@EmployeeID", newItem.EmployeeID);
        //            command.Parameters.AddWithValue("@DriverType", newItem.DriverType);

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

        //static public bool UpdateVehiclesUsage(DTO_s.UpdateVehiclesUsageDTO updatedItem)
        //{
        //    bool success = false;
        //    string query = "SP_UpdateVehiclesUsage";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@ID", updatedItem.ID);
        //            command.Parameters.AddWithValue("@VehicleID", updatedItem.VehicleID);
        //            command.Parameters.AddWithValue("@Date", updatedItem.Date);
        //            command.Parameters.AddWithValue("@EmployeeID", updatedItem.EmployeeID);
        //            command.Parameters.AddWithValue("@DriverType", updatedItem.DriverType);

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

        //static public bool DeleteVehiclesUsage(int id)
        //{
        //    bool success = false;
        //    string query = "SP_DeleteVehiclesUsage";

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

        //static public DTO_s.VehiclesUsageDTO GetVehiclesUsageByID(int id)
        //{
        //    DTO_s.VehiclesUsageDTO item = null;
        //    string query = "SP_GetVehiclesUsageById";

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
        //                        item = new DTO_s.VehiclesUsageDTO
        //                        (
        //                            reader["ID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ID"]),
        //                            reader["VehicleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["VehicleID"]),
        //                            reader["Date"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["Date"]),
        //                            reader["EmployeeID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["EmployeeID"]),
        //                            reader["DriverType"] == DBNull.Value ? false : Convert.ToBoolean(reader["DriverType"])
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

        //static public List<DTO_s.VehiclesUsageDTO> GetAllVehiclesUsages()
        //{
        //    List<DTO_s.VehiclesUsageDTO> list = new List<DTO_s.VehiclesUsageDTO>();
        //    string query = "SP_GetAllVehiclesUsages";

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
        //                        var item = new DTO_s.VehiclesUsageDTO
        //                        (
        //                            reader["ID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ID"]),
        //                            reader["VehicleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["VehicleID"]),
        //                            reader["Date"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["Date"]),
        //                            reader["EmployeeID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["EmployeeID"]),
        //                            reader["DriverType"] == DBNull.Value ? false : Convert.ToBoolean(reader["DriverType"])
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
