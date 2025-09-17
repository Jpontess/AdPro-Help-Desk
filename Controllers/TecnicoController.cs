using AdProHelpDesk.Data;
using AdProHelpDesk.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AdProHelpDesk.Controllers
{
    public class TecnicoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TecnicoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            try
            {
                id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                var chamado = await _context.Chamados
                    .Where(c => c.AtendenteId == id)
                    .Include(c => c.Status)
                    .Include(c => c.Categoria)
                    .Include(c => c.Solicitante)
                    .Include(c => c.Atendente)
                    .OrderByDescending(c => c.DataAbertura)
                    .ToListAsync();

                return View(chamado);
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar dados: " + ex.Message;
                return View(new List<Chamado>());
            }
        }
    }
}
