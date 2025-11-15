using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Contrasegna { get; set; }
        public Usuario(int id, string username, string contrasegna)
        {
            this.Id = id;
            this.Username = username;
            this.Contrasegna = contrasegna;
        }
    }
}
