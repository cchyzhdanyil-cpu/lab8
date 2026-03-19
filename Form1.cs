namespace WinFormsApp1
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            int randomNumber = random.Next(1, 101);
            int attempts = 0;
            int userGuess;

            if (!int.TryParse(textBox2.Text, out userGuess))
            {
                MessageBox.Show("Please enter a valid integer between 1 and 100.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            attempts++;

            if (userGuess == randomNumber)
            {
                MessageBox.Show($"Correct! The number was {randomNumber}. Attempts: {attempts}", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (userGuess < randomNumber)
            {
                MessageBox.Show("Too low. Try again.", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Too high. Try again.", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
