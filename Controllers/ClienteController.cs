using FoodSystem.Models;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Xml;




namespace FoodSystem.Controllers
{
    public class ClienteController : Controller
    {
        static string Cadena = "Server=VANGHELYMELGAR;Database=FoodDB;User Id=sa;Password=1135220;TrustServerCertificate=True;";


        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Registrar()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Registrar(Client cliente)
        {
            bool registrado;
            string msg;

            if(cliente.Contraseña_m == cliente.Confirmar_Contraseña_m)
            {
                cliente.Contraseña_m = ConvertirSha256(cliente.Contraseña_m);

            }
            else
            {
                ViewData["Mensaje"] = "Las contraseñas no son iguales";
                return View();
            }

            using (SqlConnection conection = new SqlConnection(Cadena) )
            {
                using (SqlCommand Query = new SqlCommand("sp_RegistroUsario", conection))
                {
                    Query.CommandType = CommandType.StoredProcedure;

                    Query.Parameters.AddWithValue("Nombre", cliente.Nombre_m);
                    Query.Parameters.AddWithValue("Apellido", cliente.Apellido_m);
                    Query.Parameters.AddWithValue("Correo", cliente.Correo_m);
                    Query.Parameters.AddWithValue("Contraseña", cliente.Contraseña_m);
                    Query.Parameters.Add("status", SqlDbType.Bit).Direction = ParameterDirection.Output;
                    Query.Parameters.Add("msg", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;

                    conection.Open();
                    Query.ExecuteNonQuery();

                    registrado = Convert.ToBoolean(Query.Parameters["status"].Value);
                    msg = Query.Parameters["msg"].Value.ToString();
                }

                ViewData["Mensaje"] = msg;

                if (registrado)
                {
                    return RedirectToAction("Login", "Cliente");
                }
                else
                {
                    return View();
                }

            }         
        }

        [HttpPost]
        public ActionResult Login(Client cliente) 
        {
            cliente.Contraseña_m = ConvertirSha256(cliente.Contraseña_m);

            using (SqlConnection conection = new SqlConnection(Cadena))
            {

                using (SqlCommand Query = new SqlCommand("sp_ValidarUsuario", conection))
                {

                    Query.Parameters.AddWithValue("Correo", cliente.Correo_m);
                    Query.Parameters.AddWithValue("Contraseña", cliente.Contraseña_m);
                    Query.CommandType = CommandType.StoredProcedure;

                    conection.Open();

                    cliente.ClienteID_m = Convert.ToInt32(Query.ExecuteScalar().ToString());
                }

                if (cliente.ClienteID_m != 0)
                {

                    using (SqlCommand cmd = new SqlCommand("SELECT Nombre, Apellido, Correo FROM CLIENTE WHERE ClienteID=@ID", conection))
                    {
                        cmd.Parameters.AddWithValue("@ID", cliente.ClienteID_m);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                HttpContext.Session.SetString("Nombre", reader["Nombre"].ToString());
                                HttpContext.Session.SetString("Apellido", reader["Apellido"].ToString());
                                HttpContext.Session.SetString("Correo", reader["Correo"].ToString());
                            }
                        }
                    }
                    //Sessiones se utilizan para guardar datos
                    HttpContext.Session.SetString("Correo", cliente.Correo_m);
                    HttpContext.Session.SetString("Contraseña", cliente.Contraseña_m);


                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewData["Mensaje"] = "Correo o contraseña incorrectos";
                    return View();
                }
            }
        }


        //Conversion para la contrase)a
        public static string ConvertirSha256(string texto)
        {
            StringBuilder Sb = new StringBuilder();
            using (SHA256 hash = SHA256.Create())
            {
                Encoding enc = Encoding.UTF8;
                byte[] result = hash.ComputeHash(enc.GetBytes(texto));

                foreach (byte b in result)
                    Sb.Append(b.ToString("x2"));
            }

            return Sb.ToString();
        }
    }
}
