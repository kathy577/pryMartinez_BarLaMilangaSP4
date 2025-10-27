namespace pryMartinez_BarLaMilangaSP4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string[] mozos = { "Julio", "Esteban", "Javier", "Gonzalo", "Alberto" };
        string[] categorias = { "Comidas", "Bebidas sin alcohol", "Bebidas con alcohol", "Postres" };
        float[,] ventas = new float[5, 4];
        bool[] mozoCargado = new bool[5];
        private void Form1_Load(object sender, EventArgs e)
        {
            dgvVentas.ColumnCount = categorias.Length;
            for (int i = 0; i < categorias.Length; i++)
                dgvVentas.Columns[i].Name = categorias[i];

            dgvVentas.RowCount = mozos.Length;
            for (int i = 0; i < mozos.Length; i++)
                dgvVentas.Rows[i].HeaderCell.Value = mozos[i];
            dgvVentas.RowHeadersVisible = true;
        }




        private void btnValidarDatos_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dgvVentas.RowCount; i++)
            {
                for (int j = 0; j < dgvVentas.ColumnCount; j++)
                {
                    object celda = dgvVentas.Rows[i].Cells[j].Value;
                    if (celda == null || string.IsNullOrWhiteSpace(celda.ToString()))
                    {
                        MessageBox.Show($"Falta dato en fila {i + 1}, columna {categorias[j]}.");
                        btnMozo.Enabled = false; // Mozo del día
                        btnTotal.Enabled = false; // Totales
                        return;
                    }

                    if (!float.TryParse(celda.ToString(), out float valor))
                    {
                        MessageBox.Show($"Dato inválido en fila {i + 1}, columna {categorias[j]}.");
                        btnMozo.Enabled = false;
                        btnTotal.Enabled = false;
                        return;
                    }

                    ventas[i, j] = valor;
                }
            }

            MessageBox.Show("Todos los datos son válidos.");
            btnMozo.Enabled = true;
            btnTotal.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int mejorMozo = 0;
            float maxTotal = 0;

            for (int i = 0; i < ventas.GetLength(0); i++)
            {
                float total = 0;
                for (int j = 0; j < ventas.GetLength(1); j++)
                    total += ventas[i, j];

                if (total > maxTotal)
                {
                    maxTotal = total;
                    mejorMozo = i;
                }
            }

            txtNombre.Text = mozos[mejorMozo];
            txtMozoImporte.Text = maxTotal.ToString("F2");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            float totalGeneral = 0;
            float[] totalesPorCategoria = new float[4];

            for (int i = 0; i < ventas.GetLength(0); i++)
            {
                for (int j = 0; j < ventas.GetLength(1); j++)
                {
                    totalGeneral += ventas[i, j];
                    totalesPorCategoria[j] += ventas[i, j];
                }
            }

            txtTotalGeneral.Text = totalGeneral.ToString("F2");
            txtTotalComidas.Text = totalesPorCategoria[0].ToString("F2");
            txtTotalSinAlcohol.Text = totalesPorCategoria[1].ToString("F2");
            txtTotalConAlcohol.Text = totalesPorCategoria[2].ToString("F2");
            txtTotalPostres.Text = totalesPorCategoria[3].ToString("F2");

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtTotalComidas_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMozoImporte_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbMozos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnDatos_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            int index = cmbMozos.SelectedIndex;
            for (int j = 0; j < dgvVentas.ColumnCount; j++)
            {
                string celda = dgvVentas.Rows[0].Cells[j].Value?.ToString();
                if (!float.TryParse(celda, out float valor))
                {
                    MessageBox.Show($"Error en categoría {categorias[j]}. Ingrese un número válido.");
                    return;
                }
                ventas[index, j] = valor;
            }

            mozoCargado[index] = true;
            lstMozo.Text = $"Datos guardados para {mozos[index]}";
        }
    }
    
}
