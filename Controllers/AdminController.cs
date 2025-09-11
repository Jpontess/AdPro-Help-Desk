using AdProHelpDesk.Data;
using AdProHelpDesk.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AdProHelpDesk.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles ="Admin")]
     
        public async Task<IActionResult> Index()
        {
            try
            {
                //Dashboard de chamados
                //Por categoria
                var chamadosPorCategoria = await _context.Chamados
                   .GroupBy(c => c.Categoria.Nome)
                   .Select(g => new { Categoria = g.Key, Quantidade = g.Count() })
                   .ToListAsync();

                //Por status
                var chamadosPorStatus = await _context.Chamados
                    .GroupBy(c => c.Status.Descricao)
                    .Select(g => new { Status = g.Key, Quantidade = g.Count() })
                    .ToListAsync();


                // ViewBags
                ViewBag.Categorias = chamadosPorCategoria.Select(x => x.Categoria).ToArray();
                ViewBag.CategoriasQuantidade = chamadosPorCategoria.Select(x => x.Quantidade).ToArray();

                ViewBag.Status = chamadosPorStatus.Select(x => x.Status).ToArray();
                ViewBag.StatusQuantidade = chamadosPorStatus.Select(x => x.Quantidade).ToArray();


                var chamado = await _context.Chamados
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
                ViewBag.Erro = "Erro ao carregar os dados: " + ex.Message;
                return View(new List<Chamado>());

            }
        }

        [HttpGet]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> Tickets()
        {
            //Buscar chamados
            try
            {
                var chamado = await _context.Chamados
                    .Include(c => c.Status)
                    .Include(c => c.Solicitante.Departamento)
                    .Include(c => c.Categoria)
                    .Include(c => c.Solicitante)
                    .Include(c => c.Atendente)
                    .OrderBy(c => c.DataAbertura)
                    .ToListAsync();

                var categorias = await _context.CategoriaChamados.ToListAsync();
                ViewBag.Categorias = categorias;

                var status = await _context.StatusChamados.ToListAsync();
                ViewBag.Status = status;

                var tecnico = await _context.Usuarios
                    .Where(t => t.FuncaoUsuarioId == 2)
                    .ToListAsync();

                ViewBag.Tecnicos = tecnico;
                
                

                return View(chamado);
            }
            catch(Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar os dados" + ex.Message;
                return View(new List<Chamado>());
            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CriarTickets(string titulo,string descricao, int categoria_Id, int status_Id = 1)
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)); // Id do usuário logado
                

                var chamado = new Chamado
                {
                    SolicitanteId = usuarioId,
                    Titulo = titulo,
                    DescricaoInicial = descricao,
                    CategoriaId = categoria_Id,
                    StatusId = status_Id,
                    DataAbertura = DateTime.Now
                };

              _context.Chamados.Add(chamado);
              await  _context.SaveChangesAsync();

                TempData["Mensagem"] = "Ticket aberto com sucesso, aguarde...";

                return RedirectToAction("Tickets");

                
            }
            catch(Exception ex)
            {
                ViewBag.Erro = "Não foi possível criar o novo ticket: " + ex.Message;
                ViewBag.Categorias =  await _context.CategoriaChamados.ToListAsync();
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditarTickets(int id, string titulo, string descricaoInicial, int? TecnicoId,  int categorias_Id, int status_Id)
        {
            try 
            {
                    
                // buscar chamado por ID
                var chamado = await _context.Chamados.FindAsync(id);
                if(chamado == null)
                {
                    return NotFound();
                }

                chamado.Titulo = titulo;
                chamado.DescricaoInicial = descricaoInicial;
                chamado.CategoriaId = categorias_Id;
                chamado.StatusId = status_Id;
                chamado.AtendenteId = TecnicoId;


                const int CHAMADORESOLVIDO_ID = 3;

                if(status_Id == CHAMADORESOLVIDO_ID)
                {
                    if(chamado.DataFechamento == null)
                    {
                        chamado.DataFechamento = DateTime.Now;
                    }
                }
                else
                {
                    chamado.DataFechamento = null;
                }

                    _context.Update(chamado);
                await _context.SaveChangesAsync();

                TempData["Mensagem"] = "Ticket atualizado com sucesso";
            }
            catch(Exception ex)
            {
                TempData["Erro"] = "Erro ao atualizar ticket: " + ex.InnerException;
            }

            return RedirectToAction("Tickets");

        }

        [HttpPost]
        public async Task<IActionResult> DeletarTicket(int id)
        {
            try
            {
                var chamado = await _context.Chamados.FindAsync(id);

                if(chamado == null)
                {
                    return NotFound();
                }
                _context.Chamados.Remove(chamado);
                await _context.SaveChangesAsync();

                TempData["Mensagem"] = "Ticket excluído com sucesso";

                return RedirectToAction("Tickets");
            }
            catch(Exception ex)
            {
                ViewBag.Erro = "Não foi possível excluir esse ticket: " + ex.InnerException;
                return View(new List<Chamado>());
            }
        }

        
    }

}
