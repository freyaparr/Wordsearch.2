namespace Wordsearch
{
    partial class AIWordList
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
            this.genListLbl = new System.Windows.Forms.Label();
            this.subjectLbl = new System.Windows.Forms.Label();
            this.subjectTB = new System.Windows.Forms.TextBox();
            this.numWordsLbl = new System.Windows.Forms.Label();
            this.numWordsInpt = new System.Windows.Forms.NumericUpDown();
            this.languageLbl = new System.Windows.Forms.Label();
            this.langaugeCmB = new System.Windows.Forms.ComboBox();
            this.appendBtn = new System.Windows.Forms.Button();
            this.replaceBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numWordsInpt)).BeginInit();
            this.SuspendLayout();
            // 
            // genListLbl
            // 
            this.genListLbl.AutoSize = true;
            this.genListLbl.Font = new System.Drawing.Font("Microsoft YaHei", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.genListLbl.Location = new System.Drawing.Point(12, 36);
            this.genListLbl.Name = "genListLbl";
            this.genListLbl.Size = new System.Drawing.Size(348, 36);
            this.genListLbl.TabIndex = 2;
            this.genListLbl.Text = "Get AI Generated Words";
            this.genListLbl.Click += new System.EventHandler(this.createNWLbl_Click);
            // 
            // subjectLbl
            // 
            this.subjectLbl.AutoSize = true;
            this.subjectLbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subjectLbl.Location = new System.Drawing.Point(43, 100);
            this.subjectLbl.Name = "subjectLbl";
            this.subjectLbl.Size = new System.Drawing.Size(80, 25);
            this.subjectLbl.TabIndex = 11;
            this.subjectLbl.Text = "Subject";
            // 
            // subjectTB
            // 
            this.subjectTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subjectTB.Location = new System.Drawing.Point(48, 138);
            this.subjectTB.Name = "subjectTB";
            this.subjectTB.Size = new System.Drawing.Size(249, 29);
            this.subjectTB.TabIndex = 12;
            // 
            // numWordsLbl
            // 
            this.numWordsLbl.AutoSize = true;
            this.numWordsLbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numWordsLbl.Location = new System.Drawing.Point(43, 190);
            this.numWordsLbl.Name = "numWordsLbl";
            this.numWordsLbl.Size = new System.Drawing.Size(122, 25);
            this.numWordsLbl.TabIndex = 13;
            this.numWordsLbl.Text = "Num Words";
            // 
            // numWordsInpt
            // 
            this.numWordsInpt.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numWordsInpt.Location = new System.Drawing.Point(48, 218);
            this.numWordsInpt.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numWordsInpt.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numWordsInpt.Name = "numWordsInpt";
            this.numWordsInpt.Size = new System.Drawing.Size(120, 29);
            this.numWordsInpt.TabIndex = 14;
            this.numWordsInpt.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // languageLbl
            // 
            this.languageLbl.AutoSize = true;
            this.languageLbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.languageLbl.Location = new System.Drawing.Point(46, 283);
            this.languageLbl.Name = "languageLbl";
            this.languageLbl.Size = new System.Drawing.Size(103, 25);
            this.languageLbl.TabIndex = 15;
            this.languageLbl.Text = "Language";
            // 
            // langaugeCmB
            // 
            this.langaugeCmB.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.langaugeCmB.FormattingEnabled = true;
            this.langaugeCmB.Items.AddRange(new object[] {
            "English",
            "French",
            "Spanish",
            "German",
            "Welsh",
            "Gaelic",
            "Italian",
            "Portuguese",
            "Dutch",
            "Russian"});
            this.langaugeCmB.Location = new System.Drawing.Point(48, 311);
            this.langaugeCmB.Name = "langaugeCmB";
            this.langaugeCmB.Size = new System.Drawing.Size(249, 32);
            this.langaugeCmB.TabIndex = 16;
            // 
            // appendBtn
            // 
            this.appendBtn.BackColor = System.Drawing.Color.Green;
            this.appendBtn.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.appendBtn.ForeColor = System.Drawing.Color.White;
            this.appendBtn.Location = new System.Drawing.Point(48, 378);
            this.appendBtn.Name = "appendBtn";
            this.appendBtn.Size = new System.Drawing.Size(120, 49);
            this.appendBtn.TabIndex = 17;
            this.appendBtn.Text = "Append List";
            this.appendBtn.UseVisualStyleBackColor = false;
            this.appendBtn.Click += new System.EventHandler(this.appendBtn_Click);
            // 
            // replaceBtn
            // 
            this.replaceBtn.BackColor = System.Drawing.Color.Green;
            this.replaceBtn.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.replaceBtn.ForeColor = System.Drawing.Color.White;
            this.replaceBtn.Location = new System.Drawing.Point(174, 378);
            this.replaceBtn.Name = "replaceBtn";
            this.replaceBtn.Size = new System.Drawing.Size(123, 49);
            this.replaceBtn.TabIndex = 18;
            this.replaceBtn.Text = "Replace List";
            this.replaceBtn.UseVisualStyleBackColor = false;
            this.replaceBtn.Click += new System.EventHandler(this.replaceBtn_Click);
            // 
            // AIWordList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(370, 471);
            this.Controls.Add(this.replaceBtn);
            this.Controls.Add(this.appendBtn);
            this.Controls.Add(this.langaugeCmB);
            this.Controls.Add(this.languageLbl);
            this.Controls.Add(this.numWordsInpt);
            this.Controls.Add(this.numWordsLbl);
            this.Controls.Add(this.subjectTB);
            this.Controls.Add(this.subjectLbl);
            this.Controls.Add(this.genListLbl);
            this.Name = "AIWordList";
            this.Text = "AIWordList";
            ((System.ComponentModel.ISupportInitialize)(this.numWordsInpt)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label genListLbl;
        private System.Windows.Forms.Label subjectLbl;
        private System.Windows.Forms.TextBox subjectTB;
        private System.Windows.Forms.Label numWordsLbl;
        private System.Windows.Forms.NumericUpDown numWordsInpt;
        private System.Windows.Forms.Label languageLbl;
        private System.Windows.Forms.ComboBox langaugeCmB;
        private System.Windows.Forms.Button appendBtn;
        private System.Windows.Forms.Button replaceBtn;
    }
}