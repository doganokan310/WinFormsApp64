namespace WinFormsApp64
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Test");
            for (int i = 0; i < 10; i++)
            {
                MessageBox.Show("Test");
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            lstSonuc.Items.Clear();
            for (int i = 1; i <= 1000; i++)
            {
                lstSonuc.Items.Add(1);
            }

        }

        private void btnTersEkle_Click(object sender, EventArgs e)
        {
            lstSonuc.Items.Clear();
            for (int i = 1000; i >= 1; i--)
            {
                lstSonuc.Items.Add(i);
            }
        }

        private void btnWhile_Click(object sender, EventArgs e)
        {
            int i = 1;
            while (i <= 1000)
            {
                lstSonuc.Items.Add(i);
                i++;
            }
        }

        private void btnDon_Click(object sender, EventArgs e)
        {
            btnAdd.BackColor = Color.Red;
            btnDon.BackColor = Color.Red;
            btnShow.BackColor = Color.Red;
        }
    }
}
