using System.Diagnostics;

namespace 프언실_1주차_과제._2
{
    public partial class Form1 : Form
    {

        int photoNumber = 1;

        public Form1()
        {
            InitializeComponent();
        }

     
        private void button1_Click(object sender, EventArgs e)
        {
            Color[] palette = {
                Color.FromArgb(66, 66, 66),
                Color.FromArgb(143, 89, 89),
                Color.FromArgb(108, 166, 155),
                Color.FromArgb(95, 110, 43),
                Color.FromArgb(76, 107, 135),
                Color.FromArgb(42, 55, 102),
                Color.FromArgb(86, 64, 122),
                Color.FromArgb(121, 52, 128),
                Color.FromArgb(105, 22, 76)
            };

            Random rand = new Random();
            int index = rand.Next(palette.Length);
            this.BackColor = palette[index];
            pictureBox1.BackColor = Color.Transparent;
        }

      
        private void button2_Click(object sender, EventArgs e)
        {
            string url = "https://github.com/mjchae2776";
            OpenUrl(url);
        }

       
        private void button3_Click(object sender, EventArgs e)
        {
            string url = "https://www.instagram.com/mdaurg/";
            OpenUrl(url);
        }

     
        private void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("브라우저를 열 수 없습니다: " + ex.Message);
            }
        }

        
        private void button4_Click(object sender, EventArgs e)
        {
            photoNumber++;
            if (photoNumber > 5) photoNumber = 1;

           
            Image? sourceImage = null;
            if (photoNumber == 1) sourceImage = Properties.Resources.photo1;
            else if (photoNumber == 2) sourceImage = Properties.Resources.photo2;
            else if (photoNumber == 3) sourceImage = Properties.Resources.photo3;
            else if (photoNumber == 4) sourceImage = Properties.Resources.photo4;
            else if (photoNumber == 5) sourceImage = Properties.Resources.photoo5;

            if (sourceImage != null)
            {
                int targetWidth = 214;
                int targetHeight = 297;

                Bitmap resizedImage = new Bitmap(targetWidth, targetHeight);
                using (Graphics g = Graphics.FromImage(resizedImage))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.DrawImage(sourceImage, 0, 0, targetWidth, targetHeight);
                }
                pictureBox1.Image = resizedImage;
                pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            }
        }

       
        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            pictureBox1.Width += 20;
            pictureBox1.Height += 20;
            pictureBox1.Left -= 10;
            pictureBox1.Top -= 10;
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            pictureBox1.Cursor = Cursors.Hand;
        }

       
        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            pictureBox1.BorderStyle = BorderStyle.None;
            pictureBox1.Width -= 20;
            pictureBox1.Height -= 20;
            pictureBox1.Left += 10;
            pictureBox1.Top += 10;
            pictureBox1.Cursor = Cursors.Default;
        }

        
        private void label2_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
    }
}