namespace Contract.KeywordRankings
{
    public class KeywordSeoPerformanceReportDto
    {
        public List<SeoPerformanceDetailDto> RawData { get; set; } = new();
        public List<SeoPerformanceDetailByResultDto> RawDataByKeywordOrDomain { get; set; } = new();
    }
    
    public class SeoPerformanceDetailDto
    {
        public string PicName { get; set; } = string.Empty;
        public string VeryEasyTitle  { get; set; } = string.Empty;
        public string EasyTitle  { get; set; } = string.Empty;
        public string MediumTitle  { get; set; } = string.Empty;
        public string HardTitle  { get; set; } = string.Empty;
        public string VeryHardTitle  { get; set; } = string.Empty;
        public string ExtremeHardTitle  { get; set; } = string.Empty;
        public string HardLevel4Title  { get; set; } = string.Empty;
        public string HardLevel5Title  { get; set; } = string.Empty;
        
        public int VeryEasy { get; set; } = 0;
        public int VeryEasyTop1 { get; set; } = 0;
        public int VeryEasyTop2 { get; set; } = 0;
        public int VeryEasyTop3 { get; set; } = 0;
        public int VeryEasyTop4 { get; set; } = 0;
        public int VeryEasyTop5 { get; set; } = 0;
        public int VeryEasyTop6 { get; set; } = 0;
        public int VeryEasyTop7 { get; set; } = 0;
        public int VeryEasyTop8 { get; set; } = 0;
        public int VeryEasyTop9 { get; set; } = 0;
        public int VeryEasyTop10 { get; set; } = 0;
        public int Easy { get; set; } = 0;
        public int EasyTop1 { get; set; } = 0;
        public int EasyTop2 { get; set; } = 0;
        public int EasyTop3 { get; set; } = 0;
        public int EasyTop4 { get; set; } = 0;
        public int EasyTop5 { get; set; } = 0;
        public int EasyTop6 { get; set; } = 0;
        public int EasyTop7 { get; set; } = 0;
        public int EasyTop8 { get; set; } = 0;
        public int EasyTop9 { get; set; } = 0;
        public int EasyTop10 { get; set; } = 0;
        public int Medium { get; set; } = 0;
        public int MediumTop1 { get; set; } = 0;
        public int MediumTop2 { get; set; } = 0;
        public int MediumTop3 { get; set; } = 0;
        public int MediumTop4 { get; set; } = 0;
        public int MediumTop5 { get; set; } = 0;
        public int MediumTop6 { get; set; } = 0;
        public int MediumTop7 { get; set; } = 0;
        public int MediumTop8 { get; set; } = 0;
        public int MediumTop9 { get; set; } = 0;
        public int MediumTop10 { get; set; } = 0;
        public int Hard { get; set; } = 0;
        public int HardTop1 { get; set; } = 0;
        public int HardTop2 { get; set; } = 0;
        public int HardTop3 { get; set; } = 0;
        public int HardTop4 { get; set; } = 0;
        public int HardTop5 { get; set; } = 0;
        public int HardTop6 { get; set; } = 0;
        public int HardTop7 { get; set; } = 0;
        public int HardTop8 { get; set; } = 0;
        public int HardTop9 { get; set; } = 0;
        public int HardTop10 { get; set; } = 0;
        public int VeryHard { get; set; } = 0;
        public int VeryHardTop1 { get; set; } = 0;
        public int VeryHardTop2 { get; set; } = 0;
        public int VeryHardTop3 { get; set; } = 0;
        public int VeryHardTop4 { get; set; } = 0;
        public int VeryHardTop5 { get; set; } = 0;
        public int VeryHardTop6 { get; set; } = 0;
        public int VeryHardTop7 { get; set; } = 0;
        public int VeryHardTop8 { get; set; } = 0;
        public int VeryHardTop9 { get; set; } = 0;
        public int VeryHardTop10 { get; set; } = 0;
        public int ExtremeHard { get; set; } = 0;
        public int ExtremeHardTop1 { get; set; } = 0;
        public int ExtremeHardTop2 { get; set; } = 0;
        public int ExtremeHardTop3 { get; set; } = 0;
        public int ExtremeHardTop4 { get; set; } = 0;
        public int ExtremeHardTop5 { get; set; } = 0;
        public int ExtremeHardTop6 { get; set; } = 0;
        public int ExtremeHardTop7 { get; set; } = 0;
        public int ExtremeHardTop8 { get; set; } = 0;
        public int ExtremeHardTop9 { get; set; } = 0;
        public int ExtremeHardTop10 { get; set; } = 0;
        public int HardLevel4 { get; set; } = 0;
        public int HardLevel4Top1 { get; set; } = 0;
        public int HardLevel4Top2 { get; set; } = 0;
        public int HardLevel4Top3 { get; set; } = 0;
        public int HardLevel4Top4 { get; set; } = 0;
        public int HardLevel4Top5 { get; set; } = 0;
        public int HardLevel4Top6 { get; set; } = 0;
        public int HardLevel4Top7 { get; set; } = 0;
        public int HardLevel4Top8 { get; set; } = 0;
        public int HardLevel4Top9 { get; set; } = 0;
        public int HardLevel4Top10 { get; set; } = 0;
        public int HardLevel5 { get; set; } = 0;
        public int HardLevel5Top1 { get; set; } = 0;
        public int HardLevel5Top2 { get; set; } = 0;
        public int HardLevel5Top3 { get; set; } = 0;
        public int HardLevel5Top4 { get; set; } = 0;
        public int HardLevel5Top5 { get; set; } = 0;
        public int HardLevel5Top6 { get; set; } = 0;
        public int HardLevel5Top7 { get; set; } = 0;
        public int HardLevel5Top8 { get; set; } = 0;
        public int HardLevel5Top9 { get; set; } = 0;
        public int HardLevel5Top10 { get; set; } = 0;
    }

    public class GroupResponseByResultAndRankDto
    {
        public string Result { get; set; } = string.Empty;
        public int RankGroup { get; set; } = 0;
        public int TimesOnTop { get; set; } = 0;
    }

     public class SeoPerformanceDetailByResultDto
    {
        public string PicName { get; set; } = string.Empty;
        public string VeryEasyTitle  { get; set; } = string.Empty;
        public string EasyTitle  { get; set; } = string.Empty;
        public string MediumTitle  { get; set; } = string.Empty;
        public string HardTitle  { get; set; } = string.Empty;
        public string VeryHardTitle  { get; set; } = string.Empty;
        public string ExtremeHardTitle  { get; set; } = string.Empty;
        public string HardLevel4Title  { get; set; } = string.Empty;
        public string HardLevel5Title  { get; set; } = string.Empty;
        
        public Dictionary<string, Dictionary<int, int>> VeryEasyResults { get; set; } = new(); 
        public Dictionary<string, Dictionary<int, int>> EasyResults { get; set; } = new(); 
        public Dictionary<string, Dictionary<int, int>> MediumResults { get; set; } = new(); 
        public Dictionary<string, Dictionary<int, int>> HardResults { get; set; } = new(); 
        public Dictionary<string, Dictionary<int, int>> VeryHardResults { get; set; } = new(); 
        public Dictionary<string, Dictionary<int, int>> ExtremeHardResults { get; set; } = new(); 
        public Dictionary<string, Dictionary<int, int>> HardLevel4Results { get; set; } = new(); 
        public Dictionary<string, Dictionary<int, int>> HardLevel5Results { get; set; } = new(); 
    }
}