using System;
using System.Collections.Generic;

namespace Contract.Brands
{
    public class BrandDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Odx { get; set; } =0;
        public string? Note { get; set; }
    }
}