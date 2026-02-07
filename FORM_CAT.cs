using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace IOT
{
    public partial class FORM_CAT : Form
    {
        private FORM_CAT form_new;

        public FORM_CAT()
        {
            InitializeComponent();
        }

        public static async System.Threading.Tasks.Task mydelay(int mm)
        {
            if (mm <= 0) return;
            await System.Threading.Tasks.Task.Delay(mm);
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

        private void FORM_CAT_Load(object sender, EventArgs e)
        {
            // 创建新窗体实例
            form_new = new FORM_CAT();
            //清空串口缓存
            Form1.serial.DiscardInBuffer();
            Form1.serial.DiscardOutBuffer();
            /*****************************************  串口接收线程    *********************************************/
            // 绑定 DataReceived 事件
            Form1.serial.DataReceived += OnDataReceived;
            this.FormClosed += FORM_FormClosed;
            this.FormClosing += YourForm_FormClosing;
            //
            TB_IP.Text = "43.136.170.252";
            TB_PORT.Text = "443";
            TB_CONTENT.Text = "hello,4G";
        }

        private CancellationTokenSource _cts = new CancellationTokenSource();
        private void FORM_FormClosed(object sender, FormClosedEventArgs e)
        {

            SerialCommon.CleanupFormOnClosed(ref _cts, ref form_new);
            // 窗体关闭后将窗体实例置空
            form_new = null;
        }

        private void DATAPROCESS(string str1)
        {
            try
            {
                
                richTextBox5.SelectionColor = Color.Red;
                richTextBox5.AppendText(str1);//将接收到的指令显示在富文本框上面
                richTextBox5.SelectionColor = Color.Black;

                //字符串分割 
                //string[] strArray = str1.Split('\r', ',');//字符串分割
                //卡号        
                if (str1.IndexOf("89860") > 0)
                {
                    string pattern = @"\d+";
                    Match match = Regex.Match(str1, pattern);
                    if (match.Success)
                    {
                        string strtemp = match.Value;
                        TB_IC.Text = strtemp;
                    }
                }
                
                //信号
                else if (str1.IndexOf("CSQ") > 0)
                {
                    string pattern = @"\d+";
                    Match match = Regex.Match(str1, pattern);
                    if (match.Success)
                    {
                        string strtemp = match.Value;
                        //richTextBox5.AppendText(strtemp + "\r\n");//将接收到的指令显示在富文本框5上面
                        int iot_csq = Convert.ToInt32(strtemp);
                        if(iot_csq > 31)
                            iot_csq = 0;
                        PB_CSQ.Value = iot_csq;
                    }
                }
                //
                else if (str1.IndexOf("SEND OK") > 0)
                {
                    richTextBox5.SelectionColor = Color.Red;
                    richTextBox5.AppendText("数据发送成功\r\n");//将接收到的指令显示在富文本框5上面
                    richTextBox5.SelectionColor = Color.Black;
                }
                //
                else if (str1.IndexOf("RDY") > 0)
                {
                    richTextBox5.SelectionColor = Color.Red;
                    richTextBox5.AppendText("4G模块已经上电\r\n");//将接收到的指令显示在富文本框5上面
                    richTextBox5.SelectionColor = Color.Black;
                    
                }
                //
                else if (str1.IndexOf("POWERED DOWN") > 0 || str1.IndexOf("POWERED") > 0)
                {
                    richTextBox5.SelectionColor = Color.Red;
                    richTextBox5.AppendText("4G模块关闭\r\n");//将接收到的指令显示在富文本框5上面
                    richTextBox5.SelectionColor = Color.Black;
                    
                }
                //入网标志
                else if (str1.IndexOf("CREG: 0,1") > 0)
                {
                    richTextBox5.SelectionColor = Color.Red;
                    richTextBox5.AppendText("入网成功\r\n");//将接收到的指令显示在富文本框5上面
                    richTextBox5.SelectionColor = Color.Black;
                    
                }
                //
                else if (str1.IndexOf("CREG: 0,0") > 0 || str1.IndexOf("CREG: 0,3") > 0)
                {
                    richTextBox5.SelectionColor = Color.Red;
                    richTextBox5.AppendText("入网失败\r\n");//将接收到的指令显示在富文本框5上面
                    richTextBox5.SelectionColor = Color.Black;
                    
                }
                //
                


            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox5.Clear();
        }

        private void richTextBox5_TextChanged(object sender, EventArgs e)
        {
            richTextBox5.SelectionStart = richTextBox5.TextLength;
            richTextBox5.ScrollToCaret();
        }

        private void BTN_READIC_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str1 = "AT+QCCID\r\n";
                //发送串口指令
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面   
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_READCSQ_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str1 = "AT+CSQ\r\n";
                //发送串口指令
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面   
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_ATE0_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str1 = "ATE0\r\n";
                //发送串口指令
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面   
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_CREG_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str1 = "AT+CREG?\r\n";
                //发送串口指令
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面   
            }
            else MessageBox.Show("请先连接串口");
        }

        private async void BTN_SEND_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                string str1, str_ip, str_port, str_content;
                str_ip = TB_IP.Text;
                str_port = TB_PORT.Text;
                str_content = TB_CONTENT.Text;
                //
                str1 = "AT+QIDEACT=1\r\n";
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面   
                await mydelay(1000);
                //
                str1 = "AT+QIACT=1\r\n";
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面   
                await mydelay(1000);
                //
                str1 = "AT+QIOPEN=1,0,\"TCP\",\"" + str_ip + "\"," + str_port + ",0,0\r\n";
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面   
                await mydelay(1000);
                //
                str1 = "AT+QISEND=0\r\n";
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面   
                await mydelay(1000);
                //
                byte[] t = new byte[2];
                t[0] = 0X1A;
                t[1] = 0x00;
                str1 = str_content;
                Form1.serial.Write(str1);
                Form1.serial.Write(t,0,1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面   
                await mydelay(1000);
            }
            else MessageBox.Show("请先连接串口");
        }

        private async void BTN_TIME_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                string str1;
                str1 = "AT+QIDEACT=1\r\n";
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面   
                await mydelay(1000);
                //
                str1 = "AT+QIACT=1\r\n";
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面   
                await mydelay(1000);
                //
                str1 = "AT+QNTP=1,\"202.112.10.36\",123\r\n";
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面   
            }
            else MessageBox.Show("请先连接串口");
        }

        private async void BTN_PING_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                string str1;
                str1 = "AT+QIDEACT=1\r\n";
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面   
                await mydelay(1000);
                //
                str1 = "AT+QIACT=1\r\n";
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面   
                await mydelay(1000);
                //
                str1 = "AT+QPING=1,\"www.baidu.com\"\r\n";
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面   
            }
            else MessageBox.Show("请先连接串口");
        }
    }
}
