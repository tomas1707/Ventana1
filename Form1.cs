namespace Ventana_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void inicio_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hola ¿Cómo estas?");
        }

        private void inicio_MouseMove(object sender, MouseEventArgs e)
        {
            MessageBox.Show("Me despertaste");
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            //el método KeyChar se utiliza para identifica una tecla presionada
            //if (e.KeyChar ==)
            //MessageBox.Show(" " + Convert.ToInt32(e.KeyChar));

            if (Convert.ToInt32(e.KeyChar) == 13)
            {
                //MessageBox.Show("Tu presionaste el enter");
                txtValor.Text = "Tu presionaste el enter";
            }
            else if (Convert.ToInt32(e.KeyChar) == 100)
            {
                txtValor.Text = "Tu presionaste la tecla d minúscula";
            }
            else if (Convert.ToInt32(e.KeyChar) == 57)
            {
                txtValor.Text = "Tu presionaste el número 9";
            }
            else
            {
                txtValor.Text = "Tecla no identificada";
            }
            
            /*
            if (e.KeyChar == 'a')
            {
                MessageBox.Show("Presionaste la a minúscula");
            }
            else if (e.KeyChar == 'A')
            {
                MessageBox.Show("Presionaste la A Mayúscula");
            }
            */
        }
    }
}
