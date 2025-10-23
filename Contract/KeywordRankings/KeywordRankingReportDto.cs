namespace Contract.KeywordRankings
{
    public class KeywordRankingReportDto
    {
        public string ResultGroup { get; set; } = string.Empty;
        public int TotalOnTop { get; set; }
        public int MaxTotalOnTop { get; set; }
        public int Rank1 { get; set; }
        public int Rank2 { get; set; }
        public int Rank3 { get; set; }
        public int Rank4 { get; set; }
        public int Rank5 { get; set; }
        public int Rank6 { get; set; }
        public int Rank7 { get; set; }
        public int Rank8 { get; set; }
        public int Rank9 { get; set; }
        public int Rank10 { get; set; }
        public int Volume1 { get; set; }
        public int Volume2 { get; set; }
        public DateTime RankingDate { get; set; }
        
    }
    
    public class ReportChartPerformanceDetail
    {
        public string ResultGroup { get; set; } = string.Empty;
        public int Rank { get; set; }
        public int Volume { get; set; } = 0;
    }
    
    public class KeywordRankingReportResponseDto
    {
        private List<KeywordRankingReportDto> _allData = new();
        private List<ReportChartPerformanceDetail> _top1Data = new();
        private List<ReportChartPerformanceDetail> _top2Data = new();
        private List<ReportChartPerformanceDetail> _top3Data = new();
        private List<ReportChartPerformanceDetail> _top4Data = new();
        private List<ReportChartPerformanceDetail> _top5Data = new();
        private List<ReportChartPerformanceDetail> _top6Data = new();
        private List<ReportChartPerformanceDetail> _top7Data = new();
        private List<ReportChartPerformanceDetail> _top8Data = new();
        private List<ReportChartPerformanceDetail> _top9Data = new();
        private List<ReportChartPerformanceDetail> _top10Data = new();

        public List<KeywordRankingReportDto> AllData 
        { 
            get => _allData;
            set
            {
                _allData = value;
            }
        }

        public List<ReportChartPerformanceDetail> Top1Data 
        { 
            get => _top1Data;
            set
            {
                _top1Data = value;
            }
        }

        public List<ReportChartPerformanceDetail> Top2Data 
        { 
            get => _top2Data;
            set
            {
                _top2Data = value;
            }
        }

        public List<ReportChartPerformanceDetail> Top3Data 
        { 
            get => _top3Data;
            set
            {
                _top3Data = value;
            }
        }

        public List<ReportChartPerformanceDetail> Top4Data 
        { 
            get => _top4Data;
            set
            {
                _top4Data = value;
            }
        }

        public List<ReportChartPerformanceDetail> Top5Data 
        { 
            get => _top5Data;
            set
            {
                _top5Data = value;
            }
        }

        public List<ReportChartPerformanceDetail> Top6Data 
        { 
            get => _top6Data;
            set
            {
                _top6Data = value;
            }
        }

        public List<ReportChartPerformanceDetail> Top7Data 
        { 
            get => _top7Data;
            set
            {
                _top7Data = value;
            }
        }

        public List<ReportChartPerformanceDetail> Top8Data 
        { 
            get => _top8Data;
            set
            {
                _top8Data = value;
            }
        }

        public List<ReportChartPerformanceDetail> Top9Data 
        { 
            get => _top9Data;
            set
            {
                _top9Data = value;
            }
        }

        public List<ReportChartPerformanceDetail> Top10Data 
        { 
            get => _top10Data;
            set
            {
                _top10Data = value;
            }
        }

        public float MaxAxisValue { get; set; } 
        public int Step { get; set; } = 1;
        public int Width { get; set; } = 30;
        
        public List<VolumeChartData> VolumeData { get; set; } = new();

        private void SortData(List<ReportChartPerformanceDetail> data)
        {
            if (data != null)
            {
                // Sort by Volume2 in descending order
                data.Sort((a, b) => b.Volume.CompareTo(a.Volume));
            }
        }

        private void SortAllData()
        {
            if (_allData != null)
            {
                // Sort by Volume2 in descending order
                _allData.Sort((a, b) => b.Volume2.CompareTo(a.Volume2));
            }
        }

        public void CalculateStep()
        {
            if (MaxAxisValue <= 0)
            {
                Step = 1;
                return;
            }

            // Calculate initial step size
            float initialStep = MaxAxisValue / 5;

            // Round to nearest nice number
            float magnitude = (float)Math.Pow(10, Math.Floor(Math.Log10(initialStep)));
            float normalizedStep = initialStep / magnitude;

            // Find the closest nice number
            float[] niceNumbers = { 1, 2, 5, 10 };
            float closestNiceNumber = niceNumbers[0];
            float minDiff = Math.Abs(normalizedStep - niceNumbers[0]);

            for (int i = 1; i < niceNumbers.Length; i++)
            {
                float diff = Math.Abs(normalizedStep - niceNumbers[i]);
                if (diff < minDiff)
                {
                    minDiff = diff;
                    closestNiceNumber = niceNumbers[i];
                }
            }

            // Calculate final step size
            Step = (int)(closestNiceNumber * magnitude)  == 0 ? 1 : (int)(closestNiceNumber * magnitude);
        }
    }
    
    public class VolumeChartData
    {
        public string ResultGroup { get; set; } = string.Empty;
        public int Volume { get; set; }
    }
}