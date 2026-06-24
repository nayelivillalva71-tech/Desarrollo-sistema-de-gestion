using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Desarrollo_de_un_Sistema_de_Gestión
{
    public partial class FrmReportes : Form
    {
        public FrmReportes()
        {
            InitializeComponent();
            CargarReportes();
        }
        

        private void CargarReportes()
        {
            Conexion con = new Conexion();

            try
            {
                con.cn.Open();

                SqlCommand cmdUsuarios =
                    new SqlCommand("SELECT COUNT(*) FROM Usuarios", con.cn);

                lblTotalUsuarios.Text =
                    cmdUsuarios.ExecuteScalar().ToString();

                SqlCommand cmdLibros =
                    new SqlCommand("SELECT COUNT(*) FROM Libros", con.cn);

                lblTotalLibros.Text =
                    cmdLibros.ExecuteScalar().ToString();

                SqlCommand cmdPrestados =
                    new SqlCommand("SELECT COUNT(*) FROM Prestamos", con.cn);

                lblLibrosPrestados.Text =
                    cmdPrestados.ExecuteScalar().ToString();

                SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT U.Nombre,
                         COUNT(*) AS TotalPrestamos
                  FROM Prestamos P
                  INNER JOIN Usuarios U
                  ON P.IdUsuario = U.IdUsuario
                  GROUP BY U.Nombre
                  ORDER BY COUNT(*) DESC",
                  con.cn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvTopUsuarios.DataSource = dt;

                con.cn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            CargarReportes();
        }        
            
        }
    }
