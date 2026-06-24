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
    public partial class FormPrestamos : Form
    {
        public FormPrestamos()
        {
            InitializeComponent();
        }

        private void CargarUsuarios()
        {
            Conexion con = new Conexion();

            SqlDataAdapter da = new SqlDataAdapter(
                 "SELECT * FROM Usuarios",
                con.cn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            cmbUsuario.DataSource = dt;
            cmbUsuario.DisplayMember = "Nombre";
            cmbUsuario.ValueMember = "IdUsuario";
        }
        private void CargarLibros()
        {
            Conexion con = new Conexion();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Libros",
                con.cn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            cmbLibro.DataSource = dt;
            cmbLibro.DisplayMember = "Titulo";
            cmbLibro.ValueMember = "IdLibro";
        }
        private void MostrarPrestamos()
        {
            Conexion con = new Conexion();

            SqlDataAdapter da = new SqlDataAdapter(
            @"SELECT P.IdPrestamo,
             U.Nombre,
             L.Titulo,
             P.FechaPrestamo,
             P.FechaDevolucion
      FROM Prestamos P
      INNER JOIN Usuarios U
      ON P.IdUsuario = U.IdUsuario
      INNER JOIN Libros L
      ON P.IdLibro = L.IdLibro",
              con.cn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvPrestamos.DataSource = dt;
        }

        private void FormPrestamos_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
            CargarLibros();
            MostrarPrestamos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Conexion con = new Conexion();

            try
            {
                con.cn.Open();

                SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Prestamos
        (IdUsuario,IdLibro,FechaPrestamo,FechaDevolucion)
        VALUES
        (@Usuario,@Libro,@Prestamo,@Devolucion)",
                con.cn);

                cmd.Parameters.AddWithValue("@Usuario", cmbUsuario.SelectedValue);
                cmd.Parameters.AddWithValue("@Libro", cmbLibro.SelectedValue);
                cmd.Parameters.AddWithValue("@Prestamo", dtpPrestamo.Value);
                cmd.Parameters.AddWithValue("@Devolucion", dtpDevolucion.Value);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Préstamo registrado correctamente");

                MostrarPrestamos();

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
                "SELECT * FROM Prestamos WHERE IdPrestamo=@Id",
                con.cn);

                cmd.Parameters.AddWithValue("@Id", txtIdPrestamo.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    cmbUsuario.SelectedValue = Convert.ToInt32(dr["IdUsuario"]);
                    cmbLibro.SelectedValue = Convert.ToInt32(dr["IdLibro"]);

                    dtpPrestamo.Value =
                        Convert.ToDateTime(dr["FechaPrestamo"]);

                    dtpDevolucion.Value =
                        Convert.ToDateTime(dr["FechaDevolucion"]);
                }
                else
                {
                    MessageBox.Show("Préstamo no encontrado");
                }

                con.cn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            Conexion con = new Conexion();

            try
            {
                con.cn.Open();

                SqlCommand cmd = new SqlCommand(
                @"UPDATE Prestamos
          SET FechaDevolucion=@Fecha
          WHERE IdPrestamo=@Id",
                con.cn);

                cmd.Parameters.AddWithValue("@Id", txtIdPrestamo.Text);
                cmd.Parameters.AddWithValue("@Fecha", DateTime.Now);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Libro devuelto correctamente");

                MostrarPrestamos();

                con.cn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        

        }
    }
    
    
    
    

