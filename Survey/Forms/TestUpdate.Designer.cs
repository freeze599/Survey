namespace Survey2_res.Forms
{
    partial class TestUpdate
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
            this.btn_TestUpdate = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ckb_IsActive = new System.Windows.Forms.CheckBox();
            this.txt_Author = new System.Windows.Forms.TextBox();
            this.np_Duration = new System.Windows.Forms.NumericUpDown();
            this.txt_Name = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.np_Duration)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_TestUpdate
            // 
            this.btn_TestUpdate.Location = new System.Drawing.Point(15, 199);
            this.btn_TestUpdate.Name = "btn_TestUpdate";
            this.btn_TestUpdate.Size = new System.Drawing.Size(209, 33);
            this.btn_TestUpdate.TabIndex = 18;
            this.btn_TestUpdate.Text = "Update";
            this.btn_TestUpdate.UseVisualStyleBackColor = true;
            this.btn_TestUpdate.Click += new System.EventHandler(this.btn_TestUpdate_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 16);
            this.label3.TabIndex = 17;
            this.label3.Text = "Author";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 16);
            this.label2.TabIndex = 16;
            this.label2.Text = "Duration";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 15;
            this.label1.Text = "Name";
            // 
            // ckb_IsActive
            // 
            this.ckb_IsActive.AutoSize = true;
            this.ckb_IsActive.Location = new System.Drawing.Point(15, 152);
            this.ckb_IsActive.Name = "ckb_IsActive";
            this.ckb_IsActive.Size = new System.Drawing.Size(78, 20);
            this.ckb_IsActive.TabIndex = 14;
            this.ckb_IsActive.Text = "Is active";
            this.ckb_IsActive.UseVisualStyleBackColor = true;
            // 
            // txt_Author
            // 
            this.txt_Author.Location = new System.Drawing.Point(104, 110);
            this.txt_Author.Name = "txt_Author";
            this.txt_Author.Size = new System.Drawing.Size(120, 22);
            this.txt_Author.TabIndex = 13;
            // 
            // np_Duration
            // 
            this.np_Duration.Location = new System.Drawing.Point(104, 62);
            this.np_Duration.Name = "np_Duration";
            this.np_Duration.Size = new System.Drawing.Size(120, 22);
            this.np_Duration.TabIndex = 12;
            // 
            // txt_Name
            // 
            this.txt_Name.Location = new System.Drawing.Point(104, 21);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new System.Drawing.Size(120, 22);
            this.txt_Name.TabIndex = 11;
            // 
            // TestUpdate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(254, 272);
            this.Controls.Add(this.btn_TestUpdate);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ckb_IsActive);
            this.Controls.Add(this.txt_Author);
            this.Controls.Add(this.np_Duration);
            this.Controls.Add(this.txt_Name);
            this.Name = "TestUpdate";
            this.Text = "TestUpdate";
            this.Load += new System.EventHandler(this.TestUpdate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.np_Duration)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_TestUpdate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox ckb_IsActive;
        private System.Windows.Forms.TextBox txt_Author;
        private System.Windows.Forms.NumericUpDown np_Duration;
        private System.Windows.Forms.TextBox txt_Name;
    }
}