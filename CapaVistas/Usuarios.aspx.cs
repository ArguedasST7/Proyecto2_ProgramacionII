using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace AppReparacionesCSharp.CapaVistas
{
    public partial class Usuarios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LlenarGrid();
        }

        protected void LlenarGrid()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand("SELECT UsuarioID, Nombre, Telefono, CorreoElectronico FROM Usuarios", con))
            {
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    GridView1.DataSource = rdr;
                    GridView1.DataBind();
                }
            }
        }

        protected void IngresarUsuario()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand("INSERT INTO Usuarios (Nombre, Telefono, CorreoElectronico) VALUES (@nombre,@telefono,@correo)", con))
            {
                cmd.Parameters.AddWithValue("@nombre", txtnombre.Text);
                cmd.Parameters.AddWithValue("@telefono", txttelefono.Text);
                cmd.Parameters.AddWithValue("@correo", txtcorreo.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }


        protected void ConsultarUsuario()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand("SELECT UsuarioID, Nombre, Telefono, CorreoElectronico FROM Usuarios WHERE UsuarioID=@codigo", con))
            {
                cmd.Parameters.AddWithValue("@codigo", txtusuario.Text);

                con.Open();

                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        txtusuario.Text = rdr["UsuarioID"].ToString();
                        txtnombre.Text = rdr["Nombre"].ToString();
                        txttelefono.Text = rdr["Telefono"].ToString();
                        txtcorreo.Text = rdr["CorreoElectronico"].ToString();
                    }
                }
            }
        }



        protected void BorrarUsuario()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Usuarios WHERE UsuarioID=@codigo", con))
            {
                cmd.Parameters.AddWithValue("@codigo", txtusuario.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LlenarGrid();
        }


        protected void ActualizarUsuario()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand("UPDATE Usuarios SET Nombre=@nombre, Telefono=@telefono, CorreoElectronico=@correo WHERE UsuarioID=@codigo", con))
            {
                cmd.Parameters.AddWithValue("@codigo", txtusuario.Text);
                cmd.Parameters.AddWithValue("@nombre", txtnombre.Text);
                cmd.Parameters.AddWithValue("@telefono", txttelefono.Text);
                cmd.Parameters.AddWithValue("@correo", txtcorreo.Text);

                con.Open();
                int filas = cmd.ExecuteNonQuery();
                Response.Write("<script>alert('Filas afectadas: " + filas + "');</script>");
            }

            LlenarGrid();
        }
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            IngresarUsuario();
            LlenarGrid();
        }

        protected void btnConsultar_Click(Object sender, EventArgs e)
        
        {
            ConsultarUsuario();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            BorrarUsuario();
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            ActualizarUsuario();
        }
    }
}