namespace Contract.Keywords
{
    public class CreateUpdateKeywordDto
    {
        public int BrandId { get; set; }
        public string KeywordText { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}


