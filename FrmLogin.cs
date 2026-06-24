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
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            Conexion con = new Conexion();

            try
            {
                con.cn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Login WHERE Usuario=@Usuario AND Clave=@Clave",
                    con.cn);

                cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text);
                cmd.Parameters.AddWithValue("@Clave", txtClave.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    FrmMenu menu = new FrmMenu();
                    menu.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }

                con.cn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
