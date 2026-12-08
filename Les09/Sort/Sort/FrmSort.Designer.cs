namespace Sort
{
    partial class FrmSort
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
            this.txt1 = new System.Windows.Forms.TextBox();
            this.txt5 = new System.Windows.Forms.TextBox();
            this.txt4 = new System.Windows.Forms.TextBox();
            this.txt3 = new System.Windows.Forms.TextBox();
            this.txt2 = new System.Windows.Forms.TextBox();
            this.btnSort = new System.Windows.Forms.Button();
            this.txt7 = new System.Windows.Forms.TextBox();
            this.txt8 = new System.Windows.Forms.TextBox();
            this.txt9 = new System.Windows.Forms.TextBox();
            this.txt10 = new System.Windows.Forms.TextBox();
            this.txt6 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txt1
            // 
            this.txt1.Location = new System.Drawing.Point(12, 12);
            this.txt1.Name = "txt1";
            this.txt1.Size = new System.Drawing.Size(40, 20);
            this.txt1.TabIndex = 0;
            // 
            // txt5
            // 
            this.txt5.Location = new System.Drawing.Point(256, 12);
            this.txt5.Name = "txt5";
            this.txt5.Size = new System.Drawing.Size(40, 20);
            this.txt5.TabIndex = 4;
            // 
            // txt4
            // 
            this.txt4.Location = new System.Drawing.Point(195, 12);
            this.txt4.Name = "txt4";
            this.txt4.Size = new System.Drawing.Size(40, 20);
            this.txt4.TabIndex = 3;
            // 
            // txt3
            // 
            this.txt3.Location = new System.Drawing.Point(134, 12);
            this.txt3.Name = "txt3";
            this.txt3.Size = new System.Drawing.Size(40, 20);
            this.txt3.TabIndex = 2;
            // 
            // txt2
            // 
            this.txt2.Location = new System.Drawing.Point(73, 12);
            this.txt2.Name = "txt2";
            this.txt2.Size = new System.Drawing.Size(40, 20);
            this.txt2.TabIndex = 1;
            // 
            // btnSort
            // 
            this.btnSort.Location = new System.Drawing.Point(12, 54);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(284, 23);
            this.btnSort.TabIndex = 5;
            this.btnSort.Text = "Sorteren";
            this.btnSort.UseVisualStyleBackColor = true;
            this.btnSort.Click += new System.EventHandler(this.BtnSort_Click);
            // 
            // txt7
            // 
            this.txt7.Location = new System.Drawing.Point(73, 100);
            this.txt7.Name = "txt7";
            this.txt7.Size = new System.Drawing.Size(40, 20);
            this.txt7.TabIndex = 10;
            // 
            // txt8
            // 
            this.txt8.Location = new System.Drawing.Point(134, 100);
            this.txt8.Name = "txt8";
            this.txt8.Size = new System.Drawing.Size(40, 20);
            this.txt8.TabIndex = 9;
            // 
            // txt9
            // 
            this.txt9.Location = new System.Drawing.Point(195, 100);
            this.txt9.Name = "txt9";
            this.txt9.Size = new System.Drawing.Size(40, 20);
            this.txt9.TabIndex = 8;
            // 
            // txt10
            // 
            this.txt10.Location = new System.Drawing.Point(256, 100);
            this.txt10.Name = "txt10";
            this.txt10.Size = new System.Drawing.Size(40, 20);
            this.txt10.TabIndex = 7;
            // 
            // txt6
            // 
            this.txt6.Location = new System.Drawing.Point(12, 100);
            this.txt6.Name = "txt6";
            this.txt6.Size = new System.Drawing.Size(40, 20);
            this.txt6.TabIndex = 6;
            // 
            // FrmSort
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(315, 135);
            this.Controls.Add(this.txt7);
            this.Controls.Add(this.txt8);
            this.Controls.Add(this.txt9);
            this.Controls.Add(this.txt10);
            this.Controls.Add(this.txt6);
            this.Controls.Add(this.btnSort);
            this.Controls.Add(this.txt2);
            this.Controls.Add(this.txt3);
            this.Controls.Add(this.txt4);
            this.Controls.Add(this.txt5);
            this.Controls.Add(this.txt1);
            this.Name = "FrmSort";
            this.Text = "Sorteren";
            this.Load += new System.EventHandler(this.FrmSort_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt1;
        private System.Windows.Forms.TextBox txt5;
        private System.Windows.Forms.TextBox txt4;
        private System.Windows.Forms.TextBox txt3;
        private System.Windows.Forms.TextBox txt2;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.TextBox txt7;
        private System.Windows.Forms.TextBox txt8;
        private System.Windows.Forms.TextBox txt9;
        private System.Windows.Forms.TextBox txt10;
        private System.Windows.Forms.TextBox txt6;
    }
}

