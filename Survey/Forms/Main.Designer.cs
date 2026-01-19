namespace Survey2_res
{
    partial class Main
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
            this.btn_TestMng = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_TestMng
            // 
            this.btn_TestMng.Location = new System.Drawing.Point(12, 108);
            this.btn_TestMng.Name = "btn_TestMng";
            this.btn_TestMng.Size = new System.Drawing.Size(157, 27);
            this.btn_TestMng.TabIndex = 0;
            this.btn_TestMng.Text = "Test Management";
            this.btn_TestMng.UseVisualStyleBackColor = true;
            this.btn_TestMng.Click += new System.EventHandler(this.btn_TestMng_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1137, 467);
            this.Controls.Add(this.btn_TestMng);
            this.Name = "Main";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_TestMng;
    }
}

