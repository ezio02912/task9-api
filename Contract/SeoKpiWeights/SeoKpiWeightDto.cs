using Core.Enum;

namespace Contract.SeoKpiWeights
{
    public class SeoKpiWeightDto
    {
        public int Id { get; set; }
        public EmployeeLevel Level { get; set; }
        public TopRange Ranking { get; set; }
        public decimal SearchVolumeVeryEasyRange { get; set; }
        public decimal SearchVolumeEasyRange { get; set; }
        public decimal SearchVolumeMediumRange { get; set; }
        public decimal SearchVolumeHardLevel1Range { get; set; }
        public decimal SearchVolumeHardLevel2Range { get; set; }
        public decimal SearchVolumeHardLevel3Range { get; set; }
        public decimal SearchVolumeHardLevel4Range { get; set; }
        public decimal SearchVolumeHardLevel5Range { get; set; }
    }
}


