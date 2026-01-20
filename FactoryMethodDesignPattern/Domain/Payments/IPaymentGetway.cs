namespace FactoryMethodDesignPattern.Domain.Payments
{
    public interface IPaymentGetway
    {
        public string Pay(decimal amount);
    }
}
