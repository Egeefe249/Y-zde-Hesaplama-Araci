namespace WinFormsAppYüzdeHesaplamaAracı
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonYüzde10_Click(object sender, EventArgs e)
        {
            int etiketFiyatı;
            double indirimliFiyat;
            etiketFiyatı = Convert.ToInt32(textBoxEtiketFiyatı.Text);
            indirimliFiyat = etiketFiyatı - (etiketFiyatı * 0.10);
            labelİndirimliFiyatı.Text = indirimliFiyat.ToString();
        }

        private void buttonYüzde25_Click(object sender, EventArgs e)
        {
            int etiketFiyatı;
            double indirimliFiyat;
            etiketFiyatı = Convert.ToInt32(textBoxEtiketFiyatı.Text);
            indirimliFiyat = etiketFiyatı - (etiketFiyatı * 0.25);
            labelİndirimliFiyatı.Text = indirimliFiyat.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int etiketFiyatı;
            double indirimliFiyat;
            etiketFiyatı = Convert.ToInt32(textBoxEtiketFiyatı.Text);
            indirimliFiyat = etiketFiyatı - (etiketFiyatı * 0.50);
            labelİndirimliFiyatı.Text = indirimliFiyat.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int etiketFiyatı;
            double indirimliFiyat;
            etiketFiyatı = Convert.ToInt32(textBoxEtiketFiyatı.Text);
            indirimliFiyat = etiketFiyatı - (etiketFiyatı * 0.75);
            labelİndirimliFiyatı.Text = indirimliFiyat.ToString();
        }
    }
}
