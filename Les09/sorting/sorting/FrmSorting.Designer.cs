namespace sorting
{
    partial class FrmSorting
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
            this.btnRandom = new System.Windows.Forms.Button();
            this.btnSort = new System.Windows.Forms.Button();
            this.btnThree = new System.Windows.Forms.Button();
            this.lbxRandom = new System.Windows.Forms.ListBox();
            this.lbxSorted = new System.Windows.Forms.ListBox();
            this.lbxThree = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // btnRandom
            // 
            this.btnRandom.Location = new System.Drawing.Point(13, 13);
            this.btnRandom.Name = "btnRandom";
            this.btnRandom.Size = new System.Drawing.Size(85, 23);
            this.btnRandom.TabIndex = 0;
            this.btnRandom.Text = "Random";
            this.btnRandom.UseVisualStyleBackColor = true;
            this.btnRandom.Click += new System.EventHandler(this.btnRandom_Click);
            // 
            // btnSort
            // 
            this.btnSort.Location = new System.Drawing.Point(104, 12);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(85, 23);
            this.btnSort.TabIndex = 1;
            this.btnSort.Text = "Sorteren";
            this.btnSort.UseVisualStyleBackColor = true;
            this.btnSort.Click += new System.EventHandler(this.btnSort_Click);
            // 
            // btnThree
            // 
            this.btnThree.Location = new System.Drawing.Point(195, 13);
            this.btnThree.Name = "btnThree";
            this.btnThree.Size = new System.Drawing.Size(85, 23);
            this.btnThree.TabIndex = 2;
            this.btnThree.Text = "Eerste drie";
            this.btnThree.UseVisualStyleBackColor = true;
            this.btnThree.Click += new System.EventHandler(this.btnThree_Click);
            // 
            // lbxRandom
            // 
            this.lbxRandom.FormattingEnabled = true;
            this.lbxRandom.Location = new System.Drawing.Point(13, 43);
            this.lbxRandom.Name = "lbxRandom";
            this.lbxRandom.Size = new System.Drawing.Size(85, 251);
            this.lbxRandom.TabIndex = 3;
            // 
            // lbxSorted
            // 
            this.lbxSorted.FormattingEnabled = true;
            this.lbxSorted.Location = new System.Drawing.Point(104, 41);
            this.lbxSorted.Name = "lbxSorted";
            this.lbxSorted.Size = new System.Drawing.Size(85, 251);
            this.lbxSorted.TabIndex = 4;
            // 
            // lbxThree
            // 
            this.lbxThree.FormattingEnabled = true;
            this.lbxThree.Location = new System.Drawing.Point(195, 41);
            this.lbxThree.Name = "lbxThree";
            this.lbxThree.Size = new System.Drawing.Size(85, 251);
            this.lbxThree.TabIndex = 5;
            // 
            // FrmSorting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(296, 308);
            this.Controls.Add(this.lbxThree);
            this.Controls.Add(this.lbxSorted);
            this.Controls.Add(this.lbxRandom);
            this.Controls.Add(this.btnThree);
            this.Controls.Add(this.btnSort);
            this.Controls.Add(this.btnRandom);
            this.Name = "FrmSorting";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.FrmSorting_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnRandom;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.Button btnThree;
        private System.Windows.Forms.ListBox lbxRandom;
        private System.Windows.Forms.ListBox lbxSorted;
        private System.Windows.Forms.ListBox lbxThree;
    }
}

