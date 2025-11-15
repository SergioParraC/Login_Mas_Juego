using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fundacionales;
using Modelo;

namespace Fachada
{
    public class ValUsuario
    {
        private ValidarUsuario val = new ValidarUsuario();
        public string Acceso(string username, string contrasegna)
        {
            return val.Acceso(username, contrasegna);
        }
        public string CrearUsuario(string username, string contrasegna)
        {
            return val.CrearUsuario(username, contrasegna);
        }
        public string ValidarNombreUsuario(string username)
        {
            return val.ValidarNombreUsuario(username);
        }
        public (string usuario, int puntaje)ConsultarTopUsuario()
        {
            return val.ConsultarTopUsuario();
        }
        public string GuardarNuevoPuntaje(string username, int puntaje)
        {
            return val.GuardarNuevoPuntaje(username, puntaje);
        }
    }
}
