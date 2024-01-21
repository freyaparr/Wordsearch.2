namespace Wordsearch
{
    partial class CreateWordsearch
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.homeBtn = new System.Windows.Forms.Button();
            this.createNWLbl = new System.Windows.Forms.Label();
            this.titleLbl = new System.Windows.Forms.Label();
            this.titleTB = new System.Windows.Forms.TextBox();
            this.descriptionLbl = new System.Windows.Forms.Label();
            this.descriptionTB = new System.Windows.Forms.RichTextBox();
            this.introLbl = new System.Windows.Forms.Label();
            this.introTB = new System.Windows.Forms.RichTextBox();
            this.createBtn = new System.Windows.Forms.Button();
            this.wordLbl = new System.Windows.Forms.Label();
            this.wordsTB = new System.Windows.Forms.RichTextBox();
            this.genListBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // homeBtn
            // 
            this.homeBtn.BackColor = System.Drawing.Color.Gainsboro;
            this.homeBtn.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.homeBtn.ForeColor = System.Drawing.Color.Green;
            this.homeBtn.Location = new System.Drawing.Point(0, 0);
            this.homeBtn.Name = "homeBtn";
            this.homeBtn.Size = new System.Drawing.Size(102, 41);
            this.homeBtn.TabIndex = 0;
            this.homeBtn.Text = "Home";
            this.homeBtn.UseVisualStyleBackColor = false;
            this.homeBtn.Click += new System.EventHandler(this.homeBtn_Click);
            // 
            // createNWLbl
            // 
            this.createNWLbl.AutoSize = true;
            this.createNWLbl.Font = new System.Drawing.Font("Microsoft YaHei", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.createNWLbl.Location = new System.Drawing.Point(105, 51);
            this.createNWLbl.Name = "createNWLbl";
            this.createNWLbl.Size = new System.Drawing.Size(475, 50);
            this.createNWLbl.TabIndex = 1;
            this.createNWLbl.Text = "Create New Wordsearch";
            // 
            // titleLbl
            // 
            this.titleLbl.AutoSize = true;
            this.titleLbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLbl.Location = new System.Drawing.Point(69, 118);
            this.titleLbl.Name = "titleLbl";
            this.titleLbl.Size = new System.Drawing.Size(60, 25);
            this.titleLbl.TabIndex = 2;
            this.titleLbl.Text = "Title*";
            // 
            // titleTB
            // 
            this.titleTB.Location = new System.Drawing.Point(74, 151);
            this.titleTB.Name = "titleTB";
            this.titleTB.Size = new System.Drawing.Size(362, 20);
            this.titleTB.TabIndex = 3;
            // 
            // descriptionLbl
            // 
            this.descriptionLbl.AutoSize = true;
            this.descriptionLbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.descriptionLbl.Location = new System.Drawing.Point(69, 184);
            this.descriptionLbl.Name = "descriptionLbl";
            this.descriptionLbl.Size = new System.Drawing.Size(308, 25);
            this.descriptionLbl.TabIndex = 4;
            this.descriptionLbl.Text = "Description (Only Visible to You)";
            // 
            // descriptionTB
            // 
            this.descriptionTB.Location = new System.Drawing.Point(74, 212);
            this.descriptionTB.Name = "descriptionTB";
            this.descriptionTB.Size = new System.Drawing.Size(362, 103);
            this.descriptionTB.TabIndex = 6;
            this.descriptionTB.Text = "";
            // 
            // introLbl
            // 
            this.introLbl.AutoSize = true;
            this.introLbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.introLbl.Location = new System.Drawing.Point(69, 325);
            this.introLbl.Name = "introLbl";
            this.introLbl.Size = new System.Drawing.Size(101, 25);
            this.introLbl.TabIndex = 7;
            this.introLbl.Text = "Intro Text";
            // 
            // introTB
            // 
            this.introTB.Location = new System.Drawing.Point(74, 353);
            this.introTB.Name = "introTB";
            this.introTB.Size = new System.Drawing.Size(362, 103);
            this.introTB.TabIndex = 8;
            this.introTB.Text = "";
            // 
            // createBtn
            // 
            this.createBtn.BackColor = System.Drawing.Color.Green;
            this.createBtn.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.createBtn.ForeColor = System.Drawing.Color.White;
            this.createBtn.Location = new System.Drawing.Point(74, 495);
            this.createBtn.Name = "createBtn";
            this.createBtn.Size = new System.Drawing.Size(165, 58);
            this.createBtn.TabIndex = 9;
            this.createBtn.Text = "Create";
            this.createBtn.UseVisualStyleBackColor = false;
            this.createBtn.Click += new System.EventHandler(this.createBtn_Click);
            // 
            // wordLbl
            // 
            this.wordLbl.AutoSize = true;
            this.wordLbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.wordLbl.Location = new System.Drawing.Point(467, 118);
            this.wordLbl.Name = "wordLbl";
            this.wordLbl.Size = new System.Drawing.Size(99, 25);
            this.wordLbl.TabIndex = 10;
            this.wordLbl.Text = "Word List";
            // 
            // wordsTB
            // 
            this.wordsTB.Location = new System.Drawing.Point(472, 146);
            this.wordsTB.Name = "wordsTB";
            this.wordsTB.Size = new System.Drawing.Size(218, 310);
            this.wordsTB.TabIndex = 11;
            this.wordsTB.Text = "";
            // 
            // genListBtn
            // 
            this.genListBtn.BackColor = System.Drawing.Color.Green;
            this.genListBtn.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.genListBtn.ForeColor = System.Drawing.Color.White;
            this.genListBtn.Location = new System.Drawing.Point(472, 450);
            this.genListBtn.Name = "genListBtn";
            this.genListBtn.Size = new System.Drawing.Size(218, 41);
            this.genListBtn.TabIndex = 12;
            this.genListBtn.Text = "AI Generated List";
            this.genListBtn.UseVisualStyleBackColor = false;
            this.genListBtn.Click += new System.EventHandler(this.genListBtn_Click);
            // 
            // CreateWordsearch
            // 
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1316, 624);
            this.Controls.Add(this.genListBtn);
            this.Controls.Add(this.wordsTB);
            this.Controls.Add(this.wordLbl);
            this.Controls.Add(this.createBtn);
            this.Controls.Add(this.introTB);
            this.Controls.Add(this.introLbl);
            this.Controls.Add(this.descriptionTB);
            this.Controls.Add(this.descriptionLbl);
            this.Controls.Add(this.titleTB);
            this.Controls.Add(this.titleLbl);
            this.Controls.Add(this.createNWLbl);
            this.Controls.Add(this.homeBtn);
            this.Name = "CreateWordsearch";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button homeBtn;
        private System.Windows.Forms.Label createNWLbl;
        private System.Windows.Forms.Label titleLbl;
        private System.Windows.Forms.TextBox titleTB;
        private System.Windows.Forms.Label descriptionLbl;
        private System.Windows.Forms.RichTextBox descriptionTB;
        private System.Windows.Forms.Label introLbl;
        private System.Windows.Forms.RichTextBox introTB;
        private System.Windows.Forms.Button createBtn;
        private System.Windows.Forms.Label wordLbl;
        private System.Windows.Forms.RichTextBox wordsTB;
        private System.Windows.Forms.Button genListBtn;
    }
}