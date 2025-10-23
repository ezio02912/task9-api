namespace Contract.Cpd
{
    /// <summary>
    /// DTO for CPD summary by date
    /// </summary>
    public record CpdSummaryItem
    {
        public DateOnly DateKey { get; set; }
        public int New { get; set; }
        public int Removed { get; set; }
        public int Changed { get; set; }
    }
}
