namespace IOT
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.BTN_DATATR_TQ = new System.Windows.Forms.Button();
            this.BTN_TESTTQ = new System.Windows.Forms.Button();
            this.BTN_TTIOT = new System.Windows.Forms.Button();
            this.BTN_TESTCAT = new System.Windows.Forms.Button();
            this.BTN_POWER = new System.Windows.Forms.Button();
            this.BTN_TESTXINBIAO = new System.Windows.Forms.Button();
            this.BTN_TESTRD3 = new System.Windows.Forms.Button();
            this.BTN_DATATR = new System.Windows.Forms.Button();
            this.BTN_TESTSB = new System.Windows.Forms.Button();
            this.BTN_TESTTC = new System.Windows.Forms.Button();
            this.BTN_TOOL = new System.Windows.Forms.Button();
            this.btnCom = new System.Windows.Forms.Button();
            this.comboBaud = new System.Windows.Forms.ComboBox();
            this.BTN_TESTRN = new System.Windows.Forms.Button();
            this.comboCom = new System.Windows.Forms.ComboBox();
            this.BTN_TESTRD = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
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
            this.splitContainer1.Panel1.BackColor = System.Drawing.SystemColors.Window;
            this.splitContainer1.Panel1.CausesValidation = false;
            this.splitContainer1.Panel1.Controls.Add(this.BTN_DATATR_TQ);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_TESTTQ);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_TTIOT);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_TESTCAT);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_POWER);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_TESTXINBIAO);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_TESTRD3);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_DATATR);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_TESTSB);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_TESTTC);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_TOOL);
            this.splitContainer1.Panel1.Controls.Add(this.btnCom);
            this.splitContainer1.Panel1.Controls.Add(this.comboBaud);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_TESTRN);
            this.splitContainer1.Panel1.Controls.Add(this.comboCom);
            this.splitContainer1.Panel1.Controls.Add(this.BTN_TESTRD);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.BackColor = System.Drawing.SystemColors.Window;
            this.splitContainer1.Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel2_Paint);
            this.splitContainer1.Size = new System.Drawing.Size(1664, 1169);
            this.splitContainer1.SplitterDistance = 222;
            this.splitContainer1.SplitterWidth = 6;
            this.splitContainer1.TabIndex = 0;
            // 
            // BTN_DATATR_TQ
            // 
            this.BTN_DATATR_TQ.AutoSize = true;
            this.BTN_DATATR_TQ.CausesValidation = false;
            this.BTN_DATATR_TQ.Location = new System.Drawing.Point(13, 719);
            this.BTN_DATATR_TQ.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_DATATR_TQ.Name = "BTN_DATATR_TQ";
            this.BTN_DATATR_TQ.Size = new System.Drawing.Size(188, 50);
            this.BTN_DATATR_TQ.TabIndex = 39;
            this.BTN_DATATR_TQ.Text = "TQ数传测试";
            this.BTN_DATATR_TQ.UseVisualStyleBackColor = true;
            this.BTN_DATATR_TQ.Click += new System.EventHandler(this.TQ_BTN_DATATR_Click_);
            // 
            // BTN_TESTTQ
            // 
            this.BTN_TESTTQ.AutoSize = true;
            this.BTN_TESTTQ.CausesValidation = false;
            this.BTN_TESTTQ.Location = new System.Drawing.Point(13, 365);
            this.BTN_TESTTQ.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_TESTTQ.Name = "BTN_TESTTQ";
            this.BTN_TESTTQ.Size = new System.Drawing.Size(188, 50);
            this.BTN_TESTTQ.TabIndex = 44;
            this.BTN_TESTTQ.Text = "测试TQ";
            this.BTN_TESTTQ.UseVisualStyleBackColor = true;
            this.BTN_TESTTQ.Click += new System.EventHandler(this.BTN_TESTTQ_Click);
            // 
            // BTN_TTIOT
            // 
            this.BTN_TTIOT.AutoSize = true;
            this.BTN_TTIOT.CausesValidation = false;
            this.BTN_TTIOT.Location = new System.Drawing.Point(13, 1003);
            this.BTN_TTIOT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_TTIOT.Name = "BTN_TTIOT";
            this.BTN_TTIOT.Size = new System.Drawing.Size(188, 51);
            this.BTN_TTIOT.TabIndex = 40;
            this.BTN_TTIOT.Text = "TTIOT测试";
            this.BTN_TTIOT.UseVisualStyleBackColor = true;
            this.BTN_TTIOT.Click += new System.EventHandler(this.BTN_TTIOT_Click);
            // 
            // BTN_TESTCAT
            // 
            this.BTN_TESTCAT.AutoSize = true;
            this.BTN_TESTCAT.CausesValidation = false;
            this.BTN_TESTCAT.Location = new System.Drawing.Point(13, 933);
            this.BTN_TESTCAT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_TESTCAT.Name = "BTN_TESTCAT";
            this.BTN_TESTCAT.Size = new System.Drawing.Size(188, 50);
            this.BTN_TESTCAT.TabIndex = 29;
            this.BTN_TESTCAT.Text = "测试4G";
            this.BTN_TESTCAT.UseVisualStyleBackColor = true;
            this.BTN_TESTCAT.Click += new System.EventHandler(this.BTN_TESTCAT_Click);
            // 
            // BTN_POWER
            // 
            this.BTN_POWER.AutoSize = true;
            this.BTN_POWER.CausesValidation = false;
            this.BTN_POWER.Location = new System.Drawing.Point(13, 1074);
            this.BTN_POWER.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_POWER.Name = "BTN_POWER";
            this.BTN_POWER.Size = new System.Drawing.Size(188, 54);
            this.BTN_POWER.TabIndex = 45;
            this.BTN_POWER.Text = "续航计算";
            this.BTN_POWER.UseVisualStyleBackColor = true;
            this.BTN_POWER.Click += new System.EventHandler(this.button1_Click);
            // 
            // BTN_TESTXINBIAO
            // 
            this.BTN_TESTXINBIAO.AutoSize = true;
            this.BTN_TESTXINBIAO.CausesValidation = false;
            this.BTN_TESTXINBIAO.Location = new System.Drawing.Point(13, 789);
            this.BTN_TESTXINBIAO.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_TESTXINBIAO.Name = "BTN_TESTXINBIAO";
            this.BTN_TESTXINBIAO.Size = new System.Drawing.Size(188, 54);
            this.BTN_TESTXINBIAO.TabIndex = 43;
            this.BTN_TESTXINBIAO.Text = "测试信标";
            this.BTN_TESTXINBIAO.UseVisualStyleBackColor = true;
            this.BTN_TESTXINBIAO.Click += new System.EventHandler(this.BTN_TESTXINBIAO_Click);
            // 
            // BTN_TESTRD3
            // 
            this.BTN_TESTRD3.AutoSize = true;
            this.BTN_TESTRD3.CausesValidation = false;
            this.BTN_TESTRD3.Location = new System.Drawing.Point(13, 223);
            this.BTN_TESTRD3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_TESTRD3.Name = "BTN_TESTRD3";
            this.BTN_TESTRD3.Size = new System.Drawing.Size(188, 50);
            this.BTN_TESTRD3.TabIndex = 26;
            this.BTN_TESTRD3.Text = "测试三代RD";
            this.BTN_TESTRD3.UseVisualStyleBackColor = true;
            this.BTN_TESTRD3.Click += new System.EventHandler(this.BTN_TESTRD3_Click);
            // 
            // BTN_DATATR
            // 
            this.BTN_DATATR.AutoSize = true;
            this.BTN_DATATR.CausesValidation = false;
            this.BTN_DATATR.Location = new System.Drawing.Point(13, 649);
            this.BTN_DATATR.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_DATATR.Name = "BTN_DATATR";
            this.BTN_DATATR.Size = new System.Drawing.Size(188, 50);
            this.BTN_DATATR.TabIndex = 38;
            this.BTN_DATATR.Text = "数传测试";
            this.BTN_DATATR.UseVisualStyleBackColor = true;
            this.BTN_DATATR.Click += new System.EventHandler(this.BTN_DATATR_Click);
            // 
            // BTN_TESTSB
            // 
            this.BTN_TESTSB.AutoSize = true;
            this.BTN_TESTSB.CausesValidation = false;
            this.BTN_TESTSB.Location = new System.Drawing.Point(13, 576);
            this.BTN_TESTSB.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_TESTSB.Name = "BTN_TESTSB";
            this.BTN_TESTSB.Size = new System.Drawing.Size(188, 53);
            this.BTN_TESTSB.TabIndex = 36;
            this.BTN_TESTSB.Text = "测试定时上报";
            this.BTN_TESTSB.UseVisualStyleBackColor = true;
            this.BTN_TESTSB.Click += new System.EventHandler(this.BTN_TESTSB_Click);
            // 
            // BTN_TESTTC
            // 
            this.BTN_TESTTC.AutoSize = true;
            this.BTN_TESTTC.CausesValidation = false;
            this.BTN_TESTTC.Location = new System.Drawing.Point(13, 506);
            this.BTN_TESTTC.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_TESTTC.Name = "BTN_TESTTC";
            this.BTN_TESTTC.Size = new System.Drawing.Size(188, 50);
            this.BTN_TESTTC.TabIndex = 35;
            this.BTN_TESTTC.Text = "测试透传";
            this.BTN_TESTTC.UseVisualStyleBackColor = true;
            this.BTN_TESTTC.Click += new System.EventHandler(this.BTN_TESTTC_Click);
            // 
            // BTN_TOOL
            // 
            this.BTN_TOOL.AutoSize = true;
            this.BTN_TOOL.CausesValidation = false;
            this.BTN_TOOL.Location = new System.Drawing.Point(13, 863);
            this.BTN_TOOL.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_TOOL.Name = "BTN_TOOL";
            this.BTN_TOOL.Size = new System.Drawing.Size(188, 50);
            this.BTN_TOOL.TabIndex = 33;
            this.BTN_TOOL.Text = "测试工具";
            this.BTN_TOOL.UseVisualStyleBackColor = true;
            this.BTN_TOOL.Click += new System.EventHandler(this.BTN_TOOL_Click);
            // 
            // btnCom
            // 
            this.btnCom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCom.Location = new System.Drawing.Point(13, 137);
            this.btnCom.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCom.Name = "btnCom";
            this.btnCom.Size = new System.Drawing.Size(188, 51);
            this.btnCom.TabIndex = 32;
            this.btnCom.Text = "未连接串口";
            this.btnCom.UseVisualStyleBackColor = true;
            this.btnCom.Click += new System.EventHandler(this.btnCom_Click);
            // 
            // comboBaud
            // 
            this.comboBaud.FormattingEnabled = true;
            this.comboBaud.ItemHeight = 24;
            this.comboBaud.Location = new System.Drawing.Point(14, 82);
            this.comboBaud.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboBaud.Name = "comboBaud";
            this.comboBaud.Size = new System.Drawing.Size(186, 32);
            this.comboBaud.TabIndex = 31;
            this.comboBaud.SelectedIndexChanged += new System.EventHandler(this.comboBaud_SelectedIndexChanged);
            // 
            // BTN_TESTRN
            // 
            this.BTN_TESTRN.AutoSize = true;
            this.BTN_TESTRN.CausesValidation = false;
            this.BTN_TESTRN.Location = new System.Drawing.Point(13, 435);
            this.BTN_TESTRN.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_TESTRN.Name = "BTN_TESTRN";
            this.BTN_TESTRN.Size = new System.Drawing.Size(188, 51);
            this.BTN_TESTRN.TabIndex = 28;
            this.BTN_TESTRN.Text = "测试RN";
            this.BTN_TESTRN.UseVisualStyleBackColor = true;
            this.BTN_TESTRN.Click += new System.EventHandler(this.BTN_TESTRN_Click);
            // 
            // comboCom
            // 
            this.comboCom.FormattingEnabled = true;
            this.comboCom.ItemHeight = 24;
            this.comboCom.Location = new System.Drawing.Point(14, 19);
            this.comboCom.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboCom.Name = "comboCom";
            this.comboCom.Size = new System.Drawing.Size(186, 32);
            this.comboCom.TabIndex = 30;
            this.comboCom.SelectedIndexChanged += new System.EventHandler(this.comboCom_SelectedIndexChanged);
            // 
            // BTN_TESTRD
            // 
            this.BTN_TESTRD.AutoSize = true;
            this.BTN_TESTRD.CausesValidation = false;
            this.BTN_TESTRD.Location = new System.Drawing.Point(13, 295);
            this.BTN_TESTRD.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_TESTRD.Name = "BTN_TESTRD";
            this.BTN_TESTRD.Size = new System.Drawing.Size(188, 50);
            this.BTN_TESTRD.TabIndex = 27;
            this.BTN_TESTRD.Text = "测试二代RD";
            this.BTN_TESTRD.UseVisualStyleBackColor = true;
            this.BTN_TESTRD.Click += new System.EventHandler(this.BTN_TESTRD_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1664, 1169);
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IOT测试软件_V77G";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button BTN_TOOL;
        private System.Windows.Forms.Button btnCom;
        private System.Windows.Forms.Button BTN_TESTCAT;
        private System.Windows.Forms.ComboBox comboBaud;
        private System.Windows.Forms.Button BTN_TESTRN;
        private System.Windows.Forms.ComboBox comboCom;
        private System.Windows.Forms.Button BTN_TESTRD;
        private System.Windows.Forms.Button BTN_TESTTC;
        private System.Windows.Forms.Button BTN_TESTSB;
        private System.Windows.Forms.Button BTN_DATATR;
        private System.Windows.Forms.Button BTN_TTIOT;
        private System.Windows.Forms.Button BTN_TESTRD3;
        private System.Windows.Forms.Button BTN_TESTXINBIAO;
        private System.Windows.Forms.Button BTN_TESTTQ;
        private System.Windows.Forms.Button BTN_POWER;
        private System.Windows.Forms.Button BTN_DATATR_TQ;
    }
}

