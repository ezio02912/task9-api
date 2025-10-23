using System;
using System.Collections.Generic;

namespace Contract.Mainsites
{
    public class MainsiteDto
    {
        public int Id { get; set; }
        public string Domain { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }
}