namespace Proyecto
{
    partial class Visualizar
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
            if (disposing)
            {
                // Liberar imagen de portada
                if (pbPortada != null && pbPortada.Image != null)
                {
                    pbPortada.Image.Dispose();
                    pbPortada.Image = null;
                }

                // Liberar controles WebView2 si existen
                if (webView2 != null)
                {
                    webView2.Dispose();
                }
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
            this.pbPortada = new System.Windows.Forms.PictureBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlWebViewContainer = new System.Windows.Forms.Panel();
            this.webView2 = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.btnAbrirPDF = new System.Windows.Forms.Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnRegresar = new System.Windows.Forms.Button();
            this.btnTraducir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbPortada)).BeginInit();
            this.pnlWebViewContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webView2)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pbPortada
            // 
            this.pbPortada.BackColor = System.Drawing.SystemColors.ControlLight;
            this.pbPortada.Location = new System.Drawing.Point(35, 88);
            this.pbPortada.Name = "pbPortada";
            this.pbPortada.Size = new System.Drawing.Size(200, 278);
            this.pbPortada.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPortada.TabIndex = 0;
            this.pbPortada.TabStop = false;
            // 
            // lblTitulo
            // 
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(35, 359);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(200, 50);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Título del Libro";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlWebViewContainer
            // 
            this.pnlWebViewContainer.Controls.Add(this.webView2);
            this.pnlWebViewContainer.Location = new System.Drawing.Point(278, 85);
            this.pnlWebViewContainer.Name = "pnlWebViewContainer";
            this.pnlWebViewContainer.Size = new System.Drawing.Size(610, 503);
            this.pnlWebViewContainer.TabIndex = 4;
            this.pnlWebViewContainer.Visible = false;
            // 
            // webView2
            // 
            this.webView2.AllowExternalDrop = true;
            this.webView2.CreationProperties = null;
            this.webView2.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView2.Location = new System.Drawing.Point(0, 3);
            this.webView2.Name = "webView2";
            this.webView2.Size = new System.Drawing.Size(607, 497);
            this.webView2.TabIndex = 0;
            this.webView2.ZoomFactor = 1D;
            // 
            // btnAbrirPDF
            // 
            this.btnAbrirPDF.BackColor = System.Drawing.Color.SteelBlue;
            this.btnAbrirPDF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirPDF.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbrirPDF.ForeColor = System.Drawing.Color.White;
            this.btnAbrirPDF.Location = new System.Drawing.Point(35, 422);
            this.btnAbrirPDF.Name = "btnAbrirPDF";
            this.btnAbrirPDF.Size = new System.Drawing.Size(200, 40);
            this.btnAbrirPDF.TabIndex = 5;
            this.btnAbrirPDF.Text = "Abrir PDF";
            this.btnAbrirPDF.UseVisualStyleBackColor = false;
            this.btnAbrirPDF.Click += new System.EventHandler(this.BtnAbrirPDF_Click);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.SteelBlue;
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Controls.Add(this.btnRegresar);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(900, 70);
            this.panelHeader.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(20, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(285, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "📚 Mi Biblioteca Digital";
            // 
            // btnRegresar
            // 
            this.btnRegresar.BackColor = System.Drawing.Color.White;
            this.btnRegresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegresar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegresar.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnRegresar.Location = new System.Drawing.Point(805, 15);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(83, 40);
            this.btnRegresar.TabIndex = 1;
            this.btnRegresar.Text = "Volver";
            this.btnRegresar.UseVisualStyleBackColor = false;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // btnTraducir
            // 
            this.btnTraducir.BackColor = System.Drawing.Color.Green;
            this.btnTraducir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTraducir.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTraducir.ForeColor = System.Drawing.Color.White;
            this.btnTraducir.Location = new System.Drawing.Point(35, 502);
            this.btnTraducir.Name = "btnTraducir";
            this.btnTraducir.Size = new System.Drawing.Size(200, 40);
            this.btnTraducir.TabIndex = 8;
            this.btnTraducir.Text = "Traducir PDF";
            this.btnTraducir.UseVisualStyleBackColor = false;
            this.btnTraducir.Visible = false;
            // 
            // Visualizar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.btnTraducir);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.btnAbrirPDF);
            this.Controls.Add(this.pnlWebViewContainer);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.pbPortada);
            this.Name = "Visualizar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Visualizar Libro";
            ((System.ComponentModel.ISupportInitialize)(this.pbPortada)).EndInit();
            this.pnlWebViewContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.webView2)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbPortada;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlWebViewContainer;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView2;
        private System.Windows.Forms.Button btnAbrirPDF;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnRegresar;
        private System.Windows.Forms.Button btnTraducir;
    }
}