namespace Contract.Cpd
{
    /// <summary>
    /// Response DTO for CPD import operation
    /// </summary>
    public class CpdImportResponse
    {
        public int Inserted { get; set; }
        public int Updated { get; set; }
        public int TotalRows { get; set; }
        public DateOnly DateKey { get; set; }
        public ChangesResponse? Diff { get; set; }
    }
}
