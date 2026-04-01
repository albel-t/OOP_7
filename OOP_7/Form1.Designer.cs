using System.Windows.Forms;

namespace OOP_7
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

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Text = "Графический редактор";
            this.WindowState = System.Windows.Forms.FormWindowState.Normal;
            this.StartPosition = FormStartPosition.CenterScreen;
        }
    }
}