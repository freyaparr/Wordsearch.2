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
using System.Threading;

namespace Wordsearch
{
    public partial class Register : Form
    {
        int count = 0;
        public Register()
        {
            InitializeComponent();
        }

        private void tologinpage_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void Register_Load(object sender, EventArgs e)
        {
            //int w = Screen.PrimaryScreen.Bounds.Width;
            //int h = Screen.PrimaryScreen.Bounds.Height;
            //this.Location = new Point(0, 0);
            //this.Size = new Size(w, h);

            fNameTB.Focus();
        }

        private void registerbutton_Click(object sender, EventArgs e)
        {
            // Set a variable called fieldsAreValid to true
            bool isFormValid = true;

            // Check that all form field are populated
            if (fNameTB.Text.Trim().Length == 0 || lNameTB.Text.Trim().Length == 0 || emailTB.Text.Trim().Length == 0 || passwordTB.Text.Trim().Length == 0 || confirmPassTB.Text.Length ==0)
            {
                isFormValid = false;
                //Display error message
                MessageBox.Show("Please fill out all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Check that email address is in a valid format
            if(Program.IsValidEmail(emailTB.Text) == false)
            {
                isFormValid = false;
                //Display error message
                MessageBox.Show("Email address is invalid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            // Check that email address does not already exist in DB
            if(Program.EmailExists(emailTB.Text) == true)
            {
                isFormValid = false;
                //Error message
                MessageBox.Show("This email is already registered. Please login.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            //Password security
            if(passwordTB.Text.Trim().Length < 8)
            {
                isFormValid = false;
                //Error message
                MessageBox.Show("Password must be at least 8 characters.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //Check two passwords match
            if(passwordTB.Text != confirmPassTB.Text)
            {
                isFormValid = false;
                //Error message
                DialogResult result = MessageBox.Show("Ensure passwords are matching", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (result == DialogResult.OK)
                {
                    passwordTB.Text = "";
                    confirmPassTB.Text = "";
                    passwordTB.Focus();
                }
            }

            // If isFormValid, submit the form
            if (isFormValid == true)
            {
                // Generate a short UUID value
                string shortUuid = Program.GenerateShortUuid();
                // Get the password from the user interface
                string password = passwordTB.Text;
                // Generate a random salt string
                string salt = Program.GenerateSaltAsString();
                // Hash the password using the salt
                string hashedPassword = Program.HashPassword(password, salt);

                clsDBConnector dbConnector = new clsDBConnector();
                string cmdStr = $"INSERT INTO [user] (short_uuid, first_name, last_name, email, salt, hashed_password) " +
                    $"VALUES ('{shortUuid}', '{fNameTB.Text}' , '{lNameTB.Text}', '{emailTB.Text}', '{salt}', '{hashedPassword}')";

                try
                {
                    dbConnector.Connect();
                    dbConnector.DoDML(cmdStr);
                    Console.WriteLine("Database row inserted successfully");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error inserting row:" + ex.Message);
                }
                finally
                {
                    dbConnector.Close();
                }
                Home home = new Home();
                home.Show();
                this.Close();
            }
        }
    }
}
