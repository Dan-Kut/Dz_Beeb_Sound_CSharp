using System;
using System.Threading;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Dz_Beeb_Sound_CSharp
{
    public partial class Form1 : Form
    {
        [DllImport("kernel32.dll")]
        public static extern bool Beep(uint dwFreq, uint dwDuration);

        [DllImport("user32.dll")]
        public static extern bool MessageBeep(uint uType);

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            ThreadPool.QueueUserWorkItem(_ =>
            {
                uint[] frequencies = { 440, 523, 659, 784 }; 
                uint duration = 300; 

                foreach (var freq in frequencies)
                {
                    Beep(freq, duration);      
                    Thread.Sleep(200);         
                }

                for (int i = 0; i < 3; i++)
                {
                    MessageBeep(0xFFFFFFFF);   
                    Thread.Sleep(500);
                }

                this.Invoke((Action)(() =>
                {
                    MessageBox.Show("Звукова послідовність завершена!", "Info");
                }));
            });
        }
    }
}
