using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using System.Runtime.Remoting.Messaging;

namespace Wordsearch
{
    public partial class AIWordList : Form
    {
        public AIWordList()
        {
            InitializeComponent();
        }

        private void createNWLbl_Click(object sender, EventArgs e)
        {

        }

        private async Task<String> GetAIWords()
        {
            int minLetters = 3;
            int maxLetters = 15;
            bool isFormValid = true;
            if(subjectTB.Text.Length == 0)
            {
                isFormValid = false;
                //Display error message
                MessageBox.Show("Please enter a subject.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if(isFormValid==true) 
            {
                //Go to ChatGPT
                string chatGPTPrompt = "";
                chatGPTPrompt += $"Give me a string of {numWordsInpt.Value} {langaugeCmB.Text} words that relate to the subject of {subjectTB.Text}. ";
                chatGPTPrompt += $"Each word should contain more than {minLetters - 1} letters and less than {maxLetters + 1}. ";
                chatGPTPrompt += $"Each word should be delimited with a comma and there should be no spaces. ";
                Console.WriteLine(chatGPTPrompt);
                string apiKey = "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";
                string apiUrl = "https://api.openai.com/v1/chat/completions";

                // Set up the request headers
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
                // client.DefaultRequestHeaders.Add("Content-Type", "application/json");

                // Set up the request payload
                string messages = "[{\"role\":\"system\",\"content\":\"You are a helpful assistant.\"},{\"role\":\"user\",\"content\":\"" + chatGPTPrompt + "\"}]";
                string requestData = $"{{\"model\":\"gpt-3.5-turbo\",\"messages\":{messages}}}";

                // Make the API request
                HttpResponseMessage response = await client.PostAsync(apiUrl, new StringContent(requestData, Encoding.UTF8, "application/json"));

                // Check if the request was successful
                if (response.IsSuccessStatusCode)
                {
                    dynamic responseObject = await response.Content.ReadAsStringAsync();
                    Console.WriteLine(responseObject);
                    Type dataType = responseObject.GetType();
                    Console.WriteLine(dataType);
                    // String wordList = responseObject.choices[0].message.ToString();
                    client.Dispose();
                    return ""; // wordList;
                }
                else
                {
                    Console.WriteLine($"Error: {response.StatusCode} - {response.ReasonPhrase}");
                    client.Dispose();
                    return "";
                }
            }
            else {
                return "";
            }
        }
        private async void replaceBtn_Click(object sender, EventArgs e)
        {
            String words = await GetAIWords();
            (Application.OpenForms["CreateWordsearch"] as CreateWordsearch)?.ReplaceWords(words);
            this.Close();
        }

        private async void appendBtn_Click(object sender, EventArgs e)
        {
            String words = await GetAIWords();
            (Application.OpenForms["CreateWordsearch"] as CreateWordsearch)?.AppendWords(words);
            this.Close();
        }
    }
}
