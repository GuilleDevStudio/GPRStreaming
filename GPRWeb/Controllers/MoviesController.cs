using GPRWeb.Controlador;
using GPRWeb.Modelos;
using GPRWeb.Models;
using System;
using System.Collections.Generic;
using System.EnterpriseServices;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.WebPages;

namespace GPRWeb.Controllers
{
    public class MoviesController : Control
    {
        public ActionResult Index()
        {

//#if (!DEBUG)
//            if (!ValidarEntrada())
//            {
//                return RedirectToAction("Index", typeof(LoginController).Name.Replace("Controller", ""));
//            }
//#endif

            MoviesViewModel viewModel = new MoviesViewModel();
            viewModel.TrendingMoviesWeek = GetTrendingMoviesWeek();

            viewModel.GeneroSeleccionado = null;

            // BORRAMOS Y DEJAMOS SOLAMENTE 6
            //viewModel.TrendingMoviesWeek.results.RemoveRange(6, viewModel.TrendingMoviesWeek.results.Count - 6);

            return View("Index", viewModel);
        }

        public ActionResult BuscarByName(MoviesViewModel viewModel) 
        {
            if (viewModel.Buscar == null || viewModel.Buscar.IsEmpty())
            {
                viewModel.TrendingMoviesWeek = GetTrendingMoviesWeek();
                return View("Index", viewModel);
            }
            viewModel.MoviesBuscar = GetMovieByName(viewModel.Buscar);
            viewModel.MoviesBuscar.results = viewModel.MoviesBuscar.results.OrderByDescending(p => p.popularity).ToList();
            return View("Index", viewModel);
        }
        public ActionResult InfoMovie(int id)
        {
            InfoMovieViewModel model = new InfoMovieViewModel();

            model.movie = GetMovieByID(id);

            return PartialView("InfoMovieModal", model);
        }

        public ActionResult Filtrar()
        {
            FiltrarModalViewModel filterViewModel = new FiltrarModalViewModel();

            return PartialView("FiltrarMoviesModal", filterViewModel);
        }
        public ActionResult FiltrarGenero(int id)
        {
            MoviesViewModel viewModel = new MoviesViewModel();
            viewModel.MoviesBuscar = GetMoviesByGenre(id);
            viewModel.GeneroSeleccionado = id;

            return View("Index", viewModel);
        }
    }
}