using System.Data.SQLite;

namespace ReservaButacas
{
    public partial class Form1 : Form
    {
        int totalButacas = 20;
        List<int> butacasSeleccionadas = new List<int>();
        List<Button> listaButacas = new List<Button>();
        public Form1()
        {
            InitializeComponent();
        }

        private void butaca_Click(object sender, EventArgs e)
        {
            // Convierte el objeto que envió el evento en un botón
            Button bt = sender as Button;
            // Obtiene el número de butaca que representa este botón
            int id = (int)bt.Tag;

            if (bt.BackColor == Color.Red)
            {
                MessageBox.Show("Esta butaca ya está reservada.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Estados: Gris=Libre, Amarillo=Seleccionada, Rojo=Reservada
            // Si está libre (gris), lo marca como seleccionada (amarillo)
            if (bt.BackColor == Color.LightGray)
            {
                bt.BackColor = Color.Yellow;
                // Guarda su ID en la lista
                butacasSeleccionadas.Add(id);
            }
            else if (bt.BackColor == Color.Yellow) // Si ya estaba seleccionada
            {
                bt.BackColor = Color.LightGray; // Vuelve a libre
                butacasSeleccionadas.Remove(id); // La quita de la lista
            }

            // Habilita el botón "Reservar" si hay al menos una butaca seleccionada
            button1.Enabled = butacasSeleccionadas.Count > 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            crearButacas();
            cargarButacas();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Abre el Form2 y le pasa las butacas seleccionadas
            Form2 frm = new Form2(butacasSeleccionadas);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                actualizarColores();
                cargarButacas();
                butacasSeleccionadas.Clear();
            }
        }

        // Crea los botones de butacas en pantalla
        private void crearButacas()
        {
            // Limpia los botones previos
            flowLayoutPanel1.Controls.Clear();
            listaButacas.Clear();

            for (int i = 0; i < totalButacas; i++)
            {
                Button bt = new Button();
                bt.Text = (i + 1).ToString();
                bt.Width = 60;
                bt.Height = 60;
                bt.Tag = i + 1;
                bt.BackColor = Color.LightGray;
                bt.Click += butaca_Click;

                flowLayoutPanel1.Controls.Add(bt);
                listaButacas.Add(bt);
            }

            SQLiteConnection conn = new SQLiteConnection("Data Source=butacas.db;Version=3;");
            conn.Open();
            string query = "SELECT IdButaca FROM reserva;";
            SQLiteCommand cmd = new SQLiteCommand();
            cmd.Connection = conn;
            cmd.CommandText = query;
            SQLiteDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int id = reader.GetInt32(0);

                // Las butacas reservadas se ponen en rojo
                if (id > 0 && id <= listaButacas.Count)
                {
                    listaButacas[id - 1].BackColor = Color.Red;
                }
            }
            conn.Close();
        }

        private void cargarButacas()
        {
            listView1.Items.Clear();

            SQLiteConnection conn = new SQLiteConnection("Data Source=butacas.db;Version=3;");
            conn.Open();
            string query = "SELECT id, Nombre, IdButaca, Fecha FROM reserva ORDER BY IdButaca ASC;";
            SQLiteCommand cmd = new SQLiteCommand();
            cmd.Connection = conn;
            cmd.CommandText = query;
            SQLiteDataReader reader = cmd.ExecuteReader();

            // Por cada reserva de la base de datos, agrega un elemento al ListView
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string nombre = reader.GetString(1);
                int idButaca = reader.GetInt32(2);
                DateTime fecha = reader.GetDateTime(3);

                ListViewItem item = new ListViewItem(nombre);
                item.SubItems.Add(idButaca.ToString());
                item.SubItems.Add(fecha.ToString("dd/MM/yyyy HH:mm"));
                item.Tag = id;
                listView1.Items.Add(item);
            }
        }

        // Habilita el botón “Cancelar Reserva” solo si hay una seleccionada
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            button2.Enabled = listView1.SelectedItems.Count > 0;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Obtiene la reserva seleccionada
            ListViewItem item = listView1.SelectedItems[0];
            int idReserva = (int)item.Tag;
            int idButaca = int.Parse(item.SubItems[1].Text);

            DialogResult dr = MessageBox.Show("Estas a punto de cancelar la reserva de la butaca " + idButaca, "Advertencia", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (dr == DialogResult.OK)
            {
                SQLiteConnection conn = new SQLiteConnection("Data Source=butacas.db;Version=3;");
                conn.Open();
                string query = "DELETE FROM reserva WHERE id = @id;";
                SQLiteCommand cmd = new SQLiteCommand();
                cmd.Connection = conn;
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@id", idReserva);
                cmd.ExecuteNonQuery();
                conn.Close();

                // Elimina la reserva del ListView
                listView1.Items.Remove(item);

                // Cambia el color de la butaca a libre (gris)
                if (idButaca > 0 && idButaca <= listaButacas.Count)
                {
                    listaButacas[idButaca - 1].BackColor = Color.LightGray;
                }
            }
        }

        private void actualizarColores()
        {
            // Primero todas libres
            foreach (Button bt in listaButacas)
            {
                bt.BackColor = Color.LightGray;
            }

            // Luego marca las reservadas en rojo
            SQLiteConnection conn = new SQLiteConnection("Data Source=butacas.db;Version=3;");
            conn.Open();
            string query = "SELECT IdButaca FROM reserva;";
            SQLiteCommand cmd = new SQLiteCommand();
            cmd.Connection = conn;
            cmd.CommandText = query;
            SQLiteDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                if (id > 0 && id <= listaButacas.Count)
                {
                    listaButacas[id - 1].BackColor = Color.Red;
                }
            }
            conn.Close();
        }
    }
}
