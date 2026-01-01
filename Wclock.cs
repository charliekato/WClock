using System.Runtime.InteropServices;

namespace Wclock
{
    public partial class Wclock : Form
    {
        public Wclock()
        {
            //this.TransparencyKey = Color.Green;
            //this.FormBorderStyle = FormBorderStyle.None;
            this.AllowTransparency = true;
            this.Opacity = 0.8;
            InitializeComponent();
            this.TopMost = true;

            this.SizeChanged += (s, e) =>
            {

                int mysize = this.Size.Height;
                float myfont = (float)mysize / 2 - (float)33;
                ChangeFontSize(myfont);
            };
            Dispclock();

        }
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(Handle, 0xA1, 0x2, 0);
        }
        private async void Dispclock()
        {

            while (true)
            {
                string formatted = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                string mytime = formatted.Substring(11, 8);
                textBoxClock.Text = mytime;
                await Task.Delay(1000);
            }
        }
        private void ChangeFontSize(float size)
        {
            textBoxClock.Font = new Font(
                textBoxClock.Font.FontFamily,
                size,
                textBoxClock.Font.Style
            );
            textBoxClock.Height = this.Size.Height - 49;
            textBoxClock.Width = this.Size.Width - 22;
        }

    }
}
