namespace 倒數計時測試版
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtSeconds = new System.Windows.Forms.TextBox();
            this.btnStartTimer = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btnOpenWindow = new System.Windows.Forms.Button();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.rdoUpper = new System.Windows.Forms.RadioButton();
            this.rdoLower = new System.Windows.Forms.RadioButton();
            this.btnChangeCase = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // txtSeconds
            // 
            this.txtSeconds.Location = new System.Drawing.Point(151, 56);
            this.txtSeconds.Name = "txtSeconds";
            this.txtSeconds.Size = new System.Drawing.Size(100, 29);
            this.txtSeconds.TabIndex = 0;
            // 
            // btnStartTimer
            // 
            this.btnStartTimer.Location = new System.Drawing.Point(44, 46);
            this.btnStartTimer.Name = "btnStartTimer";
            this.btnStartTimer.Size = new System.Drawing.Size(101, 44);
            this.btnStartTimer.TabIndex = 1;
            this.btnStartTimer.Text = "開始倒數";
            this.btnStartTimer.UseVisualStyleBackColor = true;
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            // 
            // btnOpenWindow
            // 
            this.btnOpenWindow.Location = new System.Drawing.Point(323, 46);
            this.btnOpenWindow.Name = "btnOpenWindow";
            this.btnOpenWindow.Size = new System.Drawing.Size(96, 44);
            this.btnOpenWindow.TabIndex = 2;
            this.btnOpenWindow.Text = "button1";
            this.btnOpenWindow.UseVisualStyleBackColor = true;
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(550, 46);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(86, 58);
            this.richTextBox1.TabIndex = 3;
            this.richTextBox1.Text = "";
            // 
            // rdoUpper
            // 
            this.rdoUpper.AutoSize = true;
            this.rdoUpper.Location = new System.Drawing.Point(550, 121);
            this.rdoUpper.Name = "rdoUpper";
            this.rdoUpper.Size = new System.Drawing.Size(69, 22);
            this.rdoUpper.TabIndex = 4;
            this.rdoUpper.TabStop = true;
            this.rdoUpper.Text = "大寫";
            this.rdoUpper.UseVisualStyleBackColor = true;
            // 
            // rdoLower
            // 
            this.rdoLower.AutoSize = true;
            this.rdoLower.Location = new System.Drawing.Point(550, 160);
            this.rdoLower.Name = "rdoLower";
            this.rdoLower.Size = new System.Drawing.Size(69, 22);
            this.rdoLower.TabIndex = 5;
            this.rdoLower.TabStop = true;
            this.rdoLower.Text = "小寫";
            this.rdoLower.UseVisualStyleBackColor = true;
            // 
            // btnChangeCase
            // 
            this.btnChangeCase.Location = new System.Drawing.Point(642, 46);
            this.btnChangeCase.Name = "btnChangeCase";
            this.btnChangeCase.Size = new System.Drawing.Size(101, 58);
            this.btnChangeCase.TabIndex = 6;
            this.btnChangeCase.Text = "執行轉換";
            this.btnChangeCase.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(70, 232);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 26);
            this.comboBox1.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.btnChangeCase);
            this.Controls.Add(this.rdoLower);
            this.Controls.Add(this.rdoUpper);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.btnOpenWindow);
            this.Controls.Add(this.btnStartTimer);
            this.Controls.Add(this.txtSeconds);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSeconds;
        private System.Windows.Forms.Button btnStartTimer;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnOpenWindow;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.RadioButton rdoUpper;
        private System.Windows.Forms.RadioButton rdoLower;
        private System.Windows.Forms.Button btnChangeCase;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}

