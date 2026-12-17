namespace ChatBotApi.Models;

public class FAQ
{
    public int Id { get; set; }

    public int CategoryId { get; set; }

    public int OrderNumber { get; set; }

    public string Question { get; set; } = string.Empty;

    public string Answer { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public bool IsFeatured { get; set; }

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime Created { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? Updated { get; set; }

    public int RowStatus { get; set; }
}