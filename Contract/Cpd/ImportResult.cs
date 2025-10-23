namespace Contract.Cpd
{
    /// <summary>
    /// Result DTO for CPD import operation
    /// </summary>
    public record ImportResult
    {
        public int Inserted { get; set; }
        public int Updated { get; set; }
        public int TotalRows { get; set; }
        public DateOnly DateKey { get; set; }
    }
}
