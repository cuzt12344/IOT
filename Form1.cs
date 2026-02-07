using IOT;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IOT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Width = 860;
            this.Height = 630;
        }

        public static SerialPort serial = new SerialPort();


        FORM_RN panel_rn;
        FORM_RD panel_rd;
        FORM_TC panel_tc;
        FORM_SB panel_sb;
        FORM_CAT panel_cat;
        FORM_TOOL panel_tool;
        FORM_DATATR panel_datatr;
        FORM_DATATR_TQ panel_datatr_tq;
        FORM_TTIOT panel_ttiot;
        FORM_RD3 panel_rd3;
        FORM_TQ panel_tq;
        FORM_XINBIAO panel_xinbiao;
        FORM_POWER panel_power;



        private async void OperateTestButtons(bool isVisible, string skipBtnName)
        {
            // 固定按钮列表（仅维护此处）
            var testButtons = new List<Button>
            {
                BTN_TESTRD3, BTN_TESTRN, BTN_TESTTC, BTN_TESTSB,
                BTN_TESTCAT, BTN_TOOL, BTN_DATATR, BTN_TTIOT,
                BTN_TESTXINBIAO, BTN_TESTTQ, BTN_DATATR_TQ, BTN_POWER,
                BTN_TESTRD
            };

            Button targetBtn = testButtons.FirstOrDefault(btn => btn?.Name == skipBtnName);
            if (isVisible == false)
            {
                targetBtn.Text = "测试中";
                targetBtn.Enabled = false;    // 不可点击
                targetBtn.TabStop = false;    // 取消焦点边框（不可选中）
            }

            // 核心逻辑：设置显示/隐藏，跳过指定按钮
            foreach (var btn in testButtons)
            {

                if (btn?.Name != skipBtnName)
                {
                    btn.Visible = isVisible;
                }
            }
            if (isVisible == false)
            { 
                await Task.Delay(300);
                targetBtn.Enabled = true;    // 不可点击
                targetBtn.TabStop = true;    // 取消焦点边框（不可选中）
                targetBtn.Focus();            // 仅让当前按钮获得焦点（避免多按钮高亮）
             }
            else
                await Task.Delay(100);

        }


        private void Form1_Load(object sender, EventArgs e)
        {
            this.IsMdiContainer = true;
            //BTN_RD_Click(null, null);

            //先清空列表框,装入串口号
            comboCom.Items.Clear();
            string[] comArray = SerialPort.GetPortNames();
            foreach (var item in comArray)
                comboCom.Items.Add(item);
            try
            { comboCom.SelectedIndex = 0; }
            catch { }
            //先清空列表框,装入波特率
            comboBaud.Items.Clear();
            string[] baudArray = { "115200", "9600", "19200", "4800"};
            foreach (var item in baudArray)
                comboBaud.Items.Add(item);
            /*  初始化时，波特率默认115200  */
            comboBaud.SelectedIndex = 0;
        }

        private void BTN_TESTRD_Click(object sender, EventArgs e)
        {
            if (BTN_TESTRD.Text == "测试二代RD")
            {
                /*  发送指令    */
                if (Form1.serial.IsOpen)
                {
                    /*  关闭其它测试按键    */
                    OperateTestButtons(false, "BTN_TESTRD");
                    //
                    BTN_TESTRD.Text = "测试中";
                    //创建新窗体实例
                    panel_rd = new FORM_RD();
                    //
                    panel_rd.MdiParent = this;
                    panel_rd.Parent = splitContainer1.Panel2;
                    panel_rd.Show();
                    //发送串口指令
                    string str1 = "AT+TESTRD\r\n";
                    Form1.serial.Write(str1);
                }
                else MessageBox.Show("请先连接串口");
            }
            else
            {
                /*  打开其它测试按键    */
                OperateTestButtons(true, "BTN_TESTRD");
                //
                BTN_TESTRD.Text = "测试二代RD";
                //关闭FORM
                panel_rd.Close();
            }
        }

        private void BTN_TESTRN_Click(object sender, EventArgs e)
        {
            if (BTN_TESTRN.Text == "测试RN")
            {
                /*  发送指令    */
                if (Form1.serial.IsOpen)
                {
                    /*  关闭其它测试按键    */
                    OperateTestButtons(false, "BTN_TESTRN");
                    //
                    BTN_TESTRN.Text = "测试中";
                    //创建新窗体实例
                    panel_rn = new FORM_RN();
                    //
                    panel_rn.MdiParent = this;
                    panel_rn.Parent = splitContainer1.Panel2;
                    panel_rn.Show();
                    //发送串口指令
                    string str1 = "AT+TESTRN\r\n";
                    Form1.serial.Write(str1);
                }
                else MessageBox.Show("请先连接串口");
            }
            else
            {
                /*  打开其它测试按键    */
                OperateTestButtons(true, "BTN_TESTRN");
                //
                BTN_TESTRN.Text = "测试RN";
                //关闭FORM
                panel_rn.Close();
            }
        }

        private void BTN_TESTCAT_Click(object sender, EventArgs e)
        {
            if (BTN_TESTCAT.Text == "测试4G")
            {
                /*  发送指令    */
                if (Form1.serial.IsOpen)
                {
                    /*  关闭其它测试按键    */
                    OperateTestButtons(false, "BTN_TESTCAT");
                    //
                    BTN_TESTCAT.Text = "测试中";
                    //创建新窗体实例
                    panel_cat = new FORM_CAT();
                    //
                    panel_cat.MdiParent = this;
                    panel_cat.Parent = splitContainer1.Panel2;
                    panel_cat.Show();
                    //发送串口指令
                    string str1 = "AT+TESTIOT\r\n";
                    Form1.serial.Write(str1);
                }
                else MessageBox.Show("请先连接串口");
            }
            else
            {
                /*  打开其它测试按键    */
                OperateTestButtons(true, "BTN_TESTCAT");
                //
                BTN_TESTCAT.Text = "测试4G";
                //关闭FORM
                panel_cat.Close();
            }
        }

        private void btnCom_Click(object sender, EventArgs e)
        {
            if (btnCom.Text == "未连接串口")
            {
                try
                {
                    //配置串口
                    serial.PortName = comboCom.SelectedItem.ToString();//串口号
                    serial.BaudRate = Convert.ToInt32(comboBaud.SelectedItem.ToString());//波特率
                    serial.Parity = Parity.None;//奇偶校验位 无
                    serial.StopBits = StopBits.One;//停止位 1位
                    serial.DataBits = 8;//数据位 8位
                    serial.ReadTimeout = 100;//读数据延时10ms
                    serial.WriteTimeout = 500;//写数据延时10ms
                    Form1.serial.Handshake = Handshake.None;//关闭流控制
                    serial.Encoding = Encoding.GetEncoding("gb2312");
                    serial.Open();
                    //关闭COM列表框和波特率列表框
                    comboCom.Enabled = false;
                    comboBaud.Enabled = false;
                    //按键显示已连接成功
                    btnCom.Text = "已连接√";
                }
                catch { MessageBox.Show("串口打开失败，请查询串口是否正常连接，模块供电是否正常"); }
            }
            else
            {
                //打开COM列表框和波特率列表框                                          
                comboBaud.Enabled = true;
                comboCom.Enabled = true;
                //关闭串口
                serial.Close();
                //按键显示未连接串口
                btnCom.Text = "未连接串口";
            }
        }

        private void BTN_TOOL_Click(object sender, EventArgs e)
        {
            if (BTN_TOOL.Text == "测试工具")
            {
                /*  关闭其它测试按键    */
                OperateTestButtons(false, "BTN_TOOL");
                //
                BTN_TOOL.Text = "测试中";
                //创建新窗体实例
                panel_tool = new FORM_TOOL();
                //
                panel_tool.MdiParent = this;
                panel_tool.Parent = splitContainer1.Panel2;
                panel_tool.Show();
                //发送串口指令
                string str1 = "\r\n";
                Form1.serial.Write(str1);
            }
            else
            {
                /*  打开其它测试按键    */
                OperateTestButtons(true, "BTN_TOOL");
                //
                BTN_TOOL.Text = "测试工具";
                //关闭FORM
                panel_tool.Close();
            }
        }

        private void BTN_TESTTC_Click(object sender, EventArgs e)
        {
            if (BTN_TESTTC.Text == "测试透传")
            {
                /*  发送指令    */
                if (Form1.serial.IsOpen)
                {
                    /*  关闭其它测试按键    */
                    OperateTestButtons(false, "BTN_TESTTC");
                    //
                    BTN_TESTTC.Text = "测试中";
                    //创建新窗体实例
                    panel_tc = new FORM_TC();
                    //
                    panel_tc.MdiParent = this;
                    panel_tc.Parent = splitContainer1.Panel2;
                    panel_tc.Show();
                    //发送串口指令
                    string str1 = "AT+TESTTC\r\n";
                    Form1.serial.Write(str1);
                }
                else MessageBox.Show("请先连接串口");
            }
            else
            {
                /*  打开其它测试按键    */
                OperateTestButtons(true, "BTN_TESTTC");
                //
                BTN_TESTTC.Text = "测试透传";
                //关闭FORM
                panel_tc.Close();
            }
        }

        private void BTN_TESTSB_Click(object sender, EventArgs e)
        {
            if (BTN_TESTSB.Text == "测试定时上报")
            {
                /*  发送指令    */
                if (Form1.serial.IsOpen)
                {
                    /*  关闭其它测试按键    */
                    OperateTestButtons(false, "BTN_TESTSB");
                    //
                    BTN_TESTSB.Text = "测试中";
                    //创建新窗体实例
                    panel_sb = new FORM_SB();
                    //
                    panel_sb.MdiParent = this;
                    panel_sb.Parent = splitContainer1.Panel2;
                    panel_sb.Show();
                    //发送串口指令
                    string str1 = "AT+TESTSB\r\n";
                    Form1.serial.Write(str1);
                }
                else MessageBox.Show("请先连接串口");
            }
            else
            {
                /*  打开其它测试按键    */
                OperateTestButtons(true, "BTN_TESTSB");
                //
                BTN_TESTSB.Text = "测试定时上报";
                //关闭FORM
                panel_sb.Close();
            }
        }

        private void BTN_DATATR_Click(object sender, EventArgs e)
        {
            if (BTN_DATATR.Text == "数传测试")
            {
                /*  发送指令    */
                if (Form1.serial.IsOpen)
                {
                    /*  关闭其它测试按键    */
                    OperateTestButtons(false, "BTN_DATATR");
                    //
                    BTN_DATATR.Text = "测试中";
                    //创建新窗体实例
                    panel_datatr = new FORM_DATATR();
                    //
                    panel_datatr.MdiParent = this;
                    panel_datatr.Parent = splitContainer1.Panel2;
                    panel_datatr.Show();
                    

                }
                else MessageBox.Show("请先连接串口");
            }
            else
            {
                /*  打开其它测试按键    */
                OperateTestButtons(true, "BTN_DATATR");
                //
                BTN_DATATR.Text = "数传测试";
                //关闭FORM
                panel_datatr.Close();
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //linkLabel1.LinkVisited = true;
            //Process.Start("https://shop386663243.taobao.com");
        }

        private void BTN_TTIOT_Click(object sender, EventArgs e)
        {
            if (BTN_TTIOT.Text == "TTIOT测试")
            {
                /*  发送指令    */
                if (Form1.serial.IsOpen)
                {
                    /*  关闭其它测试按键    */
                    OperateTestButtons(false, "BTN_TTIOT");
                    //
                    BTN_TTIOT.Text = "测试中";
                    //创建新窗体实例
                    panel_ttiot = new FORM_TTIOT();
                    //
                    panel_ttiot.MdiParent = this;
                    panel_ttiot.Parent = splitContainer1.Panel2;
                    panel_ttiot.Show();

                }
                else MessageBox.Show("请先连接串口");
            }
            else
            {
                /*  打开其它测试按键    */
                OperateTestButtons(true, "BTN_TTIOT");
                //
                BTN_TTIOT.Text = "TTIOT测试";
                //关闭FORM
                panel_ttiot.Close();
            }
        }

        private void BTN_TESTRD3_Click(object sender, EventArgs e)
        {
            if (BTN_TESTRD3.Text == "测试三代RD")
            {
                /*  发送指令    */
                if (Form1.serial.IsOpen)
                {
                    /*  关闭其它测试按键    */
                    OperateTestButtons(false, "BTN_TESTRD3");
                    //
                    BTN_TESTRD3.Text = "测试中";
                    //创建新窗体实例
                    panel_rd3 = new FORM_RD3();
                    //
                    panel_rd3.MdiParent = this;
                    panel_rd3.Parent = splitContainer1.Panel2;
                    panel_rd3.Show();
                    //发送串口指令
                    string str1 = "AT+TESTRD\r\n";
                    Form1.serial.Write(str1);

                }
                else MessageBox.Show("请先连接串口");
            }
            else
            {
                /*  打开其它测试按键    */
                OperateTestButtons(true, "BTN_TESTRD3");
                //
                BTN_TESTRD3.Text = "测试三代RD";
                //关闭FORM
                panel_rd3.Close();
            }
        }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //linkLabel1.LinkVisited = true;
            //Process.Start("https://shop386663243.taobao.com");
        }

        private void BTN_TESTXINBIAO_Click(object sender, EventArgs e)
        {
            if (BTN_TESTXINBIAO.Text == "测试信标")
            {
                /*  发送指令    */
                if (Form1.serial.IsOpen)
                {
                    /*  关闭其它测试按键    */
                    OperateTestButtons(false, "BTN_TESTXINBIAO");
                    //
                    BTN_TESTXINBIAO.Text = "测试中";
                    //创建新窗体实例
                    panel_xinbiao = new FORM_XINBIAO();
                    //
                    panel_xinbiao.MdiParent = this;
                    panel_xinbiao.Parent = splitContainer1.Panel2;
                    panel_xinbiao.Show();

                }
                else MessageBox.Show("请先连接串口");
            }
            else
            {
                /*  打开其它测试按键    */
                OperateTestButtons(true, "BTN_TESTXINBIAO");
                //
                BTN_TESTXINBIAO.Text = "测试信标";
                //关闭FORM
                panel_xinbiao.Close();
            }
        }

        private void comboCom_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void BTN_TESTTQ_Click(object sender, EventArgs e)
        {
            if (BTN_TESTTQ.Text == "测试TQ")
            {
                /*  发送指令    */
                if (Form1.serial.IsOpen)
                {
                    /*  关闭其它测试按键    */
                    OperateTestButtons(false, "BTN_TESTTQ");
                    //
                    BTN_TESTTQ.Text = "测试中";
                    //创建新窗体实例
                    panel_tq = new FORM_TQ();
                    //
                    panel_tq.MdiParent = this;
                    panel_tq.Parent = splitContainer1.Panel2;
                    panel_tq.Show();
                    //发送串口指令
                    string str1 = "AT+TESTRD\r\n";
                    Form1.serial.Write(str1);
                }
                else MessageBox.Show("请先连接串口");
            }
            else
            {
                /*  打开其它测试按键    */
                OperateTestButtons(true, "BTN_TESTTQ");
                //
                BTN_TESTTQ.Text = "测试TQ";
                //关闭FORM
                panel_tq.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (BTN_POWER.Text == "续航计算")
            {
                /*  发送指令    */
                if (Form1.serial.IsOpen)
                {
                    /*  关闭其它测试按键    */
                    OperateTestButtons(false, "BTN_POWER");
                    //
                    BTN_POWER.Text = "测试中";
                    //创建新窗体实例
                    panel_power = new FORM_POWER();
                    //
                    panel_power.MdiParent = this;
                    panel_power.Parent = splitContainer1.Panel2;
                    panel_power.Show();

                }
                else MessageBox.Show("请先连接串口");
            }
            else
            {
                /*  打开其它测试按键    */
                OperateTestButtons(true, "BTN_POWER");
                //
                BTN_POWER.Text = "续航计算";
                //关闭FORM
                panel_power.Close();
            }
        }

        private void TQ_BTN_DATATR_Click_(object sender, EventArgs e)
        {
            if (BTN_DATATR_TQ.Text == "TQ数传测试")
            {
                /*  发送指令    */
                if (Form1.serial.IsOpen)
                {
                    /*  关闭其它测试按键    */
                    OperateTestButtons(false, "BTN_DATATR_TQ");
                    //
                    BTN_DATATR_TQ.Text = "测试中";
                    //创建新窗体实例
                    panel_datatr_tq = new FORM_DATATR_TQ();
                    //
                    panel_datatr_tq.MdiParent = this;
                    panel_datatr_tq.Parent = splitContainer1.Panel2;
                    panel_datatr_tq.Show();


                }
                else MessageBox.Show("请先连接串口");
            }
            else
            {
                /*  打开其它测试按键    */
                OperateTestButtons(true, "BTN_DATATR_TQ");
                //
                BTN_DATATR_TQ.Text = "TQ数传测试";
                //关闭FORM
                panel_datatr_tq.Close();
            }
        }

        private void comboBaud_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

public static class SerialCommon
{
    // 【核心新增】委托：接收不同调用方的DATAPROCESS方法
    public static Action<string> DataProcessHandler;

    // 你原有OnDataReceived函数（仅新增2行标注的代码）
    public static void OnDataReceived2(object sender, SerialDataReceivedEventArgs e, Form currentForm)
    {
        // 第一层：原子校验（判断后立即用变量锁定状态，避免竞态）
        bool isFormValid = currentForm != null && !currentForm.IsDisposed && currentForm.IsHandleCreated;
        SerialPort serial = sender as SerialPort;
        bool isSerialValid = serial != null && serial.IsOpen;

        if (!isFormValid || !isSerialValid) return;

        if (currentForm.IsDisposed)
        {
            Console.WriteLine("目标窗体已销毁，停止处理");
            return;
        }
        if (serial == null || !serial.IsOpen)
            return;
        if (currentForm == null || !currentForm.IsHandleCreated || currentForm.IsDisposed)
            return;

        try
        {
            serial.ReadTimeout = 500; // 防止读取阻塞
            string str = serial.ReadLine();

            // 第二层：跨线程操作前二次校验 + 用BeginInvoke（非阻塞）
            if (currentForm.IsDisposed || !currentForm.IsHandleCreated) return;
            currentForm.BeginInvoke(new Action(() =>
            {
                // 第三层：执行前最终校验
                if (currentForm.IsDisposed) return;
                DataProcessHandler?.Invoke(str);
            }));
        }
        // 捕获所有致命异常，杜绝崩溃
        catch (ObjectDisposedException) { return; }
        catch (InvalidOperationException) { return; }
        catch (TimeoutException) { return; } // 读取超时正常忽略
        catch (Exception) { return; }
    }

    private static readonly object _cleanupLock = new object();
    [DllImport("user32.dll")]
    private static extern bool PostQuitMessage(int nExitCode);

    // P/Invoke：销毁窗口/控件句柄（正确写法）
    [DllImport("user32.dll")]
    private static extern bool DestroyWindow(IntPtr hWnd);

    // 其他DllImport方法同理，均需直接修饰“static extern方法”
    [DllImport("user32.dll")]
    private static extern bool DisableWindow(IntPtr hWnd, bool bDisable);

    [DllImport("user32.dll")]
    private static extern bool PeekMessage(out MSG lpMsg, IntPtr hWnd, uint wMsgMin, uint wMsgMax, uint wRemoveMsg);

    // 消息结构体（用于清空消息队列）
    private struct MSG
    {
        public IntPtr hwnd;
        public uint message;
        public IntPtr wParam;
        public IntPtr lParam;
        public uint time;
        public System.Drawing.Point pt;
    }

    /// <summary>
    /// 终极清理：底层阻断所有回调+清空消息队列+销毁句柄
    /// </summary>
    public static void CleanupFormOnClosed<TForm>(ref CancellationTokenSource cts,
                                                 ref TForm formInstance) where TForm : Form
    {
        if (formInstance == null) return;

        lock (_cleanupLock)
        {
            try
            {
                // ========== 1. 禁用窗体+所有控件（底层阻断消息响应） ==========
                if (formInstance.Handle != IntPtr.Zero)
                {
                    DisableWindow(formInstance.Handle, true); // 禁用窗体，不响应任何消息
                }
                foreach (Control ctrl in formInstance.Controls)
                {
                    if (ctrl.Handle != IntPtr.Zero)
                    {
                        DisableWindow(ctrl.Handle, true); // 禁用控件，阻断回调触发
                    }
                }

                // ========== 2. 清空窗体消息队列（关键：移除已入队的回调消息） ==========
                ClearMessageQueue(formInstance.Handle);

                // ========== 3. 终止后台任务+UI线程 ==========
                if (cts != null)
                {
                    cts.Cancel(true);
                    cts.Dispose();
                    cts = null;
                }
                Thread uiThread = formInstance.Tag as Thread;
                if (uiThread != null && uiThread.IsAlive)
                {
                    try
                    {
                        PostQuitMessage(0);
                        uiThread.Abort();
                    }
                    catch (ThreadAbortException)
                    {
                        Thread.ResetAbort();
                    }
                }

                // ========== 4. 解绑所有事件+销毁句柄 ==========
                UnbindAllEvents(formInstance);
                foreach (Control ctrl in formInstance.Controls)
                {
                    UnbindAllEvents(ctrl);
                    if (ctrl.Handle != IntPtr.Zero)
                    {
                        DestroyWindow(ctrl.Handle); // 销毁控件句柄，让回调访问失败
                    }
                    ctrl.Dispose();
                }

                // ========== 5. 销毁窗体+置空 ==========
                if (formInstance.Handle != IntPtr.Zero)
                {
                    DestroyWindow(formInstance.Handle);
                }
                formInstance.Controls.Clear();
                formInstance.Dispose();
                formInstance = null;
            }
            catch
            {
                // 兜底捕获所有异常
            }
        }
    }

    /// <summary>
    /// 清空窗体的消息队列（移除所有待处理的回调消息）
    /// </summary>
    private static void ClearMessageQueue(IntPtr hWnd)
    {
        MSG msg;
        // 循环移除所有已入队的消息
        while (PeekMessage(out msg, hWnd, 0, 0, 1)) { }
    }

    /// <summary>
    /// 解绑所有事件（原有逻辑）
    /// </summary>
    private static void UnbindAllEvents(Control control)
    {
        if (control == null) return;
        FieldInfo[] fields = control.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        foreach (FieldInfo field in fields)
        {
            if (field.Name.EndsWith("Event") && typeof(Delegate).IsAssignableFrom(field.FieldType))
            {
                field.SetValue(control, null);
            }
        }
        PropertyInfo eventsProp = control.GetType().GetProperty("Events", BindingFlags.Instance | BindingFlags.NonPublic);
        if (eventsProp != null)
        {
            ((EventHandlerList)eventsProp.GetValue(control))?.Dispose();
        }
    }
}