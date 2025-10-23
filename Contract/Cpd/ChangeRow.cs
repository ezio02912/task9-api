namespace Contract.Cpd
{
    /// <summary>
    /// DTO representing a single change row
    /// </summary>
    public record ChangeRow
    {
        public string ChangeType { get; set; } = string.Empty; // CHANGED|NEW|REMOVED
        public string Publink { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string? ChangeFlags { get; set; } // nullable
        public object? ChangedColumns { get; set; } // anonymous object/json
        public int Importance { get; set; }
    }
}
