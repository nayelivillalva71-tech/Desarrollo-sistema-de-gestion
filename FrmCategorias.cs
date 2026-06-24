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
    public partial class FrmCategorias : Form
    {
        private void MostrarCategorias()
        {
            Conexion con = new Conexion();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Categorias",
                con.cn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvCategorias.DataSource = dt;
        }
        public FrmCategorias()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Conexion con = new Conexion();

            try
            {
                con.cn.Open();

                SqlCommand cmd = new SqlCommand(
                "INSERT INTO Categorias(NombreCategoria,Descripcion) VALUES(@Nombre,@Descripcion)",
                con.cn);

                cmd.Parameters.AddWithValue("@Nombre", txtNombreCategoria.Text);
                cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Categoría guardada correctamente");

                MostrarCategorias();

                con.cn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmCategorias_Load(object sender, EventArgs e)
        {
            MostrarCategorias();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Conexion con = new Conexion();

            try
            {
                con.cn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Categorias WHERE IdCategoria=@Id",
                    con.cn);

                cmd.Parameters.AddWithValue("@Id", txtIdCategoria.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtNombreCategoria.Text = dr["NombreCategoria"].ToString();
                    txtDescripcion.Text = dr["Descripcion"].ToString();
                }
                else
                {
                    MessageBox.Show("Categoría no encontrada");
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
                "UPDATE Categorias SET NombreCategoria=@Nombre, Descripcion=@Descripcion WHERE IdCategoria=@Id",
                con.cn);

                cmd.Parameters.AddWithValue("@Id", txtIdCategoria.Text);
                cmd.Parameters.AddWithValue("@Nombre", txtNombreCategoria.Text);
                cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Categoría actualizada correctamente");

                MostrarCategorias();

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
                "DELETE FROM Categorias WHERE IdCategoria=@Id",
                con.cn);

                cmd.Parameters.AddWithValue("@Id", txtIdCategoria.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Categoría eliminada correctamente");

                MostrarCategorias();

                con.cn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    }
    
    
   

