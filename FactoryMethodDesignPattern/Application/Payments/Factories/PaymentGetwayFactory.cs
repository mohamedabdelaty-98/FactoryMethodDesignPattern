using FactoryMethodDesignPattern.Domain.Payments;
using FactoryMethodDesignPattern.InfraStructure.Payments;

namespace FactoryMethodDesignPattern.Application.Payments.Factories
{
    public class PaymentGetwayFactory : IPaymentGetwayFactory
    {
        private readonly IConfiguration configuration;
        private readonly IServiceProvider serviceProvider;

        public PaymentGetwayFactory(IConfiguration configuration,IServiceProvider serviceProvider)
        {
            this.configuration = configuration;
            this.serviceProvider = serviceProvider;
        }
        public IPaymentGetway Create()
        {
            var provider = configuration["Provider"];
            return provider switch
            {
                "Paymob" => serviceProvider.GetRequiredService<PaymobGetway>(),
                "Strip" => serviceProvider.GetRequiredService<StripeGetway>(),
                _ => throw new Exception("Invalid Getway")

            };
        }
    }
}
