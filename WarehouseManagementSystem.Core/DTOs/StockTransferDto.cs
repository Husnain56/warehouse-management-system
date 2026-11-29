namespace WarehouseManagementSystem.Core.DTOs;

public class StockTransferDto
{
    public int SourceWarehouseId { get; set; }
    public int DestinationWarehouseId { get; set; }
    public DateTime TransferDate { get; set; }
    public List<StockTransferItemDto> Items { get; set; } = new();
}