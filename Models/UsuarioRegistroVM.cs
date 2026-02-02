using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using Modo_Administrador_Sistema_Belleza.Models;

namespace Modo_Administrador_Sistema_Belleza.ViewModels
{
    public class UsuarioRegistroVM
    {
        public Usuarios Usuario { get; set; }
        public Datos_Personales DatosPersonales { get; set; }

        [DataType(DataType.Password)]
        public string PasswordTemporal { get; set; }

        [DataType(DataType.Password)]
        [Compare("PasswordTemporal", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmarPassword { get; set; }

        public UsuarioRegistroVM()
        {
            Usuario = new Usuarios();
            DatosPersonales = new Datos_Personales();
        }
    }
}