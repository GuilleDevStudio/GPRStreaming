using GPRWeb.Controlador;
using GPRWeb.Modelos;
using GPRWeb.Modelos.Resultado;
using GPRWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GPRWeb.Controllers
{
    public class LoginController : Control
    {
        public ActionResult Index()
        {
            LoginViewModel viewModel = new LoginViewModel();
            viewModel.resultado = new Resultado() { exito = true };
            return View(viewModel);
        }

        public ActionResult IniciarSesion(LoginViewModel viewModel)
        {
            if (ValidarEntrada())
            {
                return RedirectToAction("Index", typeof(HomeController).Name.Replace("Controller", ""));
            }
            return View(viewModel);
        }
        [HttpPost]
        public void PostTerminos()
        {
            Sesion.Terminos = true;
        }
        [HttpPost]
        public void PostReCaptcha()
        {
            Sesion.reCaptcha = true;
        }
    }
}
