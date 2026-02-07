using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IOT
{
    public partial class FORM_RD3 : Form
    {
        private FORM_RD3 form_new;
        int LSendtimes = 0, LRectimes = 0, CSendtimes = 0, CRectimes = 0, timeCount, CARD_PINDU = 60;
        double LRate = 0, CRate = 0;
        string IC = "", strCCTXA = "";
        byte[] byteArray_ALL;

        public static async System.Threading.Tasks.Task mydelay(int mm)
        {
            if (mm <= 0) return;
            await System.Threading.Tasks.Task.Delay(mm);
        }

        private void btnCommunication_Click(object sender, EventArgs e)
        {
            IC = textBoxIC.Text;
            if (IC == "")
                MessageBox.Show("请先输入接收卡号，卡号为≤8数字");
            else
            {
                if (btnCommunication.Text == "连续通信")
                {
                    if (Form1.serial.IsOpen)
                    {
                        //代码编码
                        if (CB_BIANMALEIXING.SelectedIndex == 2)
                        {
                            //读取文本框中的字符串，合并成要发送的内容
                            string str = richTextcommunication.Text;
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
                            //string strfinal = richTextcommunication.Text;
                            strfinal = "CCTCQ," + textBoxIC.Text +
                                "," + CB_PINDIAN.SelectedIndex.ToString() +
                                "," + CB_RUZHANQUEREN.SelectedIndex.ToString() +
                                "," + CB_BIANMALEIXING.SelectedIndex.ToString() +
                                "," + strfinal + ",0";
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
                            //组合所有语句
                            strCCTXA = "$" + strfinal + "*" + strtemp2 + "\r\n";
                        }
                        //汉字编码
                        else if (CB_BIANMALEIXING.SelectedIndex == 1)
                        {
                            //读取文本框中的字符串，合并成要发送的内容
                            string str = richTextcommunication.Text;
                            //
                            string strfinal = "CCTCQ," + textBoxIC.Text +
                                "," + CB_PINDIAN.SelectedIndex.ToString() +
                                "," + CB_RUZHANQUEREN.SelectedIndex.ToString() +
                                "," + CB_BIANMALEIXING.SelectedIndex.ToString() +
                                "," + str + ",0";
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
                            //组合所有语句
                            strCCTXA = "$" + strfinal + "*" + strtemp2 + "\r\n";
                        }
                        //锁定富文本框，不让修改
                        textBoxIC.ReadOnly = true;
                        richTextcommunication.ReadOnly = true;
                        //串口发送指令
                        byteArray_ALL = System.Text.Encoding.Default.GetBytes(strCCTXA);
                        Form1.serial.Write(byteArray_ALL, 0, byteArray_ALL.Length);
                        richTextBox5.AppendText(strCCTXA);//将发送的指令显示的富文本框上面                   
                        richTextBox3.AppendText("\n" + DateTime.Now.ToString() + " 发送信息 " + "\n");
                        //richTextBox3.AppendText("发送的内容为:" + richTextcommunication.Text + "\n");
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

        private void richTextcommunication_TextChanged(object sender, EventArgs e)
        {
            string str = richTextcommunication.Text;
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(str);
            int fontsize = byteArray.Length;
            LABEL_FONTSIZE.Text = fontsize.ToString();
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

        private void button5_Click(object sender, EventArgs e)
        {
            IC = textBoxIC2.Text;
            if (IC == "" || (IC.Length != 7 && IC.Length != 8))
                MessageBox.Show("请先输入接收卡号，为7/8位数字");
            else
            {
                if (Form1.serial.IsOpen)
                {
                    //读取文本框中的字符串，合并成要发送的内容
                    string str = "AT+TIME=" + RTB_PINDU.Text + "=";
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
                    strfinal = "CCTCQ," + textBoxIC2.Text +
                        "," + CB_PINDIAN.SelectedIndex.ToString() +
                        "," + CB_RUZHANQUEREN.SelectedIndex.ToString() +
                        "," + CB_BIANMALEIXING.SelectedIndex.ToString() +
                        "," + strfinal + ",0";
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
                    //组合所有语句
                    strCCTXA = "$" + strfinal + "*" + strtemp2 + "\r\n";               
                    //串口发送指令
                    byteArray_ALL = System.Text.Encoding.Default.GetBytes(strCCTXA);
                    Form1.serial.Write(byteArray_ALL, 0, byteArray_ALL.Length);
                    richTextBox5.AppendText(strCCTXA);//将发送的指令显示的富文本框上面                   
                    richTextBox3.AppendText("\n" + DateTime.Now.ToString() + " 发送信息到平台 " + "\n");
                }
                else MessageBox.Show("请先连接串口");
             }
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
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

                    }
                    else MessageBox.Show("请先连接串口");
                }
                //如果用户点击了连续通信，就在归零后重新申请
                if (timeCount == 0 && (btnCommunication.Text == "通信中"))
                {
                    if (Form1.serial.IsOpen)
                    {
                        //串口发送指令
                        Form1.serial.Write(byteArray_ALL, 0, byteArray_ALL.Length);
                        richTextBox5.AppendText(strCCTXA);//将发送的指令显示的富文本框4上面                   
                        richTextBox3.AppendText("\n\n" + DateTime.Now.ToString() + " 发送信息到平台 " + "\n");
                    }
                    else MessageBox.Show("请先连接串口");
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

        private void BTN_BBMODE_Click(object sender, EventArgs e)
        {
            string str = "$RDBBMODE,1,0,1,0,1,15\r\n";
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                Form1.serial.Write(str);
                richTextBox5.AppendText(str);//将发送的指令显示的富文本框4上面                            
            }
            else MessageBox.Show("请先连接串口");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string str = "$RDBBMODE\r\n";
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                Form1.serial.Write(str);
                richTextBox5.AppendText(str);//将发送的指令显示的富文本框4上面                            
            }
            else MessageBox.Show("请先连接串口");
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void CB_BIANMALEIXING_SelectedIndexChanged(object sender, EventArgs e)
        {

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

        private void BTN_TESTRN_Click(object sender, EventArgs e)
        {
            if (Form1.serial.IsOpen)
            {
                string str1 = "AT+TESTRN\r\n";
                //发送串口指令
                Form1.serial.Write(str1);
                richTextBox5.AppendText(str1);//将发送的指令显示的富文本框4上面                            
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


        private void btnICRead_Click(object sender, EventArgs e)
        {
            string str = "$CCICR,0,00*68\r\n";
            if (Form1.serial.IsOpen)
            {
                //发送串口指令
                Form1.serial.Write(str);
                richTextBox5.AppendText(str);//将发送的指令显示的富文本框4上面                            
            }
            else MessageBox.Show("请先连接串口");
        }

        private void btnSNR_Click(object sender, EventArgs e)
        {
            string str = "$CCRMO,PWI,2,2*32\r\n";
            if (Form1.serial.IsOpen)
            {
                //发送指令
                Form1.serial.Write(str);
                richTextBox5.AppendText(str);//将发送的指令显示的富文本框4上面                    
            }
            else MessageBox.Show("请先连接串口");
        }

        private void CB_PINDIAN_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private async void DATAPROCESS(string str)
        {
            try
            {
                string[] strArray = str.Split(',', '*');//字符串分割
                //读取和解析信号质量    
                if (strArray[0] == "$BDPWI")
                {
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
                    //将接收到的指令显示在富文本框上面 
                    richTextBox4.AppendText(str);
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
                        temp_value = int.Parse(strArray[xuhao + 1]);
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
                //
                else if (strArray[0] == "$RDBBMODE")
                {
                    //
                    richTextBox3.AppendText(str);
                    //
                    if (strArray[1] == "3")
                        richTextBox3.AppendText("操作类型：返回" + "\n");
                    //
                    if (strArray[2] == "0")
                        richTextBox3.AppendText("工作模式：对天实用" + "\n");
                    //
                    if (strArray[3] == "0")
                        richTextBox3.AppendText("指挥功能：关闭" + "\n");
                    else if (strArray[3] == "1")
                        richTextBox3.AppendText("指挥功能：开启" + "\n");
                    //
                    if (strArray[4] == "0")
                        richTextBox3.AppendText("入站速率：自适应.已经配置成功!!!" + "\n");
                    else if (strArray[4] == "1")
                        richTextBox3.AppendText("入站速率：以最大速率入站" + "\n");
                    //
                    if (strArray[5] == "0")
                        richTextBox3.AppendText("捕获并行度：8并行度" + "\n");
                    //
                    richTextBox3.AppendText("捕获空闲时间：" + strArray[6] + "s\n");

                }
                //读取和解析卡号           
                else if (strArray[0] == "$BDICP")
                {
                    //解析指令
                    richTextBox5.AppendText(str);//将接收到的指令显示在富文本框5上面
                    richTextBox1.Clear();//先清空富文本1
                    //
                    IC = strArray[1];
                    string IC_F = IC.Substring(0, 1);//提取第一个字符
                    richTextBox1.AppendText("本机地址：" + strArray[1] + "\n");
                    //如果是北二卡
                    if (IC.Length == 5 || IC.Length == 6)
                    {
                        textBoxIC.Text = IC;
                        CB_PINDIAN.SelectedIndex = 1;
                    }
                    else if (IC.Length == 7)
                    {
                        textBoxIC.Text = IC;
                        CB_PINDIAN.SelectedIndex = 2;
                    }
                    else
                    {
                        textBoxIC.Text = "15950041";
                        CB_PINDIAN.SelectedIndex = 2;
                    }

                    //
                    richTextBox1.AppendText("通播地址：" + strArray[2] + "\n");
                    //
                    if (strArray[3] == "0")
                        richTextBox1.AppendText("授启类型：非授启" + "\n");
                    else
                        richTextBox1.AppendText("授启类型：授启" + "\n");
                    //
                    if (strArray[4] == "1")
                        richTextBox1.AppendText("用户标识：北斗一号用户" + "\n");
                    else if (strArray[4] == "2")
                        richTextBox1.AppendText("用户标识：北斗二号用户" + "\n");
                    else if (strArray[4] == "3")
                        richTextBox1.AppendText("用户标识：北斗三号用户" + "\n");
                    //
                    if (strArray[5] == "0")
                        richTextBox1.AppendText("服务标记：服务启动" + "\n");
                    else
                        richTextBox1.AppendText("服务标记：服务暂停" + "\n");
                    //
                    if (strArray[6] == "E")
                        richTextBox1.AppendText("保密标识：加密" + "\n");
                    else if (strArray[6] == "N")
                        richTextBox1.AppendText("保密标识：非密" + "\n");
                    //
                    if (strArray[7] == "1")
                        richTextBox1.AppendText("终端类型：指挥型" + "\n");
                    else if (strArray[7] == "2")
                        richTextBox1.AppendText("终端类型：兼收型" + "\n");
                    else if (strArray[7] == "3")
                        richTextBox1.AppendText("终端类型：普通型" + "\n");
                    //
                    if (strArray[9] == "0")
                        richTextBox1.AppendText("军/民标识：军用" + "\n");
                    else if (strArray[9] == "1")
                        richTextBox1.AppendText("军/民标识：民用" + "\n");
                    //
                    if (strArray[10] == "0")
                        richTextBox1.AppendText("军民交互标识：无此权限" + "\n");
                    else if (strArray[10] == "1")
                        richTextBox1.AppendText("军民交互标识：有此权限" + "\n");
                    //
                    if (strArray[11] == "0")
                        richTextBox1.AppendText("我国/友国标识：我国" + "\n");
                    else if (strArray[11] == "1")
                        richTextBox1.AppendText("我国/友国标识：友国" + "\n");
                    //
                    if (strArray[12] == "1")
                        richTextBox1.AppendText("用户优先级：特级" + "\n");
                    else if (strArray[12] == "2")
                        richTextBox1.AppendText("用户优先级：高级" + "\n");
                    else if (strArray[12] == "3")
                        richTextBox1.AppendText("用户优先级：普通" + "\n");
                    //
                    if (strArray[13] == "0")
                        richTextBox1.AppendText("RD区域服务能力权限：无此权限" + "\n");
                    else if (strArray[13] == "1")
                        richTextBox1.AppendText("RD区域服务能力权限：有此权限" + "\n");
                    //
                    richTextBox1.AppendText("RD区域服务频度：" + strArray[14] + "s" + "\n");
                    CARD_PINDU = Convert.ToInt16(strArray[14]);
                    //
                    if (strArray[15] == "1")
                        richTextBox1.AppendText("RD区域通信长度等级：1级" + "\n");
                    else if (strArray[15] == "2")
                        richTextBox1.AppendText("RD区域通信长度等级：2级" + "\n");
                    else if (strArray[15] == "3")
                        richTextBox1.AppendText("RD区域通信长度等级：3级" + "\n");
                    else if (strArray[15] == "4")
                        richTextBox1.AppendText("RD区域通信长度等级：4级" + "\n");
                    else if (strArray[15] == "5")
                        richTextBox1.AppendText("RD区域通信长度等级：5级" + "\n");
                    //
                    if (strArray[17] == "0")
                        richTextBox1.AppendText("RD全球短报文交互权限：无此权限" + "\n");
                    else if (strArray[17] == "1")
                        richTextBox1.AppendText("RD全球短报文交互权限：有此权限" + "\n");
                    //
                    richTextBox1.AppendText("RD全球服务频度：" + strArray[18] + "s\n");
                    //
                    if (strArray[19] == "1")
                        richTextBox1.AppendText("RD全球通信长度等级：1级" + "\n");
                    else if (strArray[19] == "2")
                        richTextBox1.AppendText("RD全球通信长度等级：2级" + "\n");
                    //
                    richTextBox1.AppendText("下属用户数：" + strArray[20] + "\n");

                }

                //读取和解析FKI                             
                else if (strArray[0] == "$BDFKI")//说明接收到的是正确的指令
                {
                    richTextBox5.AppendText(str);//将接收到的指令显示在富文本框5上面
                    if (strArray[3] == "Y")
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
                    if (temp == 0)
                        timeCount = CARD_PINDU;
                    else
                        timeCount = (temp / 100 * 60) + (temp % 100);
                }
                //
                else if (strArray[0] == "$BDTCI")//说明接收到的是正确的指令
                {
                    //接收次数加1
                    CRectimes++;
                    //if (CRectimes > CSendtimes) CSendtimes = CRectimes;
                    textBoxCSendtimes.Text = Convert.ToString(CSendtimes);
                    textBoxCRectimes.Text = Convert.ToString(CRectimes);
                    //解析指令
                    richTextBox5.AppendText(str);//将接收到的指令显示在富文本框5上面
                    richTextBox3.AppendText("\n" + DateTime.Now.ToString() + " 收到电文 " + "\n");
                    //发信方地址
                    richTextBox3.AppendText("发信方地址：" + strArray[1] + "\n");
                    //转化电文内容                  
                    int strlength = strArray[7].Length;//获取字符串长度
                    byte[] byteArray = new byte[strlength / 2];//声明一个字节数组

                    //开始解析内容
                    int j = 0;
                    for (int i = 0; i < strlength; i += 2)
                    {
                        byteArray[j] = Convert.ToByte(strArray[7].Substring(i, 2), 16);
                        j++;
                    }
                    string strtemp = System.Text.Encoding.Default.GetString(byteArray);
                    richTextBox3.AppendText("电文内容：" + strtemp + "\n");

                }
                //读取                             
                else if (strArray[0] == "$OK")
                {
                    richTextBox5.AppendText(str);
                }

                //读取                             
                else if (strArray[0] == "$BDIBD" || strArray[0] == "$BDOBD")
                {
                    richTextBox5.AppendText(str);
                }
                else
                {
                    richTextBox3.AppendText(str);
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

        public FORM_RD3()
        {
            InitializeComponent();
        }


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

        private void FORM_RD3_Load(object sender, EventArgs e)
        {
            // 创建新窗体实例
            form_new = new FORM_RD3();
            //清空串口缓存
            Form1.serial.DiscardInBuffer();
            Form1.serial.DiscardOutBuffer();
            /*****************************************  串口接收线程    *********************************************/
            // 绑定 DataReceived 事件
            Form1.serial.DataReceived += OnDataReceived;
            //配置窗体关闭事件
            this.FormClosed += FORM_FormClosed;
            this.FormClosing += YourForm_FormClosing;            //关闭暂时用不到的按键
            btnlocation.Enabled = false;
            //BTN_GETRDSSTIME.Enabled = false;
            //将频度等待时间设置成红色字体
            labelICTime.ForeColor = Color.Red;
            //先清空列表框,装入发送频点
            CB_PINDIAN.Items.Clear();
            string[] PINDIANArray = { "...", "LfO", "Lf1", "Lf2", "Lf4" };
            foreach (var item in PINDIANArray)
                CB_PINDIAN.Items.Add(item);
            //先清空列表框,装入入站确认申请
            CB_RUZHANQUEREN.Items.Clear();
            string[] RUZHANQUERENArray = { "...", "不需确认", "需确认" };
            foreach (var item in RUZHANQUERENArray)
                CB_RUZHANQUEREN.Items.Add(item);
            //先清空列表框,装入编码类型
            CB_BIANMALEIXING.Items.Clear();
            string[] BIANMALEIXINGArray = { "...", "...", "代码", "...", "...", "..." };
            foreach (var item in BIANMALEIXINGArray)
                CB_BIANMALEIXING.Items.Add(item);
            try
            {
                CB_PINDIAN.SelectedIndex = 2;
                CB_RUZHANQUEREN.SelectedIndex = 1;
                CB_BIANMALEIXING.SelectedIndex = 2;
                textBoxIC.Text = "15950041";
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
                /*   内容   */
                richTextcommunication.Text = "hello北斗";

            }
            catch { }

        }

        private void FORM_FormClosed(object sender, FormClosedEventArgs e)
        {
            timer3.Enabled = false;
            // 窗体关闭后将窗体实例置空
            form_new = null;
        }
    }
}
