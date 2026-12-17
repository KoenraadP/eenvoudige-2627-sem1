namespace TotalPrice
{
    partial class frmTotalPrice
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
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.btnAddPrice = new System.Windows.Forms.Button();
            this.lbxPrices = new System.Windows.Forms.ListBox();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.btnCalculateTotalPrice = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(13, 13);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(100, 20);
            this.txtPrice.TabIndex = 0;
            // 
            // btnAddPrice
            // 
            this.btnAddPrice.Location = new System.Drawing.Point(13, 39);
            this.btnAddPrice.Name = "btnAddPrice";
            this.btnAddPrice.Size = new System.Drawing.Size(100, 23);
            this.btnAddPrice.TabIndex = 1;
            this.btnAddPrice.Text = "Toevoegen";
            this.btnAddPrice.UseVisualStyleBackColor = true;
            this.btnAddPrice.Click += new System.EventHandler(this.btnAddPrice_Click);
            // 
            // lbxPrices
            // 
            this.lbxPrices.FormattingEnabled = true;
            this.lbxPrices.Location = new System.Drawing.Point(13, 68);
            this.lbxPrices.Name = "lbxPrices";
            this.lbxPrices.Size = new System.Drawing.Size(100, 147);
            this.lbxPrices.TabIndex = 2;
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.Location = new System.Drawing.Point(13, 221);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(29, 13);
            this.lblTotalPrice.TabIndex = 3;
            this.lblTotalPrice.Text = "label";
            // 
            // btnCalculateTotalPrice
            // 
            this.btnCalculateTotalPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculateTotalPrice.ForeColor = System.Drawing.Color.Red;
            this.btnCalculateTotalPrice.Location = new System.Drawing.Point(13, 240);
            this.btnCalculateTotalPrice.Name = "btnCalculateTotalPrice";
            this.btnCalculateTotalPrice.Size = new System.Drawing.Size(100, 45);
            this.btnCalculateTotalPrice.TabIndex = 4;
            this.btnCalculateTotalPrice.Text = "😶‍🌫️";
            this.btnCalculateTotalPrice.UseVisualStyleBackColor = true;
            this.btnCalculateTotalPrice.Click += new System.EventHandler(this.btnCalculateTotalPrice_Click);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.Lime;
            this.btnReset.Location = new System.Drawing.Point(12, 291);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(100, 46);
            this.btnReset.TabIndex = 5;
            this.btnReset.Text = "🤮";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // frmTotalPrice
            // 
            this.AcceptButton = this.btnAddPrice;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(128, 349);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCalculateTotalPrice);
            this.Controls.Add(this.lblTotalPrice);
            this.Controls.Add(this.lbxPrices);
            this.Controls.Add(this.btnAddPrice);
            this.Controls.Add(this.txtPrice);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTotalPrice";
            this.Text = "TotalPrice";
            this.Load += new System.EventHandler(this.frmTotalPrice_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Button btnAddPrice;
        private System.Windows.Forms.ListBox lbxPrices;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Button btnCalculateTotalPrice;
        private System.Windows.Forms.Button btnReset;
    }
}

