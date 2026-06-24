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
    public partial class FrmLibros : Form
    {
        private void CargarCategorias()
        {
            Conexion con = new Conexion();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Categorias",
                con.cn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            cmbCategoria.DataSource = dt;
            cmbCategoria.DisplayMember = "NombreCategoria";
            cmbCategoria.ValueMember = "IdCategoria";
        }

        private void MostrarLibros()
        {
            Conexion con = new Conexion();

            SqlDataAdapter da = new SqlDataAdapter(
            @"SELECT L.IdLibro,
                 L.Titulo,
                 L.Autor,
                 L.Anio,
                 C.NombreCategoria
          FROM Libros L
          INNER JOIN Categorias C
          ON L.IdCategoria = C.IdCategoria",
              con.cn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvLibros.DataSource = dt;
        }

        public FrmLibros()
        {
            InitializeComponent();
        }

        private void FrmLibros_Load(object sender, EventArgs e)
        {
            CargarCategorias();
            MostrarLibros();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Conexion con = new Conexion();

            try
            {
                con.cn.Open();

                SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Libros
        (Titulo,Autor,Anio,IdCategoria)
        VALUES
        (@Titulo,@Autor,@Anio,@Categoria)",
                con.cn);

                cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text);
                cmd.Parameters.AddWithValue("@Autor", txtAutor.Text);
                cmd.Parameters.AddWithValue("@Anio", txtAnio.Text);
                cmd.Parameters.AddWithValue("@Categoria", cmbCategoria.SelectedValue);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Libro guardado correctamente");

                MostrarLibros();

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
                    "SELECT * FROM Libros WHERE IdLibro=@Id",
                    con.cn);

                cmd.Parameters.AddWithValue("@Id", txtIdLibro.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtTitulo.Text = dr["Titulo"].ToString();
                    txtAutor.Text = dr["Autor"].ToString();
                    txtAnio.Text = dr["Anio"].ToString();

                    cmbCategoria.SelectedValue =
                        Convert.ToInt32(dr["IdCategoria"]);
                }
                else
                {
                    MessageBox.Show("Libro no encontrado");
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
                @"UPDATE Libros
          SET Titulo=@Titulo,
              Autor=@Autor,
              Anio=@Anio,
              IdCategoria=@Categoria
          WHERE IdLibro=@Id",
                con.cn);

                cmd.Parameters.AddWithValue("@Id", txtIdLibro.Text);
                cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text);
                cmd.Parameters.AddWithValue("@Autor", txtAutor.Text);
                cmd.Parameters.AddWithValue("@Anio", txtAnio.Text);
                cmd.Parameters.AddWithValue("@Categoria", cmbCategoria.SelectedValue);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Libro actualizado correctamente");

                MostrarLibros();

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
                "DELETE FROM Libros WHERE IdLibro=@Id",
                con.cn);

                cmd.Parameters.AddWithValue("@Id", txtIdLibro.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Libro eliminado correctamente");

                MostrarLibros();

                con.cn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        

        }
    }
    
    
    

