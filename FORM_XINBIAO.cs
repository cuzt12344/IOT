using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.IO.Ports;

namespace IOT
{
    public partial class FORM_XINBIAO : Form
    {

        private FORM_XINBIAO form_new;
        int timeCount = 60, CARD_PINDU, READYFLAG = 0;
        int CSendtimes = 0, CRectimes = 0;
        double CRate = 0;
        string myfn;
        Int32 myfn_size;

        public static async System.Threading.Tasks.Task mydelay(int mm)
        {
            if (mm <= 0) return;
            await System.Threading.Tasks.Task.Delay(mm);
        }


        public FORM_XINBIAO()
        {
            InitializeComponent();
        }

        private void buttonASKTARGET_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+SENDTO?\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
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


        private void FORM_XINBIAO_Load(object sender, EventArgs e)
        {
            // 创建新窗体实例
            form_new = new FORM_XINBIAO();
            //清空串口缓存
            Form1.serial.DiscardInBuffer();
            Form1.serial.DiscardOutBuffer();
            /*****************************************  串口接收线程    *********************************************/
            // 绑定 DataReceived 事件
            Form1.serial.DataReceived += OnDataReceived;
            //先清空列表框,装入波特率
            comboBaud.Items.Clear();
            string[] baudArray = { "115200", "9600" };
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

        private void buttonSETTARGET_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+SENDTO=" + textBoxTARGET.Text + "=\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str + "\r\n");//将发送的指令显示的富文本框4上面                             
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_READ_DSSBPINDU_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+TIME?\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_SETUP_DSSBPINDU_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+TIME=" + TB_DSSBPINDU.Text + "=\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str + "\r\n");//将发送的指令显示的富文本框4上面                             
            }
            else MessageBox.Show("请先连接串口");
        }

        private void buttonLOADFILE_Click(object sender, EventArgs e)
        {
            //初始化进度条
            progressBarFILE.Value = 0;
            //打开文件选框
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "固件是BIN文件，请选择";
            ofd.Filter = "(*.bin)|*.bin";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                /* 获取文件名称 */
                myfn = ofd.FileName;
                /* 将文件名称显示在textbox和richtextbox */
                textBoxFILE.Text = myfn;
                RTB_CONTENT.AppendText(myfn + "\n");
                /* 获取文件字节数,显示在richtextbox */
                var size = new FileInfo(myfn).Length;
                myfn_size = (int)size;
                RTB_CONTENT.AppendText("固件大小：" + myfn_size + "字节\n");
                /* 文件打开成功，恢复发送文件按钮 */
                buttonSENDFILE.Enabled = true;
            }
        }

        private async void buttonSENDFILE_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                try
                {
                    //发送串口指令，让设备重启
                    string str = "AT+SYSTEMRESTART\r\n";
                    Form1.serial.Write(str);
                    await mydelay(100);
                    RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
                    /* 休眠一下，等待串口回传 */
                    await mydelay(1000);
                    // 保存原来的波特率
                    int originalBaudRate = Form1.serial.BaudRate;
                    /* 配置串口,把波特率调整到115200 */
                    Form1.serial.Close();
                    //Form1.serial.PortName = comboCom.SelectedItem.ToString();//串口号
                    Form1.serial.BaudRate = 115200;//波特率
                    Form1.serial.Parity = Parity.None;//奇偶校验位 无
                    Form1.serial.StopBits = StopBits.One;//停止位 1位
                    Form1.serial.DataBits = 8;//数据位 8位
                    Form1.serial.ReadTimeout = 500;//读数据延时10ms
                    Form1.serial.WriteTimeout = 500;//写数据延时10ms
                    Form1.serial.Open();
                    /* 读取BIN文件到缓存区 */
                    FileStream fs = new FileStream(myfn, FileMode.Open, FileAccess.Read);
                    byte[] mybytes = new byte[100000];
                    fs.Read(mybytes, 0, myfn_size);
                    /* 关闭sr */
                    fs.Close();
                    /* 计算内容的异或校验字节 */
                    //uint crc = 0X00;
                    Int32 i;
                    byte[] crc = new byte[1];
                    for (i = 0; i < myfn_size; i++)
                    {
                        crc[0] = (byte)(crc[0] ^ mybytes[i]);
                    }
                    /* 计算内容的CS和校验字节 */
                    byte cs = new byte();
                    int num = 0;
                    for (i = 0; i < myfn_size; i++)
                    {
                        num = (num + mybytes[i]) % 256;
                    }
                    cs = (byte)num;
                    /* 计算要分包的数量,因为C#中除法/只取整数，所以当字节数不是step整数倍时分包数需要加1 */
                    int package;
                    int step = 200;
                    package = myfn_size / step;
                    if (myfn_size % step != 0)
                        package = package + 1;
                    /* 发送串口指令,显示在richtextbox */
                    string str1 = "AT+NEWFIRMWARE:" + myfn_size + "," + package
                        + "," + crc[0] + "," + cs;
                    Form1.serial.Write(str1);
                    RTB_CONTENT.AppendText(str1 + "\r\n");
                    /* 休眠一下，等待串口回传 */
                    await mydelay(1000);
                    /* 如果收到设备回复READY，就发送固件；否则不发 */
                    if (READYFLAG == 0)
                    {
                        RTB_CONTENT.AppendText("设备没有反应，烧录失败\r\n");
                    }
                    else
                    {
                        /*  */
                        RTB_CONTENT.AppendText("设备已经准备好\r\n");
                        /* 恢复标志位 */
                        READYFLAG = 0;

                        /* 变量 */
                        double koo;
                        /* 进度条设置为0，关闭OPENFILE和SENDFILE按钮 */
                        progressBarFILE.Maximum = myfn_size;
                        progressBarFILE.Value = 0;
                        buttonLOADFILE.Enabled = false;
                        buttonSENDFILE.Enabled = false;
                        try
                        {
                            i = 0;
                            while (i < myfn_size)
                            {
                                /* 发送字节数显示在进度条 */
                                progressBarFILE.Value = i;
                                /* 发送进度显示在label */
                                koo = (double)i * 100.00 / (double)myfn_size;
                                labelNUM.Text = ((int)koo).ToString() + "%";
                                /* 如果剩余字节已经少于step，就用剩余字节数来当step */
                                if ((myfn_size - i) < step)
                                    step = myfn_size - i;
                                /* 串口发送step字节的bsend */
                                Form1.serial.Write(mybytes, i, step);
                                /* i进阶 */
                                i = i + step;
                                /* 休眠一下 */
                                await mydelay(300);
                            }
                            /* 发送字节数显示在进度条 */
                            progressBarFILE.Value = i;
                            /* 发送进度显示在label */
                            koo = (double)i * 100.00 / (double)myfn_size;
                            labelNUM.Text = ((int)koo).ToString() + "%";
                            /* 恢复OPENFILE和SENDFILE按钮 */
                            buttonLOADFILE.Enabled = true;
                            buttonSENDFILE.Enabled = true;
                            //richTextBoxCONTENT.AppendText("固件发送完成\r\n");
                        }
                        catch
                        {
                            /* 恢复OPENFILE和SENDFILE按钮 */
                            buttonLOADFILE.Enabled = true;
                            buttonSENDFILE.Enabled = true;
                            RTB_CONTENT.AppendText("固件发送异常\r\n");
                        }

                    }
                    Form1.serial.Close();
                    Form1.serial.BaudRate = originalBaudRate;
                    Form1.serial.Open();
                }
                catch { }
            }
            else MessageBox.Show("请先连接串口");
        }

        private void btnICRead_Click(object sender, EventArgs e)
        {
            string str = "AT+CARD\r\n";
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面                              
            }
            else MessageBox.Show("请先连接串口");
        }

        private void btnSNR_Click(object sender, EventArgs e)
        {
            string strCCRMO = "AT+SIGNAL\r\n";
            if (Form1.serial.IsOpen)
            {
                //发送指令
                Form1.serial.Write(strCCRMO);
                RTB_CONTENT.AppendText(strCCRMO);//将发送的指令显示的富文本框4上面                   
            }
            else MessageBox.Show("请先连接串口");
        }

        private void DATAPROCESS(string str)
        {
            try
            {

                ////获取串口缓存区的字节数
                //int n = Form1.serial.BytesToRead;
                ////声明一个临时数组存储串口数据
                //byte[] mybyte = new byte[n + 1];
                ////把串口数据读取到数组
                //Form1.serial.Read(mybyte, 0, n);
                ////转化成为字符串
                //string str = Encoding.GetEncoding("gb2312").GetString(mybyte);

                if (str.Length != 0)
                {
                    RTB_CONTENT.SelectionColor = Color.Red;
                    RTB_CONTENT.AppendText(str);//将接收到的指令显示在富文本框上面
                    RTB_CONTENT.SelectionColor = Color.Black;
                }

                //字符串分割 
                string[] strArray = str.Split('\r', ',', '*', ':');//字符串分割

                //读取到准备信号
                if (strArray[0] == "AT+READY" || strArray[0] == "T+READY")//说明接收到的是正确的指令
                {
                    READYFLAG = 1;
                }
                //目标卡号           
                else if (strArray[0] == "+SEND TO" || strArray[0] == "SEND TO")//说明接收到的是正确的指令
                {
                    //解析指令
                    textBoxTARGET.Clear();//先清空富文本
                    textBoxTARGET.AppendText(strArray[1]);
                }
                //读取和解析温度           
                else if (strArray[0] == "+TIME" || strArray[0] == "TIME")//说明接收到的是正确的指令
                {
                    //解析指令
                    TB_DSSBPINDU.Clear();//先清空富文本1
                    TB_DSSBPINDU.AppendText(strArray[1]);
                }
                //读取和解析卡号           
                else if (strArray[0] == "+LocalIC is" || strArray[0] == "LocalIC is")//说明接收到的是正确的指令
                {
                    //解析指令
                    textBoxLOCALIC.Clear();//先清空富文本
                    textBoxLOCALIC.AppendText(strArray[1]);
                    //
                }
                //读取和解析卡号           
                else if (strArray[0] == "+DSSBPINDU" || strArray[0] == "DSSBPINDU")//说明接收到的是正确的指令
                {
                    //解析指令
                    TB_DSSBPINDU.Clear();//先清空富文本
                    TB_DSSBPINDU.AppendText(strArray[1]);
                    //
                }
                //读取和解析卡号           
                else if (strArray[0] == "+CLOSEHOURS" || strArray[0] == "CLOSEHOURS")//说明接收到的是正确的指令
                {
                    //解析指令
                    TB_CLOSEHOURS.Clear();//先清空富文本
                    TB_CLOSEHOURS.AppendText(strArray[1]);
                    //
                }
                //读取和解析温度           
                else if (strArray[0] == "+VOL")//说明接收到的是正确的指令
                {
                    //解析指令
                    textBoxTEMP.Clear();//先清空富文本1
                    textBoxTEMP.AppendText(strArray[1]);
                }
            }
            catch { }
        }

        private void buttonSYSTEMRESTART_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+RESTART\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void richTextcommunication_TextChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void richTextBoxCONTENT_TextChanged(object sender, EventArgs e)
        {
            RTB_CONTENT.SelectionStart = RTB_CONTENT.TextLength;
            RTB_CONTENT.ScrollToCaret();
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

        private void BTN_READ_CLOSEHOURS_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+CLOSEHOURS?\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_SETUP_CLOSEHOURS_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+CLOSEHOURS=" + TB_CLOSEHOURS.Text + "=\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str + "\r\n");//将发送的指令显示的富文本框4上面                             
            }
            else MessageBox.Show("请先连接串口");
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            RTB_CONTENT.Clear();
        }

        private void button5_Click(object sender, EventArgs e)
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

        private void BTN_READ_RDWAIT_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+RDWAIT?\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_OPENRDWAIT_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+OPENRDWAIT\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_CLOSERDWAIT_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+CLOSERDWAIT\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+INITPARAMETER\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void buttonREADTEMP_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+VOLTAGE\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+INITPARAMETER\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void btnCommunication_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            RTB_CONTENT.Clear();
        }

        private void BTN_GET_LOCATION_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+GPS\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        
    }
}
