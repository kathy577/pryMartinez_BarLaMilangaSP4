namespace pryMartinez_BarLaMilangaSP4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string[] mozosIngresados = new string[5];
        float[,] ventas = new float[5, 4];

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


            txtNombre.Text = mozosIngresados[mejorMozo];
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
            List<string> errores = new List<string>();
            int mozosValidos = 0;

            for (int i = 0; i < dgvVentas.RowCount; i++)
            {
                object nombre = dgvVentas.Rows[i].Cells[0].Value;

                // Si no hay nombre, se ignora toda la fila
                if (nombre == null || string.IsNullOrWhiteSpace(nombre.ToString()))
                    continue;

                mozosIngresados[i] = nombre.ToString();
                bool filaValida = true;

                for (int j = 1; j < dgvVentas.ColumnCount; j++)
                {
                    object celda = dgvVentas.Rows[i].Cells[j].Value;
                    if (celda == null || string.IsNullOrWhiteSpace(celda.ToString()))
                    {
                        errores.Add($"Falta dato en fila {i + 1}, columna {dgvVentas.Columns[j].HeaderText}.");
                        filaValida = false;
                    }
                    else if (!float.TryParse(celda.ToString(), out float valor))
                    {
                        errores.Add($"Dato inválido en fila {i + 1}, columna {dgvVentas.Columns[j].HeaderText}.");
                        filaValida = false;
                    }
                    else
                    {
                        ventas[i, j - 1] = valor;
                    }
                }

                if (filaValida)
                    mozosValidos++;
            }

            if (mozosValidos == 0)
            {
                MessageBox.Show("No se ingresó ningún mozo válido.");
                btnMozo.Enabled = false;
                btnTotal.Enabled = false;
                return;
            }

            if (errores.Count > 0)
            {
                string mensaje = " Se encontraron los siguientes errores:\n\n" + string.Join("\n", errores);
                MessageBox.Show(mensaje);
                btnMozo.Enabled = false;
                btnTotal.Enabled = false;
            }
            else
            {
                MessageBox.Show($"Datos validados correctamente. Se ingresaron {mozosValidos} mozo(s).");
                btnMozo.Enabled = true;
                btnTotal.Enabled = true;
            }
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

        private void Form1_Load_1(object sender, EventArgs e)
        {
            dgvVentas.AllowUserToAddRows = false;

            dgvVentas.ColumnCount = 5;
            dgvVentas.Columns[0].Name = "Mozo";
            dgvVentas.Columns[1].Name = "Comidas";
            dgvVentas.Columns[2].Name = "Bebidas sin alcohol";
            dgvVentas.Columns[3].Name = "Bebidas con alcohol";
            dgvVentas.Columns[4].Name = "Postres";

            dgvVentas.RowCount = 5;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiar grilla
            for (int i = 0; i < dgvVentas.RowCount; i++)
            {
                for (int j = 0; j < dgvVentas.ColumnCount; j++)
                {
                    dgvVentas.Rows[i].Cells[j].Value = "";
                }
            }

            // Reiniciar arreglos
            for (int i = 0; i < mozosIngresados.Length; i++)
                mozosIngresados[i] = "";

            for (int i = 0; i < ventas.GetLength(0); i++)
            {
                for (int j = 0; j < ventas.GetLength(1); j++)
                    ventas[i, j] = 0;
            }

            // Limpiar TextBox
            txtNombre.Text = "";
            txtMozoImporte.Text = "";
            txtTotalGeneral.Text = "";
            txtTotalComidas.Text = "";
            txtTotalSinAlcohol.Text = "";
            txtTotalConAlcohol.Text = "";
            txtTotalPostres.Text = "";

            // Desactivar botones
            btnMozo.Enabled = false;
            btnTotal.Enabled = false;

            MessageBox.Show("🧹 Datos limpiados correctamente.");
        }
    }

}
