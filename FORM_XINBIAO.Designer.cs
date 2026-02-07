namespace IOT
{
    partial class FORM_XINBIAO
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
            this.buttonSETTARGET = new System.Windows.Forms.Button();
            this.textBoxTARGET = new System.Windows.Forms.TextBox();
            this.buttonASKTARGET = new System.Windows.Forms.Button();
            this.BTN_READ_DSSBPINDU = new System.Windows.Forms.Button();
            this.BTN_SETUP_DSSBPINDU = new System.Windows.Forms.Button();
            this.TB_DSSBPINDU = new System.Windows.Forms.TextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.buttonREADTEMP = new System.Windows.Forms.Button();
            this.textBoxTEMP = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.comboBaud = new System.Windows.Forms.ComboBox();
            this.button5 = new System.Windows.Forms.Button();
            this.BTN_SAVEFILE = new System.Windows.Forms.Button();
            this.BTN_SETUP_CLOSEHOURS = new System.Windows.Forms.Button();
            this.BTN_READ_CLOSEHOURS = new System.Windows.Forms.Button();
            this.TB_CLOSEHOURS = new System.Windows.Forms.TextBox();
            this.buttonSYSTEMRESTART = new System.Windows.Forms.Button();
            this.textBoxLOCALIC = new System.Windows.Forms.TextBox();
            this.btnICRead = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.RTB_CONTENT = new System.Windows.Forms.RichTextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.labelNUM = new System.Windows.Forms.Label();
            this.labelFILE = new System.Windows.Forms.Label();
            this.progressBarFILE = new System.Windows.Forms.ProgressBar();
            this.buttonLOADFILE = new System.Windows.Forms.Button();
            this.buttonSENDFILE = new System.Windows.Forms.Button();
            this.textBoxFILE = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.BTN_CLOSERDWAIT = new System.Windows.Forms.Button();
            this.BTN_READ_RDWAIT = new System.Windows.Forms.Button();
            this.BTN_OPENRDWAIT = new System.Windows.Forms.Button();
            this.groupBox4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonSETTARGET
            // 
            this.buttonSETTARGET.Location = new System.Drawing.Point(513, 50);
            this.buttonSETTARGET.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonSETTARGET.Name = "buttonSETTARGET";
            this.buttonSETTARGET.Size = new System.Drawing.Size(243, 54);
            this.buttonSETTARGET.TabIndex = 62;
            this.buttonSETTARGET.Text = "更新目标卡号";
            this.buttonSETTARGET.UseVisualStyleBackColor = true;
            this.buttonSETTARGET.Click += new System.EventHandler(this.buttonSETTARGET_Click);
            // 
            // textBoxTARGET
            // 
            this.textBoxTARGET.Location = new System.Drawing.Point(294, 62);
            this.textBoxTARGET.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxTARGET.Name = "textBoxTARGET";
            this.textBoxTARGET.Size = new System.Drawing.Size(175, 35);
            this.textBoxTARGET.TabIndex = 61;
            // 
            // buttonASKTARGET
            // 
            this.buttonASKTARGET.Location = new System.Drawing.Point(12, 50);
            this.buttonASKTARGET.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonASKTARGET.Name = "buttonASKTARGET";
            this.buttonASKTARGET.Size = new System.Drawing.Size(245, 54);
            this.buttonASKTARGET.TabIndex = 60;
            this.buttonASKTARGET.Text = "读取目标卡号";
            this.buttonASKTARGET.UseVisualStyleBackColor = true;
            this.buttonASKTARGET.Click += new System.EventHandler(this.buttonASKTARGET_Click);
            // 
            // BTN_READ_DSSBPINDU
            // 
            this.BTN_READ_DSSBPINDU.Location = new System.Drawing.Point(14, 123);
            this.BTN_READ_DSSBPINDU.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_READ_DSSBPINDU.Name = "BTN_READ_DSSBPINDU";
            this.BTN_READ_DSSBPINDU.Size = new System.Drawing.Size(244, 53);
            this.BTN_READ_DSSBPINDU.TabIndex = 145;
            this.BTN_READ_DSSBPINDU.Text = "读取定时上报频度";
            this.BTN_READ_DSSBPINDU.UseVisualStyleBackColor = true;
            this.BTN_READ_DSSBPINDU.Click += new System.EventHandler(this.BTN_READ_DSSBPINDU_Click);
            // 
            // BTN_SETUP_DSSBPINDU
            // 
            this.BTN_SETUP_DSSBPINDU.Location = new System.Drawing.Point(513, 123);
            this.BTN_SETUP_DSSBPINDU.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_SETUP_DSSBPINDU.Name = "BTN_SETUP_DSSBPINDU";
            this.BTN_SETUP_DSSBPINDU.Size = new System.Drawing.Size(243, 50);
            this.BTN_SETUP_DSSBPINDU.TabIndex = 143;
            this.BTN_SETUP_DSSBPINDU.Text = "配置定时上报频度";
            this.BTN_SETUP_DSSBPINDU.UseVisualStyleBackColor = true;
            this.BTN_SETUP_DSSBPINDU.Click += new System.EventHandler(this.BTN_SETUP_DSSBPINDU_Click);
            // 
            // TB_DSSBPINDU
            // 
            this.TB_DSSBPINDU.Location = new System.Drawing.Point(294, 134);
            this.TB_DSSBPINDU.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_DSSBPINDU.Name = "TB_DSSBPINDU";
            this.TB_DSSBPINDU.Size = new System.Drawing.Size(175, 35);
            this.TB_DSSBPINDU.TabIndex = 144;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.button2);
            this.groupBox4.Controls.Add(this.buttonREADTEMP);
            this.groupBox4.Controls.Add(this.textBoxTEMP);
            this.groupBox4.Controls.Add(this.groupBox2);
            this.groupBox4.Controls.Add(this.BTN_SAVEFILE);
            this.groupBox4.Controls.Add(this.BTN_SETUP_CLOSEHOURS);
            this.groupBox4.Controls.Add(this.BTN_READ_CLOSEHOURS);
            this.groupBox4.Controls.Add(this.TB_CLOSEHOURS);
            this.groupBox4.Controls.Add(this.buttonSYSTEMRESTART);
            this.groupBox4.Controls.Add(this.textBoxLOCALIC);
            this.groupBox4.Controls.Add(this.BTN_SETUP_DSSBPINDU);
            this.groupBox4.Controls.Add(this.BTN_READ_DSSBPINDU);
            this.groupBox4.Controls.Add(this.btnICRead);
            this.groupBox4.Controls.Add(this.buttonSETTARGET);
            this.groupBox4.Controls.Add(this.buttonASKTARGET);
            this.groupBox4.Controls.Add(this.textBoxTARGET);
            this.groupBox4.Controls.Add(this.TB_DSSBPINDU);
            this.groupBox4.Location = new System.Drawing.Point(6, 19);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox4.Size = new System.Drawing.Size(1271, 395);
            this.groupBox4.TabIndex = 146;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "指令配置";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(973, 278);
            this.button2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(278, 105);
            this.button2.TabIndex = 216;
            this.button2.Text = "谨慎点击：设备参数初始化";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // buttonREADTEMP
            // 
            this.buttonREADTEMP.Location = new System.Drawing.Point(14, 332);
            this.buttonREADTEMP.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonREADTEMP.Name = "buttonREADTEMP";
            this.buttonREADTEMP.Size = new System.Drawing.Size(243, 51);
            this.buttonREADTEMP.TabIndex = 214;
            this.buttonREADTEMP.Text = "读取电压";
            this.buttonREADTEMP.UseVisualStyleBackColor = true;
            this.buttonREADTEMP.Click += new System.EventHandler(this.buttonREADTEMP_Click);
            // 
            // textBoxTEMP
            // 
            this.textBoxTEMP.Location = new System.Drawing.Point(294, 342);
            this.textBoxTEMP.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxTEMP.Name = "textBoxTEMP";
            this.textBoxTEMP.ReadOnly = true;
            this.textBoxTEMP.Size = new System.Drawing.Size(175, 35);
            this.textBoxTEMP.TabIndex = 215;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.comboBaud);
            this.groupBox2.Controls.Add(this.button5);
            this.groupBox2.Location = new System.Drawing.Point(973, 50);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Size = new System.Drawing.Size(278, 207);
            this.groupBox2.TabIndex = 213;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "配置开发板的RN波特率";
            // 
            // comboBaud
            // 
            this.comboBaud.FormattingEnabled = true;
            this.comboBaud.ItemHeight = 24;
            this.comboBaud.Location = new System.Drawing.Point(53, 73);
            this.comboBaud.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboBaud.Name = "comboBaud";
            this.comboBaud.Size = new System.Drawing.Size(171, 32);
            this.comboBaud.TabIndex = 139;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(53, 139);
            this.button5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(171, 51);
            this.button5.TabIndex = 137;
            this.button5.Text = "更新波特率";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // BTN_SAVEFILE
            // 
            this.BTN_SAVEFILE.Location = new System.Drawing.Point(784, 123);
            this.BTN_SAVEFILE.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_SAVEFILE.Name = "BTN_SAVEFILE";
            this.BTN_SAVEFILE.Size = new System.Drawing.Size(160, 117);
            this.BTN_SAVEFILE.TabIndex = 211;
            this.BTN_SAVEFILE.Text = "保存记录到文件";
            this.BTN_SAVEFILE.UseVisualStyleBackColor = true;
            this.BTN_SAVEFILE.Click += new System.EventHandler(this.BTN_SAVEFILE_Click);
            // 
            // BTN_SETUP_CLOSEHOURS
            // 
            this.BTN_SETUP_CLOSEHOURS.Location = new System.Drawing.Point(513, 259);
            this.BTN_SETUP_CLOSEHOURS.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_SETUP_CLOSEHOURS.Name = "BTN_SETUP_CLOSEHOURS";
            this.BTN_SETUP_CLOSEHOURS.Size = new System.Drawing.Size(243, 50);
            this.BTN_SETUP_CLOSEHOURS.TabIndex = 197;
            this.BTN_SETUP_CLOSEHOURS.Text = "配置关机小时";
            this.BTN_SETUP_CLOSEHOURS.UseVisualStyleBackColor = true;
            this.BTN_SETUP_CLOSEHOURS.Click += new System.EventHandler(this.BTN_SETUP_CLOSEHOURS_Click);
            // 
            // BTN_READ_CLOSEHOURS
            // 
            this.BTN_READ_CLOSEHOURS.Location = new System.Drawing.Point(14, 256);
            this.BTN_READ_CLOSEHOURS.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_READ_CLOSEHOURS.Name = "BTN_READ_CLOSEHOURS";
            this.BTN_READ_CLOSEHOURS.Size = new System.Drawing.Size(244, 53);
            this.BTN_READ_CLOSEHOURS.TabIndex = 199;
            this.BTN_READ_CLOSEHOURS.Text = "读取关机小时";
            this.BTN_READ_CLOSEHOURS.UseVisualStyleBackColor = true;
            this.BTN_READ_CLOSEHOURS.Click += new System.EventHandler(this.BTN_READ_CLOSEHOURS_Click);
            // 
            // TB_CLOSEHOURS
            // 
            this.TB_CLOSEHOURS.Location = new System.Drawing.Point(294, 267);
            this.TB_CLOSEHOURS.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_CLOSEHOURS.Name = "TB_CLOSEHOURS";
            this.TB_CLOSEHOURS.Size = new System.Drawing.Size(175, 35);
            this.TB_CLOSEHOURS.TabIndex = 198;
            // 
            // buttonSYSTEMRESTART
            // 
            this.buttonSYSTEMRESTART.Location = new System.Drawing.Point(784, 50);
            this.buttonSYSTEMRESTART.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonSYSTEMRESTART.Name = "buttonSYSTEMRESTART";
            this.buttonSYSTEMRESTART.Size = new System.Drawing.Size(160, 54);
            this.buttonSYSTEMRESTART.TabIndex = 196;
            this.buttonSYSTEMRESTART.Text = "重启设备";
            this.buttonSYSTEMRESTART.UseVisualStyleBackColor = true;
            this.buttonSYSTEMRESTART.Click += new System.EventHandler(this.buttonSYSTEMRESTART_Click);
            // 
            // textBoxLOCALIC
            // 
            this.textBoxLOCALIC.Location = new System.Drawing.Point(294, 205);
            this.textBoxLOCALIC.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxLOCALIC.Name = "textBoxLOCALIC";
            this.textBoxLOCALIC.ReadOnly = true;
            this.textBoxLOCALIC.Size = new System.Drawing.Size(175, 35);
            this.textBoxLOCALIC.TabIndex = 147;
            // 
            // btnICRead
            // 
            this.btnICRead.Location = new System.Drawing.Point(15, 195);
            this.btnICRead.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnICRead.Name = "btnICRead";
            this.btnICRead.Size = new System.Drawing.Size(243, 51);
            this.btnICRead.TabIndex = 146;
            this.btnICRead.Text = "IC读取";
            this.btnICRead.UseVisualStyleBackColor = true;
            this.btnICRead.Click += new System.EventHandler(this.btnICRead_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1120, 43);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(131, 107);
            this.button1.TabIndex = 212;
            this.button1.Text = "清空";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // RTB_CONTENT
            // 
            this.RTB_CONTENT.Location = new System.Drawing.Point(275, 424);
            this.RTB_CONTENT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.RTB_CONTENT.Name = "RTB_CONTENT";
            this.RTB_CONTENT.ReadOnly = true;
            this.RTB_CONTENT.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical;
            this.RTB_CONTENT.Size = new System.Drawing.Size(1002, 414);
            this.RTB_CONTENT.TabIndex = 147;
            this.RTB_CONTENT.Text = "";
            this.RTB_CONTENT.TextChanged += new System.EventHandler(this.richTextBoxCONTENT_TextChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.labelNUM);
            this.groupBox1.Controls.Add(this.labelFILE);
            this.groupBox1.Controls.Add(this.progressBarFILE);
            this.groupBox1.Controls.Add(this.buttonLOADFILE);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.buttonSENDFILE);
            this.groupBox1.Controls.Add(this.textBoxFILE);
            this.groupBox1.Location = new System.Drawing.Point(6, 840);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(1271, 208);
            this.groupBox1.TabIndex = 148;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "更新固件";
            // 
            // labelNUM
            // 
            this.labelNUM.AutoSize = true;
            this.labelNUM.Location = new System.Drawing.Point(480, 170);
            this.labelNUM.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelNUM.Name = "labelNUM";
            this.labelNUM.Size = new System.Drawing.Size(34, 24);
            this.labelNUM.TabIndex = 135;
            this.labelNUM.Text = "0%";
            // 
            // labelFILE
            // 
            this.labelFILE.AutoSize = true;
            this.labelFILE.Location = new System.Drawing.Point(9, 170);
            this.labelFILE.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelFILE.Name = "labelFILE";
            this.labelFILE.Size = new System.Drawing.Size(370, 24);
            this.labelFILE.TabIndex = 134;
            this.labelFILE.Text = "请先加载固件，然后点击更新固件";
            // 
            // progressBarFILE
            // 
            this.progressBarFILE.ForeColor = System.Drawing.SystemColors.GrayText;
            this.progressBarFILE.Location = new System.Drawing.Point(160, 115);
            this.progressBarFILE.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.progressBarFILE.Name = "progressBarFILE";
            this.progressBarFILE.Size = new System.Drawing.Size(849, 35);
            this.progressBarFILE.Step = 1;
            this.progressBarFILE.TabIndex = 133;
            // 
            // buttonLOADFILE
            // 
            this.buttonLOADFILE.Location = new System.Drawing.Point(9, 54);
            this.buttonLOADFILE.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonLOADFILE.Name = "buttonLOADFILE";
            this.buttonLOADFILE.Size = new System.Drawing.Size(123, 40);
            this.buttonLOADFILE.TabIndex = 130;
            this.buttonLOADFILE.Text = "加载固件";
            this.buttonLOADFILE.UseVisualStyleBackColor = true;
            this.buttonLOADFILE.Click += new System.EventHandler(this.buttonLOADFILE_Click);
            // 
            // buttonSENDFILE
            // 
            this.buttonSENDFILE.Location = new System.Drawing.Point(9, 110);
            this.buttonSENDFILE.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonSENDFILE.Name = "buttonSENDFILE";
            this.buttonSENDFILE.Size = new System.Drawing.Size(123, 40);
            this.buttonSENDFILE.TabIndex = 131;
            this.buttonSENDFILE.Text = "更新固件";
            this.buttonSENDFILE.UseVisualStyleBackColor = true;
            this.buttonSENDFILE.Click += new System.EventHandler(this.buttonSENDFILE_Click);
            // 
            // textBoxFILE
            // 
            this.textBoxFILE.Location = new System.Drawing.Point(160, 54);
            this.textBoxFILE.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxFILE.Name = "textBoxFILE";
            this.textBoxFILE.ReadOnly = true;
            this.textBoxFILE.Size = new System.Drawing.Size(849, 35);
            this.textBoxFILE.TabIndex = 132;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.BTN_CLOSERDWAIT);
            this.groupBox3.Controls.Add(this.BTN_READ_RDWAIT);
            this.groupBox3.Controls.Add(this.BTN_OPENRDWAIT);
            this.groupBox3.Location = new System.Drawing.Point(6, 439);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox3.Size = new System.Drawing.Size(249, 369);
            this.groupBox3.TabIndex = 149;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "RD上报后是否等待短报文指令配置上报频度";
            // 
            // BTN_CLOSERDWAIT
            // 
            this.BTN_CLOSERDWAIT.Location = new System.Drawing.Point(36, 167);
            this.BTN_CLOSERDWAIT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_CLOSERDWAIT.Name = "BTN_CLOSERDWAIT";
            this.BTN_CLOSERDWAIT.Size = new System.Drawing.Size(190, 54);
            this.BTN_CLOSERDWAIT.TabIndex = 148;
            this.BTN_CLOSERDWAIT.Text = "关闭等待";
            this.BTN_CLOSERDWAIT.UseVisualStyleBackColor = true;
            this.BTN_CLOSERDWAIT.Click += new System.EventHandler(this.BTN_CLOSERDWAIT_Click);
            // 
            // BTN_READ_RDWAIT
            // 
            this.BTN_READ_RDWAIT.Location = new System.Drawing.Point(36, 242);
            this.BTN_READ_RDWAIT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_READ_RDWAIT.Name = "BTN_READ_RDWAIT";
            this.BTN_READ_RDWAIT.Size = new System.Drawing.Size(190, 54);
            this.BTN_READ_RDWAIT.TabIndex = 62;
            this.BTN_READ_RDWAIT.Text = "查询状态";
            this.BTN_READ_RDWAIT.UseVisualStyleBackColor = true;
            this.BTN_READ_RDWAIT.Click += new System.EventHandler(this.BTN_READ_RDWAIT_Click);
            // 
            // BTN_OPENRDWAIT
            // 
            this.BTN_OPENRDWAIT.Location = new System.Drawing.Point(36, 88);
            this.BTN_OPENRDWAIT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTN_OPENRDWAIT.Name = "BTN_OPENRDWAIT";
            this.BTN_OPENRDWAIT.Size = new System.Drawing.Size(190, 54);
            this.BTN_OPENRDWAIT.TabIndex = 60;
            this.BTN_OPENRDWAIT.Text = "启动等待";
            this.BTN_OPENRDWAIT.UseVisualStyleBackColor = true;
            this.BTN_OPENRDWAIT.Click += new System.EventHandler(this.BTN_OPENRDWAIT_Click);
            // 
            // FORM_XINBIAO
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1295, 1067);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.RTB_CONTENT);
            this.Controls.Add(this.groupBox4);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FORM_XINBIAO";
            this.Text = "FORM_XINBIAO";
            this.Load += new System.EventHandler(this.FORM_XINBIAO_Load);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonSETTARGET;
        private System.Windows.Forms.TextBox textBoxTARGET;
        private System.Windows.Forms.Button buttonASKTARGET;
        private System.Windows.Forms.Button BTN_READ_DSSBPINDU;
        private System.Windows.Forms.Button BTN_SETUP_DSSBPINDU;
        private System.Windows.Forms.TextBox TB_DSSBPINDU;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.RichTextBox RTB_CONTENT;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label labelNUM;
        private System.Windows.Forms.Label labelFILE;
        private System.Windows.Forms.ProgressBar progressBarFILE;
        private System.Windows.Forms.Button buttonLOADFILE;
        private System.Windows.Forms.Button buttonSENDFILE;
        private System.Windows.Forms.TextBox textBoxFILE;
        private System.Windows.Forms.TextBox textBoxLOCALIC;
        private System.Windows.Forms.Button btnICRead;
        private System.Windows.Forms.Button buttonSYSTEMRESTART;
        private System.Windows.Forms.Button BTN_SAVEFILE;
        private System.Windows.Forms.Button BTN_SETUP_CLOSEHOURS;
        private System.Windows.Forms.Button BTN_READ_CLOSEHOURS;
        private System.Windows.Forms.TextBox TB_CLOSEHOURS;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox comboBaud;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button BTN_READ_RDWAIT;
        private System.Windows.Forms.Button BTN_OPENRDWAIT;
        private System.Windows.Forms.Button BTN_CLOSERDWAIT;
        private System.Windows.Forms.Button buttonREADTEMP;
        private System.Windows.Forms.TextBox textBoxTEMP;
        private System.Windows.Forms.Button button2;
    }
}