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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            //LA CONEXION A USAR CON AUTENTICACION DE WINDOWS
            //INDICANDO LA BASE DE DATOS MASTER

            SqlConnection ccnn = new SqlConnection
            ("Server=" + "SAM\\SQLEXPRESS" + "; " + "database=master; integrated security=yes");

            //LA ORDEN T-SQL PARA CREAR LA BASE DE DATOS ES
            string CrearDB = "IF DB_ID('DB_Avanzada') IS NULL CREATE DATABASE DB_Avanzada;";

            //----------CREACION DE LA TABLA CLIENTES----------
            string tClientes = "USE DB_Avanzada;" +
                "IF OBJECT_ID('dbo.CLIENTES', 'U') IS NULL " +
                "CREATE TABLE CLIENTES(" +
                "id_Cliente int IDENTITY(1,1)," +
                "NombreCliente varchar(40)," +
                "CONSTRAINT PK_cliente PRIMARY KEY(id_Cliente));";

            //----------CREACION DE LA TABLA LIBROS----------
            string tLibros = "USE DB_Avanzada;" +
                "IF OBJECT_ID('dbo.LIBROS', 'U') IS NULL " +
                "CREATE TABLE LIBROS(" +
                "id_Libro int IDENTITY(1,1)," +
                "NombreLibro varchar(100)," +
                "CONSTRAINT PK_libro PRIMARY KEY(id_Libro));";

            //----------CREACION DE LA TABLA PEDIDOS----------
            string tPedidos = "USE DB_Avanzada;" +
                "IF OBJECT_ID('dbo.PEDIDOS', 'U') IS NULL " +
                "CREATE TABLE PEDIDOS(" +
                "id_Pedido int IDENTITY(1,1)," +
                "id_Cliente int not null," +
                "id_Libro int not null," +
                "CantidadPedido int," +
                "FechaPedido varchar(70)," +
                "CONSTRAINT PK_Pedido PRIMARY KEY(id_Pedido)," +
                "CONSTRAINT FK_Cliente FOREIGN KEY(id_Cliente) REFERENCES CLIENTES(id_Cliente)," +
                "CONSTRAINT FK_Libro FOREIGN KEY(id_Libro) REFERENCES LIBROS(id_Libro));" +
                "IF OBJECT_ID('dbo.PEDIDOS', 'U') IS NOT NULL AND COL_LENGTH('dbo.PEDIDOS', 'id_Libro') IS NULL " +
                "ALTER TABLE PEDIDOS ADD id_Libro int NULL;" +
                "IF OBJECT_ID('dbo.PEDIDOS', 'U') IS NOT NULL AND OBJECT_ID('dbo.FK_Libro', 'F') IS NULL " +
                "ALTER TABLE PEDIDOS WITH NOCHECK ADD CONSTRAINT FK_Libro FOREIGN KEY(id_Libro) REFERENCES LIBROS(id_Libro);";

            SqlCommand cmd = new SqlCommand(CrearDB, ccnn);
            SqlCommand cmd1 = new SqlCommand(tClientes, ccnn);
            SqlCommand cmd2 = new SqlCommand(tLibros, ccnn);
            SqlCommand cmd3 = new SqlCommand(tPedidos, ccnn);

            try
            {
                ccnn.Open();
                cmd.ExecuteNonQuery();
                cmd1.ExecuteNonQuery();
                cmd2.ExecuteNonQuery();
                cmd3.ExecuteNonQuery();
                ccnn.Close();
                MessageBox.Show("BASE DE DATOS" + "\nCREADA CORRECTAMENTE...", "GENERAR",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ERROR AL CREAR LA BASE DE DATOS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            Form2 formu1 = new Form2();
            formu1.Show();
            this.Hide();
        }

        private void btnPedidos_Click(object sender, EventArgs e)
        {
            Form3 formu1 = new Form3();
            formu1.Show();
            this.Hide();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLibros_Click(object sender, EventArgs e)
        {
            Form4 formu1 = new Form4();
            formu1.Show();
            this.Hide();
        }
    }
}
