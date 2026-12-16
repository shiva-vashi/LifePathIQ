namespace LiPi.BL.Finance;

public interface ICompoundGrowthEngine
{
    CompoundGrowthResult Calculate(CompoundGrowthInput input);
}
