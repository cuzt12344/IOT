using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IOT
{
    public partial class FORM_RD : Form
    {
        int LSendtimes = 0, LRectimes = 0, CSendtimes = 0, CRectimes = 0, timeCount, CARD_PINDU = 60;
        double LRate = 0, CRate = 0;
        string IC = "", strCCTXA = "";
        private FORM_RD form_new;

        private void btnSNR_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str1 = "$CCRMO,BSI,2,1*27\r\n";
                //发送串口指令
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面                            
            }
            else MessageBox.Show("请先连接串口");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str1 = "$CCRMO,ZDA,2,0*21\r\n";
                //发送串口指令
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面                            
            }
            else MessageBox.Show("请先连接串口");
        }

        private void btnlocation_Click(object sender, EventArgs e)
        {
            if (btnlocation.Text == "连续定位")
            {
                string strCCDWA = "$CCDWA,0000000,V,1,L,,0,,,0*65\r\n";
                if (Form1.serial.IsOpen)
                {
                    //串口发送指令
                    Form1.serial.Write(strCCDWA);
                    richTextBox5.AppendText(strCCDWA);//将发送的指令显示的富文本框4上面                   
                    richTextBox3.AppendText("\n" + DateTime.Now.ToString() + " 发起定位申请 " + "\n");
                    //使能定时器
                    timer3.Enabled = true;
                    //关闭通信按键
                    btnCommunication.Enabled = false;
                    //将定位按键的文本改成定位中
                    btnlocation.Text = "定位中";
                }
                else MessageBox.Show("请先连接串口");
            }
            //如果是定位中被用户点击，就恢复原状
            else { btnCommunication.Enabled = true; btnlocation.Text = "连续定位"; }
        }

        private void btnCommunication_Click(object sender, EventArgs e)
        {
            IC = textBoxIC.Text;
            if (IC == "" || (IC.Length != 6 && IC.Length != 7 && IC.Length != 8))
                MessageBox.Show("请先输入接收卡号，为7位数字");
            else
            {
                if (btnCommunication.Text == "连续通信")
                {
                    if (Form1.serial.IsOpen)
                    {
                        //读取文本框中的字符串，合并成要发送的内容
                        string str = richTextcommunication.Text;

                        byte[] byteArray = System.Text.Encoding.Default.GetBytes(str);//ASCII编码是一个字节，汉字是两个字节

                        ////混合编码需要A4这个字节做标明，所以就只能发送77字节的用户内容。
                        //string strfinal = "A4";
                        //foreach (var item in byteArray)
                        //{
                        //    string strtemp = Convert.ToString(item, 16).ToUpper();
                        //    if (strtemp.Length == 1)//如果这个字节只有低四位，就把高四位补0
                        //        strtemp = "0" + strtemp;
                        //    strfinal = strfinal + strtemp;
                        //}
                        //strfinal = "CCTXA," + textBoxIC.Text + ",1,2," + strfinal;

                        //代码编码方式也是很主流的应用，可以发送78个字节的用户内容。
                        string strfinal = "";
                        foreach (var item in byteArray)
                        {
                            string strtemp = Convert.ToString(item, 16).ToUpper();
                            if (strtemp.Length == 1)//如果这个字节只有低四位，就把高四位补0
                                strtemp = "0" + strtemp;
                            strfinal = strfinal + strtemp;
                        }
                        strfinal = "CCTXA," + textBoxIC.Text + ",1,1," + strfinal;

                        //计算异或校验字节
                        int yihuo = 0;
                        foreach (var item in strfinal)
                        {
                            int byt = (int)item;
                            yihuo = yihuo ^ byt;
                        }
                        string strtemp2 = Convert.ToString(yihuo, 16).ToUpper();
                        if (strtemp2.Length == 1)
                            strtemp2 = "0" + strtemp2;
                        strfinal = "$" + strfinal + "*" + strtemp2 + "\r\n";
                        strCCTXA = strfinal;
                        //锁定富文本框，不让修改
                        textBoxIC.ReadOnly = true;
                        richTextcommunication.ReadOnly = true;
                        //串口发送指令
                        Form1.serial.Write(strCCTXA);
                        richTextBox5.AppendText(strCCTXA);//将发送的指令显示的富文本框上面
                        richTextBox3.AppendText("\n" + DateTime.Now.ToString() + " 发起通信申请 " + "\n");
                        richTextBox3.AppendText("发送的内容为:" + richTextcommunication.Text + "\n");

                        //使能定时器
                        timer3.Enabled = true;
                        //关闭通信按键
                        btnlocation.Enabled = false;
                        //将定位按键的文本改成定位中
                        btnCommunication.Text = "通信中";
                    }
                    else MessageBox.Show("请先连接串口");
                }
                //如果是通信中被用户点击，就恢复原状
                else
                {
                    btnlocation.Enabled = true;
                    btnCommunication.Text = "连续通信";
                    richTextcommunication.ReadOnly = false;
                    textBoxIC.ReadOnly = false;
                }
            }
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            string strCCDWA = "$CCDWA,0000000,V,1,L,,0,,,0*65\r\n";
            //如果用户关闭申请，就在归零后停止
            if (timeCount == 0 && (btnCommunication.Text == "连续通信") && (btnlocation.Text == "连续定位"))
                timer3.Enabled = false;
            //用户点击了申请
            else
            {
                //自减
                if (timeCount == 0)
                    timeCount = CARD_PINDU;
                else
                {
                    timeCount--;
                    if (timeCount <= 0)
                        timeCount = 0;
                }

                labelICTime.Text = Convert.ToString(timeCount);
                //如果用户点击了连续定位，就在归零后重新申请
                if (timeCount == 0 && (btnlocation.Text == "定位中"))
                {
                    if (Form1.serial.IsOpen)
                    {
                        //串口发送指令
                        Form1.serial.Write(strCCDWA);
                        richTextBox5.AppendText(strCCDWA);//将发送的指令显示的富文本框4上面                   
                        richTextBox3.AppendText("\n\n" + DateTime.Now.ToString() + " 发起定位申请 " + "\n");
                    }
                    else MessageBox.Show("请先连接串口");
                }
                //如果用户点击了连续通信，就在归零后重新申请
                if (timeCount == 0 && (btnCommunication.Text == "通信中"))
                {
                    if (Form1.serial.IsOpen)
                    {
                        //读取文本框中的字符串，合并成要发送的内容
                        string str = richTextcommunication.Text;
                        //串口发送指令
                        Form1.serial.Write(strCCTXA);
                        richTextBox5.AppendText(strCCTXA);//将发送的指令显示的富文本框4上面                   
                        richTextBox3.AppendText("\n\n" + DateTime.Now.ToString() + " 发起通信申请 " + "\n");
                    }
                    else MessageBox.Show("请先连接串口");
                }
            }
        }

        private void richTextBox3_TextChanged(object sender, EventArgs e)
        {
            richTextBox3.SelectionStart = richTextBox3.TextLength;
            richTextBox3.ScrollToCaret();
        }

        private void richTextBox4_TextChanged(object sender, EventArgs e)
        {
            richTextBox4.SelectionStart = richTextBox4.TextLength;
            richTextBox4.ScrollToCaret();
        }

        private void richTextBox5_TextChanged(object sender, EventArgs e)
        {
            richTextBox5.SelectionStart = richTextBox5.TextLength;
            richTextBox5.ScrollToCaret();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str1 = "$CCHZM,1,1*5F\r\n";
                //发送串口指令
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面                            
            }
            else MessageBox.Show("请先连接串口");
        }

        private void textBoxIC_TextChanged(object sender, EventArgs e)
        {

        }

        private void BTN_TESTRN_Click(object sender, EventArgs e)
        {
            //
            if (Form1.serial.IsOpen)
            {
                string str1 = "AT+TESTRN\r\n";
                //发送串口指令
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面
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

        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox3.Clear();
            LRate = 0;
            LRectimes = 0;
            LSendtimes = 0;
            CRate = 0;
            CRectimes = 0;
            CSendtimes = 0;
            textBoxLrate.Text = "";
            textBoxLRectimes.Text = "";
            textBoxLSendtimes.Text = "";
            textBoxCrate.Text = "";
            textBoxCRectimes.Text = "";
            textBoxCSendtimes.Text = "";
            richTextBox5.Clear();
            richTextBox4.Clear();
        }

        

        private void btnICRead_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str1 = "$CCICA,0,00*7B\r\n";
                //发送串口指令
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面                            
            }
            else MessageBox.Show("请先连接串口");
        }

        


        private void richTextcommunication_TextChanged(object sender, EventArgs e)
        {
            string str = richTextcommunication.Text;
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(str);
            int fontsize = byteArray.Length;
            LB_TEXTNUM.Text = fontsize.ToString();
        }

        
        public FORM_RD()
        {
            InitializeComponent();
        }

        
        private async void DATAPROCESS(string str)
        {
            try
            {
                //字符串分割 
                string[] strArray = str.Split(',', '*');//字符串分割
                //读取和解析DWR
                if (strArray[0] == "$BDDWR")//说明接收到的是正确的指令
                {
                    //接收次数加1
                    LRectimes++;
                    //if (LRectimes > LSendtimes) LSendtimes = LRectimes;
                    textBoxLSendtimes.Text = Convert.ToString(LSendtimes);
                    textBoxLRectimes.Text = Convert.ToString(LRectimes);
                    //解析指令
                    richTextBox5.AppendText(str);//将接收到的指令显示在富文本框5上面
                    richTextBox3.AppendText("\n" + DateTime.Now.ToString() + " 收到定位 " + "\n");
                    switch (int.Parse(strArray[1]))
                    {
                        case 1: richTextBox3.AppendText("定位类型：用户设备定位申请\n"); break;
                        case 2: richTextBox3.AppendText("定位类型：下属用户定位申请\n"); break;
                        case 3: richTextBox3.AppendText("定位类型：接收到位置报告\n"); break;
                        default: break;
                    }
                    richTextBox3.AppendText("用户地址：" + strArray[2] + "\n");
                    richTextBox3.AppendText("定位时刻(UTC)：" + strArray[3] + "\n");
                    richTextBox3.AppendText("纬度：" + strArray[4] + " " + strArray[5] + " " + "\n");
                    richTextBox3.AppendText("经度：" + strArray[6] + " " + strArray[7] + " " + "\n");
                    richTextBox3.AppendText(@"大地高：" + strArray[8] + strArray[9]
                                        + " 高程异常：" + strArray[10] + strArray[11] + "\n");
                    if (strArray[12] == "1")
                        richTextBox3.AppendText("定位精度100米 ");
                    else
                        richTextBox3.AppendText("定位精度20米 ");
                    if (strArray[13] == "A")
                        richTextBox3.AppendText("紧急定位 ");
                    else
                        richTextBox3.AppendText("普通定位 ");
                    if (strArray[14] == "A")
                        richTextBox3.AppendText("多值解\n");
                    else
                        richTextBox3.AppendText("非多值解\n");
                    if (strArray[15] == "H")
                        richTextBox3.AppendText("高程类型：高空\n");
                    else
                        richTextBox3.AppendText("高程类型：普通\n");
                }
                //$BDTXR,1,XXXXXXX,1,,68656C6C6FB1B1B6B7*10（后面加回车换行符\r\n）
                else if (strArray[0] == "$BDTXR")//说明接收到的是正确的指令
                {
                    


                    /***************************************************    内容解析    *************************************************************/

                    //接收次数加1
                    CRectimes++;
                    //if (CRectimes > CSendtimes) CSendtimes = CRectimes;
                    textBoxCSendtimes.Text = Convert.ToString(CSendtimes);
                    textBoxCRectimes.Text = Convert.ToString(CRectimes);
                    //解析指令
                    richTextBox5.AppendText(str);//将接收到的指令显示在富文本框5上面
                    richTextBox3.AppendText("\n" + DateTime.Now.ToString() + " 收到电文 " + "\n");
                    switch (int.Parse(strArray[1]))
                    {
                        case 1: richTextBox3.AppendText("信息类型：普通通信\n"); break;
                        case 2: richTextBox3.AppendText("信息类型：特快通信\n"); break;
                        case 3: richTextBox3.AppendText("信息类型：通播通信\n"); break;
                        case 4: richTextBox3.AppendText("信息类型：按照最新存入电文查询获得的通信\n"); break;
                        case 5: richTextBox3.AppendText("信息类型：按发信方地址查询获得的通信\n"); break;
                        default: break;
                    }
                    richTextBox3.AppendText("发信方地址：" + strArray[2] + "\n");
                    int codingflag = int.Parse(strArray[3]);
                    int startposition = 0;
                    switch (codingflag)
                    {
                        case 0: richTextBox3.AppendText("电文形式：汉字\n"); startposition = 0; break;
                        case 1: richTextBox3.AppendText("电文形式：代码\n"); startposition = 0; break;
                        case 2: richTextBox3.AppendText("电文形式：混合传输\n"); startposition = 2; break;
                        default: break;
                    }
                    richTextBox3.AppendText("发信时间：" + strArray[4] + "\n");

                    //转化电文内容                  
                    int strlength = strArray[5].Length;//获取字符串长度
                    byte[] byteArray = new byte[strlength / 2];//声明一个字节数组

                    //开始解析内容
                    int j = 0;
                    for (int i = startposition; i < strlength; i += 2)
                    {
                        byteArray[j] = Convert.ToByte(strArray[5].Substring(i, 2), 16);
                        j++;
                    }
                    string strtemp = System.Text.Encoding.Default.GetString(byteArray);
                    richTextBox3.AppendText("电文内容：" + strtemp + "\n");

                    /***************************************************    组织发送到平台的报文内容    *************************************************************/
                    string sendcard = strArray[2];
                    //发送内容
                    string sendContent = strArray[5];
                    //计算消息id总长度
                    int num_id = sendcard.Length + 1 + 14 + 1 + 3;
                    //计算内容总长度
                    int contentlen = sendContent.Length / 2;
                    //计算报文总长度
                    int totallen = 4 + 1 + 20 + 1 + num_id + 2 + contentlen;
                    //
                    byte[] sendarray = new byte[1000];
                    /************************  报文总长度   ********************************/
                    int numi = 0;
                    sendarray[numi++] = (byte)(totallen >> 24);
                    sendarray[numi++] = (byte)(totallen >> 16);
                    sendarray[numi++] = (byte)(totallen >> 8);
                    sendarray[numi++] = (byte)(totallen % 0XFF);
                    /************************  请求命令编码   ********************************/
                    sendarray[numi++] = 0X01;
                    /************************  TOKEN 20个字节   ********************************/
                    for (int i = 0; i < 20; i++)
                        sendarray[numi++] = 0X00;
                    /************************  消息id长度   ********************************/
                    sendarray[numi++] = (byte)num_id;
                    /************************  消息id   ********************************/
                    //终端编号
                    for (int i = 0; i < sendcard.Length; i++)
                        sendarray[numi++] = (byte)sendcard[i];
                    //
                    sendarray[numi++] = 0X5F;
                    //时间
                    DateTime now = DateTime.Now;
                    string strtime = now.ToString("yyyyMMddHHmmss"); // 自定义格式：20251130153045
                    for (int i = 0; i < strtime.Length; i++)
                        sendarray[numi++] = (byte)strtime[i];
                    //
                    sendarray[numi++] = 0X5F;
                    //序号
                    sendarray[numi++] = 0X30;
                    sendarray[numi++] = 0X30;
                    sendarray[numi++] = 0X30;
                    /************************  内容长度   ********************************/
                    sendarray[numi++] = (byte)(contentlen >> 8);
                    sendarray[numi++] = (byte)(contentlen % 0XFF);
                    /************************  内容   ********************************/
                    for (int i = 0; i < sendContent.Length; i += 2)
                        sendarray[numi++] = Convert.ToByte(strArray[7].Substring(i, 2), 16);
                    /***************************************************    TCP推送    *************************************************************/
                    // 2. TCP配置（目标IP和端口）
                    //string targetIp = "127.0.0.1"; // 替换为实际目标IP
                    //int targetPort = 8888;         // 替换为实际目标端口
                    string targetIp = "193.112.131.71"; // 替换为实际目标IP
                    int targetPort = 17512;         // 替换为实际目标端口
                    //
                    try
                    {
                        // 建立TCP连接并发送数据，发送完自动断开连接，释放资源
                        using (TcpClient tcpClient = new TcpClient())
                        {
                            // 连接到目标服务器
                            await tcpClient.ConnectAsync(targetIp, targetPort);
                            richTextBox3.AppendText($"已连接到服务器：{targetIp}:{targetPort}\r\n");

                            // 获取网络流（用于发送数据）
                            using (NetworkStream networkStream = tcpClient.GetStream())
                            {
                                //
                                await networkStream.WriteAsync(sendarray, 0, numi);
                                //
                                richTextBox3.AppendText("数据发送成功，已断开连接\r\n");
                            }
                        }
                    }
                    catch (SocketException ex)
                    {
                        richTextBox3.AppendText($"TCP连接/发送失败：{ex.Message}\r\n");
                    }
                    catch (IOException ex)
                    {
                        richTextBox3.AppendText($"网络流操作失败：{ex.Message}\r\n");
                    }
                    catch (Exception ex)
                    {
                        richTextBox3.AppendText($"异常：{ex.Message}\r\n");
                    }


                }
                //读取和解析卡号           
                else if (strArray[0] == "$BDICI")//说明接收到的是正确的指令
                {
                    //解析指令
                    richTextBox5.AppendText(str);//将接收到的指令显示在富文本框5上面
                    richTextBox1.Clear();//先清空富文本1
                    IC = strArray[1];
                    richTextBox1.AppendText("本机地址：" + strArray[1] + "\n");
                    textBoxIC.Text = strArray[1];
                    richTextBox1.AppendText("序列号：" + strArray[2] + "\n");
                    richTextBox1.AppendText("通播地址：" + strArray[3] + "\n");
                    richTextBox1.AppendText("服务频度：" + strArray[5] + "s" + "\n");
                    CARD_PINDU = int.Parse(strArray[5]);
                    if (CARD_PINDU <= 60)
                        CARD_PINDU = 60;
                    richTextBox1.AppendText("通信等级：" + strArray[6] + "\n");
                    if (strArray[7] == "N")
                        richTextBox1.AppendText("非加密" + "\n");
                    else
                        richTextBox1.AppendText("加密" + "\n");
                    switch (strArray[4])
                    {
                        case "0": richTextBox1.AppendText("指挥机" + "\n"); richTextBox1.AppendText("下属用户数" + strArray[8] + "\n"); break;
                        case "1": richTextBox1.AppendText("一类用户机" + "\n"); break;
                        case "2": richTextBox1.AppendText("二类用户机" + "\n"); break;
                        case "3": richTextBox1.AppendText("三类用户机" + "\n"); break;
                        case "4": richTextBox1.AppendText("指挥机(身份认证)" + "\n"); richTextBox1.AppendText("下属用户数" + strArray[8] + "\n"); break;
                        case "5": richTextBox1.AppendText("一类用户机(身份认证)" + "\n"); break;
                        case "6": richTextBox1.AppendText("二类用户机(身份认证)" + "\n"); break;
                        case "7": richTextBox1.AppendText("三类用户机(身份认证)" + "\n"); break;
                        default: break;
                    }
                }
                //读取和解析信号质量    
                else if (strArray[0] == "$BDBSI")//说明接收到的是正确的指令
                {
                    richTextBox4.AppendText(str);//将接收到的指令显示在富文本框上面          
                    labelXiangying.Text = strArray[1];
                    labelShicha.Text = strArray[2];
                    progressBar1.Value = Convert.ToInt16(strArray[3]);
                    progressBar2.Value = Convert.ToInt16(strArray[4]);
                    progressBar3.Value = Convert.ToInt16(strArray[5]);
                    progressBar4.Value = Convert.ToInt16(strArray[6]);
                    progressBar5.Value = Convert.ToInt16(strArray[7]);
                    progressBar6.Value = Convert.ToInt16(strArray[8]);
                    progressBar7.Value = Convert.ToInt16(strArray[9]);
                    progressBar8.Value = Convert.ToInt16(strArray[10]);
                    progressBar9.Value = Convert.ToInt16(strArray[11]);
                    progressBar10.Value = Convert.ToInt16(strArray[12]);
                }
                //读取和解析FKI                             
                else if (strArray[0] == "$BDFKI")//说明接收到的是正确的指令
                {
                    richTextBox5.AppendText(str);//将接收到的指令显示在富文本框5上面
                    if (strArray[2] == "Y")
                    {
                        richTextBox3.AppendText("申请成功" + "\n");
                        if (btnlocation.Text == "定位中")
                        {
                            LSendtimes++;
                            textBoxLSendtimes.Text = Convert.ToString(LSendtimes);
                        }
                        else if (btnCommunication.Text == "通信中")
                        {
                            CSendtimes++;
                            textBoxCSendtimes.Text = Convert.ToString(CSendtimes);
                        }
                    }
                    else richTextBox3.AppendText("申请失败" + "\n");
                    //解析剩余频度
                    int temp = int.Parse(strArray[5]);
                    timeCount = (temp / 100 * 60) + (temp % 100);
                }
                //获取时间           
                else if (strArray[0] == "$BDZDA")//说明接收到的是正确的指令
                {
                    //解析指令
                    richTextBox4.AppendText(str);//将接收到的指令显示在富文本框5上面
                    richTextBox8.Clear();//先清空富文本   
                    if (strArray[1] == "1")
                        richTextBox8.AppendText(strArray[2] + " " + strArray[5] + strArray[4] + strArray[3] + " ");
                    else if (strArray[1] == "2")
                        richTextBox8.AppendText(strArray[2] + " " + strArray[5] + strArray[4] + strArray[3] + " ");

                    switch (strArray[6])
                    {
                        case "0": richTextBox8.AppendText("0时区"); break;
                        case "1": richTextBox8.AppendText("西一区"); break;
                        case "2": richTextBox8.AppendText("西二区"); break;
                        case "3": richTextBox8.AppendText("西三区"); break;
                        case "4": richTextBox8.AppendText("西四区"); break;
                        case "5": richTextBox8.AppendText("西五区"); break;
                        case "6": richTextBox8.AppendText("西六区"); break;
                        case "7": richTextBox8.AppendText("西七区"); break;
                        case "8": richTextBox8.AppendText("西八区"); break;
                        case "9": richTextBox8.AppendText("西九区"); break;
                        case "10": richTextBox8.AppendText("西十区"); break;
                        case "11": richTextBox8.AppendText("西十一区"); break;
                        case "12": richTextBox8.AppendText("西十二区"); break;
                        case "-1": richTextBox8.AppendText("东一区"); break;
                        case "-2": richTextBox8.AppendText("东二区"); break;
                        case "-3": richTextBox8.AppendText("东三区"); break;
                        case "-4": richTextBox8.AppendText("东四区"); break;
                        case "-5": richTextBox8.AppendText("东五区"); break;
                        case "-6": richTextBox8.AppendText("东六区"); break;
                        case "-7": richTextBox8.AppendText("东七区"); break;
                        case "-8": richTextBox8.AppendText("东八区"); break;
                        case "-9": richTextBox8.AppendText("东九区"); break;
                        case "-10": richTextBox8.AppendText("东十区"); break;
                        case "-11": richTextBox8.AppendText("东十一区"); break;
                        case "-12": richTextBox8.AppendText("东十二区"); break;
                        default: break;
                    }
                }
                else
                {
                    richTextBox3.AppendText(str);//将接收到的指令显示在富文本框5上面
                }
            }
            catch { }
            //统计收发成功率
            try
            {
                LRate = ((double)LRectimes / (double)LSendtimes) * 100;
                CRate = (double)CRectimes / (double)CSendtimes * 100;
            }
            catch { }
            textBoxLrate.Text = Convert.ToString(LRate) + "%";
            textBoxCrate.Text = Convert.ToString(CRate) + "%";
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


        private void FORM_RD_Load(object sender, EventArgs e)
        {
            // 创建新窗体实例
            form_new = new FORM_RD();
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
            timer3.Enabled = false;
            // 窗体关闭后将窗体实例置空
            form_new = null;
        }


    }
}
