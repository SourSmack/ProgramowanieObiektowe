using Hygrotherm.DTO.Analysis;
using Hygrotherm.Logic.Domain;

namespace Hygrotherm.Logic.Interfaces;

public interface IMoldRiskService
{
    MoldRiskSection Evaluate(IEnumerable<HygrothermalRoom> rooms);
}
