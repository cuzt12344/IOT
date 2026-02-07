namespace IOT
{
    partial class FORM_TOOL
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
            this.RTB_YIHUO = new System.Windows.Forms.RichTextBox();
            this.BTN_CAL_YIHUO = new System.Windows.Forms.Button();
            this.RTB_CAL_CONTENT = new System.Windows.Forms.RichTextBox();
            this.richTextBox5 = new System.Windows.Forms.RichTextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.BTN_SETUP_BD3M_5W = new System.Windows.Forms.Button();
            this.BTN_QUERY_TXPWR = new System.Windows.Forms.Button();
            this.GB2 = new System.Windows.Forms.GroupBox();
            this.BTN_CLOSE_SNR = new System.Windows.Forms.Button();
            this.BTN_CLOSE_MCH = new System.Windows.Forms.Button();
            this.BTN_TESTRTC = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.BTN_SETUPTEMPLOW = new System.Windows.Forms.Button();
            this.TB_TEMPLOW = new System.Windows.Forms.TextBox();
            this.BTN_READTEMPLOW = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.BTN_CLOSEHEAT = new System.Windows.Forms.Button();
            this.BTN_READHEAT = new System.Windows.Forms.Button();
            this.BTN_OPENHEAT = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.comboBaud = new System.Windows.Forms.ComboBox();
            this.button4 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.GB2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // RTB_YIHUO
            // 
            this.RTB_YIHUO.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.RTB_YIHUO.Location = new System.Drawing.Point(747, 646);
            this.RTB_YIHUO.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.RTB_YIHUO.MaxLength = 78;
            this.RTB_YIHUO.Multiline = false;
            this.RTB_YIHUO.Name = "RTB_YIHUO";
            this.RTB_YIHUO.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this.RTB_YIHUO.Size = new System.Drawing.Size(79, 52);
            this.RTB_YIHUO.TabIndex = 74;
            this.RTB_YIHUO.Text = "";
            // 
            // BTN_CAL_YIHUO
            // 
            this.BTN_CAL_YIHUO.Location = new System.Drawing.Point(482, 636);
            this.BTN_CAL_YIHUO.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_CAL_YIHUO.Name = "BTN_CAL_YIHUO";
            this.BTN_CAL_YIHUO.Size = new System.Drawing.Size(231, 63);
            this.BTN_CAL_YIHUO.TabIndex = 73;
            this.BTN_CAL_YIHUO.Text = "计算异或校验字节";
            this.BTN_CAL_YIHUO.UseVisualStyleBackColor = true;
            this.BTN_CAL_YIHUO.Click += new System.EventHandler(this.BTN_CAL_YIHUO_Click);
            // 
            // RTB_CAL_CONTENT
            // 
            this.RTB_CAL_CONTENT.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.RTB_CAL_CONTENT.Location = new System.Drawing.Point(17, 320);
            this.RTB_CAL_CONTENT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.RTB_CAL_CONTENT.MaxLength = 5000;
            this.RTB_CAL_CONTENT.Name = "RTB_CAL_CONTENT";
            this.RTB_CAL_CONTENT.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical;
            this.RTB_CAL_CONTENT.Size = new System.Drawing.Size(809, 289);
            this.RTB_CAL_CONTENT.TabIndex = 72;
            this.RTB_CAL_CONTENT.Text = "";
            // 
            // richTextBox5
            // 
            this.richTextBox5.Location = new System.Drawing.Point(18, 19);
            this.richTextBox5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.richTextBox5.Name = "richTextBox5";
            this.richTextBox5.ReadOnly = true;
            this.richTextBox5.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical;
            this.richTextBox5.Size = new System.Drawing.Size(1147, 291);
            this.richTextBox5.TabIndex = 75;
            this.richTextBox5.Text = "";
            this.richTextBox5.TextChanged += new System.EventHandler(this.richTextBox5_TextChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(18, 636);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(106, 62);
            this.button1.TabIndex = 76;
            this.button1.Text = "清空";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.BTN_SETUP_BD3M_5W);
            this.groupBox1.Controls.Add(this.BTN_QUERY_TXPWR);
            this.groupBox1.Location = new System.Drawing.Point(854, 320);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(300, 210);
            this.groupBox1.TabIndex = 78;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "新北三功率配置";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // BTN_SETUP_BD3M_5W
            // 
            this.BTN_SETUP_BD3M_5W.BackColor = System.Drawing.SystemColors.Window;
            this.BTN_SETUP_BD3M_5W.Location = new System.Drawing.Point(10, 39);
            this.BTN_SETUP_BD3M_5W.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.BTN_SETUP_BD3M_5W.Name = "BTN_SETUP_BD3M_5W";
            this.BTN_SETUP_BD3M_5W.Size = new System.Drawing.Size(282, 59);
            this.BTN_SETUP_BD3M_5W.TabIndex = 81;
            this.BTN_SETUP_BD3M_5W.Text = "配置发送功率为5W";
            this.BTN_SETUP_BD3M_5W.UseVisualStyleBackColor = false;
            this.BTN_SETUP_BD3M_5W.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // BTN_QUERY_TXPWR
            // 
            this.BTN_QUERY_TXPWR.BackColor = System.Drawing.SystemColors.Window;
            this.BTN_QUERY_TXPWR.Location = new System.Drawing.Point(8, 130);
            this.BTN_QUERY_TXPWR.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.BTN_QUERY_TXPWR.Name = "BTN_QUERY_TXPWR";
            this.BTN_QUERY_TXPWR.Size = new System.Drawing.Size(282, 58);
            this.BTN_QUERY_TXPWR.TabIndex = 80;
            this.BTN_QUERY_TXPWR.Text = "查询发送功率";
            this.BTN_QUERY_TXPWR.UseVisualStyleBackColor = false;
            this.BTN_QUERY_TXPWR.Click += new System.EventHandler(this.BTN_QUERY_TXPWR_Click);
            // 
            // GB2
            // 
            this.GB2.Controls.Add(this.BTN_CLOSE_SNR);
            this.GB2.Controls.Add(this.BTN_CLOSE_MCH);
            this.GB2.Location = new System.Drawing.Point(855, 681);
            this.GB2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.GB2.Name = "GB2";
            this.GB2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.GB2.Size = new System.Drawing.Size(309, 202);
            this.GB2.TabIndex = 79;
            this.GB2.TabStop = false;
            this.GB2.Text = "北三语句配置";
            // 
            // BTN_CLOSE_SNR
            // 
            this.BTN_CLOSE_SNR.Location = new System.Drawing.Point(9, 118);
            this.BTN_CLOSE_SNR.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.BTN_CLOSE_SNR.Name = "BTN_CLOSE_SNR";
            this.BTN_CLOSE_SNR.Size = new System.Drawing.Size(282, 64);
            this.BTN_CLOSE_SNR.TabIndex = 111;
            this.BTN_CLOSE_SNR.Text = "关闭功率输出";
            this.BTN_CLOSE_SNR.UseVisualStyleBackColor = true;
            this.BTN_CLOSE_SNR.Click += new System.EventHandler(this.BTN_CLOSE_SNR_Click);
            // 
            // BTN_CLOSE_MCH
            // 
            this.BTN_CLOSE_MCH.Location = new System.Drawing.Point(9, 40);
            this.BTN_CLOSE_MCH.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.BTN_CLOSE_MCH.Name = "BTN_CLOSE_MCH";
            this.BTN_CLOSE_MCH.Size = new System.Drawing.Size(282, 66);
            this.BTN_CLOSE_MCH.TabIndex = 110;
            this.BTN_CLOSE_MCH.Text = "关闭MCH输出";
            this.BTN_CLOSE_MCH.UseVisualStyleBackColor = true;
            this.BTN_CLOSE_MCH.Click += new System.EventHandler(this.button12_Click);
            // 
            // BTN_TESTRTC
            // 
            this.BTN_TESTRTC.Location = new System.Drawing.Point(855, 931);
            this.BTN_TESTRTC.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.BTN_TESTRTC.Name = "BTN_TESTRTC";
            this.BTN_TESTRTC.Size = new System.Drawing.Size(283, 64);
            this.BTN_TESTRTC.TabIndex = 112;
            this.BTN_TESTRTC.Text = "测试RTC";
            this.BTN_TESTRTC.UseVisualStyleBackColor = true;
            this.BTN_TESTRTC.Click += new System.EventHandler(this.BTN_TESTRTC_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Location = new System.Drawing.Point(854, 540);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Size = new System.Drawing.Size(300, 108);
            this.groupBox2.TabIndex = 113;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "旧北三功率配置";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(8, 39);
            this.button2.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(277, 59);
            this.button2.TabIndex = 105;
            this.button2.Text = "配置发送功率最大";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // BTN_SETUPTEMPLOW
            // 
            this.BTN_SETUPTEMPLOW.Location = new System.Drawing.Point(532, 46);
            this.BTN_SETUPTEMPLOW.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_SETUPTEMPLOW.Name = "BTN_SETUPTEMPLOW";
            this.BTN_SETUPTEMPLOW.Size = new System.Drawing.Size(247, 51);
            this.BTN_SETUPTEMPLOW.TabIndex = 139;
            this.BTN_SETUPTEMPLOW.Text = "配置低温加热温度";
            this.BTN_SETUPTEMPLOW.UseVisualStyleBackColor = true;
            this.BTN_SETUPTEMPLOW.Click += new System.EventHandler(this.BTN_SETUPTEMPLOW_Click);
            // 
            // TB_TEMPLOW
            // 
            this.TB_TEMPLOW.Location = new System.Drawing.Point(307, 56);
            this.TB_TEMPLOW.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_TEMPLOW.Name = "TB_TEMPLOW";
            this.TB_TEMPLOW.Size = new System.Drawing.Size(161, 35);
            this.TB_TEMPLOW.TabIndex = 138;
            // 
            // BTN_READTEMPLOW
            // 
            this.BTN_READTEMPLOW.Location = new System.Drawing.Point(8, 46);
            this.BTN_READTEMPLOW.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_READTEMPLOW.Name = "BTN_READTEMPLOW";
            this.BTN_READTEMPLOW.Size = new System.Drawing.Size(260, 51);
            this.BTN_READTEMPLOW.TabIndex = 137;
            this.BTN_READTEMPLOW.Text = "读取低温加热温度";
            this.BTN_READTEMPLOW.UseVisualStyleBackColor = true;
            this.BTN_READTEMPLOW.Click += new System.EventHandler(this.BTN_READTEMPLOW_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.BTN_CLOSEHEAT);
            this.groupBox3.Controls.Add(this.BTN_READHEAT);
            this.groupBox3.Controls.Add(this.BTN_OPENHEAT);
            this.groupBox3.Controls.Add(this.BTN_READTEMPLOW);
            this.groupBox3.Controls.Add(this.BTN_SETUPTEMPLOW);
            this.groupBox3.Controls.Add(this.TB_TEMPLOW);
            this.groupBox3.Location = new System.Drawing.Point(17, 849);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox3.Size = new System.Drawing.Size(810, 199);
            this.groupBox3.TabIndex = 140;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "新数传--配置低温加热";
            // 
            // BTN_CLOSEHEAT
            // 
            this.BTN_CLOSEHEAT.Location = new System.Drawing.Point(267, 131);
            this.BTN_CLOSEHEAT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_CLOSEHEAT.Name = "BTN_CLOSEHEAT";
            this.BTN_CLOSEHEAT.Size = new System.Drawing.Size(201, 51);
            this.BTN_CLOSEHEAT.TabIndex = 142;
            this.BTN_CLOSEHEAT.Text = "关闭低温加热";
            this.BTN_CLOSEHEAT.UseVisualStyleBackColor = true;
            this.BTN_CLOSEHEAT.Click += new System.EventHandler(this.BTN_CLOSEHEAT_Click);
            // 
            // BTN_READHEAT
            // 
            this.BTN_READHEAT.Location = new System.Drawing.Point(532, 131);
            this.BTN_READHEAT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_READHEAT.Name = "BTN_READHEAT";
            this.BTN_READHEAT.Size = new System.Drawing.Size(247, 51);
            this.BTN_READHEAT.TabIndex = 141;
            this.BTN_READHEAT.Text = "读取低温加热状态";
            this.BTN_READHEAT.UseVisualStyleBackColor = true;
            this.BTN_READHEAT.Click += new System.EventHandler(this.BTN_READHEAT_Click);
            // 
            // BTN_OPENHEAT
            // 
            this.BTN_OPENHEAT.Location = new System.Drawing.Point(8, 131);
            this.BTN_OPENHEAT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_OPENHEAT.Name = "BTN_OPENHEAT";
            this.BTN_OPENHEAT.Size = new System.Drawing.Size(209, 51);
            this.BTN_OPENHEAT.TabIndex = 140;
            this.BTN_OPENHEAT.Text = "启动低温加热";
            this.BTN_OPENHEAT.UseVisualStyleBackColor = true;
            this.BTN_OPENHEAT.Click += new System.EventHandler(this.BTN_OPENHEAT_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.comboBaud);
            this.groupBox4.Controls.Add(this.button4);
            this.groupBox4.Location = new System.Drawing.Point(19, 721);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox4.Size = new System.Drawing.Size(810, 101);
            this.groupBox4.TabIndex = 141;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "新数传--配置波特率";
            // 
            // comboBaud
            // 
            this.comboBaud.FormattingEnabled = true;
            this.comboBaud.ItemHeight = 24;
            this.comboBaud.Location = new System.Drawing.Point(333, 50);
            this.comboBaud.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboBaud.Name = "comboBaud";
            this.comboBaud.Size = new System.Drawing.Size(186, 32);
            this.comboBaud.TabIndex = 139;
            this.comboBaud.SelectedIndexChanged += new System.EventHandler(this.comboBaud_SelectedIndexChanged);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(539, 38);
            this.button4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(207, 51);
            this.button4.TabIndex = 137;
            this.button4.Text = "更新波特率";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // FORM_TOOL
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1188, 1070);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.BTN_TESTRTC);
            this.Controls.Add(this.GB2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.richTextBox5);
            this.Controls.Add(this.RTB_YIHUO);
            this.Controls.Add(this.BTN_CAL_YIHUO);
            this.Controls.Add(this.RTB_CAL_CONTENT);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FORM_TOOL";
            this.Text = "FORM_TOOL";
            this.Load += new System.EventHandler(this.FORM_TOOL_Load);
            this.groupBox1.ResumeLayout(false);
            this.GB2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox RTB_YIHUO;
        private System.Windows.Forms.Button BTN_CAL_YIHUO;
        private System.Windows.Forms.RichTextBox RTB_CAL_CONTENT;
        private System.Windows.Forms.RichTextBox richTextBox5;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button BTN_QUERY_TXPWR;
        private System.Windows.Forms.GroupBox GB2;
        private System.Windows.Forms.Button BTN_CLOSE_MCH;
        private System.Windows.Forms.Button BTN_CLOSE_SNR;
        private System.Windows.Forms.Button BTN_TESTRTC;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button BTN_SETUP_BD3M_5W;
        private System.Windows.Forms.Button BTN_SETUPTEMPLOW;
        private System.Windows.Forms.TextBox TB_TEMPLOW;
        private System.Windows.Forms.Button BTN_READTEMPLOW;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.ComboBox comboBaud;
        private System.Windows.Forms.Button BTN_READHEAT;
        private System.Windows.Forms.Button BTN_OPENHEAT;
        private System.Windows.Forms.Button BTN_CLOSEHEAT;
    }
}