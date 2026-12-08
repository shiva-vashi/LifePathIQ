using LiPi.Dto.Finance;

namespace LiPi.BL.Finance;

public interface ICompoundGrowthCalculator
{
    CompoundGrowthViewModel Calculate(CompoundGrowthViewModel model);
}
