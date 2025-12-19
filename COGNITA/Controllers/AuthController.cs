using COGNITA.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[AllowAnonymous]
public class AuthController : Controller
{
    private readonly UsuarioService _usuarios;

    public AuthController(UsuarioService usuarios)
    {
        _usuarios = usuarios;
    }

    [AllowAnonymous]
    public IActionResult Login() => View();

    [HttpPost]
    [AllowAnonymous]
    public IActionResult Login(string email, string senha)

    {
        var user = _usuarios.Autenticar(email, senha);
        if (user == null)
        {
            ViewBag.Erro = "Credenciais inválidas.";
            return View();
        }

        HttpContext.Session.SetString("UsuarioId", user.Id);
        HttpContext.Session.SetString("UserEmail", user.Email);
        HttpContext.Session.SetString("UserName", user.Nome);
        HttpContext.Session.SetString("IsAdmin", user.IsAdmin ? "true" : "false");


        return RedirectToAction("Index", "Exercicios");
    }

    [AllowAnonymous]
    public IActionResult Registrar() => View();

    [HttpPost]
    [AllowAnonymous]
    public IActionResult Registrar(string nome, string email, string senha)

    {
        try
        {
            _usuarios.Registrar(nome, email, senha);
            return RedirectToAction("Login");
        }
        catch (Exception e)
        {
            ViewBag.Erro = e.Message;
            return View();
        }
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
