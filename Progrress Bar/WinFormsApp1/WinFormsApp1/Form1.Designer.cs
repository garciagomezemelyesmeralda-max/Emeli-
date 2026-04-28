namespace WinFormsApp1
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            btIniciar = new Button();
            btDetener = new Button();
            txtcontador = new TextBox();
            timer1 = new System.Windows.Forms.Timer(components);
            progressBar1 = new ProgressBar();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(249, 148);
            label1.Name = "label1";
            label1.Size = new Size(71, 20);
            label1.TabIndex = 0;
            label1.Text = "Contador";
            // 
            // btIniciar
            // 
            btIniciar.Location = new Point(216, 291);
            btIniciar.Name = "btIniciar";
            btIniciar.Size = new Size(146, 59);
            btIniciar.TabIndex = 1;
            btIniciar.Text = "Iniciar";
            btIniciar.UseVisualStyleBackColor = true;
            btIniciar.Click += btIniciar_Click;
            // 
            // btDetener
            // 
            btDetener.Location = new Point(470, 291);
            btDetener.Name = "btDetener";
            btDetener.Size = new Size(146, 59);
            btDetener.TabIndex = 2;
            btDetener.Text = "Detener";
            btDetener.UseVisualStyleBackColor = true;
            btDetener.Click += btDetener_Click;
            // 
            // txtcontador
            // 
            txtcontador.Location = new Point(326, 141);
            txtcontador.Name = "txtcontador";
            txtcontador.ReadOnly = true;
            txtcontador.Size = new Size(254, 27);
            txtcontador.TabIndex = 3;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(289, 42);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(337, 34);
            progressBar1.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(progressBar1);
            Controls.Add(txtcontador);
            Controls.Add(btDetener);
            Controls.Add(btIniciar);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btIniciar;
        private Button btDetener;
        private TextBox txtcontador;
        private System.Windows.Forms.Timer timer1;
        private ProgressBar progressBar1;
    }
}
