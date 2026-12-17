using ChatBotApi.DTOs;
using ChatBotApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatBotApi.Controllers;

[ApiController, Authorize(Roles = "Admin"), Route("api/qdrant")]
public class QdrantController(QdrantService vectors, FaqVectorService index,
    AssistantService assistant, EmbeddingService embedding) : ControllerBase
{
    [HttpGet("status")]
    public async Task<IActionResult> Status(CancellationToken ct) => Ok(new {
        enabled = vectors.Enabled, collection = vectors.Collection,
        exists = vectors.Enabled && await vectors.ExistsAsync(ct)
    });

    [HttpPut("collection")]
    public async Task<IActionResult> EnsureCollection(CancellationToken ct) =>
        Ok(new { collection = vectors.Collection, created = await vectors.EnsureCollectionAsync(embedding, ct) });

    [HttpPost("index")]
    public async Task<IActionResult> IndexAll(CancellationToken ct) =>
        Ok(new { indexed = await index.IndexAsync(null, ct) });

    [HttpPut("index/{faqId:int:min(1)}")]
    public async Task<IActionResult> IndexOne(int faqId, CancellationToken ct) =>
        await index.IndexAsync(faqId, ct) == 0 ? NotFound() : Ok(new { faqId });

    [HttpPost("search")]
    public Task<List<FaqSource>> Search(VectorSearchRequest request, CancellationToken ct) =>
        index.SearchAsync(request.Question, assistant.CategoryId(request.Category), request.Limit, ct);
}
