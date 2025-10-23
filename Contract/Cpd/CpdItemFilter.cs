namespace Contract.Cpd
{
    /// <summary>
    /// Filter DTO for CPD items query
    /// </summary>
    public record CpdItemFilter
    {
        public DateOnly DateKey { get; set; }
        public string? Pic { get; set; }
        public string? Brand { get; set; }
    }
}
