using Atividade_MVC.Models;
using Atividade_MVC.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Atividade_MVC.Controllers
{
    public class MemeController : Controller
    {
        private readonly MemeRepository _repository;

        public MemeController(MemeRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var lendas = _repository.ListarTudo();
            ViewBag.Total = lendas.Count;
            return View(lendas);
        }

        [HttpGet]
        public IActionResult Cadastro() => View();

        [HttpPost]
        public IActionResult Cadastro(MemeSupremo m)
        {
            // Tratamento simples para garantir que a data não vá vazia
            if (m.DataAuge == DateTime.MinValue) m.DataAuge = DateTime.Now;

            _repository.SalvarLenda(m);
            return RedirectToAction("Index");
        }
    }
}