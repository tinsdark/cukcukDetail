using System.Text.Json.Serialization;

namespace CukcukAPIClient.ModelsDetail;

// =============================================================
// Model cho API v1/orders/{orderId} (GET)
// =============================================================

/// <summary>Chi tiết 1 đơn hàng (GET v1/orders/{orderId}).</summary>
public class OrderInfoDetail
{
    [JsonPropertyName("Id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("No")] public string? No { get; set; }
    [JsonPropertyName("Type")] public int Type { get; set; }
    [JsonPropertyName("BranchId")] public string BranchId { get; set; } = string.Empty;
    [JsonPropertyName("Status")] public int Status { get; set; }
    [JsonPropertyName("Date")] public DateTime Date { get; set; }
    [JsonPropertyName("ShippingDate")] public DateTime? ShippingDate { get; set; }
    [JsonPropertyName("CustomerId")] public string? CustomerId { get; set; }
    [JsonPropertyName("CustomerName")] public string? CustomerName { get; set; }
    [JsonPropertyName("CustomerTel")] public string? CustomerTel { get; set; }
    [JsonPropertyName("EmployeeName")] public string? EmployeeName { get; set; }
    [JsonPropertyName("ShippingAddress")] public string? ShippingAddress { get; set; }
    [JsonPropertyName("DeliveryAmount")] public decimal DeliveryAmount { get; set; }
    [JsonPropertyName("DepositAmount")] public decimal DepositAmount { get; set; }
    [JsonPropertyName("TotalAmount")] public decimal TotalAmount { get; set; }
    [JsonPropertyName("TableName")] public string? TableName { get; set; }

    /// <summary>Số người - chỉ có ở detail, không có ở paging.</summary>
    [JsonPropertyName("NumberOfPeople")] public int NumberOfPeople { get; set; }

    [JsonPropertyName("OrderDetails")] public List<OrderLineDetail>? OrderDetails { get; set; }
}

/// <summary>1 dòng món trong đơn (mức chi tiết).</summary>
public class OrderLineDetail
{
    [JsonPropertyName("Id")] public string? Id { get; set; }
    [JsonPropertyName("ItemId")] public string? ItemId { get; set; }
    [JsonPropertyName("AdditionId")] public string? AdditionId { get; set; }
    [JsonPropertyName("ParentId")] public string? ParentId { get; set; }
    [JsonPropertyName("ItemName")] public string ItemName { get; set; } = string.Empty;
    [JsonPropertyName("UnitId")] public string? UnitId { get; set; }
    [JsonPropertyName("UnitName")] public string? UnitName { get; set; }
    [JsonPropertyName("Quantity")] public decimal Quantity { get; set; }
    [JsonPropertyName("Status")] public int Status { get; set; }
    [JsonPropertyName("Price")] public decimal Price { get; set; }
    [JsonPropertyName("Amount")] public decimal Amount { get; set; }

    /// <summary>Thứ tự dòng - chỉ có ở detail, không có ở paging.</summary>
    [JsonPropertyName("SortOrder")] public int SortOrder { get; set; }
}
