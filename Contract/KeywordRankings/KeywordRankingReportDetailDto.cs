using Core.Enum;

namespace Contract.KeywordRankings
{
    // Thêm các class cho grid thống kê năm/tháng
    public class SeoStatCell
    {
        public string Brand { get; set; }
        public TopRange TopRange { get; set; }
        public LevelSearchVolumne VolumeRange { set; get; } 
        public int Month { get; set; }
        public List<string> ListKeyWord { get; set; }
        public List<string> ListDomain { get; set; }
        public int TotalKeyWord { get; set; } = 0;
        public int TotalDomain { get; set; } = 0;
        public int KeyWords { get; set; }
        public int Domains { get; set; }
        public int Count { get; set; }
    }

    public class TotalCell
    {
        public int TotalKeyWord { get; set; } = 0;
        public int TotalDomain { get; set; } = 0;
        public int CountAll { get; set; } = 0;
    }


    public class SeoStatRow
    {
        public Dictionary<string, string> Brands { set; get; } = new();
        public Dictionary<string, Dictionary<int, List<SeoStatCell>>> ReportByBrand { set; get; } =
            new Dictionary<string, Dictionary<int, List<SeoStatCell>>>();


        public Dictionary<string, Dictionary<int, TotalCell>> TotalByBrandTotal { set; get; } =
            new Dictionary<string, Dictionary<int, TotalCell>>();
    }
}