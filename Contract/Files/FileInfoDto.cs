namespace Contract.Files
{
    public class FileInfoDto
    {
        public string Name { get; set; }
        public ulong Size { get; set; }
        public string Url { get; set; }
        public DateTime LastModified { get; set; }
    }

}