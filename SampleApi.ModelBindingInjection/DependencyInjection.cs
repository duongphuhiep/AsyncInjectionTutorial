namespace SampleApi.ModelBindingInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IPartnerContextService, PartnerContextService>();

        // CurrentPartnerProvider caches the PartnerContext, so only the black-boxed PaymentRepository is deferred.
        services.AddScoped<ICurrentPartnerProvider, CurrentPartnerProvider>()
                .AddScoped<IPaymentService, PaymentService>()
                .AddScoped(serviceProvider => new Lazy<Task<IPaymentRepository>>(async () =>
                {
                    var partnerContext = await serviceProvider.GetRequiredService<ICurrentPartnerProvider>().GetPartnerContextAsync();
                    return new PaymentRepository(partnerContext.DatabaseLocation);
                }));

        return services;
    }
}
