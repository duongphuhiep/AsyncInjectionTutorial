namespace SampleApi.ModelBindingInjection;

public record Found(string Name);
public record Missing;
public record Ambiguous(string[] Names);

/// <summary>
/// The partner name that a request carries. A C# 15 union type: the filter switch is exhaustive over the 3 cases.
/// Keep this type inside the server: its JSON has no type field.
/// </summary>
public union PartnerNameResult(Found, Missing, Ambiguous);
