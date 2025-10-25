using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FinanceGate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnalyticsController : ControllerBase
{
    // TODO: Inject services
    
    public AnalyticsController()
    {
    }
    
    // TODO: Add endpoints
}
