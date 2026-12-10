namespace SEvent.Dtos.Categories;

/// <summary>Một loại sự kiện trong #7, cũng là response của #8 và #9. <c>EventCount</c> đếm mọi sự kiện thuộc loại.</summary>
public sealed record CategoryDto(int Id, string Name, string? Description, int EventCount);
