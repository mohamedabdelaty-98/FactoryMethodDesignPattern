using FactoryMethodDesignPattern.Application.Payments.Factories;

namespace FactoryMethodDesignPattern.Application.Payments.Services
{
    public class PaymentService : IPyamentSrvice
    {
        private readonly IPaymentGetwayFactory paymentGetwayFactory;

        public PaymentService(IPaymentGetwayFactory paymentGetwayFactory)
        {
            this.paymentGetwayFactory = paymentGetwayFactory;
        }
        public string Pay(decimal amount)
        {
            var getway= paymentGetwayFactory.Create();
            return getway.Pay(amount);
        }
    }
}
