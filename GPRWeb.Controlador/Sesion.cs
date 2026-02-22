using GPRWeb.Modelos;
using GPRWeb.Modelos.Enumeradores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace GPRWeb.Controlador
{
    public class Sesion
    {
        public static bool Terminos
        {
            get
            {
                return Convert.ToBoolean(HttpContext.Current.Session["Terminos"]);
            }
            set
            {
                HttpContext.Current.Session["Terminos"] = value;
            }
        }
        public static bool reCaptcha
        {
            get
            {
                return Convert.ToBoolean(HttpContext.Current.Session["reCaptcha"]);
            }
            set
            {
                HttpContext.Current.Session["reCaptcha"] = value;
            }
        }
        public static string Lenguage
        {
            set
            {
                HttpContext.Current.Session["Lenguage"] = value;
            }
        }
    }
}
