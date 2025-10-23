
using Contract.Base;

namespace Contract.KeywordRankings
{
    public class KeywordRankingImportRequest 
    {
        public byte[] ExcelBytes { set; get; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}