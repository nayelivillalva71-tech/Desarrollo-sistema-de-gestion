using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Desarrollo_de_un_Sistema_de_Gestión
{
    public partial class FrmUsuarios : Form
    {
        public FrmUsuarios()
        {
            InitializeComponent();
        }
        private void MostrarUsuarios()
        {
            Conexion con = new Conexion();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Usuarios",
                con.cn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvUsuarios.DataSource = dt;
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            MostrarUsuarios();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Conexion con = new Conexion();

            try
            {
                con.cn.Open();

                SqlCommand cmd = new SqlCommand(
                "INSERT INTO Usuarios(Nombre,Apellido,Correo,Telefono) VALUES(@Nombre,@Apellido,@Correo,@Telefono)",
                con.cn);

                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@Apellido", txtApellido.Text);
                cmd.Parameters.AddWithValue("@Correo", txtCorreo.Text);
                cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Usuario guardado correctamente");

                MostrarUsuarios();

                con.cn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Conexion con = new Conexion();

            try
            {
                con.cn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Usuarios WHERE IdUsuario=@Id",
                    con.cn);

                cmd.Parameters.AddWithValue("@Id", txtId.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtNombre.Text = dr["Nombre"].ToString();
                    txtApellido.Text = dr["Apellido"].ToString();
                    txtCorreo.Text = dr["Correo"].ToString();
                    txtTelefono.Text = dr["Telefono"].ToString();
                }
                else
                {
                    MessageBox.Show("Usuario no encontrado");
                }

                con.cn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Conexion con = new Conexion();

            try
            {
                con.cn.Open();

                SqlCommand cmd = new SqlCommand(
                "UPDATE Usuarios SET Nombre=@Nombre, Apellido=@Apellido, Correo=@Correo, Telefono=@Telefono WHERE IdUsuario=@Id",
                con.cn);

                cmd.Parameters.AddWithValue("@Id", txtId.Text);
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@Apellido", txtApellido.Text);
                cmd.Parameters.AddWithValue("@Correo", txtCorreo.Text);
                cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Usuario actualizado correctamente");

                MostrarUsuarios();

                con.cn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Conexion con = new Conexion();

            try
            {
                con.cn.Open();

                SqlCommand cmd = new SqlCommand(
                "DELETE FROM Usuarios WHERE IdUsuario=@Id",
                con.cn);

                cmd.Parameters.AddWithValue("@Id", txtId.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Usuario eliminado correctamente");

                MostrarUsuarios();

                con.cn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    }
    
 
    
