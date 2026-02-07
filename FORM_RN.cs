using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IOT
{
    public partial class FORM_RN : Form
    {
        public FORM_RN()
        {
            InitializeComponent();
        }

        private FORM_RN form_new;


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
            //int count = GetDataReceivedEventCount();
            //Console.WriteLine($"当前DataReceived绑定数量：{count}"); // 正常应为1
        }
        private void OnDataReceived(object s, SerialDataReceivedEventArgs args)
        {
            SerialCommon.OnDataReceived2(s, args, this);
            SerialCommon.DataProcessHandler = this.DATAPROCESS;
        }

        private void FORM_RN_Load(object sender, EventArgs e)
        {
            // 创建新窗体实例
            form_new = new FORM_RN();
            //清空串口缓存
            Form1.serial.DiscardInBuffer();
            Form1.serial.DiscardOutBuffer();

            //int count = GetDataReceivedEventCount();
            //Console.WriteLine($"当前DataReceived绑定数量：{count}"); // 正常应为1

            /*****************************************  串口接收线程    *********************************************/
            // 绑定 DataReceived 事件
            Form1.serial.DataReceived += OnDataReceived;

            //count = GetDataReceivedEventCount();
            //Console.WriteLine($"当前DataReceived绑定数量：{count}"); // 正常应为1

            //启动定时器4
            this.FormClosed += FORM_FormClosed;
            this.FormClosing += YourForm_FormClosing;
            //先清空列表框,装入波特率
            comboBaud.Items.Clear();
            string[] baudArray = { "115200", "9600"};
            foreach (var item in baudArray)
                comboBaud.Items.Add(item);
            /*  初始化时，波特率默认115200  */
            comboBaud.SelectedIndex = 0;
        }

        /// <summary>
        /// 统计SerialPort.DataReceived绑定的事件数量
        /// </summary>
        /// <returns>绑定的事件处理方法数量</returns>
        private int GetDataReceivedEventCount()
        {
            if (Form1.serial == null)
            {
                return 0; // 串口已释放，无事件
            }

            // 1. 反射获取DataReceived事件的私有字段（适配不同.NET版本的字段名）
            FieldInfo eventField = typeof(SerialPort).GetField("dataReceived", BindingFlags.NonPublic | BindingFlags.Instance)
                                   ?? typeof(SerialPort).GetField("_dataReceived", BindingFlags.NonPublic | BindingFlags.Instance)
                                   ?? typeof(SerialPort).GetField("DataReceived", BindingFlags.NonPublic | BindingFlags.Instance);

            if (eventField == null)
            {
                return 0; // 未找到事件字段（极少情况）
            }

            // 2. 获取委托实例并统计调用列表长度
            MulticastDelegate multicastDel = eventField.GetValue(Form1.serial) as MulticastDelegate;
            return multicastDel?.GetInvocationList().Length ?? 0;
        }

        private void FORM_FormClosed(object sender, FormClosedEventArgs e)
        {
            // 1. 解绑串口事件（关键：切断回调和旧窗体的关联）
             Form1.serial.DataReceived -= OnDataReceived;
            // 窗体关闭后将窗体实例置空
            form_new = null;
        }

        public static async System.Threading.Tasks.Task mydelay(int mm)
        {
            if (mm <= 0) return;
            await System.Threading.Tasks.Task.Delay(mm);
        }

private async void button3_Click(object sender, EventArgs e)
        {
            string strtemp;
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                strtemp = "$CFGMSG,0,0,1;\r\n";//打开RMC语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("打开RMC\r\n");                                
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGMSG,0,1,0;\r\n";//关闭VTG语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("关闭VTG\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGMSG,0,2,0;\r\n";//关闭GGA语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("关闭GGA\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGMSG,0,3,0;\r\n";//关闭GSA语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("关闭GSA\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGMSG,0,4,0;\r\n";//关闭GSV语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("关闭GSV\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGMSG,0,5,0;\r\n";//关闭GLL语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("关闭GLL\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGMSG,0,6,0;\r\n";//关闭ZDA语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("关闭ZDA\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGMSG,0,7,0;\r\n";//关闭GST语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("关闭GST\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGMSG,0,8,0;\r\n";//关闭TXT语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("关闭TXT\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGSAVE,\r\n";//保存配置
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("保存配置\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
            }
            else MessageBox.Show("请先连接串口");
        }

private async void button4_Click(object sender, EventArgs e)
        {
            string strtemp;
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                strtemp = "$CFGMSG,0,0,1;\r\n";//打开RMC语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("打开RMC\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGMSG,0,1,1;\r\n";//打开VTG语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("打开VTG\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGMSG,0,2,1;\r\n";//打开GGA语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("打开GGA\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGMSG,0,3,1;\r\n";//打开GSA语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("打开GSA\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGMSG,0,4,1;\r\n";//打开GSV语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("打开GSV\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGMSG,0,5,1;\r\n";//关闭GLL语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("打开GLL\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGMSG,0,6,1;\r\n";//打开ZDA语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("打开ZDA\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGMSG,0,7,1;\r\n";//打开GST语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("打开GST\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGMSG,0,8,1;\r\n";//打开TXT语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("打开TXT\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
                //发送串口指令
                strtemp = "$CFGSAVE,\r\n";//保存配置
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("保存配置\r\n");
                await mydelay(500); /* 休眠一下，等待串口回传 */
            }
            else MessageBox.Show("请先连接串口");
        }

private async void button10_Click(object sender, EventArgs e)
        {
            int offset = 0, step = 11;
            if (Form1.serial.IsOpen)
            {
                /************************************************   关闭GGA  ******************************************/
                byte[] mybytes0 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X00, 0X00, 0XFA, 0X0F };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes0, offset, step);
                RTB_CONTENT.AppendText("关闭GGA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                
                /************************************************   关闭GLL  ******************************************/
                byte[] mybytes1 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X01, 0X00, 0XFB, 0X11 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes1, offset, step);
                RTB_CONTENT.AppendText("关闭GLL\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GSA  ******************************************/
                byte[] mybytes2 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X02, 0X00, 0XFC, 0X13 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes2, offset, step);
                RTB_CONTENT.AppendText("关闭GSA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GRS  ******************************************/
                byte[] mybytes3 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X03, 0X00, 0XFD, 0X15 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes3, offset, step);
                RTB_CONTENT.AppendText("关闭GRS\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GSV  ******************************************/
                byte[] mybytes4 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X04, 0X00, 0XFE, 0X17 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes4, offset, step);
                RTB_CONTENT.AppendText("关闭GSV\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   打开RMC  ******************************************/
                byte[] mybytes5 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X05, 0X01, 0X00, 0X1A };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes5, offset, step);
                RTB_CONTENT.AppendText("关闭GGA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */

                /************************************************   关闭VTG  ******************************************/
                byte[] mybytes6 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X06, 0X00, 0X00, 0X1B };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes6, offset, step);
                RTB_CONTENT.AppendText("关闭VTG\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭ZDA  ******************************************/
                byte[] mybytes7 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X07, 0X00, 0X01, 0X1D };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes7, offset, step);
                RTB_CONTENT.AppendText("关闭ZDA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GST  ******************************************/
                byte[] mybytes8 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X08, 0X00, 0X02, 0X1F };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes8, offset, step);
                RTB_CONTENT.AppendText("关闭GST\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GNTXT  ******************************************/
                byte[] mybytes9 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X20, 0X00, 0X1A, 0X4F };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes9, offset, step);
                RTB_CONTENT.AppendText("关闭TXT\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   保存配置  ******************************************/
                byte[] mybytes_save = new byte[] { 0XF1, 0XD9, 0X06, 0X09, 0X08, 0X00, 0X00, 0X00, 0X00, 0X00, 0X0F, 0X00, 0X00, 0X00, 0X26, 0X37 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes_save, offset, 16);
                RTB_CONTENT.AppendText("保存配置\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
            }
            else MessageBox.Show("请先连接串口");
        }

private async void button11_Click(object sender, EventArgs e)
        {
            int offset = 0, step = 11;
            if (Form1.serial.IsOpen)
            {
                /************************************************   打开GGA  ******************************************/
                byte[] mybytes0 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X00, 0X01, 0XFB, 0X10 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes0, offset, step);
                RTB_CONTENT.AppendText("打开GGA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   打开GLL  ******************************************/
                byte[] mybytes1 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X01, 0X01, 0XFC, 0X12 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes1, offset, step);
                RTB_CONTENT.AppendText("打开GLL\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   打开GSA  ******************************************/
                byte[] mybytes2 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X02, 0X01, 0XFD, 0X14 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes2, offset, step);
                RTB_CONTENT.AppendText("打开GSA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   打开GSV  ******************************************/
                byte[] mybytes3 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X03, 0X01, 0XFE, 0X16 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes3, offset, step);
                RTB_CONTENT.AppendText("打开GSV\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************     ******************************************/
                byte[] mybytes4 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X04, 0X01, 0XFF, 0X18 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes4, offset, step);
                RTB_CONTENT.AppendText("打开GRS\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   打开RMC  ******************************************/
                byte[] mybytes5 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X05, 0X01, 0X00, 0X1A };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes5, offset, step);
                RTB_CONTENT.AppendText("打开RMC\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   打开VTG  ******************************************/
                byte[] mybytes6 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X06, 0X01, 0X01, 0X1C };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes6, offset, step);
                RTB_CONTENT.AppendText("打开VTG\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   打开ZDA  ******************************************/
                byte[] mybytes7 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X07, 0X01, 0X02, 0X1E };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes7, offset, step);
                RTB_CONTENT.AppendText("打开ZDA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   保存  ******************************************/
                byte[] mybytes8 = new byte[] { 0XF1, 0XD9, 0X06, 0X09, 0X08, 0X00, 0X00, 0X00, 0X00, 0X00, 0X0F, 0X00, 0X00, 0X00, 0X26, 0X37 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes8, offset, 16);
                RTB_CONTENT.AppendText("保存配置\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
            }
            else MessageBox.Show("请先连接串口");
        }

        private void DATAPROCESS(string str)
        {
            try
            {
                RTB_CONTENT.AppendText(str);//将接收到的指令显示在富文本框5上面
            }
            catch{ }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RTB_CONTENT.Clear();
        }

        private void richTextBox5_TextChanged(object sender, EventArgs e)
        {
            RTB_CONTENT.SelectionStart = RTB_CONTENT.TextLength;
            RTB_CONTENT.ScrollToCaret();
        }

        private void BTN_SETUP_L76K_Click(object sender, EventArgs e)
        {
            string strtemp;
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                strtemp = "$PCAS03,0,0,0,0,1,0,0,0,0,0,,,0,0*03\r\n";//只保留RMC语句
                Form1.serial.Write(strtemp);
                RTB_CONTENT.AppendText("只保留RMC\r\n");             
            }
            else MessageBox.Show("请先连接串口");
        }

private async void button2_Click(object sender, EventArgs e)
        {
            int offset = 0, step = 11;
            if (Form1.serial.IsOpen)
            {
                /************************************************   打开GGA  ******************************************/
                byte[] mybytes0 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X00, 0X01, 0XFB, 0X10 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes0, offset, step);
                RTB_CONTENT.AppendText("关闭GGA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                
                /************************************************   关闭GLL  ******************************************/
                byte[] mybytes1 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X01, 0X00, 0XFB, 0X11 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes1, offset, step);
                RTB_CONTENT.AppendText("关闭GLL\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GSA  ******************************************/
                byte[] mybytes2 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X02, 0X00, 0XFC, 0X13 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes2, offset, step);
                RTB_CONTENT.AppendText("关闭GSA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GRS  ******************************************/
                byte[] mybytes3 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X03, 0X00, 0XFD, 0X15 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes3, offset, step);
                RTB_CONTENT.AppendText("关闭GRS\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GSV  ******************************************/
                byte[] mybytes4 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X04, 0X00, 0XFE, 0X17 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes4, offset, step);
                RTB_CONTENT.AppendText("关闭GSV\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭RMC  ******************************************/
                byte[] mybytes5 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X05, 0X00, 0XFF, 0X19 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes5, offset, step);
                RTB_CONTENT.AppendText("关闭GGA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */

                /************************************************   关闭VTG  ******************************************/
                byte[] mybytes6 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X06, 0X00, 0X00, 0X1B };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes6, offset, step);
                RTB_CONTENT.AppendText("关闭VTG\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭ZDA  ******************************************/
                byte[] mybytes7 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X07, 0X00, 0X01, 0X1D };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes7, offset, step);
                RTB_CONTENT.AppendText("关闭ZDA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GST  ******************************************/
                byte[] mybytes8 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X08, 0X00, 0X02, 0X1F };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes8, offset, step);
                RTB_CONTENT.AppendText("关闭GST\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GNTXT  ******************************************/
                byte[] mybytes9 = new byte[] { 0XF1, 0XD9, 0X06, 0X01, 0X03, 0X00, 0XF0, 0X20, 0X00, 0X1A, 0X4F };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes9, offset, step);
                RTB_CONTENT.AppendText("关闭TXT\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   保存配置  ******************************************/
                byte[] mybytes_save = new byte[] { 0XF1, 0XD9, 0X06, 0X09, 0X08, 0X00, 0X00, 0X00, 0X00, 0X00, 0X0F, 0X00, 0X00, 0X00, 0X26, 0X37 };
                /* 串口发送step字节的bsend */
                Form1.serial.Write(mybytes_save, offset, 16);
                RTB_CONTENT.AppendText("保存配置\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
            }
            else MessageBox.Show("请先连接串口");
        }

private async void button5_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+RNBR=" + comboBaud.SelectedItem.ToString() + "=\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

private async void button7_Click(object sender, EventArgs e)
        {
            string str1;
            if (Form1.serial.IsOpen)
            {
                /************************************************   关闭GGA  ******************************************/
                str1 = "$CFGMSG,0,0,0,1\r\n";           
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GGA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GLL  ******************************************/
                str1 = "$CFGMSG,0,1,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GLL\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GSA  ******************************************/
                str1 = "$CFGMSG,0,2,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GSA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GSV  ******************************************/
                str1 = "$CFGMSG,0,3,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GSV\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   打开RMC  ******************************************/
                str1 = "$CFGMSG,0,4,1,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("打开RMC\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭VTG  ******************************************/
                str1 = "$CFGMSG,0,5,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭VTG\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭ZDA  ******************************************/
                str1 = "$CFGMSG,0,6,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭ZDA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GST  ******************************************/
                str1 = "$CFGMSG,0,7,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GST\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GNS  ******************************************/
                str1 = "$CFGMSG,0,8,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GNS\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GBS  ******************************************/
                str1 = "$CFGMSG,0,9,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GBS\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   保存配置  ******************************************/
                str1 = "$CFGSAVE\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("保存配置\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
            }
            else MessageBox.Show("请先连接串口");
        }

private async void button6_Click(object sender, EventArgs e)
        {
            string str1;
            if (Form1.serial.IsOpen)
            {
                /************************************************   打开GGA  ******************************************/
                str1 = "$CFGMSG,0,0,1,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("打开GGA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GLL  ******************************************/
                str1 = "$CFGMSG,0,1,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GLL\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GSA  ******************************************/
                str1 = "$CFGMSG,0,2,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GSA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GSV  ******************************************/
                str1 = "$CFGMSG,0,3,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GSV\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭RMC  ******************************************/
                str1 = "$CFGMSG,0,4,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GSV\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭VTG  ******************************************/
                str1 = "$CFGMSG,0,5,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭VTG\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭ZDA  ******************************************/
                str1 = "$CFGMSG,0,6,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭ZDA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GST  ******************************************/
                str1 = "$CFGMSG,0,7,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GST\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GNS  ******************************************/
                str1 = "$CFGMSG,0,8,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GNS\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   关闭GBS  ******************************************/
                str1 = "$CFGMSG,0,9,0,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GBS\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   保存配置  ******************************************/
                str1 = "$CFGSAVE\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("保存配置\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
            }
            else MessageBox.Show("请先连接串口");
        }

private async void button8_Click(object sender, EventArgs e)
        {
            string str1;
            if (Form1.serial.IsOpen)
            {
                /************************************************   打开GGA  ******************************************/
                str1 = "$CFGMSG,0,0,1,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GGA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   打开GLL  ******************************************/
                str1 = "$CFGMSG,0,1,1,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GLL\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   打开GSA  ******************************************/
                str1 = "$CFGMSG,0,2,1,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GSA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   打开GSV  ******************************************/
                str1 = "$CFGMSG,0,3,1,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GSV\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************  打开RMC  ******************************************/
                str1 = "$CFGMSG,0,4,1,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("打开RMC\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   打开VTG  ******************************************/
                str1 = "$CFGMSG,0,5,1,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭VTG\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   打开ZDA  ******************************************/
                str1 = "$CFGMSG,0,6,1,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭ZDA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   打开GST  ******************************************/
                str1 = "$CFGMSG,0,7,1,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GST\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   打开GNS  ******************************************/
                str1 = "$CFGMSG,0,8,1,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GNS\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   打开GBS  ******************************************/
                str1 = "$CFGMSG,0,9,1,1\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GBS\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   保存配置  ******************************************/
                str1 = "$CFGSAVE\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("保存配置\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
            }
            else MessageBox.Show("请先连接串口");
        }

private async void button9_Click(object sender, EventArgs e)
        {
            string str1;
            if (Form1.serial.IsOpen)
            {          
                /************************************************   关闭GBS  ******************************************/
                str1 = "$CFGPRT,,,9600,,\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GBS\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
            }
            else MessageBox.Show("请先连接串口");
        }

private async void button12_Click(object sender, EventArgs e)
        {
            string str1;
            if (Form1.serial.IsOpen)
            {
                /************************************************   保存配置  ******************************************/
                str1 = "$CFGSAVE\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("保存配置\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
            }
            else MessageBox.Show("请先连接串口");
        }

private async void button13_Click(object sender, EventArgs e)
        {
            string str1;
            if (Form1.serial.IsOpen)
            {
                /************************************************   关闭GBS  ******************************************/
                str1 = "$CFGPRT,,,115200,,\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("关闭GBS\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
            }
            else MessageBox.Show("请先连接串口");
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
                        string textToSave = RTB_CONTENT.Text;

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

private async void button3_Click_1(object sender, EventArgs e)
        {
            string str1;
            if (Form1.serial.IsOpen)
            {
                /************************************************   发送指令  ******************************************/
                str1 = "$PCAS03,0,0,0,0,1,0,0,0,,,,,,*03\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("打开RMC\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   保存配置  ******************************************/
                str1 = "$PCAS00*01\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("保存配置\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
            }
            else MessageBox.Show("请先连接串口");
        }

private async void button4_Click_1(object sender, EventArgs e)
        {
            string str1;
            if (Form1.serial.IsOpen)
            {
                /************************************************   发送指令  ******************************************/
                str1 = "$PCAS03,1,0,0,0,1,0,0,0,,,,,,*02\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("打开RMC和GGA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   保存配置  ******************************************/
                str1 = "$PCAS00*01\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("保存配置\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
            }
            else MessageBox.Show("请先连接串口");
        }

private async void button9_Click_1(object sender, EventArgs e)
        {
            string str1;
            if (Form1.serial.IsOpen)
            {
                /************************************************   发送指令  ******************************************/
                str1 = "$PCAS03,1,1,1,1,1,1,1,1,0,1,0,0,1,0*02\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("打开RMC和GGA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   保存配置  ******************************************/
                str1 = "$PCAS00*01\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("保存配置\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
            }
            else MessageBox.Show("请先连接串口");
        }

private async void button14_Click(object sender, EventArgs e)
        {
            string str1;
            if (Form1.serial.IsOpen)
            {
                /************************************************   发送指令  ******************************************/
                str1 = "$PCAS04,12*2A\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("打开RMC和GGA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   保存配置  ******************************************/
                str1 = "$PCAS00*01\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("保存配置\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
            }
            else MessageBox.Show("请先连接串口");
        }

private async void button15_Click(object sender, EventArgs e)
        {
            string str1;
            if (Form1.serial.IsOpen)
            {
                /************************************************   发送指令  ******************************************/
                str1 = "$PCAS04,13*2B\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("打开RMC和GGA\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
                /************************************************   保存配置  ******************************************/
                str1 = "$PCAS00*01\r\n";
                Form1.serial.Write(str1);
                RTB_CONTENT.AppendText("保存配置\r\n");
                await mydelay(250); /* 休眠一下，等待串口回传 */
            }
            else MessageBox.Show("请先连接串口");
        }
    }
}
