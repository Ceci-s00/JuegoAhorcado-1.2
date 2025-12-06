namespace JuegoAhorcado_1._2
{
    partial class Instrucciones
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Instrucciones));
            tableLayoutPanel1 = new TableLayoutPanel();
            lblJugar = new Label();
            lblInstrucciones = new Label();
            btnEntendido = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(lblJugar, 0, 0);
            tableLayoutPanel1.Controls.Add(lblInstrucciones, 0, 1);
            tableLayoutPanel1.Controls.Add(btnEntendido, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 18.9435329F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 63.02368F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 18.0327873F));
            tableLayoutPanel1.Size = new Size(660, 429);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // lblJugar
            // 
            lblJugar.AutoSize = true;
            lblJugar.Dock = DockStyle.Fill;
            lblJugar.Font = new Font("Franklin Gothic Medium", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJugar.Location = new Point(3, 0);
            lblJugar.Name = "lblJugar";
            lblJugar.Size = new Size(654, 81);
            lblJugar.TabIndex = 0;
            lblJugar.Text = "Instrucciones de Juego";
            lblJugar.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblInstrucciones
            // 
            lblInstrucciones.AutoSize = true;
            lblInstrucciones.Dock = DockStyle.Fill;
            lblInstrucciones.Font = new Font("Franklin Gothic Medium", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblInstrucciones.Location = new Point(3, 81);
            lblInstrucciones.Name = "lblInstrucciones";
            lblInstrucciones.Size = new Size(654, 270);
            lblInstrucciones.TabIndex = 1;
            lblInstrucciones.Text = resources.GetString("lblInstrucciones.Text");
            lblInstrucciones.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnEntendido
            // 
            btnEntendido.Dock = DockStyle.Fill;
            btnEntendido.Font = new Font("Franklin Gothic Medium", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEntendido.Location = new Point(3, 354);
            btnEntendido.Name = "btnEntendido";
            btnEntendido.Size = new Size(654, 72);
            btnEntendido.TabIndex = 2;
            btnEntendido.Text = "Entendido";
            btnEntendido.UseVisualStyleBackColor = true;
            btnEntendido.Click += btnEntendido_Click;
            // 
            // Instrucciones
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(660, 429);
            Controls.Add(tableLayoutPanel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Instrucciones";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Instrucciones";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label lblJugar;
        private Label lblInstrucciones;
        private Button btnEntendido;
    }
}