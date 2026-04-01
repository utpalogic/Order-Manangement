namespace CRUD_application.DTO
{
    public record CustomerCreateDto(string FullName, string Email);
    public record CustomerUpdateDto(string? FullName, string? Email);
    public record CustomerResponseDto(int Id, string FullName, string Email, DateTime CreatedAt);
}
