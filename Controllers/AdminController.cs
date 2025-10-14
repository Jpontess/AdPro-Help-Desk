using AdProHelpDesk.Data;
using AdProHelpDesk.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.Identity.Client;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text;
using AdProHelpDesk.Helpers;
using System.Security.Cryptography;

namespace AdProHelpDesk.Controllers;

public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly HttpClient _httpClient;

    public AdminController(ApplicationDbContext context, IHttpClientFactory httpClientFactory)
    {
        _context = context;
        _httpClient = httpClientFactory.CreateClient();
    }
  
    [Authorize(Roles ="Admin")]
    [HttpGet]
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

            //ViewBag das horas e data

            var horas_Agora = TimeOnly.FromDateTime(DateTime.Now);
            var Hoje = DateOnly.FromDateTime(DateTime.Now);

            ViewBag.Hoje = Hoje;
            ViewBag.Horas = horas_Agora;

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
                .Include(c => c.InteracaoChamados)
                .ThenInclude(i => i.Usuario)
                .ThenInclude(u => u.FuncaoUsuario)
                .OrderByDescending(c => c.ChamadoId)
                .ToListAsync();

            var categorias = await _context.CategoriaChamados.ToListAsync();
            ViewBag.Categorias = categorias;

            var status = await _context.StatusChamados.ToListAsync();
            ViewBag.Status = status;

            var tecnico = await _context.Usuarios
                .Where(t => t.FuncaoUsuarioId == 2 || t.FuncaoUsuarioId == 1)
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

    [Authorize(Roles = "Admin")]
    [HttpPost]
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

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> EditarTickets(int id, string titulo, string descricaoInicial, int? TecnicoId,  int categorias_Id, int status_Id)
    {
        try 
        {
                
            // buscar chamado por ID
            var chamado = await _context.Chamados.FindAsync(id);
            if(chamado == null)
            {
                TempData["Mensagem"] = "Esse chamado não existe!!!";
                return RedirectToAction("Tickets");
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

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> DeletarTicket(int id)
    {
        try
        {
            var chamado = await _context.Chamados.FindAsync(id);

            if(chamado == null)
            {
                TempData["Erro"] = "Falha: Ticket não encontrado";
                return RedirectToAction("Tickets");
            }
            //pegar todas as interações que está associada a este chamado
            var interacoesDeletar = await _context.InteracaoChamados
                .Where(i => i.ChamadoId == id)
                .ToListAsync();

            // remover todas alterações se caso tiver
            if (interacoesDeletar.Any())
            {
                 _context.InteracaoChamados.RemoveRange(interacoesDeletar);
            }

            _context.Chamados.Remove(chamado);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Ticket excluído com sucesso";

            return RedirectToAction("Tickets");
        }
        catch(Exception ex)
        {
            TempData["Erro"] = "Não foi possível excluir esse ticket: " + ex.Message;
            return RedirectToAction("Tickets");
        }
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
                    IsPrivado = User.IsInRole("Admin") && privado,
                };

                await _context.InteracaoChamados.AddAsync(novaInteracao);
                await _context.SaveChangesAsync();
                TempData["Mensagem"] = "Mensagem enviada com sucesso";
            }

            return RedirectToAction("Tickets", "Admin");

            
        }
        catch(Exception ex)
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

    public async Task<IActionResult> Analise()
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
        return View();
    }

    public IActionResult ChatComIa()
    {
        var usuario = User.FindFirstValue(ClaimTypes.Name);
        ViewBag.Usuario = usuario;
        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> EnviarMensagem([FromBody] ChatRequest chatResquest)
    {
        
        string prompt = "Aja como um assistente de suporte técnico de TI extremamente conciso." +
            $" Um usuário tem um problema. Título: '{chatResquest.Titulo}'. Descrição: '{chatResquest.Descricao}'. " +
            $"Forneça exatamente 3 sugestões curtas e práticas, em português, para o usuário tentar resolver o problema." +
            $" Numere as sugestões de 1 a 3.";

        try
        {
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
                SolicitanteId = 2,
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
        catch(Exception ex)
        {
            return Json(new { resposta = $"Erro: {ex.Message} | Detalhes: {ex.InnerException}"} );
        }
    }
    private string ExtrairRespostaFinal(string body)
    {
        try
        {
            var linhas = body.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            var ultima = linhas.LastOrDefault();

            if(ultima != null)
            {
                var json = JsonSerializer.Deserialize<JsonElement>(ultima);
                if (json.TryGetProperty("response", out var resp))
                    return resp.GetString() ?? "Sem Resposta";
            }
            return "Não consegui processar a resposta";
        }
        catch(Exception ex)
        {
            return "Erro ao ler resposta da Ia." + ex.Message;
        }
            
    }

    [HttpGet]
    public async Task<IActionResult> Configuracao()
    {
        try
        {
            var buscarUsu = await _context.Usuarios
                .Where(usu => usu.Nome != "Admin")
                .Include(usu => usu.FuncaoUsuario)
               .ToListAsync();

            var buscarEmp = await _context.Empresas.ToListAsync();

            ViewBag.Usuarios = buscarUsu;
            ViewBag.Empresas = buscarEmp;

            ViewBag.Departamentos = _context.Departamentos.ToList();
            ViewBag.Funcoes = _context.FuncaoUsuarios.ToList();

            return View();
        }
        catch (Exception ex)
        {
            TempData["Erro"] = $"Erro ao exibir os Dados {ex.Message}";
            return View();
        }
    }

    [HttpPost]
    public async Task<IActionResult> CriarUsuario(string nome, string email, string senha, string telefone, int funcaoUsuarioId, int depId, int empId)
    {
        try
        {
            var NovoUsuario = new Usuario
            {
                Nome = nome,
                Email = email,
                SenhaHash = GerarHashSha256(senha),
                Telefone = telefone,
                FuncaoUsuarioId = funcaoUsuarioId,
                DepartamentoId = depId,
                EmpresaId = empId,
                CodigoRecuperacao = null,
                DataExpiracaoCodigo = null
            };

            _context.Usuarios.Add(NovoUsuario);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = $"Usuário: {NovoUsuario.Nome} foi cadastrado com sucesso";
            return RedirectToAction("Configuracao");
        }
        catch(Exception ex)
        {
            TempData["Erro"] = "Erro: " + ex.Message;
            return RedirectToAction("Configuracao");
        }
    }

    public string GerarHashSha256(string dados)
    {
        // Cria uma instância do algoritmo SHA256
        using (SHA256 sha256Hash = SHA256.Create())
        {
            // Computa o hash - o resultado é um array de bytes
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(dados));

            // Converte o array de bytes para uma string hexadecimal
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2"));
            }
            return builder.ToString();
        }
    }

    [HttpPost]
    public async Task<IActionResult> RemoverUsuario(int id)
    {
        var procurarId = await _context.Usuarios.FindAsync(id);

        if(procurarId == null)
        {
            TempData["Erro"] = "Usuário não existe";
        }

        try
        {
            _context.Usuarios.Remove(procurarId!);
            await _context.SaveChangesAsync();
            TempData["Mensagem"] = $"Usuário: {procurarId!.Nome} foi removido com sucesso";

            return RedirectToAction("Configuracao");
        }
        catch(Exception ex)
        {
            TempData["Erro"] = "Erro: " + ex.Message;
            return RedirectToAction("Configuracao");
        }
    }

    public async Task<IActionResult> CriarEmpresa(string nome)
    {
        var NovaEmpresa = new Empresa
        {
            Nome = nome
        };

        try
        {
            _context.Empresas.Add(NovaEmpresa);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = $"A nova empresa {NovaEmpresa.Nome} foi cadastrada com sucesso";
            return RedirectToAction("Configuracao");
        }
        catch(Exception ex)
        {
            TempData["Erro"] = $"Erro: {ex.Message}";
            return RedirectToAction("Configuracao");
        }
    }

    [HttpPost]
    public async Task<IActionResult> RemoverEmpresa(int id)
    {
        var procurarId = await _context.Empresas.FindAsync(id);
        if(procurarId == null)
        {
            TempData["Erro"] = "Essa empresa não existe";
        }
        try
        {
            _context.Empresas.Remove(procurarId!);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = $"A empresa {procurarId!.Nome} foi deletada com sucesso!";

            return RedirectToAction("Configuracao");
            
        }
        catch(Exception ex)
        {
            TempData["Erro"] = "Erro:" + ex.Message;
            return RedirectToAction("Configuracao");
        }

    }
}    


