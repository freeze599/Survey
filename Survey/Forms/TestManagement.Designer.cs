namespace Survey2_res.Forms
{
    partial class TestManagement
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
            this.btn_Back = new System.Windows.Forms.Button();
            this.txt_Name = new System.Windows.Forms.TextBox();
            this.np_Duration = new System.Windows.Forms.NumericUpDown();
            this.txt_Author = new System.Windows.Forms.TextBox();
            this.ckb_IsActive = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_Process = new System.Windows.Forms.Button();
            this.gv_Tests = new System.Windows.Forms.DataGridView();
            this.gv_Question = new System.Windows.Forms.DataGridView();
            this.pn_Questions = new System.Windows.Forms.Panel();
            this.btn_AddQuestion = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.np_Duration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Tests)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Question)).BeginInit();
            this.pn_Questions.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_Back
            // 
            this.btn_Back.Location = new System.Drawing.Point(31, 29);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(209, 31);
            this.btn_Back.TabIndex = 0;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = true;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // txt_Name
            // 
            this.txt_Name.Location = new System.Drawing.Point(120, 85);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new System.Drawing.Size(120, 22);
            this.txt_Name.TabIndex = 1;
            // 
            // np_Duration
            // 
            this.np_Duration.Location = new System.Drawing.Point(120, 126);
            this.np_Duration.Name = "np_Duration";
            this.np_Duration.Size = new System.Drawing.Size(120, 22);
            this.np_Duration.TabIndex = 2;
            // 
            // txt_Author
            // 
            this.txt_Author.Location = new System.Drawing.Point(120, 174);
            this.txt_Author.Name = "txt_Author";
            this.txt_Author.Size = new System.Drawing.Size(120, 22);
            this.txt_Author.TabIndex = 3;
            // 
            // ckb_IsActive
            // 
            this.ckb_IsActive.AutoSize = true;
            this.ckb_IsActive.Location = new System.Drawing.Point(31, 216);
            this.ckb_IsActive.Name = "ckb_IsActive";
            this.ckb_IsActive.Size = new System.Drawing.Size(78, 20);
            this.ckb_IsActive.TabIndex = 5;
            this.ckb_IsActive.Text = "Is active";
            this.ckb_IsActive.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 126);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Duration";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(28, 174);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Author";
            // 
            // btn_Process
            // 
            this.btn_Process.Location = new System.Drawing.Point(115, 209);
            this.btn_Process.Name = "btn_Process";
            this.btn_Process.Size = new System.Drawing.Size(166, 33);
            this.btn_Process.TabIndex = 10;
            this.btn_Process.Text = "Register";
            this.btn_Process.UseVisualStyleBackColor = true;
            this.btn_Process.Click += new System.EventHandler(this.btn_Process_Click);
            // 
            // gv_Tests
            // 
            this.gv_Tests.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gv_Tests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gv_Tests.Location = new System.Drawing.Point(292, 29);
            this.gv_Tests.Name = "gv_Tests";
            this.gv_Tests.RowHeadersWidth = 51;
            this.gv_Tests.RowTemplate.Height = 24;
            this.gv_Tests.Size = new System.Drawing.Size(1067, 213);
            this.gv_Tests.TabIndex = 11;
            this.gv_Tests.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gv_Tests_CellContentClick);
            this.gv_Tests.SelectionChanged += new System.EventHandler(this.gv_Tests_SelectionChanged);
            // 
            // gv_Question
            // 
            this.gv_Question.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gv_Question.Location = new System.Drawing.Point(23, 3);
            this.gv_Question.Name = "gv_Question";
            this.gv_Question.RowHeadersWidth = 51;
            this.gv_Question.RowTemplate.Height = 24;
            this.gv_Question.Size = new System.Drawing.Size(1312, 247);
            this.gv_Question.TabIndex = 12;
            this.gv_Question.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gv_Question_CellContentClick);
            // 
            // pn_Questions
            // 
            this.pn_Questions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pn_Questions.Controls.Add(this.btn_AddQuestion);
            this.pn_Questions.Controls.Add(this.gv_Question);
            this.pn_Questions.Location = new System.Drawing.Point(24, 248);
            this.pn_Questions.Name = "pn_Questions";
            this.pn_Questions.Size = new System.Drawing.Size(1335, 438);
            this.pn_Questions.TabIndex = 20;
            // 
            // btn_AddQuestion
            // 
            this.btn_AddQuestion.Location = new System.Drawing.Point(23, 256);
            this.btn_AddQuestion.Name = "btn_AddQuestion";
            this.btn_AddQuestion.Size = new System.Drawing.Size(112, 65);
            this.btn_AddQuestion.TabIndex = 20;
            this.btn_AddQuestion.Text = "Add Question";
            this.btn_AddQuestion.UseVisualStyleBackColor = true;
            this.btn_AddQuestion.Click += new System.EventHandler(this.btn_AddQuestion_Click);
            // 
            // TestManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1381, 725);
            this.Controls.Add(this.pn_Questions);
            this.Controls.Add(this.gv_Tests);
            this.Controls.Add(this.btn_Process);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ckb_IsActive);
            this.Controls.Add(this.txt_Author);
            this.Controls.Add(this.np_Duration);
            this.Controls.Add(this.txt_Name);
            this.Controls.Add(this.btn_Back);
            this.Name = "TestManagement";
            this.Text = "Test Management";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.TestManagement_FormClosed);
            this.Load += new System.EventHandler(this.TestManagement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.np_Duration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Tests)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Question)).EndInit();
            this.pn_Questions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_Back;
        private System.Windows.Forms.TextBox txt_Name;
        private System.Windows.Forms.NumericUpDown np_Duration;
        private System.Windows.Forms.TextBox txt_Author;
        private System.Windows.Forms.CheckBox ckb_IsActive;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_Process;
        private System.Windows.Forms.DataGridView gv_Tests;
        private System.Windows.Forms.DataGridView gv_Question;
        private System.Windows.Forms.Panel pn_Questions;
        private System.Windows.Forms.Button btn_AddQuestion;
    }
}