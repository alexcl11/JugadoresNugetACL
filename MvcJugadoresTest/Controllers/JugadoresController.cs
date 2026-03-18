using Microsoft.AspNetCore.Mvc;
using JugadoresNugetACL.Repositories;
using JugadoresNugetACL.Models;

namespace MvcJugadoresTest.Controllers
{
    public class JugadoresController : Controller
    {
        private RepositoryJugadores repo;
        public JugadoresController(RepositoryJugadores repo)
        {
            this.repo = repo;
        }
        public IActionResult Index()
        {
            List<Jugador> jugadores = this.repo.GetJugadores();
            return View(jugadores);
        }
    }
}
