namespace Contract.Cpd
{
    /// <summary>
    /// Response DTO for changes data
    /// </summary>
    public record ChangesResponse
    {
        public DateOnly DateKey { get; set; }
        public DateOnly PreviousDate { get; set; }
        public int NewCount { get; set; }
        public int RemovedCount { get; set; }
        public int ChangedCount { get; set; }
        public IEnumerable<ChangeRow> Items { get; set; } = Enumerable.Empty<ChangeRow>();
    }
}
