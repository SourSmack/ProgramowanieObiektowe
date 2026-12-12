using Hygrotherm.DAL.Options;

namespace Hygrotherm.DAL.Interfaces;

/// <summary>Tworzy brokera bazy odpowiedniego dla wybranego źródła (realizuje XOR baz).</summary>
public interface IBuildingDataBrokerFactory
{
    IBuildingDataBroker Create(DataSourceKind kind);
}
