using Microsoft.AspNetCore.Mvc;
using NotificationsApi.Services;
using Shared;

namespace NotificationsApi.Controllers;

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
