using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace IOT
{
    public partial class FORM_TQ : Form
    {

        private FORM_TQ form_new;
        int CSendtimes = 0, WAITSECONDS = 60;

        public FORM_TQ()
        {
            InitializeComponent();
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnICRead_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str1 = "AT+CGSN?\r\n";
                //发送串口指令,显示的富文本框4上面    
                Form1.serial.Write(str1);
                richTextBox3.AppendText(DateTime.Now.ToString() + "  " + str1);
            }
            else MessageBox.Show("请先连接串口");
        }

        private void btnSNR_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str1 = "AT+CESQ?\r\n";
                //发送串口指令,显示的富文本框4上面    
                Form1.serial.Write(str1);
                richTextBox3.AppendText(DateTime.Now.ToString() + "  " + str1);
            }
            else MessageBox.Show("请先连接串口");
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
        private void FORM_TQ_Load(object sender, EventArgs e)
        {
            // 创建新窗体实例
            form_new = new FORM_TQ();
            Form1.serial.DiscardInBuffer();
            Form1.serial.DiscardOutBuffer();
            /*****************************************  串口接收线程    *********************************************/
            // 绑定 DataReceived 事件
            Form1.serial.DataReceived += OnDataReceived;
            //配置窗体关闭事件
            this.FormClosed += FORM_FormClosed;
            this.FormClosing += YourForm_FormClosing;
            /***********************************************************************************/
            RTB_CONTENT.Text = "123456789012345678901234567890abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ!@#$%^&*()_+,./;'[]";
            /***********************************************************************************/
            RTB_ASK.Text = "卫星信号质量\r\n" +
                "-128 表示完全没信号，0格\r\n" +
                "小于-10 表示信号很差，1格\r\n" +
                "-10~-6 表示信号一般，2格\r\n" +
                "-5~0 表示信号较好，3格\r\n" +
                "大于0 表示信号非常好，4格\r\n"+
                "环境噪声信号信号强度\r\n" +
                "大于-90 表明噪声大，通讯效果不佳；\r\n"+
                "小于-95 表明噪声弱，通讯效果较好。\r\n";
            /***********************************************************************************/
            RTB_CMMQ.Text = "发送数据后，先保存到存储区。存储区待发数据会在卫星过顶时自动发送给卫星";
        }

        private void FORM_FormClosed(object sender, FormClosedEventArgs e)
        {
            timer3.Enabled = false;
            // 窗体关闭后将窗体实例置空
            form_new = null;
        }

        private void DATAPROCESS(string str1)
        {
            try
            {
                //字符串分割 
                string[] strArray = str1.Split(':', '=', ',');
                //
                //读取和解析卡号           
                if (str1.IndexOf("+CGSN") != -1)//说明接收到的是正确的指令
                {
                    //
                    richTextBox3.AppendText(DateTime.Now.ToString() + "  " + str1);
                    //解析指令
                    RTB_CARD.Clear();//先清空富文本
                    RTB_CARD.AppendText(strArray[1]);
                }
                //
                else if (str1.IndexOf("+CESQ") != -1)
                {
                    //
                    richTextBox3.AppendText(DateTime.Now.ToString() + "  " + str1);
                    //
                    int iot_csq = Convert.ToInt16(strArray[1]);
                    if (iot_csq == -128)
                        PB_CESQ.Value = 0;
                    else if (iot_csq <= -10)
                        PB_CESQ.Value = 1;
                    else if (iot_csq <= -6)
                        PB_CESQ.Value = 2;
                    else if (iot_csq <= 0)
                        PB_CESQ.Value = 3;
                    else
                        PB_CESQ.Value = 4;
                }
                else if (str1.IndexOf("+CSQ") != -1)
                {
                    //
                    richTextBox3.AppendText(DateTime.Now.ToString() + "  " + str1);
                    //
                    int iot_csq = Convert.ToInt16(strArray[1]);
                    iot_csq = -iot_csq;
                    PB_CSQ.Value = iot_csq;
                }
                //
                else if (str1.IndexOf("+FrameNo") != -1)
                {
                    //
                    richTextBox3.AppendText(DateTime.Now.ToString() + "  " + str1);
                }
                //
                else if (str1.IndexOf("+CCLR") != -1)
                {
                    //
                    richTextBox3.AppendText(DateTime.Now.ToString() + "  " + str1);
                }
                //
                else if (str1.IndexOf("+CMMQ") != -1)
                {
                    string digits = new string(strArray[1].Where(char.IsDigit).ToArray());
                    int iot_CMMQ = Convert.ToInt16(digits);
                    label1.Text = iot_CMMQ.ToString();
                    richTextBox3.AppendText(DateTime.Now.ToString() + "  " + str1);
                }
                //
                else if (str1.IndexOf("OK") != -1)
                    ;
            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox3.Clear();
            CSendtimes = 0;
            TB_SENDTIMES.Text = Convert.ToString(CSendtimes);
        }

        private void BTN_SINGLESEND_Click(object sender, EventArgs e)
        {
            //
            richTextBox3.AppendText("软件将发送一次数据\r\n");
            //读取文本框中的字符串，合并成要发送的内容
            string str = RTB_CONTENT.Text;
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(str);//ASCII编码是一个字节，汉字是两个字节

            //代码编码
            string strfinal = "";
            foreach (var item in byteArray)
            {
                string strtemp = Convert.ToString(item, 16).ToUpper();
                if (strtemp.Length == 1)//如果这个字节只有低四位，就把高四位补0
                    strtemp = "0" + strtemp;
                strfinal = strfinal + strtemp;
            }
            //
            if (Form1.serial.IsOpen)
            {
                string str_send = "AT+SEND=" + byteArray.Length.ToString() + "," + strfinal + "\r\n";
                Form1.serial.Write(str_send);
                //
                richTextBox3.AppendText(DateTime.Now.ToString() + "  " + str_send);
            }
            else MessageBox.Show("请先连接串口");
            //
            CSendtimes++;
            TB_SENDTIMES.Text = Convert.ToString(CSendtimes);

        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            //读取文本框中的字符串，合并成要发送的内容
            string str = RTB_CONTENT.Text;
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(str);//ASCII编码是一个字节，汉字是两个字节

            //代码编码
            string strfinal = "";
            foreach (var item in byteArray)
            {
                string strtemp = Convert.ToString(item, 16).ToUpper();
                if (strtemp.Length == 1)//如果这个字节只有低四位，就把高四位补0
                    strtemp = "0" + strtemp;
                strfinal = strfinal + strtemp;
            }
            //
            if (Form1.serial.IsOpen)
            {
                string str_send = "AT+SEND=" + byteArray.Length.ToString() + "," + strfinal + "\r\n";
                Form1.serial.Write(str_send);
                //
                richTextBox3.AppendText(DateTime.Now.ToString() + "  " + str_send);
            }
            else MessageBox.Show("请先连接串口");
            //
            CSendtimes++;
            TB_SENDTIMES.Text = Convert.ToString(CSendtimes);

        }

        private void richTextBox3_TextChanged(object sender, EventArgs e)
        {
            richTextBox3.SelectionStart = richTextBox3.TextLength;
            richTextBox3.ScrollToCaret();
        }

        private void BTN_SAVEFILE_Click(object sender, EventArgs e)
        {
            // 创建保存文件对话框
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                // 设置对话框属性
                saveFileDialog.Filter = "文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*";
                saveFileDialog.Title = "保存文本文件";
                saveFileDialog.DefaultExt = "txt";
                saveFileDialog.AddExtension = true;
                saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                // 显示对话框并获取用户选择
                DialogResult result = saveFileDialog.ShowDialog();

                if (result == DialogResult.OK)
                {
                    try
                    {
                        //
                        string textToSave = richTextBox3.Text;

                        // 写入文件
                        File.WriteAllText(saveFileDialog.FileName, textToSave);
                        Console.WriteLine($"文件已成功保存到：{saveFileDialog.FileName}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"保存文件时出错：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    Console.WriteLine("操作已取消");
                }
            }
        }

        private void RTB_CONTENT_TextChanged(object sender, EventArgs e)
        {
            string str = RTB_CONTENT.Text;
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(str);
            int fontsize = byteArray.Length;
            LABEL_FONTSIZE.Text = fontsize.ToString();
        }

        private void BTN_CCLR_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str1 = "AT+CCLR\r\n";
                Form1.serial.Write(str1);
                richTextBox3.AppendText(DateTime.Now.ToString() + "  " + str1);
            }
            else MessageBox.Show("请先连接串口");
        }

        private async void BTN_CMMQ_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str1 = "AT+CMMQ?\r\n";
                Form1.serial.Write(str1);
                richTextBox3.AppendText(DateTime.Now.ToString() + "  " + str1);

                await Task.Delay(1000);
                str1 = "AT+CMMQ\r\n";
                Form1.serial.Write(str1);
                richTextBox3.AppendText(DateTime.Now.ToString() + "  " + str1);
            }
            else MessageBox.Show("请先连接串口");
        }

        private void LABEL_FONTSIZE_Click(object sender, EventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str1 = "AT+CSQ?\r\n";
                //发送串口指令,显示的富文本框4上面    
                Form1.serial.Write(str1);
                richTextBox3.AppendText(DateTime.Now.ToString() + "  " + str1);
            }
            else MessageBox.Show("请先连接串口");
        }

        private void PB_CESQ_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TB_SENDTIMES_TextChanged(object sender, EventArgs e)
        {

        }

        private void BTN_SSEND_Click(object sender, EventArgs e)
        {
            //
            richTextBox3.AppendText("软件将会自动每隔60秒发送一次数据\r\n");
            //读取文本框中的字符串，合并成要发送的内容
            string str = RTB_CONTENT.Text;
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(str);//ASCII编码是一个字节，汉字是两个字节

            //代码编码
            string strfinal = "";
            foreach (var item in byteArray)
            {
                string strtemp = Convert.ToString(item, 16).ToUpper();
                if (strtemp.Length == 1)//如果这个字节只有低四位，就把高四位补0
                    strtemp = "0" + strtemp;
                strfinal = strfinal + strtemp;
            }
            //
            if (Form1.serial.IsOpen)
            {
                string str_send = "AT+SEND=" + byteArray.Length.ToString() + "," + strfinal + "\r\n";
                Form1.serial.Write(str_send);
                //
                richTextBox3.AppendText(DateTime.Now.ToString() + "  " + str_send);
            }
            else MessageBox.Show("请先连接串口");
            //
            CSendtimes++;
            TB_SENDTIMES.Text = Convert.ToString(CSendtimes);

            //
            WAITSECONDS = 60;
            //
            timer3.Enabled = true;
        }
    }
}
