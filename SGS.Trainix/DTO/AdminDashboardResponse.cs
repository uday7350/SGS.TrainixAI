namespace SGS.Trainix.DTO
{
    // ─── Admin Analytics ──────────────────────────────────────────────────────
    public class AdminDashboardResponse
    {
        public int TotalFreshers { get; set; }
        public int ActiveToday { get; set; }
        public Dictionary<string, int> FreshersByTrack { get; set; } = new();
        public List<FresherProgressSummary> Freshers { get; set; } = new();
    }
}
