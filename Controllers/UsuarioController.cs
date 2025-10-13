using AdProHelpDesk.Data;
using AdProHelpDesk.Helpers;
using AdProHelpDesk.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Net.Http;

namespace AdProHelpDesk.Controllers;


public class UsuarioController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly HttpClient _httpClient;

    public UsuarioController(ApplicationDbContext context, HttpClient httpClient)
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
            id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)); // Id do usuário logado

            var chamado = await _context.Chamados
                .Where(c => c.SolicitanteId == id)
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

    [Authorize(Roles = "Usuario")]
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
                .Include(c => c.InteracaoChamados)
                .ThenInclude(u => u.Usuario)
                .ThenInclude(u => u.FuncaoUsuario)
                .OrderBy(c => c.DataAbertura)
                .ToListAsync();


            var categorias = await _context.CategoriaChamados.ToListAsync();
            ViewBag.Categorias = categorias;

            return View(chamado);

        }
        catch(Exception ex)
        {
            ViewBag.Erro = "Erro ao carregar os dados" + ex.Message;
            return View(new List<Chamado>());

        }

    }

    [Authorize(Roles = "Usuario")]
    [HttpPost]
    public async Task<IActionResult> CriarTickets(string Titulo, string Descricao, int Categoria_Id, int Status_Id = 1)
    {
        try
        {
            var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)); // Id do usuário logado

            var chamado = new Chamado
            {
                SolicitanteId = usuarioId,
                Titulo = Titulo,
                DescricaoInicial = Descricao,
                CategoriaId = Categoria_Id,
                StatusId = Status_Id,
                DataAbertura = DateTime.Now
            };

            await _context.Chamados.AddAsync(chamado);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Ticket criado com sucesso!";

            return RedirectToAction("Tickets", "Usuario");
        }
        catch(Exception ex)
        {
            ViewBag.Erro = "Não foi possível criar o novo ticket: " + ex.Message;
            ViewBag.Categorias = await _context.CategoriaChamados.ToListAsync();
            return View();
        }

    }

    [HttpPost]
    public async Task<IActionResult> DeletarTicket(int? id)
    {
        try
        {
            // Buscar chamado por id
            var chamado = await _context.Chamados.FindAsync(id);
            if (chamado == null)
            {
                TempData["Erro"] = "Ticket não encontrado";
                return RedirectToAction("Tickets");
            }

            var interacaoDeletar = await _context.InteracaoChamados
                .Where(i => i.ChamadoId == id)
                .ToListAsync();

            if (interacaoDeletar.Any())
            {
                _context.InteracaoChamados.RemoveRange(interacaoDeletar);
            }

            _context.Chamados.Remove(chamado);

            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Ticket excluído com sucesso";

            
        }
        catch(Exception ex)
        {
            ViewBag.Erro = "Não foi possível excluir esse ticket: " + ex.InnerException;
            
        }

        return RedirectToAction("Tickets");
    }

    public async Task<IActionResult> AdicionarInteracao(int ChamadoId, string Descricao, bool isPrivate = false)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Descricao))
            {
                TempData["Erro"] = "A mensagem não pode estar vazia";
            }
            else
            {   
                //Pega o Id do usuário que está logado
                var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                // Criando uma nova interação para usuário
                var chamado = new InteracaoChamado
                {
                    ChamadoId = ChamadoId,
                    UsuarioId = usuarioId,
                    Descricao = Descricao,
                    IsPrivado = isPrivate,
                    DataHora = DateTime.Now
                };

                await _context.InteracaoChamados.AddAsync(chamado);
                await _context.SaveChangesAsync();

                TempData["Mensagem"] = "Mensagem foi enviada com sucesso!";
            }

            return RedirectToAction("Tickets", "Usuario");
        }
        catch(Exception ex)
        {
            TempData["Erro"] = $"Erro:{ex.Message} ao enviar a mensagem, tente novamente";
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

    [HttpPost]
    public async Task<IActionResult> EnviarMensagem([FromBody] ChatRequest chatResquest)
    {
        string prompt = "Aja como um assistente de suporte técnico de TI extremamente conciso." +
            $" Um usuário tem um problema. Título: '{chatResquest.Titulo}'. Descrição: '{chatResquest.Descricao}'. " +
            $"Forneça exatamente 3 sugestões curtas e práticas, em português, para o usuário tentar resolver o problema." +
            $" Numere as sugestões de 1 a 3.";
        try
        {
            var usuarioLogado = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var requestBody = new
            {
                model = "gemma:2b",
                prompt = $"{prompt}",
                max_tokens = 200,
                stream = false
            };

            var abrirChamado = new Chamado
            {
                Titulo = chatResquest.Titulo!,
                DescricaoInicial = chatResquest.Descricao,
                CategoriaId = 1,
                DataAbertura = DateTime.Now,
                SolicitanteId = int.Parse(usuarioLogado!),
                StatusId = 1,
                AtendenteId = 7
          
            };

            _context.Chamados.Add(abrirChamado);
            await _context.SaveChangesAsync();

            string mensagemSucesso = $"Chamado #{abrirChamado.ChamadoId}: '{abrirChamado.Titulo}' aberto com sucesso!";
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
