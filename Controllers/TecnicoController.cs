using AdProHelpDesk.Data;
using AdProHelpDesk.Helpers;
using AdProHelpDesk.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Net.Http;

namespace AdProHelpDesk.Controllers
{
    public class TecnicoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly HttpClient _httpClient;

        public TecnicoController(ApplicationDbContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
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
                    .Include(b => b.InteracaoChamados)
                    .ThenInclude(i => i.Usuario)
                    .ThenInclude(u => u.FuncaoUsuario)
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

                var categorias = await _context.CategoriaChamados.ToListAsync();
                ViewBag.Categorias = categorias;


                var status = await _context.StatusChamados.ToListAsync();
                ViewBag.Status = status;

                var tecnico = await _context.Usuarios
                    .Where(t => t.FuncaoUsuarioId == 2 || t.FuncaoUsuarioId == 1)
                    .ToListAsync();

                ViewBag.Tecnicos = tecnico;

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

        [HttpPost]
        public async Task<IActionResult> Deletar(int? id)
        {
            try
            {
                var chamado = await _context.Chamados.FindAsync(id);

                if (chamado == null)
                {
                    TempData["Erro"] = $"Não foi encotrado nenhum chamado com esse id: {id}";
                    return RedirectToAction("Tickets");
                }

                var interacaoDeletar = await _context.InteracaoChamados
                    .Where(i => i.ChamadoId == id)
                    .ToListAsync();

                if (interacaoDeletar.Any())
                {
                    _context.InteracaoChamados.RemoveRange(interacaoDeletar);
                }

                TempData["Mensagem"] = $"Chamado {chamado.Titulo} foi excluído com sucesso!";

                _context.Chamados.Remove(chamado);

                _context.Remove(chamado);
                await _context.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                ViewBag.Erro = $"Não foi possível excluir o chamado {ex.Message}";
            }

            return RedirectToAction("Tickets");
        }

        public async Task<IActionResult> EditarChamado (int id, string titulo, string descricao, int categoria_id, int Status_Id, int? tecnico)
        {
            try
            {
                var chamadoId = await _context.Chamados.FindAsync(id);

                if(chamadoId == null)
                {
                    TempData["Erro"] = $"{chamadoId?.Titulo} não foi encotrado";
                    return RedirectToAction("Tickets");
                }

                chamadoId!.Titulo = titulo;
                chamadoId.DescricaoInicial = descricao;
                chamadoId.CategoriaId = categoria_id;
                chamadoId.StatusId = Status_Id;
                chamadoId.AtendenteId = tecnico;

                const int CHAMADORESOLVIDO_ID = 3;

                if (Status_Id == CHAMADORESOLVIDO_ID)
                {
                    if (chamadoId.DataFechamento == null)
                    {
                        chamadoId.DataFechamento = DateTime.Now;
                    }
                }
                else
                {
                    chamadoId.DataFechamento = null;
                }

                _context.Update(chamadoId);
                await _context.SaveChangesAsync();

                TempData["Mensagem"] = $"Ticket {chamadoId.ChamadoId} atualizado com sucesso";

            }
            catch (Exception ex)
            {
                TempData["Erro"] = "Erro ao atualizar ticket: " + ex.InnerException;
            }

            return RedirectToAction("Tickets");

        }

        [HttpPost]
        public async Task<IActionResult> AdicionarInteracao(int ChamadoId, string Descricao, bool privado = false)
        {
            try
            {


                if (string.IsNullOrWhiteSpace(Descricao))
                {
                    TempData["Mensagem"] = "A mensagem não pode estár vazia";
                }
                else
                {
                    var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                    var novaInteracao = new InteracaoChamado
                    {
                        ChamadoId = ChamadoId,
                        Descricao = Descricao,
                        UsuarioId = usuarioId,
                        DataHora = DateTime.Now,
                        IsPrivado = false
                    };

                    await _context.InteracaoChamados.AddAsync(novaInteracao);
                    await _context.SaveChangesAsync();
                    TempData["Mensagem"] = "Mensagem enviada com sucesso";
                }

                return RedirectToAction("Tickets");


            }
            catch (Exception ex)
            {
                TempData["Mensagem"] = $"Erro:{ex.Message} ao enviar a mensagem, tente novamente";
                return RedirectToAction("Tickets");
            }
        }

        public IActionResult BaseDeConhecimento()
        {
            return View();
        }

        public IActionResult Help()
        {
            return View();
        }

        public IActionResult ChatComIa()
        {
            var usuario = User.FindFirstValue(ClaimTypes.Name);
            ViewBag.Usuario = usuario;
            return View();
        }

        public async Task<IActionResult> EnviarMensagem([FromBody] ChatRequest chatResquest)
        {
            try
            {
                var requestBody = new
                {
                    model = "gemma:2b",
                    prompt = $"{PromptHelper.ChatPrompt} {chatResquest.Mensagem}",
                    max_tokens = 200,
                    stream = false
                };

                var json = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/Json");

                var response = await _httpClient.PostAsync("http://localhost:11434/api/generate", json);
                response.EnsureSuccessStatusCode();

                var body = await response.Content.ReadAsStringAsync();
                var resposta = ExtrairRespostaFinal(body);

                return Json(new { resposta });
            }
            catch (Exception ex)
            {
                return Json(new { resposta = $"Erro : {ex.Message}" });
            }
        }
        private string ExtrairRespostaFinal(string body)
        {
            try
            {
                var linhas = body.Split('\n', StringSplitOptions.RemoveEmptyEntries);
                var ultima = linhas.LastOrDefault();

                if (ultima != null)
                {
                    var json = JsonSerializer.Deserialize<JsonElement>(ultima);
                    if (json.TryGetProperty("response", out var resp))
                        return resp.GetString() ?? "Sem Resposta";
                }
                return "Não consegui processar a resposta";
            }
            catch (Exception ex)
            {
                return "Erro ao ler resposta da Ia." + ex.Message;
            }

        }

    }
}
