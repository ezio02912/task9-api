using Contract.Base;

namespace Contract.Cpd
{
    /// <summary>
    /// Comprehensive CPD report response containing all dashboard data
    /// </summary>
    public class CpdReportResponse
    {
        /// <summary>
        /// Summary statistics
        /// </summary>
        public CpdSummaryStats SummaryStats { get; set; } = new();

        /// <summary>
        /// Changes grouped by type
        /// </summary>
        public List<CpdChangeTypeItem> ChangesByType { get; set; } = new();

        /// <summary>
        /// Changes grouped by PIC
        /// </summary>
        public List<CpdPicItem> ChangesByPic { get; set; } = new();

        /// <summary>
        /// Detailed changes by type
        /// </summary>
        public List<CpdChangeTypeDetail> ChangeTypeDetails { get; set; } = new();

        /// <summary>
        /// Detailed changes by PIC
        /// </summary>
        public List<CpdPicDetail> PicDetails { get; set; } = new();
    }

    /// <summary>
    /// Summary statistics for the dashboard
    /// </summary>
    public class CpdSummaryStats
    {
        /// <summary>
        /// Total number of items
        /// </summary>
        public int TotalItems { get; set; }

        /// <summary>
        /// Total number of changes
        /// </summary>
        public int TotalChanges { get; set; }

        /// <summary>
        /// Number of new items
        /// </summary>
        public int NewItems { get; set; }

        /// <summary>
        /// Number of deleted items
        /// </summary>
        public int DeletedItems { get; set; }
    }

    /// <summary>
    /// Change type item for grouping
    /// </summary>
    public class CpdChangeTypeItem
    {
        /// <summary>
        /// Change type (NEW, CHANGED, REMOVED)
        /// </summary>
        public string ChangeType { get; set; } = string.Empty;

        /// <summary>
        /// Count of changes
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// Percentage of total changes
        /// </summary>
        public double Percentage { get; set; }
    }

    /// <summary>
    /// PIC item for grouping
    /// </summary>
    public class CpdPicItem
    {
        /// <summary>
        /// PIC name
        /// </summary>
        public string Pic { get; set; } = string.Empty;

        /// <summary>
        /// Count of changes
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// Percentage of total changes
        /// </summary>
        public double Percentage { get; set; }
    }

    /// <summary>
    /// Detailed change type information
    /// </summary>
    public class CpdChangeTypeDetail
    {
        /// <summary>
        /// Change type
        /// </summary>
        public string ChangeType { get; set; } = string.Empty;

        /// <summary>
        /// Quantity
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Percentage
        /// </summary>
        public double Percentage { get; set; }
    }

    /// <summary>
    /// Detailed PIC information
    /// </summary>
    public class CpdPicDetail
    {
        /// <summary>
        /// PIC name
        /// </summary>
        public string Pic { get; set; } = string.Empty;

        /// <summary>
        /// Number of changes
        /// </summary>
        public int ChangeCount { get; set; }

        /// <summary>
        /// Percentage
        /// </summary>
        public double Percentage { get; set; }
    }
}
