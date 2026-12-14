namespace Hygrotherm.Model.Core;

/// <summary>Próbka zmierzona w konkretnym czasie. Core nie zna położenia ani mierzonych wielkości.</summary>
public interface ISample
{
    DateTime Timestamp { get; }
}
