using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 倒數計時
{
    public partial class Form1 : Form
    {
        // 用來記錄剩餘秒數
        private int remainingSeconds = 0;

        private bool _isLoaded = false;


        public Form1()
        {
            InitializeComponent();

            comboBox1.Items.Add("選項 A");
            comboBox1.Items.Add("選項 B");
            comboBox1.Items.Add("選項 C");

            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;

            rdoUpper.Checked = true; 


            // 手動綁定 Click 事件
            btnHello.Click += btnHello_Click;
        }

        


        private void button1_Click(object sender, EventArgs e)
        {
            // 嘗試把 TextBox 文字轉成整數
            if (!int.TryParse(txtSeconds.Text, out remainingSeconds) || remainingSeconds <= 0)
            {
                MessageBox.Show("請輸入正確的倒數秒數（整數 > 0）");
                return;
            }

            // 每秒觸發一次 Tick
            timer1.Interval = 1000;
            timer1.Start();
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            remainingSeconds--;

            // 顯示剩餘秒數在 TextBox 上（可以看到倒數）
            txtSeconds.Text = remainingSeconds.ToString();

            if (remainingSeconds <= 0)
            {
                timer1.Stop();
                MessageBox.Show("時間到了！", "提醒",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 建立一個新的空白視窗
            Form newForm = new Form();
            newForm.Text = "新的視窗";   // 視窗標題
            newForm.Width = 300;
            newForm.Height = 200;

            // 在新視窗放一個 Label（純裝飾，可有可無）
            Label lbl = new Label();
            lbl.Text = "這是新開啟的視窗";
            lbl.AutoSize = true;
            lbl.Left = 50;
            lbl.Top = 50;
            newForm.Controls.Add(lbl);

            // 顯示新視窗
            newForm.Show();   // 如果想要阻塞主視窗，可用 ShowDialog();
        }

        private void btnChangeCase_Click(object sender, EventArgs e)
        {
            string text = richTextBox1.Text;

            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show("請先在 RichTextBox 輸入文字");
                return;
            }

            if (rdoUpper.Checked)
            {
                richTextBox1.Text = text.ToUpper();
            }
            else if (rdoLower.Checked)
            {
                richTextBox1.Text = text.ToLower();
            }
            else
            {
                MessageBox.Show("請先選擇要轉成大寫或小寫");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isLoaded) return;   // ← 防止表單載入時跳視窗

            MessageBox.Show($"你選的是：{comboBox1.SelectedItem}");
        }
        
        private void btnHello_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hello 手動事件綁定成功！");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _isLoaded = true;
        }
    }

}

