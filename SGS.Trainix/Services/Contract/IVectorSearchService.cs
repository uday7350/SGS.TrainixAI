using SGS.Trainix.Model;

namespace SGS.Trainix.Services.Contract
{
    // ── Vector search abstraction (implement with Pinecone/Qdrant SDK) ─────────
    public interface IVectorSearchService
    {
        Task<VectorSearchResult> SearchAsync(string query, string track, int topK);
    }
}
