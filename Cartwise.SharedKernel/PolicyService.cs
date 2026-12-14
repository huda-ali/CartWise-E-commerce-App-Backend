namespace Cartwise.SharedKernel;

/// <summary>
/// Lets modules ask authorization questions without owning policy implementation.
/// </summary>
public interface IPolicyService
{
    bool Can(object user, string action, string resource);
}
