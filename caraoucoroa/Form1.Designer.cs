namespace caraoucoroa
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            picMoeda = new PictureBox();
            btnCara = new Button();
            btnCoroa = new Button();
            lblResultado = new Label();
            lblPlacar = new Label();
            btnReiniciar = new Button();
            timerAnimacao = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)picMoeda).BeginInit();
            SuspendLayout();
            // 
            // picMoeda
            // 
            picMoeda.Location = new Point(45, 77);
            picMoeda.Name = "picMoeda";
            picMoeda.Size = new Size(150, 150);
            picMoeda.SizeMode = PictureBoxSizeMode.Zoom;
            picMoeda.TabIndex = 0;
            picMoeda.TabStop = false;
            // 
            // btnCara
            // 
            btnCara.Location = new Point(251, 110);
            btnCara.Name = "btnCara";
            btnCara.Size = new Size(75, 23);
            btnCara.TabIndex = 1;
            btnCara.Text = "Cara";
            btnCara.UseVisualStyleBackColor = true;
            btnCara.Click += btnCara_Click;
            // 
            // btnCoroa
            // 
            btnCoroa.Location = new Point(367, 110);
            btnCoroa.Name = "btnCoroa";
            btnCoroa.Size = new Size(75, 23);
            btnCoroa.TabIndex = 2;
            btnCoroa.Text = "Coroa";
            btnCoroa.UseVisualStyleBackColor = true;
            btnCoroa.Click += btnCoroa_Click;
            // 
            // lblResultado
            // 
            lblResultado.Location = new Point(294, 182);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(100, 23);
            lblResultado.TabIndex = 3;
            lblResultado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPlacar
            // 
            lblPlacar.AutoSize = true;
            lblPlacar.Location = new Point(285, 49);
            lblPlacar.Name = "lblPlacar";
            lblPlacar.Size = new Size(123, 15);
            lblPlacar.TabIndex = 4;
            lblPlacar.Text = "Vitórias: 0   Derrotas: 0";
            // 
            // btnReiniciar
            // 
            btnReiniciar.Location = new Point(206, 281);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(75, 23);
            btnReiniciar.TabIndex = 5;
            btnReiniciar.Text = "Reiniciar Placar";
            btnReiniciar.UseVisualStyleBackColor = true;
            btnReiniciar.Click += btnReiniciar_Click;
            // 
            // timerAnimacao
            // 
            timerAnimacao.Interval = 150;
            timerAnimacao.Tick += timerAnimacao_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 411);
            Controls.Add(btnReiniciar);
            Controls.Add(lblPlacar);
            Controls.Add(lblResultado);
            Controls.Add(btnCoroa);
            Controls.Add(btnCara);
            Controls.Add(picMoeda);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cara ou Coroa";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picMoeda).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picMoeda;
        private Button btnCara;
        private Button btnCoroa;
        private Label lblResultado;
        private Label lblPlacar;
        private Button btnReiniciar;
        private System.Windows.Forms.Timer timerAnimacao;
    }
}