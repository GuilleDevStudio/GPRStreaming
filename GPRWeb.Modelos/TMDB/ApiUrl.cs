using GPRWeb.Modelos.Enumeradores;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace GPRWeb.Modelos
{
    public class ApiUrl
    {
        public static string GetMovieByName { 
            get {
                return string.Format("{0}{1}{2}", ConfigurationManager.AppSettings["GetMovieByName"], GetApiKey, "&query=");
            }
        }
        public static string GetTvShowByName
        {
            get
            {
                return string.Format("{0}{1}{2}", ConfigurationManager.AppSettings["GetTvShowByName"], GetApiKey, "&query=");
            }
        }
        public static string GetMovieByID
        {
            get
            {
                return string.Format("{0}", ConfigurationManager.AppSettings["GetMovieByID"]);
            }
        }
        public static string GetTvShowByID
        {
            get
            {
                return string.Format("{0}", ConfigurationManager.AppSettings["GetTvShowByID"]);
            }
        }
        public static string GetTvShowSeasonByID
        {
            get
            {
                return string.Format("{0}", ConfigurationManager.AppSettings["GetTvShowByID"]);
            }
        }
        public static string GetTrending
        {
            get
            {
                return string.Format("{0}{1}{2}{3}", ConfigurationManager.AppSettings["GetTrending"], "&api_key=", GetApiKey, GetLenguage);
            }
        }

        public static string GetTrendingMoviesWeek
        {
            get
            {
                return string.Format("{0}{1}{2}", ConfigurationManager.AppSettings["GetTrendingMoviesWeek"], GetApiKey, GetLenguage);
            }
        }
        public static string GetTrendingTvWeek
        {
            get
            {
                return string.Format("{0}{1}{2}", ConfigurationManager.AppSettings["GetTrendingTvWeek"], GetApiKey, GetLenguage);
            }
        }

        public static string GetImage
        {
            get
            {
                return ConfigurationManager.AppSettings["GetImage"];
            }
        }
        public static string GetImageBack
        {
            get
            {
                return ConfigurationManager.AppSettings["GetImageBack"];
            }
        }
        public static string GetApiKey
        {
            get
            {
                return ConfigurationManager.AppSettings["ApiKey"];
            }
        }
        public static string GetLenguage
        {
            get
            {
                if (HttpContext.Current.Session["Lenguage"] == null)
                {
                    return string.Format("{0}{1}","&language=", Idiomas.Espanol.GetStringValue());
                }
                return string.Format("{0}{1}", "&language=", HttpContext.Current.Session["Lenguage"].ToString());
            }
        }
    }
}
