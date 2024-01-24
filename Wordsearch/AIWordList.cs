using System;
using System.Configuration;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using Newtonsoft.Json;

namespace Wordsearch
{
    public partial class AIWordList : Form
    {
        public AIWordList()
        {
            InitializeComponent();
            langaugeCmB.SelectedIndex = 0;
        }

        private void createNWLbl_Click(object sender, EventArgs e)
        {

        }

        private async Task<string> GetAIWords()
        {
            int minLetters = 3;
            int maxLetters = 15;
            bool isFormValid = true;
            if (subjectTB.Text.Length == 0)
            {
                isFormValid = false;
                //Display error message
                MessageBox.Show("Please enter a subject.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (isFormValid==true) 
            {
                // Go to ChatGPT
                string chatGPTPrompt = "";
                chatGPTPrompt += $"Give me a string of {numWordsInpt.Value} {langaugeCmB.Text} words with the subject of {subjectTB.Text}. ";
                chatGPTPrompt += $"Each word should contain more than {minLetters - 1} letters and less than {maxLetters + 1}. ";
                chatGPTPrompt += $"Each word should be delimited with a comma and there should be no spaces. ";
                chatGPTPrompt += "This delimited list should be in alphabetical order.";
                Console.WriteLine(chatGPTPrompt);
                string apiKey = ConfigurationManager.AppSettings["ChatGPTAPIKey"];
                string apiUrl = "https://api.openai.com/v1/chat/completions";

                // Set up the request headers
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                // Set up the request payload
                string messages = "[{\"role\":\"system\",\"content\":\"You are a helpful assistant.\"},{\"role\":\"user\",\"content\":\"" + chatGPTPrompt + "\"}]";
                string requestData = $"{{\"model\":\"gpt-3.5-turbo\",\"messages\":{messages}}}";

                // Make the API request
                HttpResponseMessage response = await client.PostAsync(apiUrl, new StringContent(requestData, Encoding.UTF8, "application/json"));

                // Check if the request was successful
                if (response.IsSuccessStatusCode)
                {
                    string jsonResponseStr = await response.Content.ReadAsStringAsync();
                    ChatGPTApiResponse jsonResponseObj = JsonConvert.DeserializeObject<ChatGPTApiResponse>(jsonResponseStr);
                    string wordList = jsonResponseObj?.Choices[0]?.Message?.Content;
                    wordList = Regex.Replace(wordList, @"\s", "");
                    wordList = Regex.Replace(wordList, ",", "\n");
                    client.Dispose();
                    return wordList;
                }
                else
                {
                    MessageBox.Show("There was an error getting the AI generated word list.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            bool isFormValid = true;

            if (subjectTB.Text.Trim().Length == 0)
            {
                subjectTB.Text = "";
                isFormValid = false;
                MessageBox.Show("Please enter a subject.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (isFormValid)
            {
                string words = await GetAIWords();
                (Application.OpenForms["CreateWordsearch"] as CreateWordsearch)?.ReplaceWords(words);
                this.Close();
            }
        }

        private async void appendBtn_Click(object sender, EventArgs e)
        {
            bool isFormValid = true;

            if (subjectTB.Text.Trim().Length == 0)
            {
                subjectTB.Text = "";
                isFormValid = false;
                MessageBox.Show("Please enter a subject.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (isFormValid)
            {
                string words = await GetAIWords();
                (Application.OpenForms["CreateWordsearch"] as CreateWordsearch)?.AppendWords(words);
                this.Close();
            }
            
        }
    }

    public class ChatGPTApiResponse
    {
        public string Id { get; set; }
        public string Object { get; set; }
        public long Created { get; set; }
        public string Model { get; set; }
        public List<Choice> Choices { get; set; }
        public Usage Usage { get; set; }
        public object SystemFingerprint { get; set; }
    }

    public class Choice
    {
        public int Index { get; set; }
        public Message Message { get; set; }
        public object Logprobs { get; set; }
        public string FinishReason { get; set; }
    }

    public class Message
    {
        public string Role { get; set; }
        public string Content { get; set; }
    }

    public class Usage
    {
        public int PromptTokens { get; set; }
        public int CompletionTokens { get; set; }
        public int TotalTokens { get; set; }
    }










}
