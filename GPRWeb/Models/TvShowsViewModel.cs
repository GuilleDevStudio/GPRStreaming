using GPRWeb.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GPRWeb.Models
{
    public class TvShowsViewModel
    {
        public RootObjectTvShows TvShowsBuscar { get; set; }
        public RootObjectTvShows TrendingTvShowsWeek { get; set; }
        public string Buscar { get; set; }
        public int? GeneroSeleccionado { get; set; }
    }
}