using COGNITA.Filters;
using COGNITA.Models;
using COGNITA.Services;
using COGNITA.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ServiceFilter(typeof(AuthFilter))]
public class ExerciciosController : Controller
{
    private readonly QuestaoService _service;

    public ExerciciosController(QuestaoService service)
    {
        _service = service;
    }

    // ===== SESSÃO =====
    private bool UsuarioLogado()
        => HttpContext.Session.GetString("UsuarioId") != null;

    private string UsuarioId
        => HttpContext.Session.GetString("UsuarioId")!;

    private bool IsAdmin
        => HttpContext.Session.GetString("IsAdmin") == "true";

    // ===== LISTAGEM =====
    [AllowAnonymous]
    public IActionResult Index(string? termo, string? tag, string? autor, string ordem = "recentes")
    {
        var lista = _service.Buscar(termo, tag, autor, ordem);
        return View(lista);
    }



    // ===== DETALHE =====
    [AllowAnonymous]
    public IActionResult Detalhe(int id)
    {
        var item = _service.ObterPorId(id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Criar()
    {
        if (!UsuarioLogado())
            return RedirectToAction("Login", "Auth");

        return View(new QuestaoFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Criar(QuestaoFormViewModel vm)
    {
        if (!UsuarioLogado())
            return RedirectToAction("Login", "Auth");

        if (!ModelState.IsValid)
            return View(vm);

        var questao = new Questao
        {
            Titulo = vm.Titulo,
            Conteudo = vm.Conteudo,
            Tags = vm.Tags.Split(",").Select(t => t.Trim()).ToList(),
            AutorId = UsuarioId,
            Autor = HttpContext.Session.GetString("UserEmail")
        };

        _service.Criar(questao);
        return RedirectToAction("Index");
    }


    [ServiceFilter(typeof(AutorOuAdminFilter))]
    public IActionResult Editar(int id)
    {
        var item = _service.ObterPorId(id);
        if (item == null) return NotFound();
        return View(item);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(QuestaoFormViewModel vm)
    {
        if (!UsuarioLogado())
            return RedirectToAction("Login", "Auth");

        if (!ModelState.IsValid)
            return View(vm);

        var questao = new Questao
        {
            Id = vm.Id,
            Titulo = vm.Titulo,
            Conteudo = vm.Conteudo,
            Tags = vm.Tags.Split(",").Select(t => t.Trim()).ToList()
        };

        _service.Atualizar(questao, UsuarioId, IsAdmin);
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ServiceFilter(typeof(AutorOuAdminFilter))]
    public IActionResult Remover(int id)
    {
        _service.Remover(id);
        return RedirectToAction("Index");
    }
}
   