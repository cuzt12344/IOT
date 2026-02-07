namespace IOT
{
    partial class FORM_TQ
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
            this.label1 = new System.Windows.Forms.Label();
            this.PB_CSQ = new System.Windows.Forms.ProgressBar();
            this.BT_CSQ = new System.Windows.Forms.Button();
            this.BTN_SSEND = new System.Windows.Forms.Button();
            this.RTB_CMMQ = new System.Windows.Forms.RichTextBox();
            this.BTN_CMMQ = new System.Windows.Forms.Button();
            this.BTN_CCLR = new System.Windows.Forms.Button();
            this.TB_SENDTIMES = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.RTB_ASK = new System.Windows.Forms.RichTextBox();
            this.BTN_SINGLESEND = new System.Windows.Forms.Button();
            this.LABEL_FONTSIZE = new System.Windows.Forms.Label();
            this.RTB_CONTENT = new System.Windows.Forms.RichTextBox();
            this.RTB_CARD = new System.Windows.Forms.RichTextBox();
            this.btnICRead = new System.Windows.Forms.Button();
            this.btnSNR = new System.Windows.Forms.Button();
            this.PB_CESQ = new System.Windows.Forms.ProgressBar();
            this.BTN_SAVEFILE = new System.Windows.Forms.Button();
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
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.PB_CSQ);
            this.splitContainer1.Panel1.Controls.Add(this.BT_CSQ);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_SSEND);
            this.splitContainer1.Panel1.Controls.Add(this.RTB_CMMQ);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_CMMQ);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_CCLR);
            this.splitContainer1.Panel1.Controls.Add(this.TB_SENDTIMES);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.RTB_ASK);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_SINGLESEND);
            this.splitContainer1.Panel1.Controls.Add(this.LABEL_FONTSIZE);
            this.splitContainer1.Panel1.Controls.Add(this.RTB_CONTENT);
            this.splitContainer1.Panel1.Controls.Add(this.RTB_CARD);
            this.splitContainer1.Panel1.Controls.Add(this.btnICRead);
            this.splitContainer1.Panel1.Controls.Add(this.btnSNR);
            this.splitContainer1.Panel1.Controls.Add(this.PB_CESQ);
            this.splitContainer1.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel1_Paint);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.BTN_SAVEFILE);
            this.splitContainer1.Panel2.Controls.Add(this.button1);
            this.splitContainer1.Panel2.Controls.Add(this.richTextBox3);
            this.splitContainer1.Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel2_Paint);
            this.splitContainer1.Size = new System.Drawing.Size(1160, 1109);
            this.splitContainer1.SplitterDistance = 440;
            this.splitContainer1.SplitterWidth = 6;
            this.splitContainer1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(370, 722);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 29);
            this.label1.TabIndex = 144;
            this.label1.Text = "0";
            // 
            // PB_CSQ
            // 
            this.PB_CSQ.ForeColor = System.Drawing.SystemColors.GrayText;
            this.PB_CSQ.Location = new System.Drawing.Point(184, 156);
            this.PB_CSQ.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.PB_CSQ.Minimum = 85;
            this.PB_CSQ.Name = "PB_CSQ";
            this.PB_CSQ.Size = new System.Drawing.Size(236, 43);
            this.PB_CSQ.Step = 1;
            this.PB_CSQ.TabIndex = 143;
            this.PB_CSQ.Value = 85;
            this.PB_CSQ.Click += new System.EventHandler(this.progressBar1_Click);
            // 
            // BT_CSQ
            // 
            this.BT_CSQ.Location = new System.Drawing.Point(10, 156);
            this.BT_CSQ.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BT_CSQ.Name = "BT_CSQ";
            this.BT_CSQ.Size = new System.Drawing.Size(147, 43);
            this.BT_CSQ.TabIndex = 142;
            this.BT_CSQ.Text = "查询噪声";
            this.BT_CSQ.UseVisualStyleBackColor = true;
            this.BT_CSQ.Click += new System.EventHandler(this.button2_Click);
            // 
            // BTN_SSEND
            // 
            this.BTN_SSEND.Location = new System.Drawing.Point(184, 484);
            this.BTN_SSEND.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_SSEND.Name = "BTN_SSEND";
            this.BTN_SSEND.Size = new System.Drawing.Size(147, 57);
            this.BTN_SSEND.TabIndex = 141;
            this.BTN_SSEND.Text = "连续通信";
            this.BTN_SSEND.UseVisualStyleBackColor = true;
            this.BTN_SSEND.Click += new System.EventHandler(this.BTN_SSEND_Click);
            // 
            // RTB_CMMQ
            // 
            this.RTB_CMMQ.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.RTB_CMMQ.Location = new System.Drawing.Point(16, 796);
            this.RTB_CMMQ.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.RTB_CMMQ.MaxLength = 56;
            this.RTB_CMMQ.Name = "RTB_CMMQ";
            this.RTB_CMMQ.ReadOnly = true;
            this.RTB_CMMQ.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this.RTB_CMMQ.Size = new System.Drawing.Size(402, 100);
            this.RTB_CMMQ.TabIndex = 140;
            this.RTB_CMMQ.Text = "";
            // 
            // BTN_CMMQ
            // 
            this.BTN_CMMQ.Location = new System.Drawing.Point(16, 710);
            this.BTN_CMMQ.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_CMMQ.Name = "BTN_CMMQ";
            this.BTN_CMMQ.Size = new System.Drawing.Size(340, 57);
            this.BTN_CMMQ.TabIndex = 139;
            this.BTN_CMMQ.Text = "查询存储区待发数据";
            this.BTN_CMMQ.UseVisualStyleBackColor = true;
            this.BTN_CMMQ.Click += new System.EventHandler(this.BTN_CMMQ_Click);
            // 
            // BTN_CCLR
            // 
            this.BTN_CCLR.Location = new System.Drawing.Point(18, 924);
            this.BTN_CCLR.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_CCLR.Name = "BTN_CCLR";
            this.BTN_CCLR.Size = new System.Drawing.Size(340, 57);
            this.BTN_CCLR.TabIndex = 138;
            this.BTN_CCLR.Text = "删除存储区待发数据";
            this.BTN_CCLR.UseVisualStyleBackColor = true;
            this.BTN_CCLR.Click += new System.EventHandler(this.BTN_CCLR_Click);
            // 
            // TB_SENDTIMES
            // 
            this.TB_SENDTIMES.Location = new System.Drawing.Point(237, 1014);
            this.TB_SENDTIMES.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_SENDTIMES.Name = "TB_SENDTIMES";
            this.TB_SENDTIMES.ReadOnly = true;
            this.TB_SENDTIMES.Size = new System.Drawing.Size(109, 35);
            this.TB_SENDTIMES.TabIndex = 76;
            this.TB_SENDTIMES.TextChanged += new System.EventHandler(this.TB_SENDTIMES_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(13, 1020);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(216, 29);
            this.label2.TabIndex = 75;
            this.label2.Text = "发送次数统计：";
            // 
            // RTB_ASK
            // 
            this.RTB_ASK.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.RTB_ASK.Location = new System.Drawing.Point(12, 224);
            this.RTB_ASK.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.RTB_ASK.MaxLength = 56;
            this.RTB_ASK.Name = "RTB_ASK";
            this.RTB_ASK.ReadOnly = true;
            this.RTB_ASK.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this.RTB_ASK.Size = new System.Drawing.Size(408, 250);
            this.RTB_ASK.TabIndex = 137;
            this.RTB_ASK.Text = "";
            // 
            // BTN_SINGLESEND
            // 
            this.BTN_SINGLESEND.Location = new System.Drawing.Point(12, 484);
            this.BTN_SINGLESEND.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_SINGLESEND.Name = "BTN_SINGLESEND";
            this.BTN_SINGLESEND.Size = new System.Drawing.Size(147, 57);
            this.BTN_SINGLESEND.TabIndex = 136;
            this.BTN_SINGLESEND.Text = "单次通信";
            this.BTN_SINGLESEND.UseVisualStyleBackColor = true;
            this.BTN_SINGLESEND.Click += new System.EventHandler(this.BTN_SINGLESEND_Click);
            // 
            // LABEL_FONTSIZE
            // 
            this.LABEL_FONTSIZE.AutoSize = true;
            this.LABEL_FONTSIZE.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LABEL_FONTSIZE.Location = new System.Drawing.Point(370, 496);
            this.LABEL_FONTSIZE.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LABEL_FONTSIZE.Name = "LABEL_FONTSIZE";
            this.LABEL_FONTSIZE.Size = new System.Drawing.Size(28, 29);
            this.LABEL_FONTSIZE.TabIndex = 135;
            this.LABEL_FONTSIZE.Text = "5";
            this.LABEL_FONTSIZE.Click += new System.EventHandler(this.LABEL_FONTSIZE_Click);
            // 
            // RTB_CONTENT
            // 
            this.RTB_CONTENT.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.RTB_CONTENT.Location = new System.Drawing.Point(16, 551);
            this.RTB_CONTENT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.RTB_CONTENT.MaxLength = 240;
            this.RTB_CONTENT.Name = "RTB_CONTENT";
            this.RTB_CONTENT.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this.RTB_CONTENT.Size = new System.Drawing.Size(408, 135);
            this.RTB_CONTENT.TabIndex = 131;
            this.RTB_CONTENT.Text = "hello";
            this.RTB_CONTENT.TextChanged += new System.EventHandler(this.RTB_CONTENT_TextChanged);
            // 
            // RTB_CARD
            // 
            this.RTB_CARD.Location = new System.Drawing.Point(184, 18);
            this.RTB_CARD.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.RTB_CARD.Multiline = false;
            this.RTB_CARD.Name = "RTB_CARD";
            this.RTB_CARD.ReadOnly = true;
            this.RTB_CARD.Size = new System.Drawing.Size(234, 49);
            this.RTB_CARD.TabIndex = 130;
            this.RTB_CARD.Text = "";
            // 
            // btnICRead
            // 
            this.btnICRead.Location = new System.Drawing.Point(10, 18);
            this.btnICRead.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnICRead.Name = "btnICRead";
            this.btnICRead.Size = new System.Drawing.Size(147, 51);
            this.btnICRead.TabIndex = 127;
            this.btnICRead.Text = "IC读取";
            this.btnICRead.UseVisualStyleBackColor = true;
            this.btnICRead.Click += new System.EventHandler(this.btnICRead_Click);
            // 
            // btnSNR
            // 
            this.btnSNR.Location = new System.Drawing.Point(10, 103);
            this.btnSNR.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSNR.Name = "btnSNR";
            this.btnSNR.Size = new System.Drawing.Size(147, 43);
            this.btnSNR.TabIndex = 128;
            this.btnSNR.Text = "查询信号";
            this.btnSNR.UseVisualStyleBackColor = true;
            this.btnSNR.Click += new System.EventHandler(this.btnSNR_Click);
            // 
            // PB_CESQ
            // 
            this.PB_CESQ.ForeColor = System.Drawing.SystemColors.GrayText;
            this.PB_CESQ.Location = new System.Drawing.Point(184, 103);
            this.PB_CESQ.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.PB_CESQ.Maximum = 4;
            this.PB_CESQ.Name = "PB_CESQ";
            this.PB_CESQ.Size = new System.Drawing.Size(236, 43);
            this.PB_CESQ.Step = 1;
            this.PB_CESQ.TabIndex = 133;
            this.PB_CESQ.Click += new System.EventHandler(this.PB_CESQ_Click);
            // 
            // BTN_SAVEFILE
            // 
            this.BTN_SAVEFILE.Location = new System.Drawing.Point(459, 924);
            this.BTN_SAVEFILE.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_SAVEFILE.Name = "BTN_SAVEFILE";
            this.BTN_SAVEFILE.Size = new System.Drawing.Size(242, 54);
            this.BTN_SAVEFILE.TabIndex = 75;
            this.BTN_SAVEFILE.Text = "保存记录到文件";
            this.BTN_SAVEFILE.UseVisualStyleBackColor = true;
            this.BTN_SAVEFILE.Click += new System.EventHandler(this.BTN_SAVEFILE_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(19, 924);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(126, 54);
            this.button1.TabIndex = 74;
            this.button1.Text = "清空";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // richTextBox3
            // 
            this.richTextBox3.Location = new System.Drawing.Point(19, 18);
            this.richTextBox3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.richTextBox3.Name = "richTextBox3";
            this.richTextBox3.ReadOnly = true;
            this.richTextBox3.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical;
            this.richTextBox3.Size = new System.Drawing.Size(682, 894);
            this.richTextBox3.TabIndex = 73;
            this.richTextBox3.Text = "";
            this.richTextBox3.TextChanged += new System.EventHandler(this.richTextBox3_TextChanged);
            // 
            // timer3
            // 
            this.timer3.Interval = 60000;
            this.timer3.Tick += new System.EventHandler(this.timer3_Tick);
            // 
            // FORM_TQ
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1160, 1109);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FORM_TQ";
            this.Text = "FORM_TQ";
            this.Load += new System.EventHandler(this.FORM_TQ_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button BTN_SINGLESEND;
        private System.Windows.Forms.Label LABEL_FONTSIZE;
        private System.Windows.Forms.RichTextBox RTB_CONTENT;
        private System.Windows.Forms.RichTextBox RTB_CARD;
        private System.Windows.Forms.Button btnICRead;
        private System.Windows.Forms.Button btnSNR;
        private System.Windows.Forms.ProgressBar PB_CESQ;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TB_SENDTIMES;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.RichTextBox richTextBox3;
        private System.Windows.Forms.RichTextBox RTB_ASK;
        private System.Windows.Forms.Timer timer3;
        private System.Windows.Forms.Button BTN_SAVEFILE;
        private System.Windows.Forms.Button BTN_CCLR;
        private System.Windows.Forms.Button BTN_CMMQ;
        private System.Windows.Forms.RichTextBox RTB_CMMQ;
        private System.Windows.Forms.Button BTN_SSEND;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ProgressBar PB_CSQ;
        private System.Windows.Forms.Button BT_CSQ;
    }
}