namespace ChatBotApi.Models;

public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public ICollection<FAQ> FAQs { get; set; }
        = new List<FAQ>();
}