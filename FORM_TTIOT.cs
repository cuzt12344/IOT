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
    public partial class FORM_TTIOT : Form
    {
        private FORM_TTIOT form_new;
        int CARD_PINDU = 60, CSendtimes=0, timeCount=0;

        public static async System.Threading.Tasks.Task mydelay(int mm)
        {
            if (mm <= 0) return;
            await System.Threading.Tasks.Task.Delay(mm);
        }

        public FORM_TTIOT()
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


        private void FORM_TTIOT_Load(object sender, EventArgs e)
        {
            // 创建新窗体实例
            form_new = new FORM_TTIOT();
            //清空串口缓存
            Form1.serial.DiscardInBuffer();
            Form1.serial.DiscardOutBuffer();
            /*****************************************  串口接收线程    *********************************************/
            // 绑定 DataReceived 事件
            Form1.serial.DataReceived += OnDataReceived;

            this.FormClosed += FORM_FormClosed;
            this.FormClosing += YourForm_FormClosing;
            //
            RTB_CONTENT.Text = "hello,tt";
        }

        private void FORM_FormClosed(object sender, FormClosedEventArgs e)
        {
            timer3.Enabled = false;
            // 窗体关闭后将窗体实例置空
            form_new = null;
        }

        private void btnICRead_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str1 = "AT+CARD\r\n";
                //发送串口指令,显示的富文本框4上面    
                Form1.serial.Write(str1);
                richTextBox3.AppendText(str1);
            }
            else MessageBox.Show("请先连接串口");
        }

        private void btnSNR_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str1 = "AT+SIGNAL\r\n";
                //发送指令,显示的富文本框4上面
                Form1.serial.Write(str1);
                richTextBox3.AppendText(str1);

            }
            else MessageBox.Show("请先连接串口");
        }

        private async void BTN_SINGLESEND_Click(object sender, EventArgs e)
        {
            /*        */
            if (RTB_CONTENT.Text == "")
                MessageBox.Show("请先输入发送内容");
            else
            {
                if (Form1.serial.IsOpen)
                {
                    //关闭按钮功能
                    BTN_SINGLESEND.Enabled = false;
                    //发送指令,显示的富文本框4上面
                    string str1 = RTB_CONTENT.Text;
                    Form1.serial.Write(str1);
                    richTextBox3.AppendText("启动通信，发送内容：" + str1 + "\r\n");
                    await mydelay(1000);
                    //使能按钮功能
                    BTN_SINGLESEND.Enabled = true;

                }
                else
                    MessageBox.Show("请先连接串口");
            }
        }

        private void BTN_SEND_Click(object sender, EventArgs e)
        {
            /*  如果按钮显示连续通信      */
            if (BTN_SEND.Text == "连续通信")
            {
                if (RTB_CONTENT.Text == "")
                    MessageBox.Show("请先输入发送内容");
                else
                {
                    if (Form1.serial.IsOpen)
                    {
                        //将定位按键的文本改成定位中
                        BTN_SEND.Text = "通信中";
                        //
                        timeCount = CARD_PINDU;
                        //使能定时器
                        timer3.Enabled = true;
                        //发送指令,显示的富文本框4上面
                        string str1 = RTB_CONTENT.Text;
                        Form1.serial.Write(str1);
                        richTextBox3.AppendText("启动通信，发送内容：" + str1 + "\r\n");

                    }
                    else
                        MessageBox.Show("请先连接串口");
                }
            }
            /*  如果按钮显示通信中      */
            else
            {
                //将定位按键的文本改成定位中
                BTN_SEND.Text = "连续通信";

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox3.Clear();
            CSendtimes = 0;
            textBoxCSendtimes.Text = Convert.ToString(CSendtimes);
        }

        private void richTextBox3_TextChanged(object sender, EventArgs e)
        {
            richTextBox3.SelectionStart = richTextBox3.TextLength;
            richTextBox3.ScrollToCaret();
        }

        private void RTB_CONTENT_TextChanged(object sender, EventArgs e)
        {
            string str = RTB_CONTENT.Text;
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(str);
            int fontsize = byteArray.Length;
            LB_COUNT.Text = fontsize.ToString();
        }

        private void buttonREADBD2_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+BD/GPS\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                richTextBox3.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void buttonREADTIME_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+UTCTIME\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                richTextBox3.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private async void timer3_Tick(object sender, EventArgs e)
        {
            //如果用户关闭申请，就在归零后停止
            if (timeCount == 0 && (BTN_SEND.Text == "连续通信"))
                timer3.Enabled = false;
            //用户点击了申请
            else
            {

                //自减
                if (timeCount <= 0)
                    timeCount = CARD_PINDU;
                else
                {
                    timeCount--;
                    if (timeCount <= 0)
                        timeCount = 0;
                }
                //
                labelICTime.Text = Convert.ToString(timeCount);
                //如果用户点击了连续通信，就在归零后重新申请
                if (timeCount == 0 && (BTN_SEND.Text == "通信中"))
                {
                    //发送指令,显示的富文本框4上面
                    string str1 = "AT+ULDATA?\r\n";
                    Form1.serial.Write(str1);
                    richTextBox3.AppendText(str1);
                    await mydelay(1000);
                    //发送指令,显示的富文本框4上面
                    str1 = "AT+ULDATA=10003,\"BASE64\",\"" + RTB_CONTENT.Text + "\"\r\n";
                    Form1.serial.Write(str1);
                    richTextBox3.AppendText(str1);
                    await mydelay(1000);
                }
            }
        }

        private void DATAPROCESS(string str1)
        {
            try
            {
                string str2 = "";
                //
                richTextBox3.AppendText(str1);
                //字符串分割 
                string[] strArray = str1.Split(':', '=', ',');
                //
                if (str1.IndexOf("SEND ONE MESSAGE") != -1)
                {
                    //显示的富文本框4上面
                    str2 = "发送成功\r\n";
                    richTextBox3.AppendText(str2);
                    //
                    CSendtimes++;
                    textBoxCSendtimes.Text = Convert.ToString(CSendtimes);
                }
                //读取和解析卡号           
                else if (strArray[0] == "CARD")//说明接收到的是正确的指令
                {
                    //解析指令
                    RTB_CARD.Clear();//先清空富文本
                    RTB_CARD.AppendText(strArray[1]);
                }
                //
                else if (strArray[0] == "CSQ")
                {
                    int iot_csq = Convert.ToInt16(strArray[1]);
                    if (iot_csq >= -115)
                        PB_CSQ.Value = 4;
                    else if (iot_csq >= -120)
                        PB_CSQ.Value = 3;
                    else if (iot_csq >= -125)
                        PB_CSQ.Value = 2;
                    else
                        PB_CSQ.Value = 1;
                }
                //读取和解析经纬度          
                else if (strArray[0] == "BD/GPS")//说明接收到的是正确的指令
                {
                    //解析指令
                    textBoxBD2.Clear();//先清空富文本1
                    textBoxBD2.AppendText(strArray[1] + ',' + strArray[2] + "  " + strArray[3] + ',' + strArray[4]);
                }
                //读取和解析时间           
                else if (strArray[0] == "UTC TIME")//说明接收到的是正确的指令
                {
                    //解析指令
                    textBoxTIME.Clear();//先清空富文本1
                    textBoxTIME.AppendText("时分秒" + strArray[1] + "  " + "日月年" + strArray[2]);
                }

            }
            catch { }
        }

    }
}
