using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;

namespace IOT
{
    public partial class FORM_DATATR : Form
    {
        private FORM_DATATR form_new;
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

        public FORM_DATATR()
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

        private void FORM_DATATR_Load(object sender, EventArgs e)
        {
            // 创建新窗体实例
            form_new = new FORM_DATATR();
            //清空串口缓存
            Form1.serial.DiscardInBuffer();
            Form1.serial.DiscardOutBuffer();
            /*****************************************  串口接收线程    *********************************************/
            // 绑定 DataReceived 事件
            Form1.serial.DataReceived += OnDataReceived;
            //启动定时器4
            this.FormClosed += FORM_FormClosed;
            this.FormClosing += YourForm_FormClosing;
            //
            richTextcommunication.Text = "欲寻芳草去，惜与故人违。当路谁相假，知音世所稀+-1234567890abcdefghijklmnopqrst";
        }

        private void FORM_FormClosed(object sender, FormClosedEventArgs e)
        {
            //关闭定时器4
            timer3.Enabled = false;
            // 窗体关闭后将窗体实例置空
            form_new = null;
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

        private void buttonREADBD2_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+BD/GPS\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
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
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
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
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void buttonREADVERSION_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+VERSION\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面                             
            }
            else MessageBox.Show("请先连接串口");
        }

        private void buttonCLOSEBD2_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+RNOUTPUTRMC\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }


        private void buttonSYSTEMRESTART_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+SYSTEMRESTART\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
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

        private void timer3_Tick(object sender, EventArgs e)
        {
            if (timeCount == 0 && (btnCommunication.Text == "连续通信"))
                timer3.Enabled = false;
            else
            {
                //自减
                if (timeCount <= 0)
                    timeCount = 61;
                else
                {
                    timeCount--;
                    if (timeCount <= 0)
                        timeCount = 0;
                }

                labelSECOND.Text = timeCount.ToString();
                //如果用户点击了连续通信，就在归零后重新申请
                if (timeCount == 0 && (btnCommunication.Text == "通信中"))
                {
                    if (Form1.serial.IsOpen)
                    {
                        //串口发送指令
                        string str1 = richTextcommunication.Text;
                        byte[] mybyte = Encoding.GetEncoding("gb2312").GetBytes(richTextcommunication.Text);
                        //byte[] mybyte = Encoding.Default.GetBytes(str1);
                        //串口发送指令
                        Form1.serial.Write(mybyte, 0, mybyte.Length);
                        RTB_CONTENT.AppendText("\n" + DateTime.Now.ToString() + " 发起通信申请 " + "\n");
                    }
                    else MessageBox.Show("请先连接串口");
                }
            }
        }

        private void DATAPROCESS(string str)
        {
            try
            {
                //
                if (str.Length != 0)
                {

                    RTB_CONTENT.SelectionColor = Color.Red;
                    RTB_CONTENT.AppendText(str);
                    RTB_CONTENT.SelectionColor = Color.Black;
                }
                

                //字符串分割 
                string[] strArray = str.Split('\r', ',', '*', ':');//字符串分割

                //读取到准备信号
                if (strArray[0].Contains("AT+READY"))//说明接收到的是正确的指令
                {
                    READYFLAG = 1;
                }
                //读取和解析TXR
                else if (strArray[0] == "$BDS")//说明接收到的是正确的指令
                {
                    //接收次数加1
                    CRectimes++;
                    textBoxCRectimes.Text = Convert.ToString(CRectimes);
                }

                //等待频度          
                else if (strArray[0] == "SEND OK.WAIT")//说明接收到的是正确的指令
                {
                    //解析指令
                    timeCount = int.Parse(strArray[1]);
                    //发送次数加1
                    CSendtimes++;
                    textBoxCSendtimes.Text = Convert.ToString(CSendtimes);
                    //为了防止电脑定时器计时过快，这里增加一秒。
                    timeCount++;
                }
                //等待频度          
                else if (strArray[0] == "SEND FAIL.WAIT")//说明接收到的是正确的指令
                {
                    //解析指令
                    timeCount = int.Parse(strArray[1]);
                    //为了防止电脑定时器计时过快，这里增加一秒。
                    timeCount++;
                }
                //目标卡号           
                else if (strArray[0] == "SEND TO")//说明接收到的是正确的指令
                {
                    //解析指令
                    textBoxTARGET.Clear();//先清空富文本
                    textBoxTARGET.AppendText(strArray[1]);
                }
                //读取和解析卡号           
                else if (strArray[0] == "LocalIC is" || strArray[0] == "ocalIC is")//说明接收到的是正确的指令
                {
                    //解析指令
                    textBoxLOCALIC.Clear();//先清空富文本
                    textBoxLOCALIC.AppendText(strArray[1] + "," + strArray[2]);
                    //
                    

                }
                //读取和解析温度           
                else if (strArray[0] == "TEMP is")//说明接收到的是正确的指令
                {
                    //解析指令
                    textBoxTEMP.Clear();//先清空富文本1
                    textBoxTEMP.AppendText(strArray[1]);
                }
                
                //读取和解析温度           
                else if (strArray[0] == "DSSBPINDU")//说明接收到的是正确的指令
                {
                    //解析指令
                    TB_DSSBPINDU.Clear();//先清空富文本1
                    TB_DSSBPINDU.AppendText(strArray[1]);
                }
                //RDSS发送频段        
                else if (strArray[0] == "RDSSLF")//说明接收到的是正确的指令
                {
                    //解析指令
                    TB_RDSSLF.Clear();//先清空富文本1
                    TB_RDSSLF.AppendText(strArray[1]);
                }
                ////读取和解析经纬度          
                //else if (strArray[0] == "BD/GPS")//说明接收到的是正确的指令
                //{
                //    //解析指令
                //    textBoxBD2.Clear();//先清空富文本1
                //    textBoxBD2.AppendText(strArray[1] + ',' + strArray[2] + "  " + strArray[3] + ',' + strArray[4]);
                //}
                //读取和解析经纬度          
                else if (strArray[0] == "LOC")//说明接收到的是正确的指令
                {
                    //解析指令
                    TB_LOCATION.Clear();//先清空富文本1
                    TB_LOCATION.AppendText(strArray[1] + ',' + strArray[2] + "," + strArray[3] + ',' + strArray[4] + "," +
                        strArray[5] + ',' + strArray[6] + "," + strArray[7] + ',' + strArray[8] + "," + strArray[9]);
                }
                ////读取和解析时间           
                //else if (strArray[0] == "UTC TIME")//说明接收到的是正确的指令
                //{
                //    //解析指令
                //    textBoxTIME.Clear();//先清空富文本1
                //    textBoxTIME.AppendText("时分秒" + strArray[1] + "  " + "日月年" + strArray[2]);
                //}
                //读取硬件版本           
                else if (strArray[0] == "+HVERSION"|| strArray[0] == "HVERSION" || strArray[0] == "VERSION")//说明接收到的是正确的指令
                {
                    //解析指令
                    TB_HVERSION.Clear();//先清空富文本1
                    TB_HVERSION.AppendText(strArray[1]);
                }
                //读取硬件版本           
                else if (strArray[0] == "+SVERSION" || strArray[0] == "SVERSION")//说明接收到的是正确的指令
                {
                    //解析指令
                    TB_SVERSION.Clear();//先清空富文本1
                    TB_SVERSION.AppendText(strArray[1]);
                }
                //获取目标卡号        
                else if (strArray[0] == "SEND TO")//说明接收到的是正确的指令
                {

                }
                //读取和解析信号质量    
                else if (strArray[0] == "$BDBSI")//说明接收到的是正确的指令
                {
                    int PB_MAX = 4;
                    PB1.Maximum = PB_MAX;
                    PB2.Maximum = PB_MAX;
                    PB3.Maximum = PB_MAX;
                    PB4.Maximum = PB_MAX;
                    PB5.Maximum = PB_MAX;
                    PB6.Maximum = PB_MAX;
                    PB7.Maximum = PB_MAX;
                    PB8.Maximum = PB_MAX;
                    PB9.Maximum = PB_MAX;
                    PB10.Maximum = PB_MAX;
                    labelXiangying.Text = strArray[1];
                    labelShicha.Text = strArray[2];
                    PB1.Value = Convert.ToInt16(strArray[3]);
                    PB2.Value = Convert.ToInt16(strArray[4]);
                    PB3.Value = Convert.ToInt16(strArray[5]);
                    PB4.Value = Convert.ToInt16(strArray[6]);
                    PB5.Value = Convert.ToInt16(strArray[7]);
                    PB6.Value = Convert.ToInt16(strArray[8]);
                    PB7.Value = Convert.ToInt16(strArray[9]);
                    PB8.Value = Convert.ToInt16(strArray[10]);
                    PB9.Value = Convert.ToInt16(strArray[11]);
                    PB10.Value = Convert.ToInt16(strArray[12]);
                }
                //读取和解析信号质量    
                else if (strArray[0] == "$BDPWI")
                {
                    int PB_MAX = 63;
                    PB1.Maximum = PB_MAX;
                    PB2.Maximum = PB_MAX;
                    PB3.Maximum = PB_MAX;
                    PB4.Maximum = PB_MAX;
                    PB5.Maximum = PB_MAX;
                    PB6.Maximum = PB_MAX;
                    PB7.Maximum = PB_MAX;
                    PB9.Maximum = PB_MAX;
                    PB10.Maximum = PB_MAX;
                    PB11.Maximum = PB_MAX;
                    PB12.Maximum = PB_MAX;
                    PB13.Maximum = PB_MAX;
                    PB14.Maximum = PB_MAX;
                    PB15.Maximum = PB_MAX;
                    PB16.Maximum = PB_MAX;
                    PB17.Maximum = PB_MAX;
                    PB18.Maximum = PB_MAX;
                    PB19.Maximum = PB_MAX;
                    PB20.Maximum = PB_MAX;
                    PB21.Maximum = PB_MAX;
                    //
                    PB1.Value = 0;
                    PB2.Value = 0;
                    PB3.Value = 0;
                    PB4.Value = 0;
                    PB5.Value = 0;
                    PB6.Value = 0;
                    PB7.Value = 0;
                    PB8.Value = 0;
                    PB9.Value = 0;
                    PB10.Value = 0;
                    PB11.Value = 0;
                    PB12.Value = 0;
                    PB13.Value = 0;
                    PB14.Value = 0;
                    PB15.Value = 0;
                    PB16.Value = 0;
                    PB17.Value = 0;
                    PB18.Value = 0;
                    PB19.Value = 0;
                    PB20.Value = 0;
                    PB21.Value = 0;
                    //
                    //将接收到的指令显示在富文本框上面 
                    //richTextBox4.AppendText(str);
                    //
                    int bosu_num = 0, xuhao = 0, bosu_value = 0, temp_value = 0;
                    //
                    if (strArray[2] == "00" || strArray[2] == "0")
                    {
                        bosu_num = int.Parse(strArray[3]);
                        xuhao = 4;
                    }
                    else
                    {
                        bosu_num = int.Parse(strArray[2]);
                        xuhao = 3;
                    }
                    //只有波速不为0，才需要显示
                    while (bosu_num > 0)
                    {
                        //
                        bosu_value = int.Parse(strArray[xuhao]);
                        temp_value = (int.Parse(strArray[xuhao + 1]) + int.Parse(strArray[xuhao + 2])) / 2;
                        //
                        switch (bosu_value)
                        {
                            case 1:
                                PB1.Value = temp_value; break;
                            case 2:
                                PB2.Value = temp_value; break;
                            case 3:
                                PB3.Value = temp_value; break;
                            case 4:
                                PB4.Value = temp_value; break;
                            case 5:
                                PB5.Value = temp_value; break;
                            case 6:
                                PB6.Value = temp_value; break;
                            case 7:
                                PB7.Value = temp_value; break;
                            case 8:
                                PB8.Value = temp_value; break;
                            case 9:
                                PB9.Value = temp_value; break;
                            case 10:
                                PB10.Value = temp_value; break;
                            case 11:
                                PB11.Value = temp_value; break;
                            case 12:
                                PB12.Value = temp_value; break;
                            case 13:
                                PB13.Value = temp_value; break;
                            case 14:
                                PB14.Value = temp_value; break;
                            case 15:
                                PB15.Value = temp_value; break;
                            case 16:
                                PB16.Value = temp_value; break;
                            case 17:
                                PB17.Value = temp_value; break;
                            case 18:
                                PB18.Value = temp_value; break;
                            case 19:
                                PB19.Value = temp_value; break;
                            case 20:
                                PB20.Value = temp_value; break;
                            case 21:
                                PB21.Value = temp_value; break;
                            default: break;
                        }
                        //
                        bosu_num--;
                        //
                        if (strArray[7] == "0" || strArray[7] == "00")
                            xuhao = xuhao + 4;
                        else
                            xuhao = xuhao + 3;
                    }
                }
            }
            catch { }
            //统计收发成功率
            try
            {
                CRate = (double)CRectimes / (double)CSendtimes * 100;
            }
            catch { }
            textBoxCrate.Text = Convert.ToString(CRate) + "%";
        }

        private void richTextBoxCONTENT_TextChanged(object sender, EventArgs e)
        {
            RTB_CONTENT.SelectionStart = RTB_CONTENT.TextLength;
            RTB_CONTENT.ScrollToCaret();
        }

        private void BTN_GET_LOCATION_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+LOCATION\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void richTextcommunication_TextChanged(object sender, EventArgs e)
        {
            string str = richTextcommunication.Text;
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(str);
            int fontsize = byteArray.Length;
            LB_FONTSIZE.Text = fontsize.ToString();
        }

        private void BTN_OPEN_TC_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+OPENTC\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_CLOSE_TC_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+CLOSETC\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_OPEN_DSSB_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+OPENDSSB\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_CLOSE_DSSB_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+CLOSEDSSB\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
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
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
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
                RTB_CONTENT.AppendText(str + "\r\n");//将发送的指令显示的富文本框4上面                             
            }
            else MessageBox.Show("请先连接串口");
        }

        private void TB_DSSBPINDU_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxTARGET_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                string str1 = richTextcommunication.Text;
                if (str1.IndexOf("BDS:SENDTO=") >= 0)
                    MessageBox.Show("前缀已经添加");
                else
                    richTextcommunication.Text = "$BDS:SENDTO=15950041," + str1;
            }
        }

        private void textBoxTEMP_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+RDSSLF?\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_READ_BD_GPS_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+READBD\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_READ_TC_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+READTC\r\n";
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
                string str = "AT+READDSSB\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面  
            }
            else MessageBox.Show("请先连接串口");
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string str;
            //发送串口指令
            string str1 = "11111111112222222222";
            Form1.serial.Write(str1);
            await mydelay(10);

            string str2 = "33333333334444444444";
            Form1.serial.Write(str2);
            await mydelay(10);

            string str3 = "55555555556666666666";
            Form1.serial.Write(str3);
            await mydelay(10);

            string str4 = "77777777778888888888";
            Form1.serial.Write(str4);
            await mydelay(10);

            string str5 = "99999999990000000000";
            Form1.serial.Write(str5);

            RTB_CONTENT.AppendText("\n" + DateTime.Now.ToString() + " 发起通信申请 " + "\n");
            RTB_CONTENT.AppendText(str1 + str2 + str3 + str4 + str5);
        }

        private void BTN_RUNMODE_TC_Click(object sender, EventArgs e)
        {
            string str = "AT+RUNMODE=TC=\r\n";
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面                              
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_RUNMODE_RDSS_Click(object sender, EventArgs e)
        {
            string str = "AT+RUNMODE=RDSS=\r\n";
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面                              
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_READ_RUNMODE_Click(object sender, EventArgs e)
        {
            string str = "AT+RUNMODE?\r\n";
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面                              
            }
            else MessageBox.Show("请先连接串口");
        }

        private void BTN_READSVERSION_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str = "AT+SVERSION\r\n";
                //发送串口指令
                Form1.serial.Write(str);
                RTB_CONTENT.AppendText(str);//将发送的指令显示的富文本框4上面                             
            }
            else MessageBox.Show("请先连接串口");
        }

        private void button3_Click_1(object sender, EventArgs e)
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

        private void button4_Click(object sender, EventArgs e)
        {
            RTB_CONTENT.Clear();
            CRate = 0;
            CRectimes = 0;
            CSendtimes = 0;
            textBoxCrate.Text = "";
            textBoxCRectimes.Text = "";
            textBoxCSendtimes.Text = "";
        }

        private void btnCommunication_Click(object sender, EventArgs e)
        {
            if (btnCommunication.Text == "连续通信")
            {
                if (Form1.serial.IsOpen)
                {
                    //锁定富文本框，不让修改
                    richTextcommunication.ReadOnly = true;
                    try
                    {
                        string str1 = richTextcommunication.Text;
                        byte[] mybyte = Encoding.GetEncoding("gb2312").GetBytes(richTextcommunication.Text);
                        //byte[] mybyte = Encoding.Default.GetBytes(str1);
                        //串口发送指令
                        Form1.serial.Write(mybyte, 0, mybyte.Length);
                        RTB_CONTENT.AppendText("\n" + DateTime.Now.ToString() + " 发起通信申请 " + "\n");
                    }
                    catch { }

                    //使能定时器
                    timer3.Enabled = true;
                    //
                    btnCommunication.Text = "通信中";
                }
                else MessageBox.Show("请先连接串口");
            }
            //如果是通信中被用户点击，就恢复原状
            else
            {
                btnCommunication.Text = "连续通信";
                richTextcommunication.ReadOnly = false;
            }
        }
    }
}
