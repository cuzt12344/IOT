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
    public partial class FORM_TOOL : Form
    {
        private FORM_TOOL form_new;

        public FORM_TOOL()
        {
            InitializeComponent();
        }

        public static async System.Threading.Tasks.Task mydelay(int mm)
        {
            if (mm <= 0) return;
            await System.Threading.Tasks.Task.Delay(mm);
        }

        private void DATAPROCESS(string str)
        {
            try
            {
                //
                richTextBox5.AppendText(str);
                //字符串分割 
                string[] strArray = str.Split('\r', ',', '*', ':');//字符串分割

                //
                if (strArray[0] == "$RDBBMODE")
                {
                    //
                    richTextBox5.AppendText(str);
                    //
                    if (strArray[1] == "3")
                        richTextBox5.AppendText("操作类型：返回" + "\n");
                    //
                    if (strArray[2] == "0")
                        richTextBox5.AppendText("工作模式：对天实用" + "\n");
                    //
                    if (strArray[3] == "0")
                        richTextBox5.AppendText("指挥功能：关闭" + "\n");
                    else if (strArray[3] == "1")
                        richTextBox5.AppendText("指挥功能：开启" + "\n");
                    //
                    if (strArray[4] == "0")
                        richTextBox5.AppendText("入站速率：自适应.已经配置成功!!!" + "\n");
                    else if (strArray[4] == "1")
                        richTextBox5.AppendText("入站速率：以最大速率入站" + "\n");
                    //
                    if (strArray[5] == "0")
                        richTextBox5.AppendText("捕获并行度：8并行度" + "\n");
                    //
                    richTextBox5.AppendText("捕获空闲时间：" + strArray[6] + "s\n");

                }
                //读取和解析温度           
                else if (strArray[0] == "TEMP is")//说明接收到的是正确的指令
                {
                    //解析指令
                    //textBoxTEMP.Clear();//先清空富文本1
                    //textBoxTEMP.AppendText(strArray[1]);
                }
                //读取和解析低温加热温度           
                else if (strArray[0] == "TEMPLOW is")//说明接收到的是正确的指令
                {
                    //解析指令
                    TB_TEMPLOW.Clear();//先清空富文本1
                    TB_TEMPLOW.AppendText(strArray[1]);
                }
            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox5.Clear();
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

        private void FORM_TOOL_Load(object sender, EventArgs e)
        {
            // 创建新窗体实例
            form_new = new FORM_TOOL();
            //清空串口缓存
            Form1.serial.DiscardInBuffer();
            Form1.serial.DiscardOutBuffer();
            /*****************************************  串口接收线程    *********************************************/
            // 绑定 DataReceived 事件
            Form1.serial.DataReceived += OnDataReceived;
            //先清空列表框,装入波特率
            comboBaud.Items.Clear();
            string[] baudArray = { "115200", "9600", "19200" };
            foreach (var item in baudArray)
                comboBaud.Items.Add(item);
            /*  初始化时，波特率默认115200  */
            comboBaud.SelectedIndex = 0;
            this.FormClosed += FORM_FormClosed;
            this.FormClosing += YourForm_FormClosing;
        }

        private void FORM_FormClosed(object sender, FormClosedEventArgs e)
        {
            // 窗体关闭后将窗体实例置空
            form_new = null;
        }

        private void richTextBox5_TextChanged(object sender, EventArgs e)
        {
            richTextBox5.SelectionStart = richTextBox5.TextLength;
            richTextBox5.ScrollToCaret();
        }

        private void BTN_BBMODE_Click(object sender, EventArgs e)
        {
            string strtemp;

            if (Form1.serial.IsOpen)
            {
                //
                //BTN_BBMODE.Enabled = false;
                //发送串口指令
               // strtemp = "$RDBBMODE,1,0,1,0,1,15\r\n";
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面
                //await mydelay(1000); /* 休眠一下，等待串口回传 */

                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,16,2,6,6,6\r\n";//打开RMC语句
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */
                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,15,2,6,6,6\r\n";//关闭VTG语句
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */
                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,14,2,6,6,6\r\n";//关闭GGA语句
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */
                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,13,2,6,6,6\r\n";//关闭GSA语句
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */
                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,12,2,6,6,6\r\n";//关闭GSV语句
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */
                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,11,2,6,6,6\r\n";//关闭GLL语句
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */
                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,10,2,6,6,6\r\n";//关闭ZDA语句
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */
                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,9,2,6,6,6\r\n";//关闭GST语句
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */
                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,8,2,6,6,6\r\n";//关闭TXT语句
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */
                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,7,2,6,6,6\r\n";//保存配置
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */
                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,6,2,6,6,6\r\n";//保存配置
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */
                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,5,2,6,6,6\r\n";//保存配置
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */
                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,4,2,6,6,6\r\n";//保存配置
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */
                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,3,2,6,6,6\r\n";//保存配置
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */
                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,2,2,6,6,6\r\n";//保存配置
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */
                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,1,2,6,6,6\r\n";//保存配置
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */
                ////发送串口指令
                //strtemp = "$RFTXPWR,1,1,-5,4,0,2,6,6,6\r\n";//保存配置
                //Form1.serial.Write(strtemp);
                //richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                //await mydelay(1000); /* 休眠一下，等待串口回传 */

                //
                //BTN_BBMODE.Enabled = true;
            }
            else MessageBox.Show("请先连接串口");
        }

        //private void button2_Click(object sender, EventArgs e)
        //{
        //    string strtemp;
        //    if (Form1.serial.IsOpen)
        //    {
        //        //
        //        BTN_SETUP_BD3M_2W.Enabled = false;
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,16,2,6,3,2\r\n";//打开RMC语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,15,2,6,3,2\r\n";//关闭VTG语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,14,2,6,3,2\r\n";//关闭GGA语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,13,2,6,3,2\r\n";//关闭GSA语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,12,2,6,3,2\r\n";//关闭GSV语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,11,2,6,3,2\r\n";//关闭GLL语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,10,2,6,3,2\r\n";//关闭ZDA语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,9,2,6,3,2\r\n";//关闭GST语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,8,2,6,3,2\r\n";//关闭TXT语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,7,2,6,3,2\r\n";//保存配置
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,6,2,6,3,2\r\n";//保存配置
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,5,2,6,3,2\r\n";//保存配置
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,4,2,6,3,2\r\n";//保存配置
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,3,2,6,3,2\r\n";//保存配置
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,2,2,6,3,2\r\n";//保存配置
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,1,2,6,3,2\r\n";//保存配置
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,0,2,6,3,2\r\n";//保存配置
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //
        //        BTN_SETUP_BD3M_2W.Enabled = true;
        //    }
        //    else MessageBox.Show("请先连接串口");
        //}

        //private void button3_Click(object sender, EventArgs e)
        //{
        //    string strtemp;
        //    if (Form1.serial.IsOpen)
        //    {
        //        //
        //        BTN_SETUP_BD3M_3W.Enabled = false;
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,16,2,6,4,4\r\n";//打开RMC语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,15,2,6,4,4\r\n";//关闭VTG语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,14,2,6,4,4\r\n";//关闭GGA语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,13,2,6,4,4\r\n";//关闭GSA语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,12,2,6,4,4\r\n";//关闭GSV语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,11,2,6,4,4\r\n";//关闭GLL语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,10,2,6,4,4\r\n";//关闭ZDA语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,9,2,6,4,4\r\n";//关闭GST语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,8,2,6,4,4\r\n";//关闭TXT语句
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,7,2,6,4,4\r\n";//保存配置
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,6,2,6,4,4\r\n";//保存配置
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,5,2,6,4,4\r\n";//保存配置
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,4,2,6,4,4\r\n";//保存配置
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,3,2,6,4,4\r\n";//保存配置
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,2,2,6,4,4\r\n";//保存配置
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,1,2,6,4,4\r\n";//保存配置
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,0,2,6,4,4\r\n";//保存配置
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //
        //        BTN_SETUP_BD3M_3W.Enabled = true;
        //    }
        //    else MessageBox.Show("请先连接串口");
        //}

        private void BTN_CAL_YIHUO_Click(object sender, EventArgs e)
        {
            string strfinal = RTB_CAL_CONTENT.Text;

            //计算异或校验字节
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(strfinal);//ASCII编码是一个字节，汉字是两个字节
            int yihuo = 0;
            foreach (var item in byteArray)
            {
                int byt = (int)item;
                yihuo = yihuo ^ byt;
            }
            //
            string strtemp2 = Convert.ToString(yihuo, 16).ToUpper();
            if (strtemp2.Length == 1)
                strtemp2 = "0" + strtemp2;

            RTB_YIHUO.Text = strtemp2;
        }

        private void BTN_QUERY_TXPWR_Click(object sender, EventArgs e)
        {
            string str = "$RFTXPWR\r\n";
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                Form1.serial.Write(str);
                richTextBox5.AppendText(str);//将发送的指令显示的富文本框4上面                            
            }
            else MessageBox.Show("请先连接串口");
        }

        private void button12_Click(object sender, EventArgs e)
        {
            /* 关闭MCH语句 */
            string str1 = "$CCRMO,MCH,1,0*3B\r\n";
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面                            
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_CLOSE_SNR_Click(object sender, EventArgs e)
        {
            /* 关闭MCH语句 */
            string str1 = "$CCRMO,PWI,2,0*30\r\n";
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面                            
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_TESTRTC_Click(object sender, EventArgs e)
        {
            string str = "AT+TESTRTC\r\n";
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                Form1.serial.Write(str);
                richTextBox5.AppendText(str);//将发送的指令显示的富文本框4上面                            
            }
            else MessageBox.Show("请先连接串口");
        }

        //private void BTN_SETUP_BD3M_Click(object sender, EventArgs e)
        //{
        //    string strtemp;
        //    if (Form1.serial.IsOpen)
        //    {
        //        //
        //        BTN_SETUP_BD3M.Enabled = false;
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,16,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,15,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,14,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,13,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,12,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,11,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,10,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,9,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,8,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,7,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,6,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,5,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,4,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,3,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,2,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,1,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //发送串口指令
        //        strtemp = "$RFTXPWR,1,1,-5,4,0,2,6,8,0\r\n";//3W
        //        Form1.serial.Write(strtemp);
        //        richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
        //        await mydelay(1000); /* 休眠一下，等待串口回传 */
        //        //
        //        BTN_SETUP_BD3M.Enabled = true;
        //    }
        //    else MessageBox.Show("请先连接串口");
        //}

        private async void button2_Click_1(object sender, EventArgs e)
        {
            string strtemp;
            if (Form1.serial.IsOpen)
            {
                //
                button2.Enabled = false;
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,16,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,15,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,14,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,13,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,12,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,11,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,10,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,9,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,8,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,7,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,6,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,5,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,4,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,3,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,2,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,1,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,0,2,6,11,2\r\n";
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //
                button2.Enabled = true;
            }
            else MessageBox.Show("请先连接串口");
        }

        private async void button3_Click_1(object sender, EventArgs e)
        {
            string strtemp;
            if (Form1.serial.IsOpen)
            {
                //
                BTN_SETUP_BD3M_5W.Enabled = false;
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,16,2,6,6,6\r\n";//打开RMC语句
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,15,2,6,6,6\r\n";//关闭VTG语句
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,14,2,6,6,6\r\n";//关闭GGA语句
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,13,2,6,6,6\r\n";//关闭GSA语句
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,12,2,6,6,6\r\n";//关闭GSV语句
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,11,2,6,6,6\r\n";//关闭GLL语句
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,10,2,6,6,6\r\n";//关闭ZDA语句
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,9,2,6,6,6\r\n";//关闭GST语句
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,8,2,6,6,6\r\n";//关闭TXT语句
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,7,2,6,6,6\r\n";//保存配置
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,6,2,6,6,6\r\n";//保存配置
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,5,2,6,6,6\r\n";//保存配置
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,4,2,6,6,6\r\n";//保存配置
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,3,2,6,6,6\r\n";//保存配置
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,2,2,6,6,6\r\n";//保存配置
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,1,2,6,6,6\r\n";//保存配置
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$RFTXPWR,1,1,-5,4,0,2,6,6,6\r\n";//保存配置
                Form1.serial.Write(strtemp);
                richTextBox5.AppendText(strtemp);//将发送的指令显示的富文本框4上面                                    
                await mydelay(1000); /* 休眠一下，等待串口回传 */
                //
                BTN_SETUP_BD3M_5W.Enabled = true;
            }
            else MessageBox.Show("请先连接串口");
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void BTN_READTEMPLOW_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+READTEMPLOW\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                richTextBox5.AppendText(str);//将发送的指令显示的富文本框4上面                             
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_SETUPTEMPLOW_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+SETUPTEMPLOW=" + TB_TEMPLOW.Text + "=\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                richTextBox5.AppendText(str + "\r\n");//将发送的指令显示的富文本框4上面                             
            }
            else MessageBox.Show("请先连接串口");
        }

        private void buttonREADTEMP_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+TEMP\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                richTextBox5.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+BAUDRATE=" + comboBaud.SelectedItem.ToString() + "=\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                richTextBox5.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_OPENHEAT_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+OPENHEAT\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                richTextBox5.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_CLOSEHEAT_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+CLOSEHEAT\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                richTextBox5.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_READHEAT_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+READHEAT\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                richTextBox5.AppendText(str);//将发送的指令显示的富文本框4上面                             
            }
            else MessageBox.Show("请先连接串口");
        }

        private void comboBaud_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
