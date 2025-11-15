using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Usuario
{
    public class Usuario
    {
        int Id { get; set; }
        string Username { get; set; }
        string Contrasegna { get; set; }
        public Usuario (int id, string username, string contrasegna)
        {
            this.Id = id;
            this.Username = username;
            this.Contrasegna = contrasegna;
        }
    }
}
