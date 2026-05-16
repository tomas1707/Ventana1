namespace Ventana_1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtValor = new Label();
            SuspendLayout();
            // 
            // txtValor
            // 
            txtValor.AutoSize = true;
            txtValor.Font = new Font("Segoe UI", 20F);
            txtValor.ForeColor = Color.White;
            txtValor.Location = new Point(71, 44);
            txtValor.Name = "txtValor";
            txtValor.Size = new Size(90, 37);
            txtValor.TabIndex = 0;
            txtValor.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Red;
            ClientSize = new Size(800, 450);
            Controls.Add(txtValor);
            Name = "Form1";
            Text = "Mexico Lindo";
            KeyPress += Form1_KeyPress;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtValor;
    }
}
