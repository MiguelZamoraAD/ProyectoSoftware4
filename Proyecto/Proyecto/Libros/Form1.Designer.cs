namespace Proyecto
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.FlowLayoutPanel flpLibros;
        private System.Windows.Forms.Button btAgregarPdf;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelHeader;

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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnTraducciones = new System.Windows.Forms.Button();
            this.btnLibros = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btAgregarPdf = new System.Windows.Forms.Button();
            this.flpLibros = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSalir = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelHeader.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.SteelBlue;
            this.panelHeader.Controls.Add(this.btnTraducciones);
            this.panelHeader.Controls.Add(this.btnLibros);
            this.panelHeader.Controls.Add(this.lblTitulo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(812, 70);
            this.panelHeader.TabIndex = 0;
            // 
            // btnTraducciones
            // 
            this.btnTraducciones.BackColor = System.Drawing.Color.White;
            this.btnTraducciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTraducciones.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTraducciones.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnTraducciones.Location = new System.Drawing.Point(609, 12);
            this.btnTraducciones.Name = "btnTraducciones";
            this.btnTraducciones.Size = new System.Drawing.Size(103, 40);
            this.btnTraducciones.TabIndex = 5;
            this.btnTraducciones.Text = "Traducciones";
            this.btnTraducciones.UseVisualStyleBackColor = false;
            this.btnTraducciones.Click += new System.EventHandler(this.btnTraducciones_Click);
            // 
            // btnLibros
            // 
            this.btnLibros.BackColor = System.Drawing.Color.White;
            this.btnLibros.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLibros.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLibros.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnLibros.Location = new System.Drawing.Point(468, 12);
            this.btnLibros.Name = "btnLibros";
            this.btnLibros.Size = new System.Drawing.Size(103, 40);
            this.btnLibros.TabIndex = 4;
            this.btnLibros.Text = "Libros ";
            this.btnLibros.UseVisualStyleBackColor = false;
            this.btnLibros.Click += new System.EventHandler(this.btnLibros_Click);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(285, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "📚 Mi Biblioteca Digital";
            // 
            // btAgregarPdf
            // 
            this.btAgregarPdf.BackColor = System.Drawing.Color.White;
            this.btAgregarPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btAgregarPdf.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAgregarPdf.ForeColor = System.Drawing.Color.SteelBlue;
            this.btAgregarPdf.Location = new System.Drawing.Point(8, 102);
            this.btAgregarPdf.Name = "btAgregarPdf";
            this.btAgregarPdf.Size = new System.Drawing.Size(74, 76);
            this.btAgregarPdf.TabIndex = 1;
            this.btAgregarPdf.Text = "➕ Agregar Libros";
            this.btAgregarPdf.UseVisualStyleBackColor = false;
            this.btAgregarPdf.Click += new System.EventHandler(this.btAgregarPdf_Click_1);
            // 
            // flpLibros
            // 
            this.flpLibros.AutoScroll = true;
            this.flpLibros.BackColor = System.Drawing.Color.WhiteSmoke;
            this.flpLibros.Location = new System.Drawing.Point(0, 58);
            this.flpLibros.Name = "flpLibros";
            this.flpLibros.Padding = new System.Windows.Forms.Padding(20);
            this.flpLibros.Size = new System.Drawing.Size(814, 541);
            this.flpLibros.TabIndex = 1;
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.White;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnSalir.Location = new System.Drawing.Point(8, 15);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(74, 40);
            this.btnSalir.TabIndex = 3;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SteelBlue;
            this.panel1.Controls.Add(this.btAgregarPdf);
            this.panel1.Controls.Add(this.btnSalir);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(812, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(88, 599);
            this.panel1.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 599);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.flpLibros);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Biblioteca Digital";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnTraducciones;
        private System.Windows.Forms.Button btnLibros;
    }
}