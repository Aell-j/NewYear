namespace NewYear
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string name = textBox1.Text;

            if (name == "")
            {
                MessageBox.Show("¬ведите им€!");
                return;
            }

            FormCongratulate form = new FormCongratulate(name);
            form.Show();
            this.Hide();
        }
    }
}
