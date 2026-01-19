namespace Survey2_res.Forms
{
    partial class TestOperation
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
            this.btn_Process = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ckb_IsActive = new System.Windows.Forms.CheckBox();
            this.txt_Author = new System.Windows.Forms.TextBox();
            this.np_Duration = new System.Windows.Forms.NumericUpDown();
            this.txt_Name = new System.Windows.Forms.TextBox();
            this.btn_Back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.np_Duration)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_Process
            // 
            this.btn_Process.Location = new System.Drawing.Point(96, 218);
            this.btn_Process.Name = "btn_Process";
            this.btn_Process.Size = new System.Drawing.Size(125, 33);
            this.btn_Process.TabIndex = 19;
            this.btn_Process.Text = "Register";
            this.btn_Process.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 183);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 16);
            this.label3.TabIndex = 18;
            this.label3.Text = "Author";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 135);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 16);
            this.label2.TabIndex = 17;
            this.label2.Text = "Duration";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 94);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 16;
            this.label1.Text = "Name";
            // 
            // ckb_IsActive
            // 
            this.ckb_IsActive.AutoSize = true;
            this.ckb_IsActive.Location = new System.Drawing.Point(12, 225);
            this.ckb_IsActive.Name = "ckb_IsActive";
            this.ckb_IsActive.Size = new System.Drawing.Size(78, 20);
            this.ckb_IsActive.TabIndex = 15;
            this.ckb_IsActive.Text = "Is active";
            this.ckb_IsActive.UseVisualStyleBackColor = true;
            // 
            // txt_Author
            // 
            this.txt_Author.Location = new System.Drawing.Point(101, 183);
            this.txt_Author.Name = "txt_Author";
            this.txt_Author.Size = new System.Drawing.Size(120, 22);
            this.txt_Author.TabIndex = 14;
            // 
            // np_Duration
            // 
            this.np_Duration.Location = new System.Drawing.Point(101, 135);
            this.np_Duration.Name = "np_Duration";
            this.np_Duration.Size = new System.Drawing.Size(120, 22);
            this.np_Duration.TabIndex = 13;
            // 
            // txt_Name
            // 
            this.txt_Name.Location = new System.Drawing.Point(101, 94);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new System.Drawing.Size(120, 22);
            this.txt_Name.TabIndex = 12;
            // 
            // btn_Back
            // 
            this.btn_Back.Location = new System.Drawing.Point(12, 38);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(209, 31);
            this.btn_Back.TabIndex = 11;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = true;
            // 
            // TestOperation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_Process);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ckb_IsActive);
            this.Controls.Add(this.txt_Author);
            this.Controls.Add(this.np_Duration);
            this.Controls.Add(this.txt_Name);
            this.Controls.Add(this.btn_Back);
            this.Name = "TestOperation";
            this.Text = "TestOperation";
            ((System.ComponentModel.ISupportInitialize)(this.np_Duration)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_Process;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox ckb_IsActive;
        private System.Windows.Forms.TextBox txt_Author;
        private System.Windows.Forms.NumericUpDown np_Duration;
        private System.Windows.Forms.TextBox txt_Name;
        private System.Windows.Forms.Button btn_Back;
    }
}