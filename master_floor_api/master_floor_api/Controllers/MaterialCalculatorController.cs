using Microsoft.AspNetCore.Mvc;
using master_floor_api.Models;
using Microsoft.EntityFrameworkCore;

namespace master_floor_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaterialCalculatorController : ControllerBase
    {
        private readonly MasterFloor1Context _context;

        public MaterialCalculatorController(MasterFloor1Context context)
        {
            _context = context;
        }

        [HttpPost("calculate")]
        public async Task<ActionResult<int>> CalculateMaterial(
            [FromBody] MaterialCalculationRequest request)
        {
            try
            {
                if (request.Quantity <= 0 || request.Width <= 0 || request.Length <= 0)
                    return -1;


                var productType = await _context.ProductsTypes
                    .FirstOrDefaultAsync(pt => pt.ProductTypeId == request.ProductTypeId);

                if (productType == null || productType.ProductTypeCoefficient == null)
                    return -1;


                var materialType = await _context.MaterialTypes
                    .FirstOrDefaultAsync(mt => mt.MaterialTypeId == request.MaterialTypeId);


                if (materialType == null || materialType.PercentReject == null)
                    return -1;

              
                double materialPerUnit = request.Width * request.Length * (double)productType.ProductTypeCoefficient.Value;

   
                double totalMaterial = materialPerUnit * request.Quantity;


                double rejectMultiplier = 1 + ((double)materialType.PercentReject.Value / 100);
                double totalMaterialWithReject = totalMaterial * rejectMultiplier;


                int result = (int)Math.Ceiling(totalMaterialWithReject);

                return Ok(result);
            }
            catch
            {
               
                return -1;
            }
        }

        [HttpGet("producttypes")]
        public async Task<ActionResult<IEnumerable<object>>> GetProductTypes()
        {
            var types = await _context.ProductsTypes
                .Select(pt => new { pt.ProductTypeId, pt.ProductTypeName, pt.ProductTypeCoefficient })
                .ToListAsync();
            return Ok(types);
        }

        [HttpGet("materialtypes")]
        public async Task<ActionResult<IEnumerable<object>>> GetMaterialTypes()
        {
            var types = await _context.MaterialTypes
                .Select(mt => new { mt.MaterialTypeId, mt.MaterialTypeName, mt.PercentReject })
                .ToListAsync();
            return Ok(types);
        }
    }

    public class MaterialCalculationRequest
    {
        public int ProductTypeId { get; set; }
        public int MaterialTypeId { get; set; }
        public int Quantity { get; set; }
        public double Width { get; set; }
        public double Length { get; set; }
    }
}


