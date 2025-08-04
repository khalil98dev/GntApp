using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;

namespace DAL_Core
{
    static public class clsOrdersData
    {
        //static public int AddNewOrders(DTO_s.CreateOrdersDTO newItem)
        //{
        //    int newID = -1;
        //    string query = "SP_AddNewOrders";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@OrderID", newItem.OrderID);
        //            command.Parameters.AddWithValue("@ClientID", newItem.ClientID);
        //            command.Parameters.AddWithValue("@DelegateID", newItem.DelegateID);
        //            command.Parameters.AddWithValue("@StoreID", newItem.StoreID);
        //            command.Parameters.AddWithValue("@OrderDate", newItem.OrderDate);
        //            command.Parameters.AddWithValue("@Status", newItem.Status);
        //            command.Parameters.AddWithValue("@Notes", newItem.Notes);
        //            command.Parameters.AddWithValue("@IsShiped", newItem.IsShiped);
        //            command.Parameters.AddWithValue("@DriverID", newItem.DriverID);
        //            command.Parameters.AddWithValue("@VehicleID", newItem.VehicleID);
        //            command.Parameters.AddWithValue("@CreatedByUserID", newItem.CreatedByUserID);
        //            command.Parameters.AddWithValue("@UpdatedByUserID", newItem.UpdatedByUserID);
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

        //static public bool UpdateOrders(DTO_s.UpdateOrdersDTO updatedItem)
        //{
        //    bool success = false;
        //    string query = "SP_UpdateOrders";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@ID", updatedItem.ID);
        //            command.Parameters.AddWithValue("@OrderID", updatedItem.OrderID);
        //            command.Parameters.AddWithValue("@ClientID", updatedItem.ClientID);
        //            command.Parameters.AddWithValue("@DelegateID", updatedItem.DelegateID);
        //            command.Parameters.AddWithValue("@StoreID", updatedItem.StoreID);
        //            command.Parameters.AddWithValue("@OrderDate", updatedItem.OrderDate);
        //            command.Parameters.AddWithValue("@Status", updatedItem.Status);
        //            command.Parameters.AddWithValue("@Notes", updatedItem.Notes);
        //            command.Parameters.AddWithValue("@IsShiped", updatedItem.IsShiped);
        //            command.Parameters.AddWithValue("@DriverID", updatedItem.DriverID);
        //            command.Parameters.AddWithValue("@VehicleID", updatedItem.VehicleID);
        //            command.Parameters.AddWithValue("@CreatedByUserID", updatedItem.CreatedByUserID);
        //            command.Parameters.AddWithValue("@UpdatedByUserID", updatedItem.UpdatedByUserID);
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

        //static public bool DeleteOrders(int id)
        //{
        //    bool success = false;
        //    string query = "SP_DeleteOrders";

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

        static public OrdersDTO GetOrdersByID(int id)
        {
            OrdersDTO item = null;
            string query = "SP_GetOrderByID";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@OrderID", id);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                item = new OrdersDTO
                                (
                                    reader["OrderID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["OrderID"]),
                                    reader["ClientID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ClientID"]),
                                    reader["DelegateID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DelegateID"]),
                                    reader["StoreID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["StoreID"]),
                                    reader["OrderDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["OrderDate"]),
                                    reader["Status"] == DBNull.Value ? false : Convert.ToBoolean(reader["Status"]),
                                    reader["Notes"] == DBNull.Value ? string.Empty : reader["Notes"].ToString(),
                                    reader["IsShiped"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsShiped"]),
                                    reader["DriverID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DriverID"]),
                                    reader["VehicleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["VehicleID"]),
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

        //static public List<DTO_s.OrdersDTO> GetAllOrderss()
        //{
        //    List<DTO_s.OrdersDTO> list = new List<DTO_s.OrdersDTO>();
        //    string query = "SP_GetAllOrderss";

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
        //                        var item = new DTO_s.OrdersDTO
        //                        (
        //                            reader["OrderID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["OrderID"]),
        //                            reader["ClientID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ClientID"]),
        //                            reader["DelegateID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DelegateID"]),
        //                            reader["StoreID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["StoreID"]),
        //                            reader["OrderDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["OrderDate"]),
        //                            reader["Status"] == DBNull.Value ? false : Convert.ToBoolean(reader["Status"]),
        //                            reader["Notes"] == DBNull.Value ? string.Empty : reader["Notes"].ToString(),
        //                            reader["IsShiped"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsShiped"]),
        //                            reader["DriverID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DriverID"]),
        //                            reader["VehicleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["VehicleID"]),
        //                            reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
        //                            reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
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
    }
}
