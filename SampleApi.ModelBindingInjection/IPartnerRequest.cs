namespace SampleApi.ModelBindingInjection;

/// <summary>
/// A request DTO that knows where its partner name is: in the route, in a header, or deep in the JSON body.
/// Implement PartnerName explicitly. A public union property adds a fake "PartnerName.Value" parameter
/// to the OpenAPI document, and MVC model binding calls a public getter during binding.
/// </summary>
public interface IPartnerRequest
{
    PartnerNameResult PartnerName { get; }
}
