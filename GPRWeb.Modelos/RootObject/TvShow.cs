using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GPRWeb.Modelos
{
    public class TvShow
    {
        public bool adult { get; set; }
        public string backdrop_path { get; set; }
        public int id { get; set; }
        public string overview { get; set; }
        public string original_title { get; set; }
        public string release_date { get; set; }
        public string poster_path { get; set; }
        public double popularity { get; set; }
        public string name { get; set; }
        public bool video { get; set; }
        public double vote_average { get; set; }
        public int vote_count { get; set; }
        public int number_of_seasons { get; set; }
    }

    public class TvShow_Seasons
    {
        public List<TvShow_Episodies> episodes { get; set; }
        public string backdrop_path { get; set; }
    }

    public class TvShow_Episodies
    {
        public int id { get; set; }
        public string name { get; set; }
        public string overview { get; set; }
        public string still_path { get; set; }
        public double vote_average { get; set; }
    }
}
