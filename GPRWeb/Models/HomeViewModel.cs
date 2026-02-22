using GPRWeb.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GPRWeb.Models
{
    public class HomeViewModel
    {
        public RootObjectMovies TrendingMoviesWeek { get; set; }
        public RootObjectTvShows TrendingTvWeek { get; set; }
        public RootObjectMovies MoviesBuscar { get; set; }
        public RootObjectTvShows TvShowsBuscar { get; set; }
        public string Buscar { get; set; }
    }
}