namespace CadetWinApp
{
    partial class AddCadetForm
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
            txtCadetNumberlabel = new Label();
            txtCadetNumber = new TextBox();
            SuspendLayout();
            // 
            // txtCadetNumberlabel
            // 
            txtCadetNumberlabel.AutoSize = true;
            txtCadetNumberlabel.Location = new Point(75, 48);
            txtCadetNumberlabel.Name = "txtCadetNumberlabel";
            txtCadetNumberlabel.Size = new Size(97, 41);
            txtCadetNumberlabel.TabIndex = 0;
            txtCadetNumberlabel.Text = "label1";
            // 
            // txtCadetNumber
            // 
            txtCadetNumber.Location = new Point(75, 108);
            txtCadetNumber.Name = "txtCadetNumber";
            txtCadetNumber.Size = new Size(364, 47);
            txtCadetNumber.TabIndex = 1;
            // 
            // AddCadetForm
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1693, 865);
            Controls.Add(txtCadetNumber);
            Controls.Add(txtCadetNumberlabel);
            Name = "AddCadetForm";
            Text = "AddCadetForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtCadetNumberlabel;
        private TextBox txtCadetNumber;
    }
}