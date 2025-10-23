

namespace Contract.KeywordRankings
{
    public class KeywordRankingDto
    {
        public int Id { get; set; }
        public string Group { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Keyword { get; set; } = string.Empty;
        public DateTime RankingDate { get; set; }
        public int Rank { get; set; }
        public string Domain { get; set; } = string.Empty;
        public int Volume1 { get; set; }
        public int Volume2 { get; set; }
        public string PicName { get; set; } = string.Empty;
    }
}