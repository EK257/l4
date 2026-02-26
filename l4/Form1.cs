namespace l4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n1 = (int)numericUpDown1.Value;
            int n2 = (int)numericUpDown2.Value;
            int n3 = (int)numericUpDown3.Value;
            int n4 = (int)numericUpDown4.Value;
            int n5 = (int)numericUpDown5.Value;

            int[] mas = {n1, n2, n3, n4, n5};
            int[] mas2 = new int[5];

            for (int i = 0; i < 5; i++)
            {
                mas2[i] = mas[4 - i];
            }
            label1.Text = "";
            for (int i = 0; i < 5; i++)
            {
                label1.Text += mas2[i] + " ";
            }

        }
    }
}
