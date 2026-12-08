namespace arrays
{
    partial class FrmArrays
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
            this.btnNumbers = new System.Windows.Forms.Button();
            this.lbxArrayDemo = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // btnNumbers
            // 
            this.btnNumbers.Location = new System.Drawing.Point(13, 13);
            this.btnNumbers.Name = "btnNumbers";
            this.btnNumbers.Size = new System.Drawing.Size(120, 23);
            this.btnNumbers.TabIndex = 0;
            this.btnNumbers.Text = "Numbers";
            this.btnNumbers.UseVisualStyleBackColor = true;
            this.btnNumbers.Click += new System.EventHandler(this.btnNumbers_Click);
            // 
            // lbxArrayDemo
            // 
            this.lbxArrayDemo.FormattingEnabled = true;
            this.lbxArrayDemo.Location = new System.Drawing.Point(13, 43);
            this.lbxArrayDemo.Name = "lbxArrayDemo";
            this.lbxArrayDemo.Size = new System.Drawing.Size(120, 186);
            this.lbxArrayDemo.TabIndex = 1;
            // 
            // FrmArrays
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(145, 236);
            this.Controls.Add(this.lbxArrayDemo);
            this.Controls.Add(this.btnNumbers);
            this.Name = "FrmArrays";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.FrmArrays_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnNumbers;
        private System.Windows.Forms.ListBox lbxArrayDemo;
    }
}

