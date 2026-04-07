namespace Karingal_IT201NS_Lesson5Activity
{
    partial class PayslipForm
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
            this.txtPayslip = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtPayslip
            // 
            this.txtPayslip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPayslip.Location = new System.Drawing.Point(0, 0);
            this.txtPayslip.Multiline = true;
            this.txtPayslip.Name = "txtPayslip";
            this.txtPayslip.ReadOnly = true;
            this.txtPayslip.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPayslip.Size = new System.Drawing.Size(800, 450);
            this.txtPayslip.TabIndex = 0;
            // 
            // PayslipForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtPayslip);
            this.Name = "PayslipForm";
            this.Text = "PayslipForm";
            this.Load += new System.EventHandler(this.PayslipForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtPayslip;
    }
}