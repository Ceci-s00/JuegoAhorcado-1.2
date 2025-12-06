namespace JuegoAhorcado_1._2
{
    partial class FinPartida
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FinPartida));
            tableLayoutPanel1 = new TableLayoutPanel();
            lblResultado = new Label();
            btnReiniciar = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 5;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Controls.Add(lblResultado, 1, 0);
            tableLayoutPanel1.Controls.Add(btnReiniciar, 2, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50.0000076F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 49.9999962F));
            tableLayoutPanel1.Size = new Size(734, 405);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(lblResultado, 3);
            lblResultado.Dock = DockStyle.Fill;
            lblResultado.Font = new Font("Franklin Gothic Medium", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(149, 0);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(432, 202);
            lblResultado.TabIndex = 0;
            lblResultado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnReiniciar
            // 
            btnReiniciar.Dock = DockStyle.Bottom;
            btnReiniciar.Font = new Font("Franklin Gothic Medium", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReiniciar.Location = new Point(295, 298);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(140, 104);
            btnReiniciar.TabIndex = 1;
            btnReiniciar.Text = "Reiniciar Partida";
            btnReiniciar.UseVisualStyleBackColor = true;
            btnReiniciar.Click += btnReiniciar_Click;
            // 
            // FinPartida
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(734, 405);
            Controls.Add(tableLayoutPanel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FinPartida";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Fin Partida";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label lblResultado;
        private Button btnReiniciar;
    }
}