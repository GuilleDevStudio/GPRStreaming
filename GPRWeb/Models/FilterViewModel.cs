using GPRWeb.Modelos.Enumeradores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GPRWeb.Models
{
    public class FiltrarModalViewModel
    {
        public Dictionary<int,string> Generos {
            get
            {
                Dictionary<int, string> list = new Dictionary<int, string>();
                foreach (Generos genero in Enum.GetValues(typeof(Generos)))
                {
                    int idGenero = (int)genero;
                    string generoString = genero.GetStringValue();
                    list.Add(idGenero, generoString);
                }
                return list;
            }
        }
    }
}