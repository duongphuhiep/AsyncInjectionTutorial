namespace SampleApi.ModelBindingInjection;

public interface ICurrentPartnerProvider
{
    void ProvidePartnerName(string partnerName);
    Task<PartnerContext> GetPartnerContextAsync();
}

/// <summary>
/// Holds the partner name of the current request. The instance is scoped, so one request writes it once.
/// </summary>
public class CurrentPartnerProvider(IPartnerContextService _partnerContextService) : ICurrentPartnerProvider
{
    private string? _partnerName;

    // Store the Task, not the value: concurrent awaits in the same request share one call.
    private Task<PartnerContext>? _partnerContextTask;

    public void ProvidePartnerName(string partnerName)
    {
        if (_partnerName is not null)
        {
            throw new InvalidOperationException("Partner name is already provided. You can only do it once per request");
        }
        _partnerName = partnerName;
    }

    public Task<PartnerContext> GetPartnerContextAsync() => _partnerName is null
        ? throw new InvalidOperationException("No partner name is provided")
        : _partnerContextTask ??= _partnerContextService.GetPartnerContextAsync(_partnerName);
}
