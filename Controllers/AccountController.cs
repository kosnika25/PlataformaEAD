using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Plataforma_EAD.Models;
using Plataforma_EAD.ViewModels;

namespace Plataforma_EAD.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly SignInManager<Usuario> _signInManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<Usuario> userManager,
            SignInManager<Usuario> signInManager,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        // GET: Account/Login
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(
                    model.Email, 
                    model.Senha, 
                    model.LembrarMe, 
                    lockoutOnFailure: false);
                    
                if (result.Succeeded)
                {
                    _logger.LogInformation("Usu�rio logado com sucesso.");
                    
                    // Atualizar �ltimo acesso
                    var user = await _userManager.FindByEmailAsync(model.Email);
                    if (user != null)
                    {
                        user.UltimoAcesso = DateTime.UtcNow;
                        await _userManager.UpdateAsync(user);
                    }
                    
                    TempData["SuccessMessage"] = "Login realizado com sucesso!";
                    return RedirectToLocal(returnUrl);
                }
                
                if (result.IsLockedOut)
                {
                    _logger.LogWarning("Conta de usu�rio bloqueada.");
                    ModelState.AddModelError(string.Empty, "Sua conta est� temporariamente bloqueada.");
                    return View(model);
                }
                
                ModelState.AddModelError(string.Empty, "E-mail ou senha inv�lidos.");
            }

            return View(model);
        }

        // GET: Account/Register
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegistroViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            
            if (ModelState.IsValid)
            {
                var user = new Usuario
                {
                    UserName = model.Email,
                    Email = model.Email,
                    NomeCompleto = model.NomeCompleto,
                    PhoneNumber = model.Telefone,
                    DataCadastro = DateTime.UtcNow,
                    Ativo = true
                };
                
                var result = await _userManager.CreateAsync(user, model.Senha);
                
                if (result.Succeeded)
                {
                    _logger.LogInformation("Novo usu�rio criado com sucesso.");
                    
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    TempData["SuccessMessage"] = "Conta criada com sucesso! Bem-vindo � Plataforma EAD.";
                    
                    return RedirectToLocal(returnUrl);
                }
                
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("Usuário deslogado.");
            TempData["SuccessMessage"] = "Você saiu da sua conta com sucesso.";
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // GET: Account/Perfil
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Perfil()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            var model = new PerfilViewModel
            {
                NomeCompleto = user.NomeCompleto,
                Email = user.Email ?? "",
                Telefone = user.PhoneNumber,
                FotoPerfil = user.FotoPerfil,
                DataCadastro = user.DataCadastro,
                UltimoAcesso = user.UltimoAcesso
            };

            return View(model);
        }

        // POST: Account/Perfil
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Perfil(PerfilViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            // Verificar se o email mudou e se já existe
            if (user.Email != model.Email)
            {
                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null && existingUser.Id != user.Id)
                {
                    ModelState.AddModelError("Email", "Este e-mail já está em uso.");
                    return View(model);
                }
                user.Email = model.Email;
                user.UserName = model.Email;
            }

            user.NomeCompleto = model.NomeCompleto;
            user.PhoneNumber = model.Telefone;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Perfil atualizado com sucesso!";
                return RedirectToAction("Perfil");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // GET: Account/AlterarSenha
        [HttpGet]
        [Authorize]
        public IActionResult AlterarSenha()
        {
            return View();
        }

        // POST: Account/AlterarSenha
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AlterarSenha(AlterarSenhaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            var result = await _userManager.ChangePasswordAsync(user, model.SenhaAtual, model.NovaSenha);
            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                TempData["SuccessMessage"] = "Senha alterada com sucesso!";
                return RedirectToAction("Perfil");
            }

            foreach (var error in result.Errors)
            {
                if (error.Code == "PasswordMismatch")
                {
                    ModelState.AddModelError("SenhaAtual", "Senha atual incorreta.");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        // GET: Account/Configuracoes
        [HttpGet]
        [Authorize]
        public IActionResult Configuracoes()
        {
            // Em uma aplicação real, você carregaria as configurações do banco de dados
            var model = new ConfiguracoesViewModel();
            
            // Carregar configurações dos cookies/session se existirem
            if (Request.Cookies.TryGetValue("tema", out var tema))
            {
                model.Tema = tema;
            }
            
            return View(model);
        }

        // POST: Account/Configuracoes
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult Configuracoes(ConfiguracoesViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Salvar tema em cookie
            Response.Cookies.Append("tema", model.Tema, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                HttpOnly = false,
                Secure = true,
                SameSite = SameSiteMode.Lax
            });

            // Em uma aplicação real, você salvaria as outras configurações no banco de dados

            TempData["SuccessMessage"] = "Configurações salvas com sucesso!";
            return RedirectToAction("Configuracoes");
        }

        // GET: Account/ExcluirConta
        [HttpGet]
        [Authorize]
        public IActionResult ExcluirConta()
        {
            return View();
        }

        // POST: Account/ExcluirConta
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExcluirConta(ExcluirContaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            // Verificar senha
            var passwordValid = await _userManager.CheckPasswordAsync(user, model.Senha);
            if (!passwordValid)
            {
                ModelState.AddModelError("Senha", "Senha incorreta.");
                return View(model);
            }

            // Fazer logout primeiro
            await _signInManager.SignOutAsync();

            // Excluir conta
            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                _logger.LogInformation("Usuário excluiu sua conta.");
                TempData["SuccessMessage"] = "Sua conta foi excluída com sucesso.";
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        #region Helpers

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        #endregion
    }
}