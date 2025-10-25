using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FinanceGate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoryController : ControllerBase
{
    // TODO: Inject services
    
    public CategoryController()
    {
    }
    
    // TODO: Add endpoints
}
