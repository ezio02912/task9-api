using System;

namespace Contract.KeywordRankings
{
    public class KeywordRankingWithPicDto
    {
        public string Domain { get; set; }
        public string PicName { get; set; }
        public string Keyword { get; set; }
        public int Rank { get; set; }
        public int Volume1 { set; get; }
        public int Volume2 { set; get; }
        public DateTime RankingDate { get; set; }
    }
} 