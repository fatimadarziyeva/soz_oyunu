namespace soz_oyunu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblSoz = new System.Windows.Forms.Label();
            this.lblCan = new System.Windows.Forms.Label();
            this.txtHerf = new System.Windows.Forms.TextBox();
            this.btnYoxla = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblSoz
            // 
            this.lblSoz.AutoSize = true;
            this.lblSoz.Font = new System.Drawing.Font("Consolas", 28F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoz.Location = new System.Drawing.Point(25, 25);
            this.lblSoz.Name = "lblSoz";
            this.lblSoz.Size = new System.Drawing.Size(222, 44);
            this.lblSoz.TabIndex = 0;
            this.lblSoz.Text = "_ _ _ _ _";
            // 
            // lblCan
            // 
            this.lblCan.AutoSize = true;
            this.lblCan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCan.Location = new System.Drawing.Point(30, 88);
            this.lblCan.Name = "lblCan";
            this.lblCan.Size = new System.Drawing.Size(102, 21);
            this.lblCan.TabIndex = 1;
            this.lblCan.Text = "Qalan can: 3";
            // 
            // txtHerf
            // 
            this.txtHerf.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHerf.Location = new System.Drawing.Point(34, 125);
            this.txtHerf.MaxLength = 1;
            this.txtHerf.Name = "txtHerf";
            this.txtHerf.Size = new System.Drawing.Size(75, 32);
            this.txtHerf.TabIndex = 2;
            this.txtHerf.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnYoxla
            // 
            this.btnYoxla.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnYoxla.Location = new System.Drawing.Point(130, 125);
            this.btnYoxla.Name = "btnYoxla";
            this.btnYoxla.Size = new System.Drawing.Size(115, 32);
            this.btnYoxla.TabIndex = 3;
            this.btnYoxla.Text = "Yoxla";
            this.btnYoxla.UseVisualStyleBackColor = true;
            this.btnYoxla.Click += new System.EventHandler(this.btnYoxla_Click);
            // 
            // Form1
            // 
            this.AcceptButton = this.btnYoxla;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(380, 190);
            this.Controls.Add(this.btnYoxla);
            this.Controls.Add(this.txtHerf);
            this.Controls.Add(this.lblCan);
            this.Controls.Add(this.lblSoz);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sözü tap";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblSoz;
        private System.Windows.Forms.Label lblCan;
        private System.Windows.Forms.TextBox txtHerf;
        private System.Windows.Forms.Button btnYoxla;
    }
}