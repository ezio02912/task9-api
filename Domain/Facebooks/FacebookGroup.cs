
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Facebooks
{
    [Table("facebook_groups")]
    public class FacebookGroup
    {        
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }
            [Column("name")]
        public string Name { get; set; } = string.Empty;
        [Column("group_url")]

        public string GroupUrl { get; set; } = string.Empty;
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }


    [Table("facebook_comments")]
    public class FacebookComment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Column("commenter_name")]
        public string CommenterName { get; set; } = string.Empty;

        [Column("facebook_url")]
        public string FacebookUrl { get; set; } = string.Empty;  // unique

        [Column("comment")]
        public string? Comment { get; set; }
        [Column("profile_url")]
        public string ProfileUrl { get; set; } = string.Empty;
        [Column("profile_picture")]
        public string ProfilePicture { get; set; } = string.Empty;
        [Column("profile_id")]
        public string ProfileId { get; set; } = string.Empty;
        [Column("profile_name")]
        public string ProfileName { get; set; } = string.Empty;
        [Column("facebook_id")]
        public string FacebookId { get; set; } = string.Empty;
        [Column("post_title")]
        public string PostTitle { get; set; } = string.Empty;
        [Column("group_title")]
        public string GroupTitle { get; set; } = string.Empty;
        [Column("input_url")]
        public string InputUrl { get; set; } = string.Empty;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
