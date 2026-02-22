using GPRWeb.Controlador;
using GPRWeb.Modelos;
using GPRWeb.Modelos.Enumeradores;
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
    public class HomeController : Control
    {
        public ActionResult Index()
        {

//#if (!DEBUG)
//            if (!ValidarEntrada())
//            {
//                return RedirectToAction("Index", typeof(LoginController).Name.Replace("Controller", ""));
//            }
//#endif

            HomeViewModel viewModel = new HomeViewModel();
            viewModel.TrendingMoviesWeek = GetTrendingMoviesWeek();
            viewModel.TrendingTvWeek = GetTrendingTvWeek();

            // BORRAMOS Y DEJAMOS SOLAMENTE 6
            viewModel.TrendingMoviesWeek.results.RemoveRange(6, viewModel.TrendingMoviesWeek.results.Count - 6);
            viewModel.TrendingTvWeek.results.RemoveRange(6, viewModel.TrendingTvWeek.results.Count - 6);

            return View(viewModel);
        }

        public void CambiarIdioma(int num)
        {
            Idiomas idioma = (Idiomas)num;
            Sesion.Lenguage = idioma.GetStringValue();

        }

        public ActionResult InfoMovie(int id)
        {
            InfoMovieViewModel model = new InfoMovieViewModel();

            model.movie = GetMovieByID(id);

            return PartialView("InfoMovieModal", model);
        }

        public ActionResult InfoTvShow(int id)
        {
            InfoTvShowViewModel model = new InfoTvShowViewModel();

            model.TvShow = GetTvShowByID(id);
            model.ListaTemporadas = new List<TvShow_Seasons>();
            model.ListaTemporadasDrop = new List<string>();
            model.ListaCapitulosDrop = new Dictionary<string, List<string>>();

            for (int i = 1; i <= model.TvShow.number_of_seasons; i++)
            {
                TvShow_Seasons season = GetTvShowSeasonByID(id, i);
                model.ListaTemporadas.Add(season);
                model.ListaTemporadasDrop.Add("Temporada: " + i);
                int j = 1;
                List<string> cap = new List<string>();
                foreach (TvShow_Episodies capitulo in season.episodes)
                {
                    cap.Add("Capítulo: " + j + " - " + capitulo.name);
                    j++;
                }
                model.ListaCapitulosDrop.Add("Temporada: " + i, cap);
            }
            model.TemporadaSelected = model.ListaTemporadasDrop.Last();


            return PartialView("InfoTvShowModal", model);
        }

        public ActionResult BuscarByName(HomeViewModel viewModel)
        {
            if (viewModel.Buscar == null || viewModel.Buscar.IsEmpty())
            {
                viewModel.TrendingMoviesWeek = GetTrendingMoviesWeek();
                return View("Index", viewModel);
            }
            viewModel.MoviesBuscar = GetMovieByName(viewModel.Buscar);
            viewModel.MoviesBuscar.results = viewModel.MoviesBuscar.results.OrderByDescending(p => p.popularity).ToList();

            viewModel.TvShowsBuscar = GetTvShowByName(viewModel.Buscar);
            viewModel.TvShowsBuscar.results = viewModel.TvShowsBuscar.results.OrderByDescending(p => p.popularity).ToList();

            return View("Index", viewModel);
        }
    }
}