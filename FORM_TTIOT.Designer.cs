namespace IOT
{
    partial class FORM_TTIOT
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
            this.components = new System.ComponentModel.Container();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.textBoxTIME = new System.Windows.Forms.TextBox();
            this.textBoxBD2 = new System.Windows.Forms.TextBox();
            this.buttonREADTIME = new System.Windows.Forms.Button();
            this.buttonREADBD2 = new System.Windows.Forms.Button();
            this.BTN_SINGLESEND = new System.Windows.Forms.Button();
            this.LB_COUNT = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.RTB_CONTENT = new System.Windows.Forms.RichTextBox();
            this.labelICTime = new System.Windows.Forms.Label();
            this.BTN_SEND = new System.Windows.Forms.Button();
            this.RTB_CARD = new System.Windows.Forms.RichTextBox();
            this.btnICRead = new System.Windows.Forms.Button();
            this.btnSNR = new System.Windows.Forms.Button();
            this.PB_CSQ = new System.Windows.Forms.ProgressBar();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxCSendtimes = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.richTextBox3 = new System.Windows.Forms.RichTextBox();
            this.timer3 = new System.Windows.Forms.Timer(this.components);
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
            this.splitContainer1.Panel1.Controls.Add(this.textBoxTIME);
            this.splitContainer1.Panel1.Controls.Add(this.textBoxBD2);
            this.splitContainer1.Panel1.Controls.Add(this.buttonREADTIME);
            this.splitContainer1.Panel1.Controls.Add(this.buttonREADBD2);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_SINGLESEND);
            this.splitContainer1.Panel1.Controls.Add(this.LB_COUNT);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.RTB_CONTENT);
            this.splitContainer1.Panel1.Controls.Add(this.labelICTime);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_SEND);
            this.splitContainer1.Panel1.Controls.Add(this.RTB_CARD);
            this.splitContainer1.Panel1.Controls.Add(this.btnICRead);
            this.splitContainer1.Panel1.Controls.Add(this.btnSNR);
            this.splitContainer1.Panel1.Controls.Add(this.PB_CSQ);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.label2);
            this.splitContainer1.Panel2.Controls.Add(this.textBoxCSendtimes);
            this.splitContainer1.Panel2.Controls.Add(this.button1);
            this.splitContainer1.Panel2.Controls.Add(this.richTextBox3);
            this.splitContainer1.Size = new System.Drawing.Size(1225, 866);
            this.splitContainer1.SplitterDistance = 450;
            this.splitContainer1.SplitterWidth = 6;
            this.splitContainer1.TabIndex = 0;
            // 
            // textBoxTIME
            // 
            this.textBoxTIME.Location = new System.Drawing.Point(189, 308);
            this.textBoxTIME.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxTIME.Multiline = true;
            this.textBoxTIME.Name = "textBoxTIME";
            this.textBoxTIME.ReadOnly = true;
            this.textBoxTIME.Size = new System.Drawing.Size(238, 95);
            this.textBoxTIME.TabIndex = 126;
            // 
            // textBoxBD2
            // 
            this.textBoxBD2.Location = new System.Drawing.Point(189, 180);
            this.textBoxBD2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxBD2.Multiline = true;
            this.textBoxBD2.Name = "textBoxBD2";
            this.textBoxBD2.ReadOnly = true;
            this.textBoxBD2.Size = new System.Drawing.Size(234, 95);
            this.textBoxBD2.TabIndex = 125;
            // 
            // buttonREADTIME
            // 
            this.buttonREADTIME.Location = new System.Drawing.Point(20, 308);
            this.buttonREADTIME.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonREADTIME.Name = "buttonREADTIME";
            this.buttonREADTIME.Size = new System.Drawing.Size(144, 98);
            this.buttonREADTIME.TabIndex = 124;
            this.buttonREADTIME.Text = "UTC时间";
            this.buttonREADTIME.UseVisualStyleBackColor = true;
            this.buttonREADTIME.Click += new System.EventHandler(this.buttonREADTIME_Click);
            // 
            // buttonREADBD2
            // 
            this.buttonREADBD2.Location = new System.Drawing.Point(16, 180);
            this.buttonREADBD2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonREADBD2.Name = "buttonREADBD2";
            this.buttonREADBD2.Size = new System.Drawing.Size(147, 98);
            this.buttonREADBD2.TabIndex = 122;
            this.buttonREADBD2.Text = "经纬度";
            this.buttonREADBD2.UseVisualStyleBackColor = true;
            this.buttonREADBD2.Click += new System.EventHandler(this.buttonREADBD2_Click);
            // 
            // BTN_SINGLESEND
            // 
            this.BTN_SINGLESEND.Location = new System.Drawing.Point(20, 429);
            this.BTN_SINGLESEND.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_SINGLESEND.Name = "BTN_SINGLESEND";
            this.BTN_SINGLESEND.Size = new System.Drawing.Size(147, 75);
            this.BTN_SINGLESEND.TabIndex = 40;
            this.BTN_SINGLESEND.Text = "单次通信";
            this.BTN_SINGLESEND.UseVisualStyleBackColor = true;
            this.BTN_SINGLESEND.Click += new System.EventHandler(this.BTN_SINGLESEND_Click);
            // 
            // LB_COUNT
            // 
            this.LB_COUNT.AutoSize = true;
            this.LB_COUNT.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LB_COUNT.Location = new System.Drawing.Point(362, 824);
            this.LB_COUNT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LB_COUNT.Name = "LB_COUNT";
            this.LB_COUNT.Size = new System.Drawing.Size(28, 29);
            this.LB_COUNT.TabIndex = 39;
            this.LB_COUNT.Text = "5";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(176, 824);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(158, 29);
            this.label1.TabIndex = 38;
            this.label1.Text = "字数统计：";
            // 
            // RTB_CONTENT
            // 
            this.RTB_CONTENT.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.RTB_CONTENT.Location = new System.Drawing.Point(23, 514);
            this.RTB_CONTENT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.RTB_CONTENT.MaxLength = 56;
            this.RTB_CONTENT.Name = "RTB_CONTENT";
            this.RTB_CONTENT.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this.RTB_CONTENT.Size = new System.Drawing.Size(408, 286);
            this.RTB_CONTENT.TabIndex = 34;
            this.RTB_CONTENT.Text = "hello";
            this.RTB_CONTENT.TextChanged += new System.EventHandler(this.RTB_CONTENT_TextChanged);
            // 
            // labelICTime
            // 
            this.labelICTime.AutoSize = true;
            this.labelICTime.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelICTime.Location = new System.Drawing.Point(387, 475);
            this.labelICTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelICTime.Name = "labelICTime";
            this.labelICTime.Size = new System.Drawing.Size(28, 29);
            this.labelICTime.TabIndex = 35;
            this.labelICTime.Text = "0";
            // 
            // BTN_SEND
            // 
            this.BTN_SEND.Location = new System.Drawing.Point(194, 429);
            this.BTN_SEND.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_SEND.Name = "BTN_SEND";
            this.BTN_SEND.Size = new System.Drawing.Size(147, 75);
            this.BTN_SEND.TabIndex = 32;
            this.BTN_SEND.Text = "连续通信";
            this.BTN_SEND.UseVisualStyleBackColor = true;
            this.BTN_SEND.Click += new System.EventHandler(this.BTN_SEND_Click);
            // 
            // RTB_CARD
            // 
            this.RTB_CARD.Location = new System.Drawing.Point(191, 19);
            this.RTB_CARD.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.RTB_CARD.Multiline = false;
            this.RTB_CARD.Name = "RTB_CARD";
            this.RTB_CARD.ReadOnly = true;
            this.RTB_CARD.Size = new System.Drawing.Size(234, 49);
            this.RTB_CARD.TabIndex = 33;
            this.RTB_CARD.Text = "";
            // 
            // btnICRead
            // 
            this.btnICRead.Location = new System.Drawing.Point(17, 19);
            this.btnICRead.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnICRead.Name = "btnICRead";
            this.btnICRead.Size = new System.Drawing.Size(147, 51);
            this.btnICRead.TabIndex = 30;
            this.btnICRead.Text = "IC读取";
            this.btnICRead.UseVisualStyleBackColor = true;
            this.btnICRead.Click += new System.EventHandler(this.btnICRead_Click);
            // 
            // btnSNR
            // 
            this.btnSNR.Location = new System.Drawing.Point(17, 104);
            this.btnSNR.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSNR.Name = "btnSNR";
            this.btnSNR.Size = new System.Drawing.Size(147, 43);
            this.btnSNR.TabIndex = 31;
            this.btnSNR.Text = "查询信号";
            this.btnSNR.UseVisualStyleBackColor = true;
            this.btnSNR.Click += new System.EventHandler(this.btnSNR_Click);
            // 
            // PB_CSQ
            // 
            this.PB_CSQ.ForeColor = System.Drawing.SystemColors.GrayText;
            this.PB_CSQ.Location = new System.Drawing.Point(191, 104);
            this.PB_CSQ.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.PB_CSQ.Maximum = 4;
            this.PB_CSQ.Name = "PB_CSQ";
            this.PB_CSQ.Size = new System.Drawing.Size(236, 43);
            this.PB_CSQ.Step = 1;
            this.PB_CSQ.TabIndex = 36;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(34, 824);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(216, 29);
            this.label2.TabIndex = 41;
            this.label2.Text = "发送次数统计：";
            // 
            // textBoxCSendtimes
            // 
            this.textBoxCSendtimes.Location = new System.Drawing.Point(280, 822);
            this.textBoxCSendtimes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxCSendtimes.Name = "textBoxCSendtimes";
            this.textBoxCSendtimes.ReadOnly = true;
            this.textBoxCSendtimes.Size = new System.Drawing.Size(170, 35);
            this.textBoxCSendtimes.TabIndex = 72;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(613, 803);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(126, 54);
            this.button1.TabIndex = 26;
            this.button1.Text = "清空";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // richTextBox3
            // 
            this.richTextBox3.Location = new System.Drawing.Point(20, 18);
            this.richTextBox3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.richTextBox3.Name = "richTextBox3";
            this.richTextBox3.ReadOnly = true;
            this.richTextBox3.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical;
            this.richTextBox3.Size = new System.Drawing.Size(719, 775);
            this.richTextBox3.TabIndex = 13;
            this.richTextBox3.Text = "";
            this.richTextBox3.TextChanged += new System.EventHandler(this.richTextBox3_TextChanged);
            // 
            // timer3
            // 
            this.timer3.Interval = 1000;
            this.timer3.Tick += new System.EventHandler(this.timer3_Tick);
            // 
            // FORM_TTIOT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1225, 866);
            this.ControlBox = false;
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FORM_TTIOT";
            this.Text = "FORM_TTIOT";
            this.Load += new System.EventHandler(this.FORM_TTIOT_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button BTN_SINGLESEND;
        private System.Windows.Forms.Label LB_COUNT;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RichTextBox RTB_CONTENT;
        private System.Windows.Forms.Label labelICTime;
        private System.Windows.Forms.Button BTN_SEND;
        private System.Windows.Forms.RichTextBox RTB_CARD;
        private System.Windows.Forms.Button btnICRead;
        private System.Windows.Forms.Button btnSNR;
        private System.Windows.Forms.ProgressBar PB_CSQ;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.RichTextBox richTextBox3;
        private System.Windows.Forms.Timer timer3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxCSendtimes;
        private System.Windows.Forms.Button buttonREADBD2;
        private System.Windows.Forms.Button buttonREADTIME;
        private System.Windows.Forms.TextBox textBoxTIME;
        private System.Windows.Forms.TextBox textBoxBD2;
    }
}