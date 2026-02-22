using GPRWeb.AccesoDatos;
using GPRWeb.Modelos;
using GPRWeb.Modelos.Resultado;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace GPRWeb.Controlador
{
    public class Control : Controller
    {
        private TMDB tmdb;
        private Validator validator;
        public Control()
        {
            tmdb = new TMDB();
            validator = new Validator();
        }

        #region API
        public RootObjectMovies GetTrending()
        {
            return tmdb.GetTrending();
        }

        public RootObjectMovies GetTrendingMoviesWeek()
        {
            return tmdb.GetTrendingMoviesWeek();
        }

        public RootObjectTvShows GetTrendingTvWeek()
        {
            return tmdb.GetTrendingTvWeek();
        }

        public RootObjectMovies GetMovieByName(string name)
        {
            return tmdb.GetMovieByName(name);
        }
        public RootObjectTvShows GetTvShowByName(string name)
        {
            return tmdb.GetTvShowByName(name);
        }
        public Movie GetMovieByID(int id)
        {
            return tmdb.GetMovieByID(id);
        }
        public TvShow GetTvShowByID(int id)
        {
            return tmdb.GetTvShowByID(id);
        }

        public TvShow_Seasons GetTvShowSeasonByID(int idTvShow, int idSeason)
        {
            return tmdb.GetTvShowSeasonByID(idTvShow, idSeason);
        }
        public RootObjectMovies GetMoviesByGenre(int id)
        {
            return tmdb.GetMoviesByGenre(id);
        }
        public RootObjectTvShows GetTvShowsByGenre(int id)
        {
            return tmdb.GetTvShowsByGenre(id);
        }
        #endregion

        #region Validaciones
        public bool ValidarEntrada()
        {
            return validator.IsValidEnter();
        }
        #endregion
    }
}
