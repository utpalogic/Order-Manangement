namespace CRUD_application.DTO
{
    public record OrderCreateDto(int CustomerId, decimal TotalAmount, string Status);
    public record OrderUpdateDto(decimal? TotalAmount, string? Status);
    public record OrderResponseDto(int Id, int CustomerId, DateTime OrderDate, decimal TotalAmount, string Status);
}
