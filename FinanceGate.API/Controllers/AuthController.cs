using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FinanceGate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AuthController : ControllerBase
{
    // TODO: Inject services
    
    public AuthController()
    {
    }
    
    // TODO: Add endpoints
}
