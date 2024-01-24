using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace Wordsearch
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            //int w = Screen.PrimaryScreen.Bounds.Width;
            //int h = Screen.PrimaryScreen.Bounds.Height;
            //this.Location = new Point(0, 0);
            //this.Size = new Size(w, h);
            emailTB.Focus();
        }

        private void passwordlabel_Click(object sender, EventArgs e)
        {

        }

        private void toregpage_Click(object sender, EventArgs e)
        {
            Register register = new Register();
            register.Show();
            this.Close();
        }

        private void loginbutton_Click(object sender, EventArgs e)
        {
            string email = emailTB.Text;
            string passwordEntered = passwordTB.Text;
            int? id = null;
            string firstName = "";
            string lastName = "";
            bool isFormValid = true;
            bool emailExists = true;
            bool passwordMatches = false;
            bool isValidEmail = true;

            // Check that all form field are populated
            if (email.Trim().Length == 0 || passwordEntered.Trim().Length == 0)
            {
                isFormValid = false;
                //Display error message
                MessageBox.Show("Please fill out all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            if (Program.IsValidEmail(email) == false)
            {
                isValidEmail = false;
                MessageBox.Show("Invalid email address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (isValidEmail && Program.EmailExists(email) == false)
            {
                emailExists = false;
                //Display error message
                MessageBox.Show("User not found. Please register.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (isValidEmail && emailExists == true)
            {
                OleDbDataReader reader = Program.GetUserByEmail(email);

                if (reader.Read())
                {
                    id = (int)reader["id"];
                    firstName = reader["first_name"].ToString();
                    lastName = reader["last_name"].ToString();
                    string salt = reader["salt"].ToString();
                    string hashedPasswordStored = reader["hashed_password"].ToString();
                    string hashedPasswordEntered = Program.HashPassword(passwordEntered, salt);
                    if (hashedPasswordEntered != hashedPasswordStored)
                    {
                        DialogResult result = MessageBox.Show("Incorrect password. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        if (result == DialogResult.OK)
                        {
                            passwordTB.Text = "";
                            passwordTB.Focus();
                        }
                    }
                    else { passwordMatches = true; }
                }
            }

            if (isFormValid && isValidEmail && emailExists && passwordMatches)
            {
                GlobalState.UserId = id;
                GlobalState.UserEmail = email;
                GlobalState.UserFirstName = firstName;
                GlobalState.UserLastName = lastName;
                Home home = new Home();
                home.Show();
                this.Close();
            }
        }

        private void loginlabel_Click(object sender, EventArgs e)
        {

        }

        private void emailtextbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void AutoFillBtn_Click(object sender, EventArgs e)
        {
            emailTB.Text = "freyaparr@gmail.com";
            passwordTB.Text = "password";
            loginbutton_Click(sender, e);
        }
    }
}
