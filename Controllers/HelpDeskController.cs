using ChatBotApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChatBotApi.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize]
[ApiController]
[Route("api/[controller]")]
public class HelpDeskController : ControllerBase
{
    private readonly HelpDeskDbContext _context;

    public HelpDeskController(HelpDeskDbContext context)
    {
        _context = context;
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _context.Categories
            .Where(x => x.IsActive)
            .ToListAsync();

        return Ok(categories);
    }
    [HttpGet("faqs/{categoryId}")]
    public async Task<IActionResult> GetFaqs(int categoryId)
    {
        var faqs = await _context.FAQs
            .Where(x => x.CategoryId == categoryId && x.IsActive)
            .OrderBy(x => x.OrderNumber)
            .ToListAsync();

        return Ok(faqs);
    }
}