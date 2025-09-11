using AdProHelpDesk.Data;
using AdProHelpDesk.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AdProHelpDesk.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsuarioController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)); // Id do usuário logado

                var chamado = await _context.Chamados
                    .Where(c => c.SolicitanteId == usuarioId)
                    .Include(c => c.Status)
                    .Include(c => c.Categoria)
                    .Include(c => c.Solicitante)
                    .Include(c => c.Atendente)
                    .OrderByDescending(c => c.DataAbertura)
                    .ToListAsync();

               

                return View(chamado);

            }
            catch(Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar os dados" + ex.Message;
                return View(new List<Chamado>());

            }           
        }

        [HttpGet]
        public async Task<IActionResult> Tickets()
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)); // Id do usuário logado

                var chamado = await _context.Chamados
                    .Where(c => c.SolicitanteId == usuarioId)
                    .Where(c => c.StatusId != 3)
                    .Include(c => c.Status)
                    .Include(c => c.Solicitante.Departamento)
                    .Include(c => c.Categoria)
                    .Include(c => c.Solicitante)
                    .Include(c => c.Atendente)
                    .OrderBy(c => c.DataAbertura)
                    .ToListAsync();

                return View(chamado);

            }
            catch(Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar os dados" + ex.Message;
                return View(new List<Chamado>());

            }

        }

      
    }
}
