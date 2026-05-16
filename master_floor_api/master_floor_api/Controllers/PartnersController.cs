using master_floor_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace master_floor_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PartnersController : ControllerBase
    {
        private readonly MasterFloor1Context _context;

        public PartnersController(MasterFloor1Context context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetPartners()
        {
            var partners = await _context.Partners
                .Include(p => p.PartnerType)
                .Include(p => p.PartnerProducts)
                .Include(p => p.Address)
                .ToListAsync();

            var result = partners.Select(p => new
            {
                p.PartnerId,
                p.PartnerName,
                p.DirectorLastName,
                p.DirectorFirstName,
                p.DirectorPatronymic,
                p.Phone,
                p.Rating,
                p.Email,
                PartnerTypeName = p.PartnerType?.TypeName ?? "Не указан",
                Index = p.Address?.Index ?? "",
                Region = p.Address?.Region ?? "",
                City = p.Address?.City ?? "",
                Street = p.Address?.Street ?? "",
                House = p.Address?.House ?? "",
                TotalSalesQuantity = p.PartnerProducts?.Sum(pp => pp.QuantityProduct ?? 0) ?? 0,
                DiscountPercent = CalculateDiscount(p.PartnerProducts?.Sum(pp => pp.QuantityProduct ?? 0) ?? 0)
            });

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetPartner(int id)
        {
            var partner = await _context.Partners
                .Include(p => p.PartnerType)
                .Include(p => p.Address)
                .FirstOrDefaultAsync(p => p.PartnerId == id);

            if (partner == null)
                return NotFound();

            return Ok(new
            {
                partner.PartnerId,
                partner.PartnerName,
                partner.DirectorLastName,
                partner.DirectorFirstName,
                partner.DirectorPatronymic,
                partner.Phone,
                partner.Rating,
                partner.Email,
                partner.PartnerTypeId,
                PartnerTypeName = partner.PartnerType?.TypeName,
                Index = partner.Address?.Index ?? "",
                Region = partner.Address?.Region ?? "",
                City = partner.Address?.City ?? "",
                Street = partner.Address?.Street ?? "",
                House = partner.Address?.House ?? ""
            });
        }

        [HttpPost]
        public async Task<IActionResult> AddPartner([FromBody] PartnerDto dto)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Добавление партнера: {dto.PartnerName}");

                var address = new Address
                {
                    Index = dto.Index ?? "",
                    Region = dto.Region ?? "",
                    City = dto.City ?? "",
                    Street = dto.Street ?? "",
                    House = dto.House ?? ""
                };

                _context.Addresses.Add(address);

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException ex)
                {
                    if (ex.InnerException is PostgresException pgEx && pgEx.SqlState == "23505")
                    {
                        System.Diagnostics.Debug.WriteLine("Sequence error, fixing...");
                        await _context.Database.ExecuteSqlRawAsync("SELECT setval('address_address_id_seq', (SELECT COALESCE(MAX(address_id), 0) FROM address))");
                        _context.Entry(address).State = EntityState.Detached;
                        address.AddressId = 0;
                        _context.Addresses.Add(address);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        throw;
                    }
                }

                System.Diagnostics.Debug.WriteLine($"Адрес сохранен с ID: {address.AddressId}");

                var partner = new Partner
                {
                    PartnerName = dto.PartnerName,
                    PartnerTypeId = dto.PartnerTypeId ?? 1,
                    DirectorLastName = dto.DirectorLastName ?? "",
                    DirectorFirstName = dto.DirectorFirstName ?? "",
                    DirectorPatronymic = dto.DirectorPatronymic ?? "",
                    Phone = dto.Phone ?? "",
                    Rating = dto.Rating ?? 0,
                    Email = dto.Email ?? "",
                    Inn = dto.Inn ?? "",
                    AddressId = address.AddressId
                };

                _context.Partners.Add(partner);
                await _context.SaveChangesAsync();
                System.Diagnostics.Debug.WriteLine($"Партнер сохранен с ID: {partner.PartnerId}");

                return Ok(new { success = true, partnerId = partner.PartnerId });
            }
            catch (DbUpdateException dbEx)
            {
                var innerMessage = dbEx.InnerException?.Message ?? dbEx.Message;
                System.Diagnostics.Debug.WriteLine($"DbUpdateException: {innerMessage}");
                return BadRequest(new { error = $"Ошибка базы данных: {innerMessage}" });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Exception: {ex.Message}");
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePartner(int id, [FromBody] PartnerDto dto)
        {
            var partner = await _context.Partners
                .Include(p => p.Address)
                .FirstOrDefaultAsync(p => p.PartnerId == id);

            if (partner == null)
                return NotFound();

            partner.PartnerName = dto.PartnerName;
            partner.PartnerTypeId = dto.PartnerTypeId ?? 1;
            partner.DirectorLastName = dto.DirectorLastName;
            partner.DirectorFirstName = dto.DirectorFirstName;
            partner.DirectorPatronymic = dto.DirectorPatronymic;
            partner.Phone = dto.Phone;
            partner.Rating = dto.Rating ?? 0;
            partner.Email = dto.Email;
            partner.Inn = dto.Inn ?? "";

            if (partner.Address != null)
            {
                partner.Address.Index = dto.Index ?? "";
                partner.Address.Region = dto.Region ?? "";
                partner.Address.City = dto.City ?? "";
                partner.Address.Street = dto.Street ?? "";
                partner.Address.House = dto.House ?? "";
            }
            else
            {
                var address = new Address
                {
                    Index = dto.Index ?? "",
                    Region = dto.Region ?? "",
                    City = dto.City ?? "",
                    Street = dto.Street ?? "",
                    House = dto.House ?? ""
                };
                _context.Addresses.Add(address);
                await _context.SaveChangesAsync();
                partner.AddressId = address.AddressId;
            }

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { success = true });
            }
            catch (DbUpdateException dbEx)
            {
                var innerMessage = dbEx.InnerException?.Message ?? dbEx.Message;
                return BadRequest(new { error = $"Ошибка базы данных: {innerMessage}" });
            }


            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{id}/history")]
        public async Task<ActionResult<IEnumerable<object>>> GetPartnerHistory(int id)
        {
            var partnerExists = await _context.Partners.AnyAsync(p => p.PartnerId == id);
            if (!partnerExists)
                return NotFound();

            var history = await _context.PartnerProducts
                .Include(pp => pp.Product)
                .ThenInclude(p => p.ProductType)
                .Where(pp => pp.PartnerId == id && pp.Product != null)
                .OrderByDescending(pp => pp.DateSale)
                .Select(pp => new
                {
                    ProductName = pp.Product!.ProductName ?? "Неизвестно",
                    Quantity = pp.QuantityProduct ?? 0,
                    SaleDate = pp.DateSale,
                    MinPrice = pp.Product.MinPrice
                })
                .ToListAsync();

            return Ok(history);
        }

        private double CalculateDiscount(int totalSales)
        {
            if (totalSales < 10000) return 0;
            if (totalSales >= 10000 && totalSales < 50000) return 5;
            if (totalSales >= 50000 && totalSales < 300000) return 10;
            return 15;
        }
    }
}