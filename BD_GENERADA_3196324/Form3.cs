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
    public partial class Form3 : Form
    {
        //VARIABLES
        private SqlConnection conn;

        private string sCn;

        private SqlDataAdapter da1;
        private SqlDataReader dr1;
        public Form3()
        {
            InitializeComponent();

            CONEXION cn = new CONEXION();
            cn.conec();
            sCn = cn.cadena;
            conn = new SqlConnection(sCn);
        }

        public void llenar()
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter("SELECT id_Cliente FROM CLIENTES", conn);
            da.Fill(ds, "CLIENTES");
            cbClientes.DataSource = ds.Tables[0].DefaultView;
            cbClientes.ValueMember = "id_Cliente";
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            llenar();
        }


        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                int idCliente;
                int idLibro;

                if (!Int32.TryParse(cbClientes.Text, out idCliente))
                {
                    MessageBox.Show("Por favor, seleccione o ingrese un ID de cliente valido.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (!Int32.TryParse(txtIdLibroPedido.Text, out idLibro))
                {
                    MessageBox.Show("Por favor, ingrese un ID de libro valido.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string insertPedido;
                insertPedido = "INSERT INTO PEDIDOS(id_Cliente, id_Libro, CantidadPedido, FechaPedido) ";
                insertPedido += "VALUES (@id_Cliente, @id_Libro, @CantidadPedido, @FechaPedido)";

                SqlCommand insert1 = new SqlCommand(insertPedido, conn);
                insert1.Parameters.Add(new SqlParameter("@id_Cliente", SqlDbType.Int));
                insert1.Parameters["@id_Cliente"].Value = idCliente;
                insert1.Parameters.Add(new SqlParameter("@id_Libro", SqlDbType.Int));
                insert1.Parameters["@id_Libro"].Value = idLibro;
                insert1.Parameters.Add(new SqlParameter("@CantidadPedido", SqlDbType.Int));
                insert1.Parameters["@CantidadPedido"].Value = Convert.ToInt32(nUDcant.Value);
                insert1.Parameters.Add(new SqlParameter("@FechaPedido", SqlDbType.VarChar, 70));
                insert1.Parameters["@FechaPedido"].Value = dTime1.Text;

                conn.Open();
                insert1.ExecuteNonQuery();
                cbClientes.Text = "";
                txtIdLibroPedido.Text = "";
                nUDcant.Value = 0;
                MessageBox.Show("REGISTRO AGREGADO...",
                    "Pedido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                conn.Close();
            }

            catch
            {
                MessageBox.Show("EL REGISTRO NO FUE AGREGADO...",
                    "ERROR",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cbClientes.Text = "";
            txtIdLibroPedido.Text = "";
            nUDcant.Value = 0;
            lblNombre.Text = "";
        }
        private void cbCliente_TextChanged(object sender, EventArgs e)
        {
            int numero;
            if (!Int32.TryParse(this.cbClientes.Text, out numero))
            {

            }
            else
            {
                try
                {
                    conn.Open();
                    int num1 = int.Parse(cbClientes.Text);
                    string seleccion;
                    seleccion = "SELECT * FROM CLIENTES WHERE id_Cliente = " +
                        num1;
                    da1 = new SqlDataAdapter(seleccion, conn);
                    SqlParameter prm = new SqlParameter("id_Cliente", SqlDbType.Int);

                    prm.Value = num1;
                    da1.SelectCommand.Parameters.Add(prm);
                    dr1 = da1.SelectCommand.ExecuteReader();
                    while (dr1.Read())
                    {
                        lblNombre.Visible = true;
                        lblNombre.Text = dr1["NombreCliente"].ToString().Trim();
                    }
                    conn.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex + "");
                }
                if (dr1 != null)
                {
                    dr1.Close();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Validar que el campo del ID no esté vacío
                if (string.IsNullOrEmpty(cbClientes.Text)) // O el TextBox/TxtId que uses para identificar el registro
                {
                    MessageBox.Show("Por favor, seleccione o ingrese el ID del registro a eliminar.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Pedir confirmación al usuario (Buena práctica de mantenimiento)
                DialogResult confirmacion = MessageBox.Show("¿Está seguro de que desea eliminar este registro?",
                    "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    conn.Open();

                    // Cambia 'PEDIDOS' e 'id_Pedido' por la tabla/campo que corresponda en cada formulario
                    string deleteQuery = "DELETE FROM PEDIDOS WHERE id_Cliente = @id_Cliente";

                    SqlCommand cmdEliminar = new SqlCommand(deleteQuery, conn);

                    // Configuramos el parámetro igual que en tus otros botones
                    cmdEliminar.Parameters.Add(new SqlParameter("@id_Cliente", SqlDbType.Int));
                    cmdEliminar.Parameters["@id_Cliente"].Value = cbClientes.Text;

                    int filasAfectadas = cmdEliminar.ExecuteNonQuery();
                    conn.Close();

                    // 3. Verificar si el registro realmente existía y fue borrado
                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("REGISTRO ELIMINADO CON ÉXITO...",
                            "Mantenimiento", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Aquí puedes llamar a tu método de limpiar campos o actualizar controles
                        btnLimpiar_Click(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("No se encontró ningún registro con ese ID.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("OCURRIÓ UN ERROR AL ELIMINAR: " + ex.Message,
                    "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Nos aseguramos de cerrar la conexión si quedó abierta por el error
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
    }
}
