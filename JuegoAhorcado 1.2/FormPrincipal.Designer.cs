
namespace JuegoAhorcado_1._2
{
    partial class FormPrincipal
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            label1 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            label2 = new Label();
            lblTitulo = new Label();
            txtUsuario = new TextBox();
            btnInsertar = new Button();
            lblPalabra = new Label();
            lblPista = new Label();
            lblTimer = new Label();
            lblIntentos = new Label();
            lblLetrasError = new Label();
            lblImagen = new PictureBox();
            menuStrip1 = new MenuStrip();
            cToolStripMenuItem = new ToolStripMenuItem();
            timer1 = new System.Windows.Forms.Timer(components);
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lblImagen).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(378, 78);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 7;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.264462F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.5289249F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.5289249F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.5289249F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.5289249F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.5289268F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9.090909F));
            tableLayoutPanel1.Controls.Add(label2, 2, 0);
            tableLayoutPanel1.Controls.Add(lblTitulo, 2, 0);
            tableLayoutPanel1.Controls.Add(txtUsuario, 1, 4);
            tableLayoutPanel1.Controls.Add(btnInsertar, 2, 4);
            tableLayoutPanel1.Controls.Add(lblPalabra, 1, 2);
            tableLayoutPanel1.Controls.Add(lblPista, 3, 6);
            tableLayoutPanel1.Controls.Add(lblTimer, 0, 6);
            tableLayoutPanel1.Controls.Add(lblIntentos, 3, 4);
            tableLayoutPanel1.Controls.Add(lblLetrasError, 1, 3);
            tableLayoutPanel1.Controls.Add(lblImagen, 4, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 7;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(982, 753);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(732, 0);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 0;
            label2.Text = "label2";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(lblTitulo, 3);
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("MV Boli", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(246, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(480, 107);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Juego del Ahorcado";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtUsuario
            // 
            txtUsuario.Dock = DockStyle.Bottom;
            txtUsuario.Location = new Point(84, 505);
            txtUsuario.MaxLength = 1;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(156, 27);
            txtUsuario.TabIndex = 2;
            // 
            // btnInsertar
            // 
            btnInsertar.Dock = DockStyle.Bottom;
            btnInsertar.Location = new Point(246, 503);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(156, 29);
            btnInsertar.TabIndex = 3;
            btnInsertar.Text = "Prueba suerte";
            btnInsertar.UseVisualStyleBackColor = true;
            btnInsertar.Click += btnInsertar_Click;
            // 
            // lblPalabra
            // 
            lblPalabra.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(lblPalabra, 3);
            lblPalabra.Dock = DockStyle.Fill;
            lblPalabra.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPalabra.Location = new Point(84, 214);
            lblPalabra.Name = "lblPalabra";
            lblPalabra.Size = new Size(480, 107);
            lblPalabra.TabIndex = 4;
            lblPalabra.Text = "PALABRA";
            lblPalabra.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPista
            // 
            lblPista.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(lblPista, 3);
            lblPista.Dock = DockStyle.Fill;
            lblPista.Font = new Font("Franklin Gothic Medium", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPista.Location = new Point(408, 642);
            lblPista.Name = "lblPista";
            lblPista.Size = new Size(480, 111);
            lblPista.TabIndex = 6;
            lblPista.Text = "PISTA_SELECCIONADA";
            lblPista.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = true;
            lblTimer.Dock = DockStyle.Bottom;
            lblTimer.Location = new Point(3, 733);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(75, 20);
            lblTimer.TabIndex = 7;
            lblTimer.Text = "0 seg";
            // 
            // lblIntentos
            // 
            lblIntentos.AutoSize = true;
            lblIntentos.Dock = DockStyle.Bottom;
            lblIntentos.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIntentos.Location = new Point(408, 507);
            lblIntentos.Name = "lblIntentos";
            lblIntentos.Size = new Size(156, 28);
            lblIntentos.TabIndex = 8;
            lblIntentos.Text = "Intentos";
            // 
            // lblLetrasError
            // 
            lblLetrasError.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(lblLetrasError, 3);
            lblLetrasError.Dock = DockStyle.Fill;
            lblLetrasError.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLetrasError.Location = new Point(84, 321);
            lblLetrasError.Name = "lblLetrasError";
            lblLetrasError.Size = new Size(480, 107);
            lblLetrasError.TabIndex = 9;
            lblLetrasError.Text = "Letras_Error";
            lblLetrasError.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblImagen
            // 
            tableLayoutPanel1.SetColumnSpan(lblImagen, 3);
            lblImagen.Dock = DockStyle.Fill;
            lblImagen.Location = new Point(570, 110);
            lblImagen.Name = "lblImagen";
            tableLayoutPanel1.SetRowSpan(lblImagen, 4);
            lblImagen.Size = new Size(409, 422);
            lblImagen.SizeMode = PictureBoxSizeMode.Zoom;
            lblImagen.TabIndex = 10;
            lblImagen.TabStop = false;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { cToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(982, 28);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // cToolStripMenuItem
            // 
            cToolStripMenuItem.Name = "cToolStripMenuItem";
            cToolStripMenuItem.Size = new Size(108, 24);
            cToolStripMenuItem.Text = "Instrucciones";
            cToolStripMenuItem.Click += cToolStripMenuItem_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += tick_tiempo;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(982, 753);
            Controls.Add(menuStrip1);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Juego del Ahorcado";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)lblImagen).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem cToolStripMenuItem;
        private Label label2;
        private Label lblTitulo;
        private TextBox txtUsuario;
        private Button btnInsertar;
        private Label lblPalabra;
        private Label lblPista;
        private System.Windows.Forms.Timer timer1;
        private Label lblTimer;
        private Label lblIntentos;
        private Label lblLetrasError;
        private PictureBox lblImagen;
    }
}
