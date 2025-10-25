using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FinanceGate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExpenseController : ControllerBase
{
    // TODO: Inject services
    
    public ExpenseController()
    {
    }
    
    // TODO: Add endpoints
}
