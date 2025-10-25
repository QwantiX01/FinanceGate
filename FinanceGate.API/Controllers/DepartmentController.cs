using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FinanceGate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepartmentController : ControllerBase
{
    // TODO: Inject services
    
    public DepartmentController()
    {
    }
    
    // TODO: Add endpoints
}
