namespace Loops
{
    partial class FrmLoops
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
            this.txtLoop = new System.Windows.Forms.TextBox();
            this.btnLoop = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtLoop
            // 
            this.txtLoop.Location = new System.Drawing.Point(12, 41);
            this.txtLoop.Multiline = true;
            this.txtLoop.Name = "txtLoop";
            this.txtLoop.ReadOnly = true;
            this.txtLoop.Size = new System.Drawing.Size(100, 208);
            this.txtLoop.TabIndex = 0;
            // 
            // btnLoop
            // 
            this.btnLoop.Location = new System.Drawing.Point(12, 12);
            this.btnLoop.Name = "btnLoop";
            this.btnLoop.Size = new System.Drawing.Size(100, 23);
            this.btnLoop.TabIndex = 1;
            this.btnLoop.Text = "loop uitvoeren";
            this.btnLoop.UseVisualStyleBackColor = true;
            this.btnLoop.Click += new System.EventHandler(this.btnLoop_Click);
            // 
            // FrmLoops
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(124, 261);
            this.Controls.Add(this.btnLoop);
            this.Controls.Add(this.txtLoop);
            this.Name = "FrmLoops";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtLoop;
        private System.Windows.Forms.Button btnLoop;
    }
}

