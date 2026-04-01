namespace CRUD_application.DTO
{
    public record OrderItemCreateDto(int OrderId, string ProductName, int Quantity, decimal UnitPrice);
    public record OrderItemUpdateDto(string? ProductName, int? Quantity, decimal? UnitPrice);
    public record OrderItemResponseDto(int Id, int OrderId, string ProductName, int Quantity, decimal UnitPrice);
}
