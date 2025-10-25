using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FinanceGate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ApprovalController : ControllerBase
{
    // TODO: Inject services
    
    public ApprovalController()
    {
    }
    
    // TODO: Add endpoints
}
