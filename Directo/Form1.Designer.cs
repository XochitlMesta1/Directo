namespace Directo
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
            this.dgvDatos = new System.Windows.Forms.DataGridView();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.dgvPropiedades = new System.Windows.Forms.DataGridView();
            this.btnCrearArchivo = new System.Windows.Forms.Button();
            this.btnOrganizarArchivo = new System.Windows.Forms.Button();
            this.btnVerPropiedades = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnMover = new System.Windows.Forms.Button();
            this.btnCopiar = new System.Windows.Forms.Button();
            this.btnOrganizarCarpeta = new System.Windows.Forms.Button();
            this.dgvArchivos = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPropiedades)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArchivos)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDatos
            // 
            this.dgvDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDatos.Location = new System.Drawing.Point(13, 45);
            this.dgvDatos.Name = "dgvDatos";
            this.dgvDatos.RowHeadersWidth = 62;
            this.dgvDatos.RowTemplate.Height = 28;
            this.dgvDatos.Size = new System.Drawing.Size(474, 269);
            this.dgvDatos.TabIndex = 0;
            // 
            // dgvPropiedades
            // 
            this.dgvPropiedades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPropiedades.Location = new System.Drawing.Point(510, 45);
            this.dgvPropiedades.Name = "dgvPropiedades";
            this.dgvPropiedades.RowHeadersWidth = 62;
            this.dgvPropiedades.RowTemplate.Height = 28;
            this.dgvPropiedades.Size = new System.Drawing.Size(369, 269);
            this.dgvPropiedades.TabIndex = 1;
            // 
            // btnCrearArchivo
            // 
            this.btnCrearArchivo.Location = new System.Drawing.Point(13, 367);
            this.btnCrearArchivo.Name = "btnCrearArchivo";
            this.btnCrearArchivo.Size = new System.Drawing.Size(111, 59);
            this.btnCrearArchivo.TabIndex = 2;
            this.btnCrearArchivo.Text = "Crear Archivo";
            this.btnCrearArchivo.UseVisualStyleBackColor = true;
            this.btnCrearArchivo.Click += new System.EventHandler(this.btnCrearArchivo_Click);
            // 
            // btnOrganizarArchivo
            // 
            this.btnOrganizarArchivo.Location = new System.Drawing.Point(284, 432);
            this.btnOrganizarArchivo.Name = "btnOrganizarArchivo";
            this.btnOrganizarArchivo.Size = new System.Drawing.Size(111, 53);
            this.btnOrganizarArchivo.TabIndex = 3;
            this.btnOrganizarArchivo.Text = "Organizar Archivo";
            this.btnOrganizarArchivo.UseVisualStyleBackColor = true;
            this.btnOrganizarArchivo.Click += new System.EventHandler(this.btnOrganizarArchivo_Click_1);
            // 
            // btnVerPropiedades
            // 
            this.btnVerPropiedades.Location = new System.Drawing.Point(152, 432);
            this.btnVerPropiedades.Name = "btnVerPropiedades";
            this.btnVerPropiedades.Size = new System.Drawing.Size(111, 53);
            this.btnVerPropiedades.TabIndex = 4;
            this.btnVerPropiedades.Text = "Ver Propiedades";
            this.btnVerPropiedades.UseVisualStyleBackColor = true;
            this.btnVerPropiedades.Click += new System.EventHandler(this.btnVerPropiedades_Click_1);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(13, 432);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(111, 47);
            this.btnEliminar.TabIndex = 5;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click_1);
            // 
            // btnMover
            // 
            this.btnMover.Location = new System.Drawing.Point(284, 367);
            this.btnMover.Name = "btnMover";
            this.btnMover.Size = new System.Drawing.Size(111, 47);
            this.btnMover.TabIndex = 6;
            this.btnMover.Text = "Mover";
            this.btnMover.UseVisualStyleBackColor = true;
            this.btnMover.Click += new System.EventHandler(this.btnMover_Click_1);
            // 
            // btnCopiar
            // 
            this.btnCopiar.Location = new System.Drawing.Point(152, 367);
            this.btnCopiar.Name = "btnCopiar";
            this.btnCopiar.Size = new System.Drawing.Size(111, 47);
            this.btnCopiar.TabIndex = 7;
            this.btnCopiar.Text = "Copiar";
            this.btnCopiar.UseVisualStyleBackColor = true;
            this.btnCopiar.Click += new System.EventHandler(this.btnCopiar_Click);
            // 
            // btnOrganizarCarpeta
            // 
            this.btnOrganizarCarpeta.Location = new System.Drawing.Point(411, 367);
            this.btnOrganizarCarpeta.Name = "btnOrganizarCarpeta";
            this.btnOrganizarCarpeta.Size = new System.Drawing.Size(111, 59);
            this.btnOrganizarCarpeta.TabIndex = 8;
            this.btnOrganizarCarpeta.Text = "Organizar Carpeta";
            this.btnOrganizarCarpeta.UseVisualStyleBackColor = true;
            this.btnOrganizarCarpeta.Click += new System.EventHandler(this.btnOrganizarCarpeta_Click_1);
            // 
            // dgvArchivos
            // 
            this.dgvArchivos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvArchivos.Location = new System.Drawing.Point(542, 332);
            this.dgvArchivos.Name = "dgvArchivos";
            this.dgvArchivos.RowHeadersWidth = 62;
            this.dgvArchivos.RowTemplate.Height = 28;
            this.dgvArchivos.Size = new System.Drawing.Size(337, 282);
            this.dgvArchivos.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(906, 651);
            this.Controls.Add(this.dgvArchivos);
            this.Controls.Add(this.btnOrganizarCarpeta);
            this.Controls.Add(this.btnCopiar);
            this.Controls.Add(this.btnMover);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnVerPropiedades);
            this.Controls.Add(this.btnOrganizarArchivo);
            this.Controls.Add(this.btnCrearArchivo);
            this.Controls.Add(this.dgvPropiedades);
            this.Controls.Add(this.dgvDatos);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPropiedades)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArchivos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDatos;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.DataGridView dgvPropiedades;
        private System.Windows.Forms.Button btnCrearArchivo;
        private System.Windows.Forms.Button btnOrganizarArchivo;
        private System.Windows.Forms.Button btnVerPropiedades;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnMover;
        private System.Windows.Forms.Button btnCopiar;
        private System.Windows.Forms.Button btnOrganizarCarpeta;
        private System.Windows.Forms.DataGridView dgvArchivos;
    }
}

