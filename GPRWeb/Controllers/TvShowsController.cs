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
    public class TvShowsController : Control
    {
        public ActionResult Index()
        {

//#if (!DEBUG)
//            if (!ValidarEntrada())
//            {
//                return RedirectToAction("Index", typeof(LoginController).Name.Replace("Controller", ""));
//            }
//#endif

            TvShowsViewModel viewModel = new TvShowsViewModel();
            viewModel.TrendingTvShowsWeek = GetTrendingTvWeek();

            // BORRAMOS Y DEJAMOS SOLAMENTE 6
            //viewModel.TrendingTvShowsWeek.results.RemoveRange(6, viewModel.TrendingTvShowsWeek.results.Count - 6);

            return View("Index", viewModel);
        }

        public ActionResult BuscarByName(TvShowsViewModel viewModel) 
        {
            if (viewModel.Buscar == null || viewModel.Buscar.IsEmpty())
            {
                viewModel.TrendingTvShowsWeek = GetTrendingTvWeek();
                return View("Index", viewModel);
            }
            viewModel.TrendingTvShowsWeek = GetTvShowByName(viewModel.Buscar);
            viewModel.TrendingTvShowsWeek.results = viewModel.TrendingTvShowsWeek.results.OrderByDescending(p => p.popularity).ToList();
            return View("Index", viewModel);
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
                    cap.Add("Capítulo: " + j + " - "  + capitulo.name);
                    j++;
                }
                model.ListaCapitulosDrop.Add("Temporada: " + i,cap);
            }
            model.TemporadaSelected = model.ListaTemporadasDrop.Last();
            

            return PartialView("InfoTvShowModal", model);
        }
        public ActionResult FiltrarGenero(int id)
        {
            TvShowsViewModel viewModel = new TvShowsViewModel();
            viewModel.TvShowsBuscar = GetTvShowsByGenre(id);
            viewModel.GeneroSeleccionado = id;

            return View("Index", viewModel);
        }
    }
}