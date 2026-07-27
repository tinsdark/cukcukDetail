using System.Text.Json.Serialization;

namespace CukcukAPIClient.ModelsDetail;

// =============================================================
// Model cho API v1/sainvoices/detail/{refId} (GET) 
// =============================================================

/// <summary>Chi tiết 1 hóa đơn (GET v1/sainvoices/detail/{refId}).</summary>
public class SAInvoiceInfoDetail
{
    [JsonPropertyName("SAInvoiceDetails")] public List<SAInvoiceLineDetail>? SAInvoiceDetails { get; set; }
    [JsonPropertyName("SAInvoicePayments")] public List<SAInvoicePaymentDetail>? SAInvoicePayments { get; set; }
    [JsonPropertyName("SAInvoiceCoupons")] public List<SAInvoiceCouponDetail>? SAInvoiceCoupons { get; set; }
    [JsonPropertyName("SAVATInfo")] public SAVATInfoDetail? SAVATInfo { get; set; }
}

/// <summary>1 dòng hàng trong hóa đơn.</summary>
public class SAInvoiceLineDetail
{
    // --- Field response thật đã trả về ---
    [JsonPropertyName("RefDetailID")] public string? RefDetailID { get; set; }
    [JsonPropertyName("RefDetailType")] public int RefDetailType { get; set; }
    [JsonPropertyName("RefID")] public string? RefID { get; set; }
    [JsonPropertyName("ItemID")] public string? ItemID { get; set; }
    [JsonPropertyName("ItemName")] public string? ItemName { get; set; }
    [JsonPropertyName("Quantity")] public decimal Quantity { get; set; }
    [JsonPropertyName("UnitPrice")] public decimal UnitPrice { get; set; }
    [JsonPropertyName("UnitID")] public string? UnitID { get; set; }
    [JsonPropertyName("UnitName")] public string? UnitName { get; set; }
    [JsonPropertyName("Amount")] public decimal Amount { get; set; }
    [JsonPropertyName("DiscountRate")] public decimal DiscountRate { get; set; }
    [JsonPropertyName("SortOrder")] public int SortOrder { get; set; }
    [JsonPropertyName("InventoryItemType")] public int InventoryItemType { get; set; }
    [JsonPropertyName("IsSeftPrice")] public bool IsSeftPrice { get; set; }
    [JsonPropertyName("PromotionRate")] public decimal PromotionRate { get; set; }
    [JsonPropertyName("PromotionType")] public int PromotionType { get; set; }
    [JsonPropertyName("PromotionName")] public string? PromotionName { get; set; }
    [JsonPropertyName("OrderDetailID")] public string? OrderDetailID { get; set; }
    [JsonPropertyName("SAInvoicePromotionAmount")] public decimal SAInvoicePromotionAmount { get; set; }
    [JsonPropertyName("ItemCode")] public string? ItemCode { get; set; }
    [JsonPropertyName("PromotionAmount")] public decimal PromotionAmount { get; set; }
    [JsonPropertyName("AllocationAmount")] public decimal AllocationAmount { get; set; }
    [JsonPropertyName("TaxRate")] public decimal TaxRate { get; set; }
    [JsonPropertyName("TaxAmount")] public decimal TaxAmount { get; set; }

    // --- Field có trong example JSON của doc nhưng Definition table không liệt kê ---
    [JsonPropertyName("HaveAddition")] public bool HaveAddition { get; set; }
    [JsonPropertyName("IsSelected")] public bool IsSelected { get; set; }

    // --- Field response trả nhưng KHÔNG có trong doc (lệch) ---
    [JsonPropertyName("TaxReductionAmount")] public decimal TaxReductionAmount { get; set; }
    [JsonPropertyName("DirectTaxRate")] public decimal DirectTaxRate { get; set; }
    [JsonPropertyName("IsItemByTime")] public bool IsItemByTime { get; set; }
    [JsonPropertyName("RevenueAmount")] public decimal RevenueAmount { get; set; }

    // --- Field doc-only (test chưa trả, giữ để sau bắt được) ---
    [JsonPropertyName("Description")] public string? Description { get; set; }
    [JsonPropertyName("ParentID")] public string? ParentID { get; set; }
    [JsonPropertyName("InventoryItemAdditionID")] public string? InventoryItemAdditionID { get; set; }
    [JsonPropertyName("RefDate")] public DateTime? RefDate { get; set; }
    [JsonPropertyName("InventoryItemCategoryID")] public string? InventoryItemCategoryID { get; set; }
    [JsonPropertyName("PreTaxAmount")] public decimal PreTaxAmount { get; set; }
    [JsonPropertyName("AllocationDeliveryPromotionAmount")] public decimal AllocationDeliveryPromotionAmount { get; set; }
}

/// <summary>1 dòng thanh toán của hóa đơn.</summary>
public class SAInvoicePaymentDetail
{
    // --- Field response thật đã trả về ---
    [JsonPropertyName("SAInvoicePaymentID")] public string? SAInvoicePaymentID { get; set; }
    [JsonPropertyName("RefID")] public string? RefID { get; set; }
    [JsonPropertyName("PaymentType")] public int PaymentType { get; set; }
    [JsonPropertyName("Amount")] public decimal Amount { get; set; }
    [JsonPropertyName("CustomerID")] public string? CustomerID { get; set; }
    [JsonPropertyName("PaymentName")] public string? PaymentName { get; set; }
    [JsonPropertyName("FoodAmount")] public decimal FoodAmount { get; set; }
    [JsonPropertyName("DrinkAmount")] public decimal DrinkAmount { get; set; }
    [JsonPropertyName("ApplyVoucherType")] public int ApplyVoucherType { get; set; }
    [JsonPropertyName("VoucherAllAmount")] public decimal VoucherAllAmount { get; set; }
    [JsonPropertyName("VoucherFoodAmount")] public decimal VoucherFoodAmount { get; set; }
    [JsonPropertyName("VoucherDrinkAmount")] public decimal VoucherDrinkAmount { get; set; }
    [JsonPropertyName("ExchangeRate")] public decimal ExchangeRate { get; set; }
    [JsonPropertyName("ExchangeAmount")] public decimal ExchangeAmount { get; set; }

    // --- Field doc-only (test chưa trả, giữ để sau bắt được) ---
    [JsonPropertyName("RefNo")] public string? RefNo { get; set; }
    [JsonPropertyName("CustomerName")] public string? CustomerName { get; set; }
    [JsonPropertyName("VoucherID")] public string? VoucherID { get; set; }
    [JsonPropertyName("VoucherQuantity")] public int VoucherQuantity { get; set; }
    [JsonPropertyName("VoucherAmount")] public decimal VoucherAmount { get; set; }
    [JsonPropertyName("VoucherCode")] public string? VoucherCode { get; set; }
    [JsonPropertyName("VoucherName")] public string? VoucherName { get; set; }
    [JsonPropertyName("CardID")] public string? CardID { get; set; }
    [JsonPropertyName("CardName")] public string? CardName { get; set; }
    [JsonPropertyName("CardNo")] public string? CardNo { get; set; }
    [JsonPropertyName("ApprovalCode")] public string? ApprovalCode { get; set; }
    [JsonPropertyName("CustomerAddress")] public string? CustomerAddress { get; set; }
    [JsonPropertyName("BankName")] public string? BankName { get; set; }
    [JsonPropertyName("BankAccountNumber")] public string? BankAccountNumber { get; set; }
    [JsonPropertyName("CurrencyID")] public string? CurrencyID { get; set; }
    [JsonPropertyName("MainCurrency")] public string? MainCurrency { get; set; }
}

/// <summary>1 mã ưu đãi trong hóa đơn (theo doc InvoiceCoupon; test chưa có data).</summary>
public class SAInvoiceCouponDetail
{
    [JsonPropertyName("SAInvoiceCouponID")] public string? SAInvoiceCouponID { get; set; }
    [JsonPropertyName("RefID")] public string? RefID { get; set; }
    [JsonPropertyName("CouponID")] public string? CouponID { get; set; }
    [JsonPropertyName("CouponCode")] public string? CouponCode { get; set; }
    [JsonPropertyName("DiscountType")] public int DiscountType { get; set; }
    [JsonPropertyName("DiscountPercent")] public decimal DiscountPercent { get; set; }
    [JsonPropertyName("DiscountAmount")] public decimal DiscountAmount { get; set; }
    [JsonPropertyName("ApplyFromDate")] public DateTime? ApplyFromDate { get; set; }
    [JsonPropertyName("ApplyToDate")] public DateTime? ApplyToDate { get; set; }
    [JsonPropertyName("ApplyCondition")] public string? ApplyCondition { get; set; }
    [JsonPropertyName("IsUnlimitedApply")] public bool IsUnlimitedApply { get; set; }
    [JsonPropertyName("ApplyFor")] public string? ApplyFor { get; set; }
    [JsonPropertyName("InvoiceDiscountAmount")] public decimal InvoiceDiscountAmount { get; set; }
}

/// <summary>Thông tin hóa đơn GTGT (theo doc SAVATInfo; test chưa có data).</summary>
public class SAVATInfoDetail
{
    [JsonPropertyName("VATID")] public string? VATID { get; set; }
    [JsonPropertyName("RefID")] public string? RefID { get; set; }
    [JsonPropertyName("ReceiverEIvoiceName")] public string? ReceiverEIvoiceName { get; set; }
    [JsonPropertyName("Tel")] public string? Tel { get; set; }
    [JsonPropertyName("CompanyName")] public string? CompanyName { get; set; }
    [JsonPropertyName("CompanyAddress")] public string? CompanyAddress { get; set; }
    [JsonPropertyName("TaxCode")] public string? TaxCode { get; set; }
    [JsonPropertyName("Email")] public string? Email { get; set; }
    [JsonPropertyName("Status")] public bool Status { get; set; }
    [JsonPropertyName("StatusReleaseEInvoice")] public int StatusReleaseEInvoice { get; set; }
    [JsonPropertyName("EInvoiceNumber")] public string? EInvoiceNumber { get; set; }
    [JsonPropertyName("StatusSendEmail")] public int StatusSendEmail { get; set; }
    [JsonPropertyName("TransactionID")] public string? TransactionID { get; set; }
    [JsonPropertyName("SellerTaxCode")] public string? SellerTaxCode { get; set; }
    [JsonPropertyName("TemplateCode")] public string? TemplateCode { get; set; }
    [JsonPropertyName("InvoiceSeries")] public string? InvoiceSeries { get; set; }
    [JsonPropertyName("RefDateReleaseEInvoice")] public DateTime? RefDateReleaseEInvoice { get; set; }
    [JsonPropertyName("StatusSendToTax")] public int? StatusSendToTax { get; set; }
    [JsonPropertyName("AccountObjectIdentificationNumber")] public string? AccountObjectIdentificationNumber { get; set; }
    [JsonPropertyName("IsCalculatingMachinePublishing")] public bool? IsCalculatingMachinePublishing { get; set; }
    [JsonPropertyName("ErrorNoteEinvoice")] public string? ErrorNoteEinvoice { get; set; }
}
