using FactoryMethodDesignPattern.Domain.Payments;

namespace FactoryMethodDesignPattern.InfraStructure.Payments
{
    public class StripeGetway : IPaymentGetway
    {
        public string Pay(decimal amount)
        {
            return $"this is the StripGetway with amount: {amount}";
        }
    }
}
