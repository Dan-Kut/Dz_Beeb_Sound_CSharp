namespace Dz_Beeb_Sound_CSharp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button buttonStart;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buttonStart = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonStart
            // 
            this.buttonStart.Location = new System.Drawing.Point(50, 30);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(200, 50);
            this.buttonStart.TabIndex = 0;
            this.buttonStart.Text = "Запустити звуки";
            this.buttonStart.UseVisualStyleBackColor = true;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(300, 120);
            this.Controls.Add(this.buttonStart);
            this.Name = "Form1";
            this.Text = "Beep Demo";
            this.ResumeLayout(false);
        }
    }
}
