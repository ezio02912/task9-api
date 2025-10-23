namespace Contract
{
  public class FacebookGroupDto
    {        
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string GroupUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    
    public class FacebookCommentDto
    {
        public int Id { get; set; }
        public string ProfileUrl { get; set; } = string.Empty;
        public string ProfilePicture { get; set; } = string.Empty;
        public string ProfileId { get; set; } = string.Empty;
        public string ProfileName { get; set; } = string.Empty;
        public string FacebookId { get; set; } = string.Empty;
        public string PostTitle { get; set; } = string.Empty;
        public string GroupTitle { get; set; } = string.Empty;
        public string InputUrl { get; set; } = string.Empty;
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }


}