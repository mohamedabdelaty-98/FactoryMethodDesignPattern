using FactoryMethodDesignPattern.Application.Payments.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FactoryMethodDesignPattern.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPyamentSrvice pyamentSrvice;

        public PaymentController(IPyamentSrvice pyamentSrvice)
        {
            this.pyamentSrvice = pyamentSrvice;
        }
        [HttpGet]
        public IActionResult Get(decimal amount) {
            return Ok(pyamentSrvice.Pay(amount));
        }
    }
}
