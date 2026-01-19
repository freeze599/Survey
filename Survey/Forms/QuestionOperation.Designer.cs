namespace Survey2_res.Forms
{
    partial class QuestionOperation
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
            this.txt_Answer1 = new System.Windows.Forms.TextBox();
            this.txt_Question = new System.Windows.Forms.TextBox();
            this.txt_Answer2 = new System.Windows.Forms.TextBox();
            this.txt_Answer3 = new System.Windows.Forms.TextBox();
            this.txt_Answer4 = new System.Windows.Forms.TextBox();
            this.btn_QuestionOperation = new System.Windows.Forms.Button();
            this.np_CorrectAnswer = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.np_CorrectAnswer)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_Answer1
            // 
            this.txt_Answer1.Location = new System.Drawing.Point(12, 55);
            this.txt_Answer1.Name = "txt_Answer1";
            this.txt_Answer1.Size = new System.Drawing.Size(212, 22);
            this.txt_Answer1.TabIndex = 19;
            // 
            // txt_Question
            // 
            this.txt_Question.Location = new System.Drawing.Point(12, 12);
            this.txt_Question.Name = "txt_Question";
            this.txt_Question.Size = new System.Drawing.Size(998, 22);
            this.txt_Question.TabIndex = 23;
            // 
            // txt_Answer2
            // 
            this.txt_Answer2.Location = new System.Drawing.Point(273, 55);
            this.txt_Answer2.Name = "txt_Answer2";
            this.txt_Answer2.Size = new System.Drawing.Size(239, 22);
            this.txt_Answer2.TabIndex = 20;
            // 
            // txt_Answer3
            // 
            this.txt_Answer3.Location = new System.Drawing.Point(556, 55);
            this.txt_Answer3.Name = "txt_Answer3";
            this.txt_Answer3.Size = new System.Drawing.Size(198, 22);
            this.txt_Answer3.TabIndex = 21;
            // 
            // txt_Answer4
            // 
            this.txt_Answer4.Location = new System.Drawing.Point(800, 55);
            this.txt_Answer4.Name = "txt_Answer4";
            this.txt_Answer4.Size = new System.Drawing.Size(207, 22);
            this.txt_Answer4.TabIndex = 22;
            // 
            // btn_QuestionOperation
            // 
            this.btn_QuestionOperation.Location = new System.Drawing.Point(1039, 55);
            this.btn_QuestionOperation.Name = "btn_QuestionOperation";
            this.btn_QuestionOperation.Size = new System.Drawing.Size(120, 23);
            this.btn_QuestionOperation.TabIndex = 25;
            this.btn_QuestionOperation.Text = "Add";
            this.btn_QuestionOperation.UseVisualStyleBackColor = true;
            this.btn_QuestionOperation.Click += new System.EventHandler(this.btn_QuestionOperation_Click);
            // 
            // np_CorrectAnswer
            // 
            this.np_CorrectAnswer.Location = new System.Drawing.Point(1039, 13);
            this.np_CorrectAnswer.Maximum = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.np_CorrectAnswer.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.np_CorrectAnswer.Name = "np_CorrectAnswer";
            this.np_CorrectAnswer.Size = new System.Drawing.Size(120, 22);
            this.np_CorrectAnswer.TabIndex = 24;
            this.np_CorrectAnswer.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // QuestionOperation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1236, 450);
            this.Controls.Add(this.btn_QuestionOperation);
            this.Controls.Add(this.np_CorrectAnswer);
            this.Controls.Add(this.txt_Answer1);
            this.Controls.Add(this.txt_Question);
            this.Controls.Add(this.txt_Answer2);
            this.Controls.Add(this.txt_Answer3);
            this.Controls.Add(this.txt_Answer4);
            this.Name = "QuestionOperation";
            this.Text = "AddQuestion";
          
            ((System.ComponentModel.ISupportInitialize)(this.np_CorrectAnswer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_Answer1;
        private System.Windows.Forms.TextBox txt_Question;
        private System.Windows.Forms.TextBox txt_Answer2;
        private System.Windows.Forms.TextBox txt_Answer3;
        private System.Windows.Forms.TextBox txt_Answer4;
        private System.Windows.Forms.Button btn_QuestionOperation;
        private System.Windows.Forms.NumericUpDown np_CorrectAnswer;
    }
}