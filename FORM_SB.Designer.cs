namespace IOT
{
    partial class FORM_SB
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
            this.button1 = new System.Windows.Forms.Button();
            this.richTextBoxCONTENT = new System.Windows.Forms.RichTextBox();
            this.BTN_SETUP_DSSBPINDU = new System.Windows.Forms.Button();
            this.BTN_READ_DSSBPINDU = new System.Windows.Forms.Button();
            this.TB_DSSBPINDU = new System.Windows.Forms.TextBox();
            this.BTN_SETUP_SENDTO1 = new System.Windows.Forms.Button();
            this.TB_TARGET1 = new System.Windows.Forms.TextBox();
            this.BTN_READ_SENDTO1 = new System.Windows.Forms.Button();
            this.BTN_SETUP_SENDTO2 = new System.Windows.Forms.Button();
            this.TB_TARGET2 = new System.Windows.Forms.TextBox();
            this.BTN_READ_SENDTO2 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(884, 762);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(259, 53);
            this.button1.TabIndex = 77;
            this.button1.Text = "清空";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // richTextBoxCONTENT
            // 
            this.richTextBoxCONTENT.Location = new System.Drawing.Point(18, 19);
            this.richTextBoxCONTENT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.richTextBoxCONTENT.Name = "richTextBoxCONTENT";
            this.richTextBoxCONTENT.ReadOnly = true;
            this.richTextBoxCONTENT.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical;
            this.richTextBoxCONTENT.Size = new System.Drawing.Size(846, 806);
            this.richTextBoxCONTENT.TabIndex = 78;
            this.richTextBoxCONTENT.Text = "";
            this.richTextBoxCONTENT.TextChanged += new System.EventHandler(this.richTextBox5_TextChanged);
            // 
            // BTN_SETUP_DSSBPINDU
            // 
            this.BTN_SETUP_DSSBPINDU.Location = new System.Drawing.Point(884, 642);
            this.BTN_SETUP_DSSBPINDU.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_SETUP_DSSBPINDU.Name = "BTN_SETUP_DSSBPINDU";
            this.BTN_SETUP_DSSBPINDU.Size = new System.Drawing.Size(259, 51);
            this.BTN_SETUP_DSSBPINDU.TabIndex = 146;
            this.BTN_SETUP_DSSBPINDU.Text = "配置定时上报频度";
            this.BTN_SETUP_DSSBPINDU.UseVisualStyleBackColor = true;
            this.BTN_SETUP_DSSBPINDU.Click += new System.EventHandler(this.BTN_SETUP_DSSBPINDU_Click);
            // 
            // BTN_READ_DSSBPINDU
            // 
            this.BTN_READ_DSSBPINDU.Location = new System.Drawing.Point(884, 507);
            this.BTN_READ_DSSBPINDU.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_READ_DSSBPINDU.Name = "BTN_READ_DSSBPINDU";
            this.BTN_READ_DSSBPINDU.Size = new System.Drawing.Size(259, 52);
            this.BTN_READ_DSSBPINDU.TabIndex = 148;
            this.BTN_READ_DSSBPINDU.Text = "读取定时上报频度";
            this.BTN_READ_DSSBPINDU.UseVisualStyleBackColor = true;
            this.BTN_READ_DSSBPINDU.Click += new System.EventHandler(this.BTN_READ_DSSBPINDU_Click);
            // 
            // TB_DSSBPINDU
            // 
            this.TB_DSSBPINDU.Location = new System.Drawing.Point(884, 582);
            this.TB_DSSBPINDU.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_DSSBPINDU.Name = "TB_DSSBPINDU";
            this.TB_DSSBPINDU.Size = new System.Drawing.Size(259, 35);
            this.TB_DSSBPINDU.TabIndex = 147;
            // 
            // BTN_SETUP_SENDTO1
            // 
            this.BTN_SETUP_SENDTO1.Location = new System.Drawing.Point(8, 147);
            this.BTN_SETUP_SENDTO1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_SETUP_SENDTO1.Name = "BTN_SETUP_SENDTO1";
            this.BTN_SETUP_SENDTO1.Size = new System.Drawing.Size(243, 51);
            this.BTN_SETUP_SENDTO1.TabIndex = 145;
            this.BTN_SETUP_SENDTO1.Text = "更新目标卡号1";
            this.BTN_SETUP_SENDTO1.UseVisualStyleBackColor = true;
            this.BTN_SETUP_SENDTO1.Click += new System.EventHandler(this.buttonSETTARGET_Click);
            // 
            // TB_TARGET1
            // 
            this.TB_TARGET1.Location = new System.Drawing.Point(8, 102);
            this.TB_TARGET1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_TARGET1.Name = "TB_TARGET1";
            this.TB_TARGET1.Size = new System.Drawing.Size(243, 35);
            this.TB_TARGET1.TabIndex = 144;
            // 
            // BTN_READ_SENDTO1
            // 
            this.BTN_READ_SENDTO1.Location = new System.Drawing.Point(8, 46);
            this.BTN_READ_SENDTO1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_READ_SENDTO1.Name = "BTN_READ_SENDTO1";
            this.BTN_READ_SENDTO1.Size = new System.Drawing.Size(243, 46);
            this.BTN_READ_SENDTO1.TabIndex = 143;
            this.BTN_READ_SENDTO1.Text = "读取目标卡号1";
            this.BTN_READ_SENDTO1.UseVisualStyleBackColor = true;
            this.BTN_READ_SENDTO1.Click += new System.EventHandler(this.buttonASKTARGET_Click);
            // 
            // BTN_SETUP_SENDTO2
            // 
            this.BTN_SETUP_SENDTO2.Location = new System.Drawing.Point(8, 363);
            this.BTN_SETUP_SENDTO2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_SETUP_SENDTO2.Name = "BTN_SETUP_SENDTO2";
            this.BTN_SETUP_SENDTO2.Size = new System.Drawing.Size(243, 51);
            this.BTN_SETUP_SENDTO2.TabIndex = 151;
            this.BTN_SETUP_SENDTO2.Text = "更新目标卡号2";
            this.BTN_SETUP_SENDTO2.UseVisualStyleBackColor = true;
            this.BTN_SETUP_SENDTO2.Click += new System.EventHandler(this.BTN_SETUP_SENDTO2_Click);
            // 
            // TB_TARGET2
            // 
            this.TB_TARGET2.Location = new System.Drawing.Point(8, 318);
            this.TB_TARGET2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_TARGET2.Name = "TB_TARGET2";
            this.TB_TARGET2.Size = new System.Drawing.Size(243, 35);
            this.TB_TARGET2.TabIndex = 150;
            // 
            // BTN_READ_SENDTO2
            // 
            this.BTN_READ_SENDTO2.Location = new System.Drawing.Point(8, 248);
            this.BTN_READ_SENDTO2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_READ_SENDTO2.Name = "BTN_READ_SENDTO2";
            this.BTN_READ_SENDTO2.Size = new System.Drawing.Size(243, 46);
            this.BTN_READ_SENDTO2.TabIndex = 149;
            this.BTN_READ_SENDTO2.Text = "读取目标卡号2";
            this.BTN_READ_SENDTO2.UseVisualStyleBackColor = true;
            this.BTN_READ_SENDTO2.Click += new System.EventHandler(this.BTN_READ_SENDTO2_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.BTN_READ_SENDTO1);
            this.groupBox1.Controls.Add(this.BTN_SETUP_SENDTO2);
            this.groupBox1.Controls.Add(this.TB_TARGET1);
            this.groupBox1.Controls.Add(this.TB_TARGET2);
            this.groupBox1.Controls.Add(this.BTN_SETUP_SENDTO1);
            this.groupBox1.Controls.Add(this.BTN_READ_SENDTO2);
            this.groupBox1.Location = new System.Drawing.Point(884, 19);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(259, 440);
            this.groupBox1.TabIndex = 152;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "目标卡号";
            // 
            // FORM_SB
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1165, 839);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.BTN_SETUP_DSSBPINDU);
            this.Controls.Add(this.BTN_READ_DSSBPINDU);
            this.Controls.Add(this.TB_DSSBPINDU);
            this.Controls.Add(this.richTextBoxCONTENT);
            this.Controls.Add(this.button1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FORM_SB";
            this.Text = "FORM_SB";
            this.Load += new System.EventHandler(this.FORM_SB_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.RichTextBox richTextBoxCONTENT;
        private System.Windows.Forms.Button BTN_SETUP_DSSBPINDU;
        private System.Windows.Forms.Button BTN_READ_DSSBPINDU;
        private System.Windows.Forms.TextBox TB_DSSBPINDU;
        private System.Windows.Forms.Button BTN_SETUP_SENDTO1;
        private System.Windows.Forms.TextBox TB_TARGET1;
        private System.Windows.Forms.Button BTN_READ_SENDTO1;
        private System.Windows.Forms.Button BTN_SETUP_SENDTO2;
        private System.Windows.Forms.TextBox TB_TARGET2;
        private System.Windows.Forms.Button BTN_READ_SENDTO2;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}