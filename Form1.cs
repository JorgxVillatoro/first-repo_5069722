using System.Data;
using System.Data.OleDb;
namespace PELICULAS5069722
{
    public partial class Form1 : Form
    {
        OleDbConnection conexion = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\MINEDUCYT\Desktop\JORGE5069722\PELICULAS5069722.accdb");

        string sAccion = ""; // Variable global para almacenar la acción

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public void abrirConexion()
        {
            try
            {
                conexion.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\MINEDUCYT\Desktop\JORGE5069722\PELICULAS5069722.accdb;Persist Security Info=False";
                conexion.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }

        public void cerrarConexion()
        {
            if (conexion.State == ConnectionState.Open)
            {
                conexion.Close();
            }
        }

        private void butAceptar_Click(object sender, EventArgs e)
        {
            abrirConexion(); // ✅ abrir conexión

            if (sAccion == "Consulta")
            {
                try
                {
                    if (Convert.ToInt32(txtCodigo.Text) > 0)
                    {
                        String sConsulta = "SELECT Titulo, Duracion FROM Peliculas WHERE Codigo=" + txtCodigo.Text;

                        OleDbCommand oleComando = new OleDbCommand(sConsulta, conexion);
                        OleDbDataReader oleReader = oleComando.ExecuteReader();

                        if (oleReader.Read())
                        {
                            txtTitulo.Text = Convert.ToString(oleReader["Titulo"]);
                            txtDuracion.Text = Convert.ToString(oleReader["Duracion"]);
                        }
                        else
                        {
                            MessageBox.Show("El codigo introducido no existe");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Introducir un codigo valido antes de consultar");
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Introducir un codigo antes de consultar");
                }
            }
            else if (sAccion == "Alta")
            {
                try
                {
                    String sConsulta = "INSERT INTO Peliculas (Titulo, Duracion) VALUES ('"
                                       + txtTitulo.Text + "', " + txtDuracion.Text + ")";

                    OleDbCommand oleComando = new OleDbCommand();
                    oleComando.CommandType = CommandType.Text;
                    oleComando.CommandText = sConsulta;
                    oleComando.Connection = conexion;

                    oleComando.ExecuteNonQuery();

                    txtCodigo.Text = "";
                    txtTitulo.Text = "";
                    txtDuracion.Text = "";
                }
                catch (Exception)
                {
                    MessageBox.Show("Error en la insercion");
                }
            }
            else if (sAccion == "Baja")
            {
                try
                {
                    String sConsulta = "DELETE FROM Peliculas WHERE Codigo=" + txtCodigo.Text;

                    OleDbCommand oleComando = new OleDbCommand();
                    oleComando.CommandType = CommandType.Text;
                    oleComando.CommandText = sConsulta;
                    oleComando.Connection = conexion;

                    oleComando.ExecuteNonQuery();

                    txtCodigo.Text = "";
                    txtTitulo.Text = "";
                    txtDuracion.Text = "";
                }
                catch (Exception)
                {
                    MessageBox.Show("Error en el borrado");
                }
            }
            else if (sAccion == "Modificacion")
            {
                try
                {
                    String sConsulta = "UPDATE Peliculas SET Titulo='" + txtTitulo.Text +
                                       "', Duracion=" + txtDuracion.Text +
                                       " WHERE Codigo=" + txtCodigo.Text;

                    OleDbCommand oleComando = new OleDbCommand();
                    oleComando.CommandType = CommandType.Text;
                    oleComando.CommandText = sConsulta;
                    oleComando.Connection = conexion;

                    oleComando.ExecuteNonQuery();

                    txtCodigo.Text = "";
                    txtTitulo.Text = "";
                    txtDuracion.Text = "";
                }
                catch (Exception)
                {
                    MessageBox.Show("Error al modificar");
                }
            }

            cerrarConexion(); // ✅ cerrar conexión

            sAccion = "";

            activarAcciones();
        }

        private void butCancelar_Click(object sender, EventArgs e)
        {
            activarAcciones();
        }

        private void butConsulta_Click(object sender, EventArgs e)
        {
            sAccion = "Consulta";
            desactivarAcciones();
        }

        private void butAlta_Click(object sender, EventArgs e)
        {
            sAccion = "Alta";

            txtCodigo.Text = "";
            txtTitulo.Text = "";
            txtDuracion.Text = "";

            desactivarAcciones();
        }

        private void butBaja_Click(object sender, EventArgs e)
        {
            sAccion = "Baja";
            desactivarAcciones();
        }

        private void ButModificacion_Click(object sender, EventArgs e)
        {
            sAccion = "Modificacion";
            desactivarAcciones();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            activarAcciones();
        }

        private void butSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void desactivarAcciones()
        {
            butConsulta.Enabled = false;
            butAlta.Enabled = false;
            butBaja.Enabled = false;
            ButModificacion.Enabled = false;

            butAceptar.Enabled = true;
            butCancelar.Enabled = true;
        }

        private void activarAcciones()
        {
            butConsulta.Enabled = true;
            butAlta.Enabled = true;
            butBaja.Enabled = true;
            ButModificacion.Enabled = true;

            butAceptar.Enabled = false;
            butCancelar.Enabled = false;

            sAccion = "";
        }

        private void txtTitulo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDuracion_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
