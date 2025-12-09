using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ReservaButacas
{
    public partial class Form2 : Form
    {
        List<int> butacasSeleccionadas;
        public Form2()
        {
            InitializeComponent();
        }

        public Form2(List<int> butacas)
        {
            InitializeComponent();
            butacasSeleccionadas = butacas;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Muestra al usuario qué butacas reservó
            label1.Text = "Butacas seleccionadas: " + string.Join(", ", butacasSeleccionadas);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = textBox1.Text;

            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Debe ingresar un nombre", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SQLiteConnection conn = new SQLiteConnection("Data Source=butacas.db;Version=3;");
                conn.Open();
                string query = "INSERT INTO reserva (Nombre, IdButaca, Fecha) VALUES (@nombre, @id, @fecha);";

                // Inserta una fila por cada butaca seleccionada
                foreach (int id in butacasSeleccionadas)
                {
                    SQLiteCommand cmd = new SQLiteCommand();
                    cmd.Connection = conn;
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@fecha", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}