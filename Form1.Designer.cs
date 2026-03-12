namespace Laboratorio_De_Repaso3
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelTitulo = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.buttonCargarDatos = new System.Windows.Forms.Button();
            this.buttonOrdenar = new System.Windows.Forms.Button();
            this.buttonCuotaAlta = new System.Windows.Forms.Button();
            this.buttonCuotasBajas = new System.Windows.Forms.Button();
            this.buttonMayorCuota = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // labelTitulo
            // 
            this.labelTitulo.AutoSize = true;
            this.labelTitulo.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.labelTitulo.Location = new System.Drawing.Point(227, 23);
            this.labelTitulo.Name = "labelTitulo";
            this.labelTitulo.Size = new System.Drawing.Size(319, 16);
            this.labelTitulo.TabIndex = 1;
            this.labelTitulo.Text = "Control de Cuotas de Mantenimiento del Condominio";
            this.labelTitulo.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(389, 56);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(399, 353);
            this.dataGridView1.TabIndex = 2;
            // 
            // buttonCargarDatos
            // 
            this.buttonCargarDatos.Location = new System.Drawing.Point(61, 68);
            this.buttonCargarDatos.Name = "buttonCargarDatos";
            this.buttonCargarDatos.Size = new System.Drawing.Size(148, 38);
            this.buttonCargarDatos.TabIndex = 3;
            this.buttonCargarDatos.Text = "Cargar Datos";
            this.buttonCargarDatos.UseVisualStyleBackColor = true;
            this.buttonCargarDatos.Click += new System.EventHandler(this.buttonCargarDatos_Click);
            // 
            // buttonOrdenar
            // 
            this.buttonOrdenar.Location = new System.Drawing.Point(61, 142);
            this.buttonOrdenar.Name = "buttonOrdenar";
            this.buttonOrdenar.Size = new System.Drawing.Size(148, 38);
            this.buttonOrdenar.TabIndex = 4;
            this.buttonOrdenar.Text = "Ordenar por Cuota";
            this.buttonOrdenar.UseVisualStyleBackColor = true;
            this.buttonOrdenar.Click += new System.EventHandler(this.buttonOrdenar_Click);
            // 
            // buttonCuotaAlta
            // 
            this.buttonCuotaAlta.Location = new System.Drawing.Point(61, 214);
            this.buttonCuotaAlta.Name = "buttonCuotaAlta";
            this.buttonCuotaAlta.Size = new System.Drawing.Size(148, 38);
            this.buttonCuotaAlta.TabIndex = 5;
            this.buttonCuotaAlta.Text = "Mostrar Cuotas Altas";
            this.buttonCuotaAlta.UseVisualStyleBackColor = true;
            this.buttonCuotaAlta.Click += new System.EventHandler(this.buttonCuotaAlta_Click);
            // 
            // buttonCuotasBajas
            // 
            this.buttonCuotasBajas.Location = new System.Drawing.Point(61, 282);
            this.buttonCuotasBajas.Name = "buttonCuotasBajas";
            this.buttonCuotasBajas.Size = new System.Drawing.Size(148, 38);
            this.buttonCuotasBajas.TabIndex = 6;
            this.buttonCuotasBajas.Text = "Mostrar Cuotas Bajas";
            this.buttonCuotasBajas.UseVisualStyleBackColor = true;
            this.buttonCuotasBajas.Click += new System.EventHandler(this.buttonCuotasBajas_Click);
            // 
            // buttonMayorCuota
            // 
            this.buttonMayorCuota.Location = new System.Drawing.Point(61, 353);
            this.buttonMayorCuota.Name = "buttonMayorCuota";
            this.buttonMayorCuota.Size = new System.Drawing.Size(148, 38);
            this.buttonMayorCuota.TabIndex = 7;
            this.buttonMayorCuota.Text = "Cuota Total Mas Alta";
            this.buttonMayorCuota.UseVisualStyleBackColor = true;
            this.buttonMayorCuota.Click += new System.EventHandler(this.buttonMayorCuota_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonMayorCuota);
            this.Controls.Add(this.buttonCuotasBajas);
            this.Controls.Add(this.buttonCuotaAlta);
            this.Controls.Add(this.buttonOrdenar);
            this.Controls.Add(this.buttonCargarDatos);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.labelTitulo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTitulo;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button buttonCargarDatos;
        private System.Windows.Forms.Button buttonOrdenar;
        private System.Windows.Forms.Button buttonCuotaAlta;
        private System.Windows.Forms.Button buttonCuotasBajas;
        private System.Windows.Forms.Button buttonMayorCuota;
    }
}

