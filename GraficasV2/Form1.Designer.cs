namespace GraficasV2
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
            cmbFiltroGenero = new ComboBox();
            dgvDatos = new DataGridView();
            btnCargar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // cmbFiltroGenero
            // 
            cmbFiltroGenero.FormattingEnabled = true;
            cmbFiltroGenero.Location = new Point(62, 531);
            cmbFiltroGenero.Name = "cmbFiltroGenero";
            cmbFiltroGenero.Size = new Size(289, 23);
            cmbFiltroGenero.TabIndex = 0;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(12, 32);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.Size = new Size(665, 451);
            dgvDatos.TabIndex = 1;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(390, 531);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(212, 31);
            btnCargar.TabIndex = 2;
            btnCargar.Text = "Cargar";
            btnCargar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1438, 807);
            Controls.Add(btnCargar);
            Controls.Add(dgvDatos);
            Controls.Add(cmbFiltroGenero);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbFiltroGenero;
        private DataGridView dgvDatos;
        private Button btnCargar;
    }
}
