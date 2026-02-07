namespace IOT
{
    partial class FORM_TC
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
            this.richTextcommunication = new System.Windows.Forms.RichTextBox();
            this.btnCommunication = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.LABEL_FONTSIZE = new System.Windows.Forms.Label();
            this.buttonSETTARGET = new System.Windows.Forms.Button();
            this.textBoxTARGET = new System.Windows.Forms.TextBox();
            this.buttonASKTARGET = new System.Windows.Forms.Button();
            this.richTextBoxCONTENT = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // richTextcommunication
            // 
            this.richTextcommunication.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.richTextcommunication.Location = new System.Drawing.Point(18, 618);
            this.richTextcommunication.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.richTextcommunication.MaxLength = 1000;
            this.richTextcommunication.Name = "richTextcommunication";
            this.richTextcommunication.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical;
            this.richTextcommunication.Size = new System.Drawing.Size(1089, 161);
            this.richTextcommunication.TabIndex = 51;
            this.richTextcommunication.Text = "";
            this.richTextcommunication.TextChanged += new System.EventHandler(this.richTextcommunication_TextChanged);
            // 
            // btnCommunication
            // 
            this.btnCommunication.Location = new System.Drawing.Point(848, 789);
            this.btnCommunication.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCommunication.Name = "btnCommunication";
            this.btnCommunication.Size = new System.Drawing.Size(259, 51);
            this.btnCommunication.TabIndex = 52;
            this.btnCommunication.Text = "透传通信";
            this.btnCommunication.UseVisualStyleBackColor = true;
            this.btnCommunication.Click += new System.EventHandler(this.btnCommunication_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(848, 547);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(259, 54);
            this.button1.TabIndex = 77;
            this.button1.Text = "清空";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // LABEL_FONTSIZE
            // 
            this.LABEL_FONTSIZE.AutoSize = true;
            this.LABEL_FONTSIZE.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LABEL_FONTSIZE.Location = new System.Drawing.Point(501, 798);
            this.LABEL_FONTSIZE.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LABEL_FONTSIZE.Name = "LABEL_FONTSIZE";
            this.LABEL_FONTSIZE.Size = new System.Drawing.Size(100, 29);
            this.LABEL_FONTSIZE.TabIndex = 78;
            this.LABEL_FONTSIZE.Text = "字节数";
            // 
            // buttonSETTARGET
            // 
            this.buttonSETTARGET.Location = new System.Drawing.Point(848, 154);
            this.buttonSETTARGET.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonSETTARGET.Name = "buttonSETTARGET";
            this.buttonSETTARGET.Size = new System.Drawing.Size(259, 51);
            this.buttonSETTARGET.TabIndex = 81;
            this.buttonSETTARGET.Text = "更新目标卡号";
            this.buttonSETTARGET.UseVisualStyleBackColor = true;
            this.buttonSETTARGET.Click += new System.EventHandler(this.buttonSETTARGET_Click);
            // 
            // textBoxTARGET
            // 
            this.textBoxTARGET.Location = new System.Drawing.Point(848, 89);
            this.textBoxTARGET.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxTARGET.Name = "textBoxTARGET";
            this.textBoxTARGET.Size = new System.Drawing.Size(259, 35);
            this.textBoxTARGET.TabIndex = 80;
            // 
            // buttonASKTARGET
            // 
            this.buttonASKTARGET.Location = new System.Drawing.Point(848, 19);
            this.buttonASKTARGET.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonASKTARGET.Name = "buttonASKTARGET";
            this.buttonASKTARGET.Size = new System.Drawing.Size(259, 46);
            this.buttonASKTARGET.TabIndex = 79;
            this.buttonASKTARGET.Text = "读取目标卡号";
            this.buttonASKTARGET.UseVisualStyleBackColor = true;
            this.buttonASKTARGET.Click += new System.EventHandler(this.buttonASKTARGET_Click);
            // 
            // richTextBoxCONTENT
            // 
            this.richTextBoxCONTENT.Location = new System.Drawing.Point(18, 19);
            this.richTextBoxCONTENT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.richTextBoxCONTENT.Name = "richTextBoxCONTENT";
            this.richTextBoxCONTENT.ReadOnly = true;
            this.richTextBoxCONTENT.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical;
            this.richTextBoxCONTENT.Size = new System.Drawing.Size(822, 582);
            this.richTextBoxCONTENT.TabIndex = 76;
            this.richTextBoxCONTENT.Text = "";
            this.richTextBoxCONTENT.TextChanged += new System.EventHandler(this.richTextBox5_TextChanged);
            // 
            // FORM_TC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 862);
            this.ControlBox = false;
            this.Controls.Add(this.buttonSETTARGET);
            this.Controls.Add(this.textBoxTARGET);
            this.Controls.Add(this.buttonASKTARGET);
            this.Controls.Add(this.LABEL_FONTSIZE);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.richTextBoxCONTENT);
            this.Controls.Add(this.btnCommunication);
            this.Controls.Add(this.richTextcommunication);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FORM_TC";
            this.Text = "FORM_TC";
            this.Load += new System.EventHandler(this.FORM_TC_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.RichTextBox richTextcommunication;
        private System.Windows.Forms.Button btnCommunication;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label LABEL_FONTSIZE;
        private System.Windows.Forms.Button buttonSETTARGET;
        private System.Windows.Forms.TextBox textBoxTARGET;
        private System.Windows.Forms.Button buttonASKTARGET;
        private System.Windows.Forms.RichTextBox richTextBoxCONTENT;
    }
}