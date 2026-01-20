using FactoryMethodDesignPattern.Domain.Payments;

namespace FactoryMethodDesignPattern.InfraStructure.Payments
{
    public class PaymobGetway : IPaymentGetway
    {
        public string Pay(decimal amount)
        {
            return $"this is the paymobgetway with amout: {amount}";
        }
    }
}
