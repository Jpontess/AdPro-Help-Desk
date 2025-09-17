using AdProHelpDesk.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AdProHelpDesk.Helpers;
using Microsoft.EntityFrameworkCore;


namespace AdProHelpDesk.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Login()
        {
            return View();
        }

       

        [HttpPost]
        public async Task<IActionResult> Login(string email, string senha)
        {
            try
            {
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
                {
                    ViewBag.Erro = "Por favor preencha todos os campos";
                    return View();
                }


                var hashSenha = SecurityHelper.HashSenha(senha);

                //Buscar usuário no banco com email e hash da senha
                var usuario = _context.Usuarios
                    .Include(u => u.FuncaoUsuario)
                    .FirstOrDefault(u => u.Email == email && u.SenhaHash == hashSenha);

                if (usuario == null)
                {
                    ViewBag.Erro = "Usuário ou senha inválidos";
                    return View();
                }

                // Verifica se FuncaoUsuario está preenchida
                if (usuario.FuncaoUsuario == null)
                {
                    ViewBag.Erro = "Função do usuário não configurada. Contate o administrador.";
                    return View();
                }


                // Criar claims
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Name, usuario.Nome),
                    new Claim(ClaimTypes.Email, usuario.Email),
                    new Claim(ClaimTypes.Role, usuario.FuncaoUsuario.Nome.ToString()) // Admin, Suporte ou Usuario
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                //ViewBag.BoasVindas = $"Bem-vindo(a), {usuario.Nome}!";

                // Redireciona conforme função
                return usuario.FuncaoUsuario.Nome switch
                {
                    "Admin" => RedirectToAction("Index", "Admin"),
                    "Suporte" => RedirectToAction("Index", "Tecnico"),
                    _ => RedirectToAction("Index", "Usuario")
                };

               
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Ocorreu um erro ao tentar fazer o login: " + ex.Message;
                return View();
            }


        }

     


    }
}
