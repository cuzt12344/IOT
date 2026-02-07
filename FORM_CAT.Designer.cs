namespace IOT
{
    partial class FORM_CAT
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.BTN_PING = new System.Windows.Forms.Button();
            this.BTN_TIME = new System.Windows.Forms.Button();
            this.BTN_CREG = new System.Windows.Forms.Button();
            this.BTN_ATE0 = new System.Windows.Forms.Button();
            this.TB_CONTENT = new System.Windows.Forms.TextBox();
            this.LB_SENDTEXT = new System.Windows.Forms.Label();
            this.LB_PORT = new System.Windows.Forms.Label();
            this.LB_IP = new System.Windows.Forms.Label();
            this.BTN_SEND = new System.Windows.Forms.Button();
            this.TB_PORT = new System.Windows.Forms.TextBox();
            this.TB_IP = new System.Windows.Forms.TextBox();
            this.TB_IC = new System.Windows.Forms.TextBox();
            this.PB_CSQ = new System.Windows.Forms.ProgressBar();
            this.BTN_READIC = new System.Windows.Forms.Button();
            this.BTN_READCSQ = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.richTextBox5 = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.BTN_PING);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_TIME);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_CREG);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_ATE0);
            this.splitContainer1.Panel1.Controls.Add(this.TB_CONTENT);
            this.splitContainer1.Panel1.Controls.Add(this.LB_SENDTEXT);
            this.splitContainer1.Panel1.Controls.Add(this.LB_PORT);
            this.splitContainer1.Panel1.Controls.Add(this.LB_IP);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_SEND);
            this.splitContainer1.Panel1.Controls.Add(this.TB_PORT);
            this.splitContainer1.Panel1.Controls.Add(this.TB_IP);
            this.splitContainer1.Panel1.Controls.Add(this.TB_IC);
            this.splitContainer1.Panel1.Controls.Add(this.PB_CSQ);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_READIC);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_READCSQ);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.button1);
            this.splitContainer1.Panel2.Controls.Add(this.richTextBox5);
            this.splitContainer1.Size = new System.Drawing.Size(1138, 905);
            this.splitContainer1.SplitterDistance = 317;
            this.splitContainer1.SplitterWidth = 6;
            this.splitContainer1.TabIndex = 0;
            // 
            // BTN_PING
            // 
            this.BTN_PING.Location = new System.Drawing.Point(18, 462);
            this.BTN_PING.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_PING.Name = "BTN_PING";
            this.BTN_PING.Size = new System.Drawing.Size(291, 51);
            this.BTN_PING.TabIndex = 129;
            this.BTN_PING.Text = "PING百度";
            this.BTN_PING.UseVisualStyleBackColor = true;
            this.BTN_PING.Click += new System.EventHandler(this.BTN_PING_Click);
            // 
            // BTN_TIME
            // 
            this.BTN_TIME.Location = new System.Drawing.Point(18, 390);
            this.BTN_TIME.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_TIME.Name = "BTN_TIME";
            this.BTN_TIME.Size = new System.Drawing.Size(291, 51);
            this.BTN_TIME.TabIndex = 128;
            this.BTN_TIME.Text = "同步时间";
            this.BTN_TIME.UseVisualStyleBackColor = true;
            this.BTN_TIME.Click += new System.EventHandler(this.BTN_TIME_Click);
            // 
            // BTN_CREG
            // 
            this.BTN_CREG.Location = new System.Drawing.Point(18, 318);
            this.BTN_CREG.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_CREG.Name = "BTN_CREG";
            this.BTN_CREG.Size = new System.Drawing.Size(291, 51);
            this.BTN_CREG.TabIndex = 127;
            this.BTN_CREG.Text = "查询是否入网";
            this.BTN_CREG.UseVisualStyleBackColor = true;
            this.BTN_CREG.Click += new System.EventHandler(this.BTN_CREG_Click);
            // 
            // BTN_ATE0
            // 
            this.BTN_ATE0.Location = new System.Drawing.Point(74, 19);
            this.BTN_ATE0.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_ATE0.Name = "BTN_ATE0";
            this.BTN_ATE0.Size = new System.Drawing.Size(138, 51);
            this.BTN_ATE0.TabIndex = 126;
            this.BTN_ATE0.Text = "取消回显";
            this.BTN_ATE0.UseVisualStyleBackColor = true;
            this.BTN_ATE0.Click += new System.EventHandler(this.BTN_ATE0_Click);
            // 
            // TB_CONTENT
            // 
            this.TB_CONTENT.Location = new System.Drawing.Point(18, 683);
            this.TB_CONTENT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_CONTENT.Multiline = true;
            this.TB_CONTENT.Name = "TB_CONTENT";
            this.TB_CONTENT.Size = new System.Drawing.Size(289, 154);
            this.TB_CONTENT.TabIndex = 125;
            // 
            // LB_SENDTEXT
            // 
            this.LB_SENDTEXT.AutoSize = true;
            this.LB_SENDTEXT.Location = new System.Drawing.Point(86, 638);
            this.LB_SENDTEXT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LB_SENDTEXT.Name = "LB_SENDTEXT";
            this.LB_SENDTEXT.Size = new System.Drawing.Size(154, 24);
            this.LB_SENDTEXT.TabIndex = 124;
            this.LB_SENDTEXT.Text = "要发送的内容";
            // 
            // LB_PORT
            // 
            this.LB_PORT.AutoSize = true;
            this.LB_PORT.Location = new System.Drawing.Point(231, 541);
            this.LB_PORT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LB_PORT.Name = "LB_PORT";
            this.LB_PORT.Size = new System.Drawing.Size(82, 24);
            this.LB_PORT.TabIndex = 123;
            this.LB_PORT.Text = "端口号";
            // 
            // LB_IP
            // 
            this.LB_IP.AutoSize = true;
            this.LB_IP.Location = new System.Drawing.Point(50, 541);
            this.LB_IP.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LB_IP.Name = "LB_IP";
            this.LB_IP.Size = new System.Drawing.Size(130, 24);
            this.LB_IP.TabIndex = 122;
            this.LB_IP.Text = "独立IP地址";
            // 
            // BTN_SEND
            // 
            this.BTN_SEND.Location = new System.Drawing.Point(169, 847);
            this.BTN_SEND.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_SEND.Name = "BTN_SEND";
            this.BTN_SEND.Size = new System.Drawing.Size(138, 51);
            this.BTN_SEND.TabIndex = 121;
            this.BTN_SEND.Text = "发送信息";
            this.BTN_SEND.UseVisualStyleBackColor = true;
            this.BTN_SEND.Click += new System.EventHandler(this.BTN_SEND_Click);
            // 
            // TB_PORT
            // 
            this.TB_PORT.Location = new System.Drawing.Point(213, 574);
            this.TB_PORT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_PORT.Name = "TB_PORT";
            this.TB_PORT.Size = new System.Drawing.Size(94, 35);
            this.TB_PORT.TabIndex = 120;
            // 
            // TB_IP
            // 
            this.TB_IP.Location = new System.Drawing.Point(18, 574);
            this.TB_IP.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_IP.Name = "TB_IP";
            this.TB_IP.Size = new System.Drawing.Size(184, 35);
            this.TB_IP.TabIndex = 119;
            // 
            // TB_IC
            // 
            this.TB_IC.Location = new System.Drawing.Point(18, 150);
            this.TB_IC.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_IC.Name = "TB_IC";
            this.TB_IC.ReadOnly = true;
            this.TB_IC.Size = new System.Drawing.Size(289, 35);
            this.TB_IC.TabIndex = 118;
            // 
            // PB_CSQ
            // 
            this.PB_CSQ.ForeColor = System.Drawing.SystemColors.GrayText;
            this.PB_CSQ.Location = new System.Drawing.Point(18, 256);
            this.PB_CSQ.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.PB_CSQ.Maximum = 31;
            this.PB_CSQ.Name = "PB_CSQ";
            this.PB_CSQ.Size = new System.Drawing.Size(291, 42);
            this.PB_CSQ.Step = 1;
            this.PB_CSQ.TabIndex = 117;
            // 
            // BTN_READIC
            // 
            this.BTN_READIC.Location = new System.Drawing.Point(74, 89);
            this.BTN_READIC.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_READIC.Name = "BTN_READIC";
            this.BTN_READIC.Size = new System.Drawing.Size(138, 51);
            this.BTN_READIC.TabIndex = 116;
            this.BTN_READIC.Text = "读取卡号";
            this.BTN_READIC.UseVisualStyleBackColor = true;
            this.BTN_READIC.Click += new System.EventHandler(this.BTN_READIC_Click);
            // 
            // BTN_READCSQ
            // 
            this.BTN_READCSQ.Location = new System.Drawing.Point(74, 195);
            this.BTN_READCSQ.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_READCSQ.Name = "BTN_READCSQ";
            this.BTN_READCSQ.Size = new System.Drawing.Size(138, 51);
            this.BTN_READCSQ.TabIndex = 115;
            this.BTN_READCSQ.Text = "读取信号";
            this.BTN_READCSQ.UseVisualStyleBackColor = true;
            this.BTN_READCSQ.Click += new System.EventHandler(this.BTN_READCSQ_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(690, 847);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(106, 51);
            this.button1.TabIndex = 62;
            this.button1.Text = "清空";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // richTextBox5
            // 
            this.richTextBox5.Location = new System.Drawing.Point(21, 19);
            this.richTextBox5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.richTextBox5.Name = "richTextBox5";
            this.richTextBox5.ReadOnly = true;
            this.richTextBox5.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical;
            this.richTextBox5.Size = new System.Drawing.Size(775, 818);
            this.richTextBox5.TabIndex = 57;
            this.richTextBox5.Text = "";
            this.richTextBox5.TextChanged += new System.EventHandler(this.richTextBox5_TextChanged);
            // 
            // FORM_CAT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1138, 905);
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FORM_CAT";
            this.Text = "FORM_CAT";
            this.Load += new System.EventHandler(this.FORM_CAT_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.RichTextBox richTextBox5;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox TB_CONTENT;
        private System.Windows.Forms.Label LB_SENDTEXT;
        private System.Windows.Forms.Label LB_PORT;
        private System.Windows.Forms.Label LB_IP;
        private System.Windows.Forms.Button BTN_SEND;
        private System.Windows.Forms.TextBox TB_PORT;
        private System.Windows.Forms.TextBox TB_IP;
        private System.Windows.Forms.TextBox TB_IC;
        private System.Windows.Forms.ProgressBar PB_CSQ;
        private System.Windows.Forms.Button BTN_READIC;
        private System.Windows.Forms.Button BTN_READCSQ;
        private System.Windows.Forms.Button BTN_ATE0;
        private System.Windows.Forms.Button BTN_CREG;
        private System.Windows.Forms.Button BTN_PING;
        private System.Windows.Forms.Button BTN_TIME;
    }
}