using Hygrotherm.DTO.Analysis;
using Hygrotherm.Logic.Domain;

namespace Hygrotherm.Logic.Interfaces;

public interface ILossEstimationService
{
    LossSection Estimate(House house);
}
