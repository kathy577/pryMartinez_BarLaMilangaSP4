namespace pryMartinez_BarLaMilangaSP4
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            dgvVentas = new DataGridView();
            colMozos = new DataGridViewTextBoxColumn();
            colComidas = new DataGridViewTextBoxColumn();
            colBebidasalcohol = new DataGridViewTextBoxColumn();
            colBebidasSinAlcohol = new DataGridViewTextBoxColumn();
            colPostres = new DataGridViewTextBoxColumn();
            btnDatos = new Button();
            btnMozo = new Button();
            btnTotal = new Button();
            btnCerrar = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtMozoImporte = new TextBox();
            txtTotalGeneral = new TextBox();
            txtTotalComidas = new TextBox();
            txtTotalSinAlcohol = new TextBox();
            txtTotalConAlcohol = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtTotalPostres = new TextBox();
            label8 = new Label();
            tabpages = new TabControl();
            TabCarga = new TabPage();
            tabConsulta = new TabPage();
            txtNombre = new TextBox();
            label9 = new Label();
            btnLimpiar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            tabpages.SuspendLayout();
            TabCarga.SuspendLayout();
            tabConsulta.SuspendLayout();
            SuspendLayout();
            // 
            // dgvVentas
            // 
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentas.Columns.AddRange(new DataGridViewColumn[] { colMozos, colComidas, colBebidasalcohol, colBebidasSinAlcohol, colPostres });
            dgvVentas.Location = new Point(6, 16);
            dgvVentas.Name = "dgvVentas";
            dgvVentas.Size = new Size(523, 204);
            dgvVentas.TabIndex = 0;
            // 
            // colMozos
            // 
            colMozos.HeaderText = "Mozos";
            colMozos.Name = "colMozos";
            // 
            // colComidas
            // 
            colComidas.HeaderText = "Comidas";
            colComidas.Name = "colComidas";
            // 
            // colBebidasalcohol
            // 
            colBebidasalcohol.HeaderText = "Bebidas con alcohol ";
            colBebidasalcohol.Name = "colBebidasalcohol";
            // 
            // colBebidasSinAlcohol
            // 
            colBebidasSinAlcohol.HeaderText = "Bebidas sin Alcohol";
            colBebidasSinAlcohol.Name = "colBebidasSinAlcohol";
            // 
            // colPostres
            // 
            colPostres.HeaderText = "Postres";
            colPostres.Name = "colPostres";
            // 
            // btnDatos
            // 
            btnDatos.Location = new Point(418, 240);
            btnDatos.Name = "btnDatos";
            btnDatos.Size = new Size(111, 30);
            btnDatos.TabIndex = 1;
            btnDatos.Text = "Validar Datos";
            btnDatos.UseVisualStyleBackColor = true;
            btnDatos.Click += btnDatos_Click;
            // 
            // btnMozo
            // 
            btnMozo.Location = new Point(363, 79);
            btnMozo.Name = "btnMozo";
            btnMozo.Size = new Size(89, 28);
            btnMozo.TabIndex = 2;
            btnMozo.Text = "Mozo del Dia";
            btnMozo.UseVisualStyleBackColor = true;
            btnMozo.Click += button2_Click;
            // 
            // btnTotal
            // 
            btnTotal.Location = new Point(372, 245);
            btnTotal.Name = "btnTotal";
            btnTotal.Size = new Size(89, 26);
            btnTotal.TabIndex = 3;
            btnTotal.Text = "Totales";
            btnTotal.UseVisualStyleBackColor = true;
            btnTotal.Click += button3_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(473, 339);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(86, 24);
            btnCerrar.TabIndex = 4;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseMnemonic = false;
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += button4_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(283, 210);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 6;
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label3.Location = new Point(10, 166);
            label3.Name = "label3";
            label3.Size = new Size(90, 17);
            label3.TabIndex = 7;
            label3.Text = "Total General";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label4.Location = new Point(10, 202);
            label4.Name = "label4";
            label4.Size = new Size(96, 17);
            label4.TabIndex = 8;
            label4.Text = "Total Comidas";
            // 
            // txtMozoImporte
            // 
            txtMozoImporte.Location = new Point(341, 31);
            txtMozoImporte.Name = "txtMozoImporte";
            txtMozoImporte.Size = new Size(119, 23);
            txtMozoImporte.TabIndex = 10;
            txtMozoImporte.TextChanged += txtMozoImporte_TextChanged;
            // 
            // txtTotalGeneral
            // 
            txtTotalGeneral.Location = new Point(112, 164);
            txtTotalGeneral.Name = "txtTotalGeneral";
            txtTotalGeneral.Size = new Size(104, 23);
            txtTotalGeneral.TabIndex = 11;
            // 
            // txtTotalComidas
            // 
            txtTotalComidas.Location = new Point(112, 201);
            txtTotalComidas.Name = "txtTotalComidas";
            txtTotalComidas.Size = new Size(104, 23);
            txtTotalComidas.TabIndex = 12;
            txtTotalComidas.TextChanged += txtTotalComidas_TextChanged;
            // 
            // txtTotalSinAlcohol
            // 
            txtTotalSinAlcohol.Location = new Point(372, 164);
            txtTotalSinAlcohol.Name = "txtTotalSinAlcohol";
            txtTotalSinAlcohol.Size = new Size(100, 23);
            txtTotalSinAlcohol.TabIndex = 13;
            // 
            // txtTotalConAlcohol
            // 
            txtTotalConAlcohol.Location = new Point(372, 196);
            txtTotalConAlcohol.Name = "txtTotalConAlcohol";
            txtTotalConAlcohol.Size = new Size(100, 23);
            txtTotalConAlcohol.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label5.Location = new Point(254, 167);
            label5.Name = "label5";
            label5.Size = new Size(112, 17);
            label5.TabIndex = 15;
            label5.Text = "Total sin Alcohol";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label6.Location = new Point(254, 204);
            label6.Name = "label6";
            label6.Size = new Size(116, 17);
            label6.TabIndex = 16;
            label6.Text = "Total con Alcohol";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label7.Location = new Point(10, 249);
            label7.Name = "label7";
            label7.Size = new Size(88, 17);
            label7.TabIndex = 17;
            label7.Text = "Total Postres";
            // 
            // txtTotalPostres
            // 
            txtTotalPostres.Location = new Point(112, 243);
            txtTotalPostres.Name = "txtTotalPostres";
            txtTotalPostres.Size = new Size(100, 23);
            txtTotalPostres.TabIndex = 18;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(278, 34);
            label8.Name = "label8";
            label8.Size = new Size(57, 17);
            label8.TabIndex = 20;
            label8.Text = "Importe";
            label8.Click += label8_Click;
            // 
            // tabpages
            // 
            tabpages.Controls.Add(TabCarga);
            tabpages.Controls.Add(tabConsulta);
            tabpages.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabpages.Location = new Point(16, 12);
            tabpages.Name = "tabpages";
            tabpages.SelectedIndex = 0;
            tabpages.Size = new Size(543, 320);
            tabpages.TabIndex = 21;
            // 
            // TabCarga
            // 
            TabCarga.Controls.Add(btnDatos);
            TabCarga.Controls.Add(dgvVentas);
            TabCarga.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TabCarga.Location = new Point(4, 30);
            TabCarga.Name = "TabCarga";
            TabCarga.Padding = new Padding(3);
            TabCarga.Size = new Size(535, 286);
            TabCarga.TabIndex = 0;
            TabCarga.Text = "Carga ";
            TabCarga.UseVisualStyleBackColor = true;
            TabCarga.Click += tabPage1_Click;
            // 
            // tabConsulta
            // 
            tabConsulta.Controls.Add(txtNombre);
            tabConsulta.Controls.Add(label9);
            tabConsulta.Controls.Add(btnTotal);
            tabConsulta.Controls.Add(label8);
            tabConsulta.Controls.Add(txtMozoImporte);
            tabConsulta.Controls.Add(txtTotalConAlcohol);
            tabConsulta.Controls.Add(label6);
            tabConsulta.Controls.Add(btnMozo);
            tabConsulta.Controls.Add(txtTotalSinAlcohol);
            tabConsulta.Controls.Add(txtTotalPostres);
            tabConsulta.Controls.Add(label5);
            tabConsulta.Controls.Add(label3);
            tabConsulta.Controls.Add(label7);
            tabConsulta.Controls.Add(label4);
            tabConsulta.Controls.Add(txtTotalGeneral);
            tabConsulta.Controls.Add(txtTotalComidas);
            tabConsulta.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabConsulta.Location = new Point(4, 30);
            tabConsulta.Name = "tabConsulta";
            tabConsulta.Padding = new Padding(3);
            tabConsulta.Size = new Size(535, 286);
            tabConsulta.TabIndex = 2;
            tabConsulta.Text = "Consulta";
            tabConsulta.UseVisualStyleBackColor = true;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(151, 31);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 22;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(26, 33);
            label9.Name = "label9";
            label9.Size = new Size(119, 17);
            label9.TabIndex = 21;
            label9.Text = "Nombre del Mozo";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(376, 341);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 22;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PeachPuff;
            ClientSize = new Size(570, 375);
            Controls.Add(btnLimpiar);
            Controls.Add(tabpages);
            Controls.Add(label2);
            Controls.Add(btnCerrar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Bar la Milanga";
            Load += Form1_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            tabpages.ResumeLayout(false);
            TabCarga.ResumeLayout(false);
            tabConsulta.ResumeLayout(false);
            tabConsulta.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvVentas;
        private Button btnDatos;
        private Button btnMozo;
        private Button btnTotal;
        private Button btnCerrar;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtMozoImporte;
        private TextBox txtTotalGeneral;
        private TextBox txtTotalComidas;
        private TextBox txtTotalSinAlcohol;
        private TextBox txtTotalConAlcohol;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtTotalPostres;
        private Label label8;
        private TabControl tabpages;
        private TabPage TabCarga;
        private TabPage tabConsulta;
        private TextBox txtNombre;
        private Label label9;
        private DataGridViewTextBoxColumn colMozos;
        private DataGridViewTextBoxColumn colComidas;
        private DataGridViewTextBoxColumn colBebidasalcohol;
        private DataGridViewTextBoxColumn colBebidasSinAlcohol;
        private DataGridViewTextBoxColumn colPostres;
        private Button btnLimpiar;
    }
}
