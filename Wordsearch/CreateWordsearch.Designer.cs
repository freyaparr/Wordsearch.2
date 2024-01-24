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
            this.columnsLbl = new System.Windows.Forms.Label();
            this.rowsLbl = new System.Windows.Forms.Label();
            this.columnsInpt = new System.Windows.Forms.NumericUpDown();
            this.rowsInpt = new System.Windows.Forms.NumericUpDown();
            this.caseLbl = new System.Windows.Forms.Label();
            this.fillLettersLbl = new System.Windows.Forms.Label();
            this.caseCmB = new System.Windows.Forms.ComboBox();
            this.fillCmB = new System.Windows.Forms.ComboBox();
            this.wordDirLbl = new System.Windows.Forms.Label();
            this.visShareLbl = new System.Windows.Forms.Label();
            this.allowDiagChk = new System.Windows.Forms.CheckBox();
            this.allowBackChk = new System.Windows.Forms.CheckBox();
            this.publicChk = new System.Windows.Forms.CheckBox();
            this.cloneChk = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.columnsInpt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rowsInpt)).BeginInit();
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
            this.titleTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleTB.Location = new System.Drawing.Point(74, 146);
            this.titleTB.Name = "titleTB";
            this.titleTB.Size = new System.Drawing.Size(362, 29);
            this.titleTB.TabIndex = 3;
            // 
            // descriptionLbl
            // 
            this.descriptionLbl.AutoSize = true;
            this.descriptionLbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.descriptionLbl.Location = new System.Drawing.Point(69, 209);
            this.descriptionLbl.Name = "descriptionLbl";
            this.descriptionLbl.Size = new System.Drawing.Size(308, 25);
            this.descriptionLbl.TabIndex = 4;
            this.descriptionLbl.Text = "Description (Only Visible to You)";
            // 
            // descriptionTB
            // 
            this.descriptionTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.descriptionTB.Location = new System.Drawing.Point(74, 237);
            this.descriptionTB.Name = "descriptionTB";
            this.descriptionTB.Size = new System.Drawing.Size(362, 103);
            this.descriptionTB.TabIndex = 6;
            this.descriptionTB.Text = "";
            // 
            // introLbl
            // 
            this.introLbl.AutoSize = true;
            this.introLbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.introLbl.Location = new System.Drawing.Point(69, 382);
            this.introLbl.Name = "introLbl";
            this.introLbl.Size = new System.Drawing.Size(101, 25);
            this.introLbl.TabIndex = 7;
            this.introLbl.Text = "Intro Text";
            // 
            // introTB
            // 
            this.introTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.introTB.Location = new System.Drawing.Point(74, 410);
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
            this.createBtn.Location = new System.Drawing.Point(74, 535);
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
            this.wordLbl.Size = new System.Drawing.Size(137, 25);
            this.wordLbl.TabIndex = 10;
            this.wordLbl.Text = "Word List (0)*";
            // 
            // wordsTB
            // 
            this.wordsTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.wordsTB.Location = new System.Drawing.Point(472, 146);
            this.wordsTB.Name = "wordsTB";
            this.wordsTB.Size = new System.Drawing.Size(285, 320);
            this.wordsTB.TabIndex = 11;
            this.wordsTB.Text = "";
            this.wordsTB.TextChanged += new System.EventHandler(this.wordsTB_TextChanged);
            // 
            // genListBtn
            // 
            this.genListBtn.BackColor = System.Drawing.Color.Green;
            this.genListBtn.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.genListBtn.ForeColor = System.Drawing.Color.White;
            this.genListBtn.Location = new System.Drawing.Point(472, 472);
            this.genListBtn.Name = "genListBtn";
            this.genListBtn.Size = new System.Drawing.Size(285, 41);
            this.genListBtn.TabIndex = 12;
            this.genListBtn.Text = "Get AI Generated Words (Optn)";
            this.genListBtn.UseVisualStyleBackColor = false;
            this.genListBtn.Click += new System.EventHandler(this.genListBtn_Click);
            // 
            // columnsLbl
            // 
            this.columnsLbl.AutoSize = true;
            this.columnsLbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.columnsLbl.Location = new System.Drawing.Point(779, 118);
            this.columnsLbl.Name = "columnsLbl";
            this.columnsLbl.Size = new System.Drawing.Size(144, 25);
            this.columnsLbl.TabIndex = 13;
            this.columnsLbl.Text = "Num Columns";
            this.columnsLbl.Click += new System.EventHandler(this.label1_Click);
            // 
            // rowsLbl
            // 
            this.rowsLbl.AutoSize = true;
            this.rowsLbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rowsLbl.Location = new System.Drawing.Point(942, 118);
            this.rowsLbl.Name = "rowsLbl";
            this.rowsLbl.Size = new System.Drawing.Size(111, 25);
            this.rowsLbl.TabIndex = 14;
            this.rowsLbl.Text = "Num Rows";
            // 
            // columnsInpt
            // 
            this.columnsInpt.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.columnsInpt.Location = new System.Drawing.Point(786, 146);
            this.columnsInpt.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.columnsInpt.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.columnsInpt.Name = "columnsInpt";
            this.columnsInpt.Size = new System.Drawing.Size(139, 29);
            this.columnsInpt.TabIndex = 15;
            this.columnsInpt.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // rowsInpt
            // 
            this.rowsInpt.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rowsInpt.Location = new System.Drawing.Point(947, 146);
            this.rowsInpt.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.rowsInpt.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.rowsInpt.Name = "rowsInpt";
            this.rowsInpt.Size = new System.Drawing.Size(139, 29);
            this.rowsInpt.TabIndex = 17;
            this.rowsInpt.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // caseLbl
            // 
            this.caseLbl.AutoSize = true;
            this.caseLbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.caseLbl.Location = new System.Drawing.Point(779, 194);
            this.caseLbl.Name = "caseLbl";
            this.caseLbl.Size = new System.Drawing.Size(56, 25);
            this.caseLbl.TabIndex = 18;
            this.caseLbl.Text = "Case";
            // 
            // fillLettersLbl
            // 
            this.fillLettersLbl.AutoSize = true;
            this.fillLettersLbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fillLettersLbl.Location = new System.Drawing.Point(942, 194);
            this.fillLettersLbl.Name = "fillLettersLbl";
            this.fillLettersLbl.Size = new System.Drawing.Size(105, 25);
            this.fillLettersLbl.TabIndex = 19;
            this.fillLettersLbl.Text = "Fill Letters";
            // 
            // caseCmB
            // 
            this.caseCmB.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.caseCmB.FormattingEnabled = true;
            this.caseCmB.Location = new System.Drawing.Point(786, 222);
            this.caseCmB.Name = "caseCmB";
            this.caseCmB.Size = new System.Drawing.Size(144, 32);
            this.caseCmB.TabIndex = 20;
            // 
            // fillCmB
            // 
            this.fillCmB.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fillCmB.FormattingEnabled = true;
            this.fillCmB.Location = new System.Drawing.Point(947, 222);
            this.fillCmB.Name = "fillCmB";
            this.fillCmB.Size = new System.Drawing.Size(144, 32);
            this.fillCmB.TabIndex = 21;
            // 
            // wordDirLbl
            // 
            this.wordDirLbl.AutoSize = true;
            this.wordDirLbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.wordDirLbl.Location = new System.Drawing.Point(781, 273);
            this.wordDirLbl.Name = "wordDirLbl";
            this.wordDirLbl.Size = new System.Drawing.Size(160, 25);
            this.wordDirLbl.TabIndex = 22;
            this.wordDirLbl.Text = "Word Directions";
            // 
            // visShareLbl
            // 
            this.visShareLbl.AutoSize = true;
            this.visShareLbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.visShareLbl.Location = new System.Drawing.Point(781, 368);
            this.visShareLbl.Name = "visShareLbl";
            this.visShareLbl.Size = new System.Drawing.Size(319, 25);
            this.visShareLbl.TabIndex = 23;
            this.visShareLbl.Text = "Wordsearch Visibility/Shareability";
            // 
            // allowDiagChk
            // 
            this.allowDiagChk.AutoSize = true;
            this.allowDiagChk.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.allowDiagChk.Location = new System.Drawing.Point(786, 301);
            this.allowDiagChk.Name = "allowDiagChk";
            this.allowDiagChk.Size = new System.Drawing.Size(137, 24);
            this.allowDiagChk.TabIndex = 24;
            this.allowDiagChk.Text = "Allow Diagonal";
            this.allowDiagChk.UseVisualStyleBackColor = true;
            // 
            // allowBackChk
            // 
            this.allowBackChk.AutoSize = true;
            this.allowBackChk.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.allowBackChk.Location = new System.Drawing.Point(786, 331);
            this.allowBackChk.Name = "allowBackChk";
            this.allowBackChk.Size = new System.Drawing.Size(149, 24);
            this.allowBackChk.TabIndex = 25;
            this.allowBackChk.Text = "Allow Backwards";
            this.allowBackChk.UseVisualStyleBackColor = true;
            // 
            // publicChk
            // 
            this.publicChk.AutoSize = true;
            this.publicChk.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.publicChk.Location = new System.Drawing.Point(786, 396);
            this.publicChk.Name = "publicChk";
            this.publicChk.Size = new System.Drawing.Size(87, 24);
            this.publicChk.TabIndex = 26;
            this.publicChk.Text = "Is Public";
            this.publicChk.UseVisualStyleBackColor = true;
            // 
            // cloneChk
            // 
            this.cloneChk.AutoSize = true;
            this.cloneChk.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cloneChk.Location = new System.Drawing.Point(786, 426);
            this.cloneChk.Name = "cloneChk";
            this.cloneChk.Size = new System.Drawing.Size(137, 24);
            this.cloneChk.TabIndex = 27;
            this.cloneChk.Text = "Can Be Cloned ";
            this.cloneChk.UseVisualStyleBackColor = true;
            // 
            // CreateWordsearch
            // 
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1316, 624);
            this.Controls.Add(this.cloneChk);
            this.Controls.Add(this.publicChk);
            this.Controls.Add(this.allowBackChk);
            this.Controls.Add(this.allowDiagChk);
            this.Controls.Add(this.visShareLbl);
            this.Controls.Add(this.wordDirLbl);
            this.Controls.Add(this.fillCmB);
            this.Controls.Add(this.caseCmB);
            this.Controls.Add(this.fillLettersLbl);
            this.Controls.Add(this.caseLbl);
            this.Controls.Add(this.rowsInpt);
            this.Controls.Add(this.columnsInpt);
            this.Controls.Add(this.rowsLbl);
            this.Controls.Add(this.columnsLbl);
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
            ((System.ComponentModel.ISupportInitialize)(this.columnsInpt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rowsInpt)).EndInit();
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
        private System.Windows.Forms.Label columnsLbl;
        private System.Windows.Forms.Label rowsLbl;
        private System.Windows.Forms.NumericUpDown columnsInpt;
        private System.Windows.Forms.NumericUpDown rowsInpt;
        private System.Windows.Forms.Label caseLbl;
        private System.Windows.Forms.Label fillLettersLbl;
        private System.Windows.Forms.ComboBox caseCmB;
        private System.Windows.Forms.ComboBox fillCmB;
        private System.Windows.Forms.Label wordDirLbl;
        private System.Windows.Forms.Label visShareLbl;
        private System.Windows.Forms.CheckBox allowDiagChk;
        private System.Windows.Forms.CheckBox allowBackChk;
        private System.Windows.Forms.CheckBox publicChk;
        private System.Windows.Forms.CheckBox cloneChk;
    }
}