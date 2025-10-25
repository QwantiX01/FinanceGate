using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FinanceGate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BudgetController : ControllerBase
{
    // TODO: Inject services
    
    public BudgetController()
    {
    }
    
    // TODO: Add endpoints
}
