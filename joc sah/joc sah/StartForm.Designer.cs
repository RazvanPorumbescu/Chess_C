namespace joc_sah
{
    partial class StartForm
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
            button1 = new Button();
            btnIesire = new Button();
            btnJoin = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(350, 200);
            button1.Name = "button1";
            button1.Size = new Size(100, 40);
            button1.TabIndex = 0;
            button1.Text = "START";
            button1.Click += button1_Click;
            // 
            // btnIesire
            // 
            btnIesire.Location = new Point(350, 300);
            btnIesire.Name = "btnIesire";
            btnIesire.Size = new Size(100, 40);
            btnIesire.TabIndex = 2;
            btnIesire.Text = "IESIRE";
            btnIesire.Click += btnIesire_Click;
            // 
            // btnJoin
            // 
            btnJoin.Location = new Point(350, 250);
            btnJoin.Name = "btnJoin";
            btnJoin.Size = new Size(100, 40);
            btnJoin.TabIndex = 1;
            btnJoin.Text = "JOIN";
            btnJoin.Click += btnJoin_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Segoe UI", 26.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(310, 82);
            label1.Name = "label1";
            label1.Size = new Size(180, 49);
            label1.TabIndex = 3;
            label1.Text = "Joc de Sah";
            // 
            // StartForm
            // 
            BackgroundImage = Properties.Resources.Empty_Chessboard_PNG_Clipart_1072;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(btnJoin);
            Controls.Add(btnIesire);
            DoubleBuffered = true;
            Name = "StartForm";
            Text = "Joc de Sah";
            Load += StartForm_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnIesire;
        private System.Windows.Forms.Button btnJoin;
        private Label label1;
    }
}