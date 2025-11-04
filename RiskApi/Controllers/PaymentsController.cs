using Microsoft.AspNetCore.Mvc;
using RiskApi.Services;
using Shared;

namespace RiskApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<PaymentEvent>> GetAll()
    {
        var payments = InMemoryPaymentStore.GetAll();
        return Ok(payments);
    }
}
