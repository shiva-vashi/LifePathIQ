using LiPi.Dto.Finance;

namespace LiPi.BL.Finance;

public interface ICompoundGrowthGuideCalculator
{
    CompoundGrowthGuideViewModel Calculate(CompoundGrowthGuideViewModel model);
}
