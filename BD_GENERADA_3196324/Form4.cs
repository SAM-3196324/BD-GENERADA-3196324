using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BD_GENERADA_3196324
{
    public partial class Form4 : Form
    {
        private SqlConnection conn;
        private string sCn;

        public Form4()
        {
            InitializeComponent();
            // Reutilizamos tu clase de conexión existente
            CONEXION cn = new CONEXION();
            cn.conec();
            sCn = cn.cadena;
            conn = new SqlConnection(sCn);
        }

        private void btnIngresar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitulo.Text))
                {
                    MessageBox.Show("Por favor, ingrese el nombre del libro.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string insertLibro = "INSERT INTO LIBROS (NombreLibro) VALUES (@NombreLibro)";

                SqlCommand cmd = new SqlCommand(insertLibro, conn);

                cmd.Parameters.Add(new SqlParameter("@NombreLibro", SqlDbType.VarChar, 100));
                cmd.Parameters["@NombreLibro"].Value = txtTitulo.Text.Trim();

                conn.Open();

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("LIBRO AGREGADO...", "Mantenimiento Libros", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("EL REGISTRO NO FUE AGREGADO: " + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void LimpiarCampos()
        {
            txtIdLibro.Text = "";
            txtTitulo.Text = "";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {

            txtIdLibro.Text = "";
            txtTitulo.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Validar que el campo del ID del libro no esté vacío
                if (string.IsNullOrEmpty(txtIdLibro.Text))
                {
                    MessageBox.Show("Por favor, ingrese el ID del libro que desea eliminar.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Pedir confirmación al usuario antes de borrar de la base de datos
                DialogResult confirmacion = MessageBox.Show("¿Está seguro de que desea eliminar este libro?",
                    "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    // Abrimos la conexión que ya declaraste a nivel de clase
                    conn.Open();

                    // Sentencia SQL para eliminar por ID
                    string deleteQuery = "DELETE FROM LIBROS WHERE id_Libro = @id_Libro";

                    SqlCommand cmdEliminar = new SqlCommand(deleteQuery, conn);

                    // Configuramos el parámetro de forma segura
                    cmdEliminar.Parameters.Add(new SqlParameter("@id_Libro", SqlDbType.Int));
                    cmdEliminar.Parameters["@id_Libro"].Value = txtIdLibro.Text;

                    // Ejecutamos la consulta y guardamos cuántas filas se borraron
                    int filasAfectadas = cmdEliminar.ExecuteNonQuery();
                    conn.Close();

                    // 3. Verificar si el libro realmente existía
                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("EL LIBRO FUE ELIMINADO CON ÉXITO...",
                            "Mantenimiento Libros", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Limpiamos los TextBoxes después de borrar llamando a tu método de limpiar
                        btnLimpiar_Click(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("No se encontró ningún libro registrado con ese ID.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("EL REGISTRO NO PUESTO SER ELIMINADO: " + ex.Message,
                    "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Si ocurre un error, nos aseguramos de que la conexión no se quede abierta bloqueando la BD
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            // 1. Creamos una nueva instancia del formulario principal
            Form1 menuPrincipal = new Form1();

            // 2. Lo mostramos en pantalla
            menuPrincipal.Show();

            // 3. Cerramos el formulario de libros actual
            this.Close();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            //------------------CREACION DE LA TABLA CLIENTES------------------
            string tClientes = "USE DB_Avanzada;" +
                "CREATE TABLE CLIENTES(" +
                "id_Cliente int IDENTITY(1,1)," +
                "NombreCliente varchar(40)," +
                "CONSTRAINT PK_cliente PRIMARY KEY(id_Cliente));";

            //------------------CREACION DE LA TABLA LIBROS------------------
            string tLibros = "USE DB_Avanzada;" +
                "CREATE TABLE LIBROS(" +
                "id_Libro int IDENTITY(1,1)," +
                "NombreLibro varchar(100)," +
                "CONSTRAINT PK_libro PRIMARY KEY(id_Libro));";

            //------------------CREACION DE LA TABLA PEDIDOS------------------
            string tPedidos = "USE DB_Avanzada;" +
                "CREATE TABLE PEDIDOS(" +
                "id_Pedido int IDENTITY(1,1)," +
                "id_Cliente int not null," +
                "id_Libro int not null," +
                "CantidadPedido int," +
                "FechaPedido varchar(70)," +
                "CONSTRAINT PK_Pedido PRIMARY KEY(id_Pedido)," +
                "CONSTRAINT FK_Cliente FOREIGN KEY(id_Cliente) REFERENCES CLIENTES(id_Cliente)," +
                "CONSTRAINT FK_Libro FOREIGN KEY(id_Libro) REFERENCES LIBROS(id_Libro));";
        }
    }
}
