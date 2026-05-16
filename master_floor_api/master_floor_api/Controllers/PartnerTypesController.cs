using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using master_floor_api.Models;

namespace master_floor_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PartnerTypesController : ControllerBase
    {
        private readonly MasterFloor1Context _context;

        public PartnerTypesController(MasterFloor1Context context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PartnerType>>> GetPartnerTypes()
        {
            var partnerTypes = await _context.PartnerTypes.ToListAsync();
            return Ok(partnerTypes);
        }
    }
}