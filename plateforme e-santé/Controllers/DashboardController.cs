using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using plateforme_e_santé.Data;
using plateforme_e_santé.DTO;

namespace plateforme_e_santé.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public DashboardController(ApplicationContext context)
        {
            _context = context;
        }

        private int GetCurrentPharmacienId()
        {
            var pharmacienIdClaim = User.FindFirst("PharmacienId")?.Value;
            if (string.IsNullOrEmpty(pharmacienIdClaim))
            {
                throw new UnauthorizedAccessException("Pharmacien non identifié.");
            }

            return int.Parse(pharmacienIdClaim);
        }

        [HttpGet("stats")]
        public async Task<ActionResult<DashboardStatsDTO>> GetStats()
        {
            try
            {
                var pharmacienId = GetCurrentPharmacienId();

                var ordonnancesQuery = _context.Ordonnances.Where(o => o.PharmacienId == pharmacienId);

                var totalOrdonnances = await ordonnancesQuery.CountAsync();
                var delivrees = await ordonnancesQuery.Where(o => o.EstDelivree).CountAsync();
                var enAttente = await ordonnancesQuery.Where(o => !o.EstDelivree).CountAsync();

                // For patients, we count distinct patients associated with the pharmacist's ordonnances
                var totalPatients = await ordonnancesQuery.Select(o => o.PatientId).Distinct().CountAsync();

                return new DashboardStatsDTO
                {
                    TotalOrdonnances = totalOrdonnances,
                    OrdonnancesDelivrees = delivrees,
                    OrdonnancesEnAttente = enAttente,
                    TotalPatients = totalPatients
                };
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }
    }
}
