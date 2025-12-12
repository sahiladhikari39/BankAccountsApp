namespace BankAccountsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            BankAccount account = new BankAccount();
            account.OwnerName = "John Doe";
            account.AccountNumber = Guid.NewGuid();
            account.Balance = 10000;

            BankAccount account2 = new BankAccount();
            account2.OwnerName = "Jane Smith";
            account2.AccountNumber = Guid.NewGuid();
            account2.Balance = 25000;

            List < BankAccount > bankaccounts = new List<BankAccount>();
            bankaccounts.Add(account);
            bankaccounts.Add(account2);

            bankAccountsGrid.DataSource = bankaccounts;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
