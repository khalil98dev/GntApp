using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;

namespace DAL_Core
{
    static public class clsPaymentsData
    {
        //static public int AddNewPayments(DTO_s.CreatePaymentsDTO newItem)
        //{
        //    int newID = -1;
        //    string query = "SP_AddNewPayments";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@PaymentID", newItem.PaymentID);
        //            command.Parameters.AddWithValue("@OrderID", newItem.OrderID);
        //            command.Parameters.AddWithValue("@PayementMethodeID", newItem.PayementMethodeID);
        //            command.Parameters.AddWithValue("@PayementCode", newItem.PayementCode);
        //            command.Parameters.AddWithValue("@TotalFees", newItem.TotalFees);
        //            command.Parameters.AddWithValue("@PaidAmmount", newItem.PaidAmmount);
        //            command.Parameters.AddWithValue("@IssueDate", newItem.IssueDate);
        //            command.Parameters.AddWithValue("@DueDate", newItem.DueDate);
        //            command.Parameters.AddWithValue("@LateDays", newItem.LateDays);
        //            command.Parameters.AddWithValue("@CreatedByUserID", newItem.CreatedByUserID);
        //            command.Parameters.AddWithValue("@UpdatedByUserID", newItem.UpdatedByUserID);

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

        //static public bool UpdatePayments(DTO_s.UpdatePaymentsDTO updatedItem)
        //{
        //    bool success = false;
        //    string query = "SP_UpdatePayments";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@ID", updatedItem.ID);
        //            command.Parameters.AddWithValue("@PaymentID", updatedItem.PaymentID);
        //            command.Parameters.AddWithValue("@OrderID", updatedItem.OrderID);
        //            command.Parameters.AddWithValue("@PayementMethodeID", updatedItem.PayementMethodeID);
        //            command.Parameters.AddWithValue("@PayementCode", updatedItem.PayementCode);
        //            command.Parameters.AddWithValue("@TotalFees", updatedItem.TotalFees);
        //            command.Parameters.AddWithValue("@PaidAmmount", updatedItem.PaidAmmount);
        //            command.Parameters.AddWithValue("@IssueDate", updatedItem.IssueDate);
        //            command.Parameters.AddWithValue("@DueDate", updatedItem.DueDate);
        //            command.Parameters.AddWithValue("@LateDays", updatedItem.LateDays);
        //            command.Parameters.AddWithValue("@CreatedByUserID", updatedItem.CreatedByUserID);
        //            command.Parameters.AddWithValue("@UpdatedByUserID", updatedItem.UpdatedByUserID);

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

        //static public bool DeletePayments(int id)
        //{
        //    bool success = false;
        //    string query = "SP_DeletePayments";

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

        //static public DTO_s.PaymentsDTO GetPaymentsByID(int id)
        //{
        //    DTO_s.PaymentsDTO item = null;
        //    string query = "SP_GetPaymentsById";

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
        //                        item = new DTO_s.PaymentsDTO
        //                        (
        //                            reader["PaymentID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PaymentID"]),
        //                            reader["OrderID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["OrderID"]),
        //                            reader["PayementMethodeID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PayementMethodeID"]),
        //                            reader["PayementCode"] == DBNull.Value ? string.Empty : reader["PayementCode"].ToString(),
        //                            reader["TotalFees"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["TotalFees"]),
        //                            reader["PaidAmmount"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["PaidAmmount"]),
        //                            reader["IssueDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["IssueDate"]),
        //                            reader["DueDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["DueDate"]),
        //                            reader["LateDays"] == DBNull.Value ? 0 : Convert.ToInt32(reader["LateDays"]),
        //                            reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
        //                            reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"])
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

        //static public List<DTO_s.PaymentsDTO> GetAllPaymentss()
        //{
        //    List<DTO_s.PaymentsDTO> list = new List<DTO_s.PaymentsDTO>();
        //    string query = "SP_GetAllPaymentss";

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
        //                        var item = new DTO_s.PaymentsDTO
        //                        (
        //                            reader["PaymentID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PaymentID"]),
        //                            reader["OrderID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["OrderID"]),
        //                            reader["PayementMethodeID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PayementMethodeID"]),
        //                            reader["PayementCode"] == DBNull.Value ? string.Empty : reader["PayementCode"].ToString(),
        //                            reader["TotalFees"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["TotalFees"]),
        //                            reader["PaidAmmount"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["PaidAmmount"]),
        //                            reader["IssueDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["IssueDate"]),
        //                            reader["DueDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["DueDate"]),
        //                            reader["LateDays"] == DBNull.Value ? 0 : Convert.ToInt32(reader["LateDays"]),
        //                            reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
        //                            reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"])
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
