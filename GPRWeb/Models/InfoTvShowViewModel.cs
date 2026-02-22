using GPRWeb.Modelos;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GPRWeb.Models
{
    public class InfoTvShowViewModel
    {
        public TvShow TvShow { get; set; }
        public List<string> ListaTemporadasDrop { get; set; }
        public string TemporadaSelected { get; set; }
        public Dictionary<string, List<string>> ListaCapitulosDrop { get; set; }
        public string CapituloSelected { get; set; }

        public List<TvShow_Seasons> ListaTemporadas { get; set; }
    }
}