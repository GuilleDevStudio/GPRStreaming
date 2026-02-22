using GPRWeb.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GPRWeb.Models
{
    public class MoviesViewModel
    {
        public RootObjectMovies MoviesBuscar { get; set; }
        public RootObjectMovies TrendingMoviesWeek { get; set; }
        public string Buscar { get; set; }
        public int? GeneroSeleccionado { get; set; }
    }
}