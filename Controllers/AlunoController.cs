using Microsoft.AspNetCore.Mvc;
using FormularioAluno.Models;

namespace FormularioAluno.Controllers
{
    public class AlunoController : Controller
    {
        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar(Aluno aluno)
        {
            if (ModelState.IsValid)
            {
                return View("Sucesso", aluno);
            }

            return View(aluno);
        }
    }
}