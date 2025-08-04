using System;

public class PaymentsDTO
{
    public int PaymentID { get; set; }
    public int? OrderID { get; set; }
    public int? PayementMethodeID { get; set; }
    public string PayementCode { get; set; }
    public decimal? TotalFees { get; set; }
    public decimal? PaidAmmount { get; set; }
    public DateTime? IssueDate { get; set; }
    public DateTime? DueDate { get; set; }
    public int? LateDays { get; set; }
    public int? CreatedByUserID { get; set; }
    public int? UpdatedByUserID { get; set; }

    public PaymentsDTO() { }

    public PaymentsDTO(int paymentID, int? orderID, int? payementMethodeID, string payementCode, decimal? totalFees, decimal? paidAmmount, DateTime? issueDate, DateTime? dueDate, int? lateDays, int? createdByUserID, int? updatedByUserID)
    {
        this.PaymentID = paymentID;
        this.OrderID = orderID;
        this.PayementMethodeID = payementMethodeID;
        this.PayementCode = payementCode;
        this.TotalFees = totalFees;
        this.PaidAmmount = paidAmmount;
        this.IssueDate = issueDate;
        this.DueDate = dueDate;
        this.LateDays = lateDays;
        this.CreatedByUserID = createdByUserID;
        this.UpdatedByUserID = updatedByUserID;
    }
}
