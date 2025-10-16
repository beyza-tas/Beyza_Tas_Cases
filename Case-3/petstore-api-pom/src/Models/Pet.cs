namespace Petstore.ApiTests.src.Models
{
    public record Pet(long id, Category? category, string name, string[] photoUrls, Tag[]? tags, string status);
}
