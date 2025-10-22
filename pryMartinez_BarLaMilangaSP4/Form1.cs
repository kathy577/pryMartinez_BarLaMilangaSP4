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
            cmbMozos.Items.AddRange(mozos);
            cmbMozos.SelectedIndex = 0;

            dgvVentas.ColumnCount = categorias.Length;
            for (int i = 0; i < categorias.Length; i++)
                dgvVentas.Columns[i].Name = categorias[i];

            dgvVentas.RowCount = 1;
        }




        private void btnValidarDatos_Click(object sender, EventArgs e)
        {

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
}
