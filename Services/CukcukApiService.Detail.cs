using CukcukAPIClient.Models;
using CukcukAPIClient.ModelsDetail;

namespace CukcukAPIClient.Services;

// =============================================================
// Phần API DETAIL (GET) - nhiệm vụ do DATNT phụ trách.
// Tách riêng bằng partial class để không đụng file service chính.
// Điều kiện build: file service chính phải khai báo
//   public partial class CukcukApiService
// =============================================================
public partial class CukcukApiService
{
    /// <summary>api/v1/inventoryitems/detail/{id} - Lấy chi tiết 1 món ăn. GET, id trên URL, không body.</summary>
    public async Task<InventoryItemDetail?> GetInventoryItemDetailAsync(string id, CancellationToken ct = default)
    {
        var result = await SendAsync(HttpMethod.Get, $"v1/inventoryitems/detail/{id}", null, ct);
        return result.GetData<InventoryItemDetail>();
    }

    /// <summary>api/v1/orders/{orderId} - Lấy chi tiết 1 đơn hàng. GET, id trên URL, không body.</summary>
    public async Task<OrderInfoDetail?> GetOrderDetailAsync(string orderId, CancellationToken ct = default)
    {
        var result = await SendAsync(HttpMethod.Get, $"v1/orders/{orderId}", null, ct);
        return result.GetData<OrderInfoDetail>();
    }

    /// <summary>api/v1/sainvoices/detail/{refId} - Lấy chi tiết 1 hóa đơn. GET, id trên URL, không body.</summary>
    public async Task<SAInvoiceInfoDetail?> GetSAInvoiceDetailAsync(string refId, CancellationToken ct = default)
    {
        var result = await SendAsync(HttpMethod.Get, $"v1/sainvoices/detail/{refId}", null, ct);
        return result.GetData<SAInvoiceInfoDetail>();
    }

    /// <summary>api/v1/promotions/{promotionId} - Lấy chi tiết 1 khuyến mại. GET, id trên URL, không body.</summary>
    public async Task<PromotionInfoDetail?> GetPromotionDetailAsync(string promotionId, CancellationToken ct = default)
    {
        var result = await SendAsync(HttpMethod.Get, $"v1/promotions/{promotionId}", null, ct);
        return result.GetData<PromotionInfoDetail>();
    }

    /// <summary>api/v1/categories/list - Lấy danh sách nhóm thực đơn (dạng phẳng). GET, includeInactive trên query, không body.</summary>
    public async Task<List<InventoryItemCategory>> GetCategoriesAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        string path = $"v1/categories/list?includeInactive={(includeInactive ? "true" : "false")}";
        var result = await SendAsync(HttpMethod.Get, path, null, ct);
        return result.GetData<List<InventoryItemCategory>>() ?? new();
    }

    /// <summary>api/v1/tables/{branchId} - Lấy sơ đồ bàn theo chi nhánh. GET, branchId trên URL, không body.</summary>
    public async Task<BranchTables?> GetTablesAsync(string branchId, CancellationToken ct = default)
    {
        var result = await SendAsync(HttpMethod.Get, $"v1/tables/{branchId}", null, ct);
        return result.GetData<BranchTables>();
    }
}
