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
    public partial class CreateWordsearch : Form
    {
        public CreateWordsearch()
        {
            InitializeComponent();
        }

        private void homeBtn_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Close();
        }

        private void createBtn_Click(object sender, EventArgs e)
        {
            string shortUuid = Program.GenerateShortUuid();
            string title = titleTB.Text;
            string description = descriptionTB.Text;
            string intro = introTB.Text;
            bool isFormValid = true;

            if (title.Length == 0)
            {
                isFormValid = false;
                //Display error message
                MessageBox.Show("Please fill all required(*) fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if(isFormValid==true)
            {
                clsDBConnector dbConnector = new clsDBConnector();
                string cmdStr = $"INSERT INTO [wordsearch] (short_uuid, user_id, title, meta_description, intro_text) " +
                    $"VALUES ('{shortUuid}', '{GlobalState.UserId}', '{title}' , '{description}', '{intro}')";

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
            }
        }

        private void genListBtn_Click(object sender, EventArgs e)
        {
            AIWordList aiWordList = new AIWordList();
            aiWordList.Show();
        }

        public void ReplaceWords(string words)
        {
            wordsTB.Text = words;
        }
        public void AppendWords(string words)
        {
            wordsTB.Text = wordsTB.Text + "\n" + words;
        }
    }
}
