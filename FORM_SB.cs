using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IOT
{
    public partial class FORM_SB : Form
    {
        private FORM_TOOL form_new;

        public FORM_SB()
        {
            InitializeComponent();
        }

        // 📥 DataReceived 事件处理（在后台线程触发）
        private void OnDataReceived(object s, SerialDataReceivedEventArgs args)
        {
            SerialCommon.OnDataReceived2(s, args, this);
            SerialCommon.DataProcessHandler = this.DATAPROCESS;
        }

        // 窗口关闭事件（在窗体类中定义）
        private void YourForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 1. 先解绑 DataReceived 事件
            if (Form1.serial != null)
            {
                // 核心：移除事件绑定（与绑定的方法完全匹配）
                Form1.serial.DataReceived -= OnDataReceived;
                SerialCommon.DataProcessHandler = null;
            }
        }
        private void FORM_SB_Load(object sender, EventArgs e)
        {
            // 创建新窗体实例
            form_new = new FORM_TOOL();
            //清空串口缓存
            Form1.serial.DiscardInBuffer();
            Form1.serial.DiscardOutBuffer();
            /*****************************************  串口接收线程    *********************************************/
            // 绑定 DataReceived 事件
            Form1.serial.DataReceived += OnDataReceived;
            this.FormClosed += FORM_FormClosed;
            this.FormClosing += YourForm_FormClosing;

        }

        private void FORM_FormClosed(object sender, FormClosedEventArgs e)
        {
            // 窗体关闭后将窗体实例置空
            form_new = null;
        }

        private void DATAPROCESS(string str)
        {
            try
            {
                //
                if (str.Length != 0)
                {
                    richTextBoxCONTENT.SelectionColor = Color.Red;
                    richTextBoxCONTENT.AppendText(str);//将接收到的指令显示在富文本框上面
                    richTextBoxCONTENT.SelectionColor = Color.Black;
                }
                //
                //字符串分割 
                string[] strArray = str.Split('\r', ',', '*', ':');//字符串分割
                //
                //目标卡号           
                if (strArray[0] == "SEND TO")//说明接收到的是正确的指令
                {
                    //解析指令
                    TB_TARGET1.Clear();//先清空富文本
                    TB_TARGET1.AppendText(strArray[1]);
                }
                //目标卡号           
                else if (strArray[0] == "SEND TO2")//说明接收到的是正确的指令
                {
                    //解析指令
                    TB_TARGET2.Clear();//先清空富文本
                    TB_TARGET2.AppendText(strArray[1]);
                }
                //读取和解析温度           
                else if (strArray[0] == "DSSBPINDU")//说明接收到的是正确的指令
                {
                    //解析指令
                    TB_DSSBPINDU.Clear();//先清空富文本1
                    TB_DSSBPINDU.AppendText(strArray[1]);
                }

            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            richTextBoxCONTENT.Clear();
        }

        private void richTextBox5_TextChanged(object sender, EventArgs e)
        {
            richTextBoxCONTENT.SelectionStart = richTextBoxCONTENT.TextLength;
            richTextBoxCONTENT.ScrollToCaret();
        }

        private void buttonASKTARGET_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+SENDTO?\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                richTextBoxCONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void buttonSETTARGET_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+SENDTO=" + TB_TARGET1.Text + "=\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                richTextBoxCONTENT.AppendText(str + "\r\n");//将发送的指令显示的富文本框4上面                             
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_READ_DSSBPINDU_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+DSSBPINDU?\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                richTextBoxCONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_SETUP_DSSBPINDU_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+DSSBPINDU=" + TB_DSSBPINDU.Text + "=\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                richTextBoxCONTENT.AppendText(str + "\r\n");//将发送的指令显示的富文本框4上面                             
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_READ_SENDTO2_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+SENDTO2?\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                richTextBoxCONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_SETUP_SENDTO2_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+SENDTO2=" + TB_TARGET2.Text + "=\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                richTextBoxCONTENT.AppendText(str + "\r\n");//将发送的指令显示的富文本框4上面                             
            }
            else MessageBox.Show("请先连接串口");
        }
    }
}
