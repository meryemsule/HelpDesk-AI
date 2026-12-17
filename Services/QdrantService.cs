using ChatBotApi.DTOs;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace ChatBotApi.Services;

public sealed class QdrantService(IConfiguration cfg) : IDisposable
{
    private readonly Lazy<QdrantClient> connection = new(() =>
    {
        var uri = new Uri(cfg["Qdrant:Url"]!);
        return new QdrantClient(host: uri.Host, port: uri.IsDefaultPort ? 6334 : uri.Port,
            https: uri.Scheme == "https", apiKey: cfg["Qdrant:ApiKey"]);
    });

    public string Collection => cfg["Qdrant:CollectionName"] ?? "";
    public bool Enabled => cfg.GetValue<bool>("Qdrant:Enabled")
        && !string.IsNullOrWhiteSpace(Collection)
        && Uri.TryCreate(cfg["Qdrant:Url"], UriKind.Absolute, out var url)
        && (url.Scheme == "https" || (url.IsLoopback && url.Scheme == "http"));

    private QdrantClient Client => Enabled ? connection.Value
        : throw new IntegrationDisabledException("Qdrant kapalı veya yapılandırması eksik.");

    public Task<bool> ExistsAsync(CancellationToken ct) =>
        Client.CollectionExistsAsync(Collection, cancellationToken: ct);

    public async Task<bool> EnsureCollectionAsync(EmbeddingService embedding, CancellationToken ct)
    {
        if (await ExistsAsync(ct)) return false;
        var sample = await embedding.EmbedAsync("boyut testi", ct);
        await Client.CreateCollectionAsync(Collection,
            new VectorParams { Size = (ulong)sample.Length, Distance = Distance.Cosine }, cancellationToken: ct);
        return true;
    }

    public async Task UpsertAsync(Models.FAQ faq, float[] vector, CancellationToken ct)
    {
        var point = new PointStruct {
            Id = (ulong)faq.Id, Vectors = vector,
            Payload = { ["categoryId"] = faq.CategoryId }
        };
        await Client.UpsertAsync(Collection, new[] { point }, wait: true, cancellationToken: ct);
    }

    public async Task<List<VectorHit>> SearchAsync(int categoryId, float[] vector, int limit, CancellationToken ct)
    {
        var hits = await Client.QueryAsync(Collection, query: vector,
            filter: Conditions.Match("categoryId", (long)categoryId),
            limit: (ulong)limit, cancellationToken: ct);
        return hits.Where(h => h.Id.Num is > 0 and <= int.MaxValue)
            .Select(h => new VectorHit((int)h.Id.Num, h.Score)).ToList();
    }

    public void Dispose()
    {
        if (connection.IsValueCreated) connection.Value.Dispose();
    }
}
