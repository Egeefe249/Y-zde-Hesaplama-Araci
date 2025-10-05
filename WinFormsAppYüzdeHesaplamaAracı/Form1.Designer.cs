namespace WinFormsAppYüzdeHesaplamaAracı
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
            textBoxEtiketFiyatı = new TextBox();
            labelEtiketFiyatı = new Label();
            buttonYüzde10 = new Button();
            buttonYüzde25 = new Button();
            button1 = new Button();
            button2 = new Button();
            labelİndirimliFiyatı = new Label();
            SuspendLayout();
            // 
            // textBoxEtiketFiyatı
            // 
            textBoxEtiketFiyatı.Location = new Point(277, 30);
            textBoxEtiketFiyatı.Name = "textBoxEtiketFiyatı";
            textBoxEtiketFiyatı.Size = new Size(100, 23);
            textBoxEtiketFiyatı.TabIndex = 0;
            // 
            // labelEtiketFiyatı
            // 
            labelEtiketFiyatı.AutoSize = true;
            labelEtiketFiyatı.Location = new Point(174, 33);
            labelEtiketFiyatı.Name = "labelEtiketFiyatı";
            labelEtiketFiyatı.Size = new Size(67, 15);
            labelEtiketFiyatı.TabIndex = 1;
            labelEtiketFiyatı.Text = "Etiket Fiyatı";
            // 
            // buttonYüzde10
            // 
            buttonYüzde10.BackColor = Color.FromArgb(255, 224, 192);
            buttonYüzde10.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonYüzde10.Location = new Point(174, 63);
            buttonYüzde10.Name = "buttonYüzde10";
            buttonYüzde10.Size = new Size(67, 62);
            buttonYüzde10.TabIndex = 2;
            buttonYüzde10.Text = "YÜZDE 10 İNDİRİM";
            buttonYüzde10.UseVisualStyleBackColor = false;
            buttonYüzde10.Click += buttonYüzde10_Click;
            // 
            // buttonYüzde25
            // 
            buttonYüzde25.BackColor = Color.FromArgb(255, 192, 128);
            buttonYüzde25.Location = new Point(247, 63);
            buttonYüzde25.Name = "buttonYüzde25";
            buttonYüzde25.Size = new Size(67, 62);
            buttonYüzde25.TabIndex = 3;
            buttonYüzde25.Text = "YÜZDE 25 İNDİRİM";
            buttonYüzde25.UseVisualStyleBackColor = false;
            buttonYüzde25.Click += buttonYüzde25_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 128, 0);
            button1.Location = new Point(320, 63);
            button1.Name = "button1";
            button1.Size = new Size(67, 62);
            button1.TabIndex = 4;
            button1.Text = "YÜZDE 50 İNDİRİM";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(192, 64, 0);
            button2.Location = new Point(393, 63);
            button2.Name = "button2";
            button2.Size = new Size(67, 62);
            button2.TabIndex = 5;
            button2.Text = "YÜZDE 75 İNDİRİM";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // labelİndirimliFiyatı
            // 
            labelİndirimliFiyatı.AutoSize = true;
            labelİndirimliFiyatı.Location = new Point(174, 150);
            labelİndirimliFiyatı.Name = "labelİndirimliFiyatı";
            labelİndirimliFiyatı.Size = new Size(103, 15);
            labelİndirimliFiyatı.TabIndex = 6;
            labelİndirimliFiyatı.Text = "İndirimli Fiyatı : 30";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelİndirimliFiyatı);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(buttonYüzde25);
            Controls.Add(buttonYüzde10);
            Controls.Add(labelEtiketFiyatı);
            Controls.Add(textBoxEtiketFiyatı);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxEtiketFiyatı;
        private Label labelEtiketFiyatı;
        private Button buttonYüzde10;
        private Button buttonYüzde25;
        private Button button1;
        private Button button2;
        private Label labelİndirimliFiyatı;
    }
}
