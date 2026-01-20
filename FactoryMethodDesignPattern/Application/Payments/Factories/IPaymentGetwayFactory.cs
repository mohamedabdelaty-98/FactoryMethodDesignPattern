using FactoryMethodDesignPattern.Domain.Payments;

namespace FactoryMethodDesignPattern.Application.Payments.Factories
{
    public interface IPaymentGetwayFactory
    {
        public IPaymentGetway Create();
    }
}
