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
            wordsTB.Leave += wordsTB_Leave;
        }

        private void homeBtn_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Close();
        }

        private void wordsTB_Leave(object sender, EventArgs e)
        {
            countWordsAndUpdate();
        }

        private void countWordsAndUpdate()
        {
            string[] lines = wordsTB.Lines;
            List<string> nonEmptyLines = lines.Where(line => !string.IsNullOrWhiteSpace(line)).ToList();
            wordsTB.Lines = nonEmptyLines.ToArray();
            wordLbl.Text = $"Word List ({wordsTB.Lines.Length})*";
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

        private AIWordList GetFormByName(string formName)
        {
            // Search for a form by name in the OpenForms collection
            foreach (Form form in Application.OpenForms)
            {
                if (form.Name == formName && form is AIWordList)
                {
                    return (AIWordList)form;
                }
            }
            return null;
        }

        private void genListBtn_Click(object sender, EventArgs e)
        {
            if (Program.IsFormShowing(typeof(AIWordList)))
            {
                AIWordList existingForm = GetFormByName("AIWordList");
                if (existingForm != null)
                {
                    existingForm.BringToFront();
                }
            }
            else {
                AIWordList aiWordList = new AIWordList();
                aiWordList.Show();
            }
        }

        public void ReplaceWords(string words)
        {
            wordsTB.Text = words;
            countWordsAndUpdate();
        }
        public void AppendWords(string words)
        {
            wordsTB.Text = wordsTB.Text + "\n" + words;
            countWordsAndUpdate();
        }

        private void wordsTB_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
