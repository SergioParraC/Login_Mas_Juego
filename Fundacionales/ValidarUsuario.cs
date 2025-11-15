using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelo;
using MySql.Data.MySqlClient;
using System.Security.Cryptography;
using System.Text;


namespace Fundacionales
{
    public class ValidarUsuario
    {
        private string conexion = "Server=localhost;Database=login;Uid=root;Pwd=;";
        // Encriptado y desencriptado de contraseñas
        private static string HashContrasegna(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(32);
            byte[] hashBytes = new byte[48];
            Array.Copy(salt, 0, hashBytes, 0, 16);
            Array.Copy(hash, 0, hashBytes, 16, 32);

            return Convert.ToBase64String(hashBytes);
        }
        private static bool VerificarContrasegna(string contrasegna, string contrasegnaHash)
        {
            byte[] hashBytes = Convert.FromBase64String(contrasegnaHash);
            byte[] salt = new byte[16];
            Array.Copy(hashBytes, 0, salt, 0, 16);
            var pbkdf2 = new Rfc2898DeriveBytes(contrasegna, salt, 100000, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(32);
            for (int i = 0; i < 32; i++)
            {
                if (hashBytes[i + 16] != hash[i]) return false;
            }
            return true;
        }
        public string CrearUsuario(string username, string contrasegna)
        {
            
            string contrasegnaHash = HashContrasegna(contrasegna);
            using (MySqlConnection conn = new MySqlConnection(conexion))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("sp_insertar_usuario", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_username", username);
                        cmd.Parameters.AddWithValue("@p_contrasegna", contrasegnaHash);
                        MySqlParameter resultado = new MySqlParameter("@p_resultado", MySqlDbType.VarChar, 100);
                        resultado.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(resultado);
                        cmd.ExecuteNonQuery();
                        string mensaje = resultado.Value.ToString();
                        return mensaje;
                    }
                }
                catch (Exception ex)
                {
                    return "Error: " + ex.Message;
                }
            }
        }

        public string ValidarNombreUsuario(string username)
        {
            using (MySqlConnection conn = new MySqlConnection(conexion))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("sp_revisar_username", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_username", username);
                        MySqlParameter resultado = new MySqlParameter("@p_resultado", MySqlDbType.VarChar, 100);
                        resultado.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(resultado);
                        cmd.ExecuteNonQuery();
                        string mensaje = resultado.Value.ToString();
                        return mensaje;
                    }
                }
                catch (Exception ex)
                {
                    return "Error: " + ex.Message;
                }
            }
        }

        public string Acceso(string username, string contrasegna)
        {
            using (MySqlConnection conn = new MySqlConnection(conexion))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("sp_validar_usuario", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_username", username);
                        MySqlParameter contrasegnaHash = new MySqlParameter("@p_contrasegna", MySqlDbType.VarChar, 100);
                        contrasegnaHash.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(contrasegnaHash);
                        cmd.ExecuteNonQuery();
                        {
                            if (VerificarContrasegna(contrasegna, contrasegnaHash.Value.ToString()))
                            {
                                return "";
                            }
                            else
                            {
                                return "Usuario o contraseña incorrecta";
                            }
                        }

                    }
                }
                catch (Exception ex)
                {
                    return "Error: " + ex.Message;
                }
            }
        }
        public (string usuario, int puntaje)ConsultarTopUsuario()
        {
            using (MySqlConnection conn = new MySqlConnection(conexion))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("sp_top_usuario", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        MySqlParameter username = new MySqlParameter("@p_username", MySqlDbType.VarChar, 100);
                        MySqlParameter puntaje = new MySqlParameter("@p_puntaje", MySqlDbType.VarChar, 100);
                        username.Direction = ParameterDirection.Output;
                        puntaje.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(username);
                        cmd.Parameters.Add(puntaje);
                        cmd.ExecuteNonQuery();
                        {
                            int valor = Convert.ToInt32(puntaje.Value.ToString());
                            return (username.Value.ToString(), valor);
                        }

                    }
                }
                catch (Exception ex)
                {
                    return ("Error: " + ex.Message, 0);
                }
            }
        }
        public string GuardarNuevoPuntaje(string username, int puntaje)
        {
            using (MySqlConnection conn = new MySqlConnection(conexion))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("sp_guardar_puntaje", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_username", username);
                        cmd.Parameters.AddWithValue("@p_puntaje", puntaje);
                        MySqlParameter resultado = new MySqlParameter("@p_resultado", MySqlDbType.VarChar, 100);
                        resultado.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(resultado);
                        cmd.ExecuteNonQuery();
                        string mensaje = resultado.Value.ToString();
                        return mensaje;
                    }
                }
                catch (Exception ex)
                {
                    return "Error: " + ex.Message;
                }
            }
        }


    }
}
