using GPRWeb.Modelos;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace GPRWeb.AccesoDatos
{
    public class TMDB
    {

        public TMDB()
        {
            
        }

        public RootObjectMovies GetMovieByName(string name)
        {
            try
            {
                string url = GetUrlByName(name);
                url = string.Format("{0}{1}{2}", ApiUrl.GetMovieByName, url, ApiUrl.GetLenguage);
                HttpWebRequest WebReq = (HttpWebRequest)WebRequest.Create(url);

                WebReq.Method = "GET";

                HttpWebResponse WebResp = (HttpWebResponse)WebReq.GetResponse();

                string jsonString;
                using (Stream stream = WebResp.GetResponseStream())
                {
                    StreamReader reader = new StreamReader(stream, System.Text.Encoding.UTF8);
                    jsonString = reader.ReadToEnd();
                }
                var items = JsonConvert.DeserializeObject<RootObjectMovies>(jsonString);
                return items;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener películas: {ex.Message}");
                return null;
            }
        }

        public RootObjectTvShows GetTvShowByName(string name)
        {
            try
            {
                string url = GetUrlByName(name);
                url = string.Format("{0}{1}{2}", ApiUrl.GetTvShowByName, url, ApiUrl.GetLenguage);
                HttpWebRequest WebReq = (HttpWebRequest)WebRequest.Create(url);

                WebReq.Method = "GET";

                HttpWebResponse WebResp = (HttpWebResponse)WebReq.GetResponse();

                string jsonString;
                using (Stream stream = WebResp.GetResponseStream())
                {
                    StreamReader reader = new StreamReader(stream, System.Text.Encoding.UTF8);
                    jsonString = reader.ReadToEnd();
                }
                var items = JsonConvert.DeserializeObject<RootObjectTvShows>(jsonString);
                return items;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener películas: {ex.Message}");
                return null;
            }
        }

        public RootObjectMovies GetTrending()
        {
            try
            {
                string url = ApiUrl.GetTrending;
                HttpWebRequest WebReq = (HttpWebRequest)WebRequest.Create(url);

                WebReq.Method = "GET";

                HttpWebResponse WebResp = (HttpWebResponse)WebReq.GetResponse();

                string jsonString;
                using (Stream stream = WebResp.GetResponseStream())   //modified from your code since the using statement disposes the stream automatically when done
                {
                    StreamReader reader = new StreamReader(stream, System.Text.Encoding.UTF8);
                    jsonString = reader.ReadToEnd();
                }
                var items = JsonConvert.DeserializeObject<RootObjectMovies>(jsonString);
                return items;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener películas: {ex.Message}");
                return null;
            }
        }

        public RootObjectMovies GetTrendingMoviesWeek()
        {
            try
            {
                string url = ApiUrl.GetTrendingMoviesWeek;
                HttpWebRequest WebReq = (HttpWebRequest)WebRequest.Create(url);

                WebReq.Method = "GET";

                HttpWebResponse WebResp = (HttpWebResponse)WebReq.GetResponse();

                string jsonString;
                using (Stream stream = WebResp.GetResponseStream())   //modified from your code since the using statement disposes the stream automatically when done
                {
                    StreamReader reader = new StreamReader(stream, System.Text.Encoding.UTF8);
                    jsonString = reader.ReadToEnd();
                }
                var items = JsonConvert.DeserializeObject<RootObjectMovies>(jsonString);
                return items;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener películas: {ex.Message}");
                return null;
            }
        }
        public RootObjectTvShows GetTrendingTvWeek()
        {
            try
            {
                string url = ApiUrl.GetTrendingTvWeek;
                HttpWebRequest WebReq = (HttpWebRequest)WebRequest.Create(url);

                WebReq.Method = "GET";

                HttpWebResponse WebResp = (HttpWebResponse)WebReq.GetResponse();

                string jsonString;
                using (Stream stream = WebResp.GetResponseStream())   //modified from your code since the using statement disposes the stream automatically when done
                {
                    StreamReader reader = new StreamReader(stream, System.Text.Encoding.UTF8);
                    jsonString = reader.ReadToEnd();
                }
                var items = JsonConvert.DeserializeObject<RootObjectTvShows>(jsonString);
                return items;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener películas: {ex.Message}");
                return null;
            }
        }


        public Movie GetMovieByID(int id)
        {
            try
            {
                string url = ApiUrl.GetMovieByID + id + "?api_key=" + ApiUrl.GetApiKey + ApiUrl.GetLenguage;
                HttpWebRequest WebReq = (HttpWebRequest)WebRequest.Create(url);

                WebReq.Method = "GET";

                HttpWebResponse WebResp = (HttpWebResponse)WebReq.GetResponse();

                string jsonString;
                using (Stream stream = WebResp.GetResponseStream())   //modified from your code since the using statement disposes the stream automatically when done
                {
                    StreamReader reader = new StreamReader(stream, System.Text.Encoding.UTF8);
                    jsonString = reader.ReadToEnd();
                }
                var items = JsonConvert.DeserializeObject<Movie>(jsonString);
                return items;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener películas: {ex.Message}");
                return null;
            }
        }

        public TvShow GetTvShowByID(int id)
        {
            try
            {
                string url = ApiUrl.GetTvShowByID + id + "?api_key=" + ApiUrl.GetApiKey + ApiUrl.GetLenguage;
                HttpWebRequest WebReq = (HttpWebRequest)WebRequest.Create(url);

                WebReq.Method = "GET";

                HttpWebResponse WebResp = (HttpWebResponse)WebReq.GetResponse();

                string jsonString;
                using (Stream stream = WebResp.GetResponseStream())   //modified from your code since the using statement disposes the stream automatically when done
                {
                    StreamReader reader = new StreamReader(stream, System.Text.Encoding.UTF8);
                    jsonString = reader.ReadToEnd();
                }
                var items = JsonConvert.DeserializeObject<TvShow>(jsonString);
                return items;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener películas: {ex.Message}");
                return null;
            }
        }
        public TvShow_Seasons GetTvShowSeasonByID(int idTvShow, int idSeason)
        {
            try
            {
                string url = ApiUrl.GetTvShowSeasonByID + idTvShow + "/season/" + idSeason + "?api_key=" + ApiUrl.GetApiKey + ApiUrl.GetLenguage;
                HttpWebRequest WebReq = (HttpWebRequest)WebRequest.Create(url);

                WebReq.Method = "GET";

                HttpWebResponse WebResp = (HttpWebResponse)WebReq.GetResponse();

                string jsonString;
                using (Stream stream = WebResp.GetResponseStream())   //modified from your code since the using statement disposes the stream automatically when done
                {
                    StreamReader reader = new StreamReader(stream, System.Text.Encoding.UTF8);
                    jsonString = reader.ReadToEnd();
                }
                var items = JsonConvert.DeserializeObject<TvShow_Seasons>(jsonString);
                return items;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener películas: {ex.Message}");
                return null;
            }
        }
        public RootObjectTvShows GetTvShowsByGenre(int id)
        {
            try
            {
                string url = string.Format("{0}{1}{2}", ApiUrl.GetTvShowByName.Replace("query", "with_genres").Replace("search", "discover"), id, ApiUrl.GetLenguage);
                HttpWebRequest WebReq = (HttpWebRequest)WebRequest.Create(url);

                WebReq.Method = "GET";

                HttpWebResponse WebResp = (HttpWebResponse)WebReq.GetResponse();

                string jsonString;
                using (Stream stream = WebResp.GetResponseStream())
                {
                    StreamReader reader = new StreamReader(stream, System.Text.Encoding.UTF8);
                    jsonString = reader.ReadToEnd();
                }
                var items = JsonConvert.DeserializeObject<RootObjectTvShows>(jsonString);
                return items;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener películas: {ex.Message}");
                return null;
            }
        }

        private string GetUrlByName(string name)
        {
            string textoModificado = "";
            bool espacioPrevio = false;

            foreach (char c in name)
            {
                if (c == ' ')
                {
                    // Si hay más de un espacio consecutivo, ignoramos los espacios adicionales
                    if (!espacioPrevio)
                    {
                        textoModificado += "+";
                        espacioPrevio = true;
                    }
                }
                else
                {
                    textoModificado += c;
                    espacioPrevio = false;
                }
            }
            return textoModificado;
        }

        public RootObjectMovies GetMoviesByGenre(int id)
        {
            try
            {
                string url = string.Format("{0}{1}{2}", ApiUrl.GetMovieByName.Replace("query", "with_genres").Replace("search","discover"), id,ApiUrl.GetLenguage);
                HttpWebRequest WebReq = (HttpWebRequest)WebRequest.Create(url);

                WebReq.Method = "GET";

                HttpWebResponse WebResp = (HttpWebResponse)WebReq.GetResponse();

                string jsonString;
                using (Stream stream = WebResp.GetResponseStream())
                {
                    StreamReader reader = new StreamReader(stream, System.Text.Encoding.UTF8);
                    jsonString = reader.ReadToEnd();
                }
                var items = JsonConvert.DeserializeObject<RootObjectMovies>(jsonString);
                return items;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener películas: {ex.Message}");
                return null;
            }
        }
    }
}
