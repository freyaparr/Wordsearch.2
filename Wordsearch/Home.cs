using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Wordsearch
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void Home_Load(object sender, EventArgs e)
        {
            Console.WriteLine("Home_Load");
            Console.WriteLine("userId: " + GlobalState.UserId);
            Console.WriteLine("userFirstName: " + GlobalState.UserFirstName);
            Console.WriteLine("userLastName: " + GlobalState.UserLastName);
            Console.WriteLine("userEmail: " + GlobalState.UserEmail);
            titleLbl.Text = "Hi, " + GlobalState.UserFirstName;
        }

        private void loginlabel_Click(object sender, EventArgs e)
        {

        }

        private void emaillabel_Click(object sender, EventArgs e)
        {

        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            GlobalState.LogOut();
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CreateWordsearch create = new CreateWordsearch();
            create.Show();
            this.Close();
        }
    }
}
