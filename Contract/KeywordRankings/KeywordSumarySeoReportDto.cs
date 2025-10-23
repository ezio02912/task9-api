namespace Contract.KeywordRankings
{
    public class KeywordSumarySeoReportDto
    {
        public List<ByKeywordsSummaryDto> RawData { get; set; } = new();
    }
    
    public class RawDataSummaryDto
    {
        public string MonthYear { get; set; } = string.Empty;
        public int Volume { get; set; } = 0;
        public string Keyword { get; set; } = string.Empty;
        public string Domain { get; set; } = string.Empty;
        public int DaysOnTop { get; set; } = 0;
    }

    public class ByKeywordsSummaryDto
    {
        public string PicName { get; set; } = string.Empty;
        public string Keyword { get; set; } = string.Empty;
        public int Volume { get; set; } = 0;
        public List<string> Domains { get; set; } =new();
        public int TotalOnTop { get; set; } = 0;
        public Dictionary<string, int> DomainDays { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, Dictionary<string, int>> DomainTops { get; set; } = new Dictionary<string, Dictionary<string, int>>();
    }
}