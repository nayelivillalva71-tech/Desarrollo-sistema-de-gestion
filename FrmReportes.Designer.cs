namespace Desarrollo_de_un_Sistema_de_Gestión
{
    partial class FrmReportes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTotalUsuarios = new System.Windows.Forms.Label();
            this.lblTotalLibros = new System.Windows.Forms.Label();
            this.lblLibrosPrestados = new System.Windows.Forms.Label();
            this.dgvTopUsuarios = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopUsuarios)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTotalUsuarios
            // 
            this.lblTotalUsuarios.AutoSize = true;
            this.lblTotalUsuarios.Location = new System.Drawing.Point(31, 13);
            this.lblTotalUsuarios.Name = "lblTotalUsuarios";
            this.lblTotalUsuarios.Size = new System.Drawing.Size(111, 20);
            this.lblTotalUsuarios.TabIndex = 0;
            this.lblTotalUsuarios.Text = "Total Usuarios";
            // 
            // lblTotalLibros
            // 
            this.lblTotalLibros.AutoSize = true;
            this.lblTotalLibros.Location = new System.Drawing.Point(35, 62);
            this.lblTotalLibros.Name = "lblTotalLibros";
            this.lblTotalLibros.Size = new System.Drawing.Size(91, 20);
            this.lblTotalLibros.TabIndex = 1;
            this.lblTotalLibros.Text = "Total Libros";
            // 
            // lblLibrosPrestados
            // 
            this.lblLibrosPrestados.AutoSize = true;
            this.lblLibrosPrestados.Location = new System.Drawing.Point(35, 109);
            this.lblLibrosPrestados.Name = "lblLibrosPrestados";
            this.lblLibrosPrestados.Size = new System.Drawing.Size(127, 20);
            this.lblLibrosPrestados.TabIndex = 2;
            this.lblLibrosPrestados.Text = "Libros prestados";
            // 
            // dgvTopUsuarios
            // 
            this.dgvTopUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTopUsuarios.Location = new System.Drawing.Point(35, 153);
            this.dgvTopUsuarios.Name = "dgvTopUsuarios";
            this.dgvTopUsuarios.RowHeadersWidth = 62;
            this.dgvTopUsuarios.RowTemplate.Height = 28;
            this.dgvTopUsuarios.Size = new System.Drawing.Size(753, 195);
            this.dgvTopUsuarios.TabIndex = 3;
            // 
            // FrmReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvTopUsuarios);
            this.Controls.Add(this.lblLibrosPrestados);
            this.Controls.Add(this.lblTotalLibros);
            this.Controls.Add(this.lblTotalUsuarios);
            this.Name = "FrmReportes";
            this.Text = "FrmReportes";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopUsuarios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTotalUsuarios;
        private System.Windows.Forms.Label lblTotalLibros;
        private System.Windows.Forms.Label lblLibrosPrestados;
        private System.Windows.Forms.DataGridView dgvTopUsuarios;
    }
}