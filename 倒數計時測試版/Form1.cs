using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace 倒數計時測試版
{
    public partial class Form1 : Form
    {
        private int remainingSeconds=0;

        public Form1()
        {
            InitializeComponent();
            // ---- [第四題] 初始化 ComboBox 選項 ----
            comboBox1.Items.Add("選項 A");
            comboBox1.Items.Add("選項 B");
            comboBox1.Items.Add("選項 C");

            // 預設選擇第一個（可有可無）
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;

            // ---- [第三題] 預設選取其中一個 RadioButton ----
            rdoUpper.Checked = true;

            // 綁定事件（也可以在設計工具用屬性視窗綁）
            timer1.Tick += timer1_Tick;
            btnStartTimer.Click += btnStartTimer_Click;
            btnOpenWindow.Click += btnOpenWindow_Click;
            btnChangeCase.Click += btnChangeCase_Click;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        }
        
    
        // ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
        // 一、倒數計時器：輸入秒數，到時跳出視窗
        // ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
        private void btnStartTimer_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSeconds.Text, out remainingSeconds) || remainingSeconds <= 0)
            {
                MessageBox.Show("請輸入正確的倒數秒數（整數 > 0）");
                return;
            }

            timer1.Interval = 1000; // 1 秒
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            remainingSeconds--;

            // 你也可以把剩餘秒數顯示在 TextBox 上
            txtSeconds.Text = remainingSeconds.ToString();

            if (remainingSeconds <= 0)
            {
                timer1.Stop();
                MessageBox.Show("時間到了！", "提醒",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
        // 二、按按鈕開啟新視窗
        // ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
        private void btnOpenWindow_Click(object sender, EventArgs e)
        {
            Form newForm = new Form();
            newForm.Text = "新的視窗";
            newForm.Width = 300;
            newForm.Height = 200;

            Label lbl = new Label();
            lbl.Text = "這是新開啟的視窗";
            lbl.AutoSize = true;
            lbl.Left = 50;
            lbl.Top = 50;

            newForm.Controls.Add(lbl);
            newForm.Show();    // 若要「阻塞」原本視窗可用 ShowDialog()
        }

        // ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
        // 三、RichTextBox 英文大小寫轉換（RadioButton 選模式）
        // ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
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

        // ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
        // 四、ComboBox 下拉選單，選取後跳出視窗顯示選了什麼
        // ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                string selected = comboBox1.SelectedItem.ToString();
                MessageBox.Show($"你選的是：{selected}");
            }
        }
    }
}

