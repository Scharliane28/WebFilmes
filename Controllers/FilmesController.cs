using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Routing;
using WebFilmes.Services;
using WebFilmes.ViewModels;

namespace WebFilmes.Controllers
{
    public class FilmesController(FilmeService filmeService) : Controller
    {


        public async Task<ActionResult> Index(string? termoBusca, CancellationToken cancellationToken) =>
            View(await filmeService.ListarAsync(termoBusca, cancellationToken));
        [HttpGet]
        public async Task<ActionResult> Detalhes(int? id, CancellationToken cancellationToken)
        {
            if (id is null)
            {
                return NotFound();
            }

            var filme = await filmeService.ObterAsync(id.Value, cancellationToken);

            if (filme is null)
            {
                return NotFound();
            }

            return View(filme);
        }






        public IActionResult Criar() =>
            View(new FilmeFormViewModel { AnoLancamento = DateTime.Today.Year });


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Criar(FilmeFormViewModel modelo, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var resultado = await filmeService.CriarAsync(modelo, cancellationToken);
            if (resultado.ErroImagem is not null)
            {
                ModelState.AddModelError(nameof(FilmeFormViewModel.Imagem), resultado.ErroImagem);
            }
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]

        public async Task<ActionResult> Editar(int? id, CancellationToken cancellationToken)
        {
            if (id is null)
            {
                return NotFound();
            }
            var filme = await filmeService.ObterParaEdicaoAsync(id.Value, cancellationToken);
            return filme is null ? NotFound() : View(filme);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Editar(int id, FilmeFormViewModel modelo, CancellationToken cancellationToken)
        {
            if (id != modelo.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                await filmeService.PreencherImagemAtualAsync(modelo, cancellationToken);
                return View(modelo);
            }

            var resultado = await filmeService.EditarAsync(modelo, cancellationToken);

            if (resultado.NaoEncontrado)
            {
                return NotFound();
            }

            if (resultado.ErroImagem is not null)
            {
                ModelState.AddModelError(nameof(FilmeFormViewModel.Imagem), resultado.ErroImagem);
                await filmeService.PreencherImagemAtualAsync(modelo, cancellationToken);
                return View(modelo);
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<ActionResult> Excluir(int? id, CancellationToken cancellationToken)
        {
            if (id is null)
            {
                return NotFound();
            }

            var filme = await filmeService.ObterAsync(id.Value, cancellationToken);

            return filme is null ? NotFound() : View(filme);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Excluir(int id, CancellationToken cancellationToken)
        {
            var excluido = await filmeService.ExcluirAsync(id, cancellationToken);

            if (!excluido)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}










