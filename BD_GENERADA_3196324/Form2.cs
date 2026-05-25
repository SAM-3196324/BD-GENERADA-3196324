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
namespace BD_GENERADA_3196324
{
    public partial class Form2 : Form
    {
        //VARIABLES
        private SqlConnection conn;
        private SqlCommand insert1;
        private string sCn;
        public Form2()
        {
            InitializeComponent();

            //OBJETO DE CONEXION
            CONEXION cn = new CONEXION();

            //ACCESO A LA FUNCION CONEC DE LA BASE CONEXION
            cn.conec();

            //VARIABLE PARA LA CADENA DE CONEXION
            sCn = cn.cadena;

            //CONEXION
            conn = new SqlConnection(sCn);
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                //VARIABLE INSERTAR
                string insertClientes;
                insertClientes = "INSERT INTO CLIENTES(NombreCliente)";
                insertClientes += "VALUES (@nombreClientes)";

                insert1 = new SqlCommand(insertClientes, conn);
                insert1.Parameters.Add(new SqlParameter("@nombreClientes", SqlDbType.VarChar));

                insert1.Parameters["@nombreClientes"].Value = txtCliente.Text;
                insert1.ExecuteNonQuery();
                txtCliente.Clear();

                MessageBox.Show("REGISTRO INGRESADO...", "INGRESAR", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conn.Close();
            }
            catch
            {
                MessageBox.Show("EL REGISTRO NO FUE INGRESADO...",
                "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCliente.Clear();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Form1 formu1 = new Form1();
            formu1.Show();
            this.Hide();
        }
    }
}
