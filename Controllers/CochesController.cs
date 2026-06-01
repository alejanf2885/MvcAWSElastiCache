using Microsoft.AspNetCore.Mvc;
using MvcAWSElastiCache.Models;
using MvcAWSElastiCache.Repositories;
using MvcAWSElastiCache.Services;

namespace MvcAWSElastiCache.Controllers
{
    public class CochesController : Controller
    {
        private RepositoryCoches repo;
        private ServiceAwsCache service;

        public CochesController()
        {
            this.repo = new RepositoryCoches();
            this.service = new ServiceAwsCache();
        }

        public IActionResult Index()
        {
            List<Coche> coches = this.repo.GetCoches();
            return View(coches);
        }

        public IActionResult Details(int id)
        {
            Coche coche = this.repo.FindCoche(id);
            return View(coche);
        }

        public async Task<IActionResult> Favoritos()
        {
            List<Coche> cochesFavoritos = await this.service.GetCochesAsync();
            return View(cochesFavoritos);
        }

        public async Task<IActionResult> AddFavorito(int idCoche)
        {
            Coche favorito = this.repo.FindCoche(idCoche);
            await this.service.AddFavoritoAsync(favorito);
            return RedirectToAction("Favoritos");
        }

        public async Task<IActionResult> DeteleFavortios(int idCoche)
        {
            await this.service.DeleteFavoritoAsync(idCoche);
            return RedirectToAction("Favoritos");
        }
    }
}
