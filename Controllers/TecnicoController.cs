using AdProHelpDesk.Data;
using AdProHelpDesk.Models;
using Microsoft.AspNetCore.Authorization;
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
                    .Where(c => c.AtendenteId == id || c.SolicitanteId == id)
                    .Include(c => c.Status)
                    .Include(c => c.Categoria)
                    .Include(c => c.Solicitante)
                    .Include(c => c.Atendente)
                    .OrderByDescending(c => c.DataAbertura)
                    .ToListAsync();


                //ViewBag das horas e data

                var horas_Agora = TimeOnly.FromDateTime(DateTime.Now);
                var Hoje = DateOnly.FromDateTime(DateTime.Now);

                ViewBag.Hoje = Hoje;
                ViewBag.Horas = horas_Agora;
                

                return View(chamado);
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar dados: " + ex.Message;
                return View(new List<Chamado>());
            }
        }


        [HttpGet]
        public async Task<IActionResult> Tickets()
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                var buscar_Dados = await _context.Chamados
                    .Where(b => b.Status.Descricao != "Resolvido")
                    .Where(b => b.Atendente == null || b.Atendente.Id == usuarioId)
                    .Include(b => b.Solicitante.Departamento)
                    .Include(c => c.Status)
                    .Include(c => c.Categoria)
                    .Include(c => c.Solicitante)
                    .Include(c => c.Atendente)
                    .OrderByDescending(c => c.ChamadoId)
                    .ToListAsync();


                var ticketsAberto = buscar_Dados.Count(b => b.Status.Descricao != "Resolvido");
                ViewBag.Tickets = ticketsAberto;

                var ticketsResolvidos = await _context.Chamados
                    .Where(c => c.Status.Descricao == "Resolvido")
                    .Where(c => c.AtendenteId == usuarioId)
                    .ToListAsync();
                ViewBag.TicketsResolvidos = ticketsResolvidos.Count();

                var prioridadeTickets = await _context.CategoriaChamados.ToListAsync();
                ViewBag.Categorias = prioridadeTickets;


                return View(buscar_Dados);
            }
            catch(Exception ex)
            {
                TempData["Erro"] = "Erro: " + ex.Message;
                return View(new List<Chamado>());
            }
        }


        [HttpPost]
        public async Task<IActionResult> CriarTickets(string titulo, string descricao, int prioridade_id, int status_id = 1)
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)); // Id do usuário logado

                var chamadoNew = new Chamado
                {
                    SolicitanteId = usuarioId,
                    Titulo = titulo,
                    DescricaoInicial = descricao,
                    CategoriaId = prioridade_id,
                    StatusId = status_id,
                    DataAbertura = DateTime.Now
                };

                await _context.AddAsync(chamadoNew);
                await _context.SaveChangesAsync();

                TempData["Mensagem"] = "Ticket criado com sucesso";

                return RedirectToAction("Tickets","Tecnico");
            }
            catch(Exception ex)
            {
                TempData["Erro"] = $"Erro ao criar ticket {ex.Message}";
                return RedirectToAction("Tickets","Tecnico");
            }
        }
    }
}
