
namespace 프언실_1주차_과제._2
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox1 = new PictureBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(53, 58);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(195, 275);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            pictureBox1.MouseEnter += pictureBox1_MouseEnter;
            pictureBox1.MouseLeave += pictureBox1_MouseLeave;
            // 
            // button1
            // 
            button1.BackColor = Color.Cornsilk;
            button1.Font = new Font("한컴산뜻돋움", 9.75F);
            button1.Location = new Point(557, 13);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(135, 29);
            button1.TabIndex = 1;
            button1.Text = "배경 색상 변경";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = SystemColors.ButtonFace;
            button2.Location = new Point(368, 283);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(242, 25);
            button2.TabIndex = 2;
            button2.Text = "https://github.com/mjchae2776";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = SystemColors.ButtonFace;
            button3.Location = new Point(414, 230);
            button3.Margin = new Padding(3, 4, 3, 4);
            button3.Name = "button3";
            button3.Size = new Size(229, 25);
            button3.TabIndex = 3;
            button3.Text = "https://www.instagram.com/mdaurg/";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Cornsilk;
            button4.Font = new Font("한컴산뜻돋움", 9.75F);
            button4.Location = new Point(110, 350);
            button4.Margin = new Padding(3, 4, 3, 4);
            button4.Name = "button4";
            button4.Size = new Size(82, 29);
            button4.TabIndex = 4;
            button4.Text = "사진변경";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("함초롬돋움", 17.9999981F, FontStyle.Bold);
            label2.Location = new Point(275, 71);
            label2.Name = "label2";
            label2.Size = new Size(81, 32);
            label2.TabIndex = 5;
            label2.Text = "Name";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("함초롬돋움", 17.9999981F, FontStyle.Bold);
            label1.Location = new Point(275, 122);
            label1.Name = "label1";
            label1.Size = new Size(148, 32);
            label1.TabIndex = 6;
            label1.Text = "Department";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("함초롬돋움", 17.9999981F, FontStyle.Bold);
            label3.Location = new Point(275, 172);
            label3.Name = "label3";
            label3.Size = new Size(78, 32);
            label3.TabIndex = 7;
            label3.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("함초롬돋움", 17.9999981F, FontStyle.Bold);
            label4.Location = new Point(275, 223);
            label4.Name = "label4";
            label4.Size = new Size(129, 32);
            label4.TabIndex = 8;
            label4.Text = "Instagram";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("함초롬돋움", 17.9999981F, FontStyle.Bold);
            label5.Location = new Point(275, 276);
            label5.Name = "label5";
            label5.Size = new Size(86, 32);
            label5.TabIndex = 9;
            label5.Text = "Github";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("한컴산뜻돋움", 12F, FontStyle.Regular, GraphicsUnit.Point, 129);
            label6.Location = new Point(348, 81);
            label6.Name = "label6";
            label6.Size = new Size(66, 21);
            label6.TabIndex = 10;
            label6.Text = "| 채민정";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("한컴산뜻돋움", 12F);
            label7.Location = new Point(419, 132);
            label7.Name = "label7";
            label7.Size = new Size(166, 21);
            label7.TabIndex = 11;
            label7.Text = "| 컴퓨터SW 24017096";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("한컴산뜻돋움", 12F);
            label8.Location = new Point(348, 182);
            label8.Name = "label8";
            label8.Size = new Size(205, 21);
            label8.TabIndex = 12;
            label8.Text = "| mjchae2776@naver.com";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("한컴산뜻돋움", 12F);
            label9.Location = new Point(397, 234);
            label9.Name = "label9";
            label9.Size = new Size(17, 21);
            label9.TabIndex = 13;
            label9.Text = "|";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("한컴산뜻돋움", 12F);
            label10.Location = new Point(353, 287);
            label10.Name = "label10";
            label10.Size = new Size(17, 21);
            label10.TabIndex = 14;
            label10.Text = "|";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(97, 79, 61);
            ClientSize = new Size(704, 411);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Controls.Add(label10);
            Controls.Add(label5);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label2;
        private Label label1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
    }
}