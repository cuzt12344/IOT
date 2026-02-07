using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IOT
{
    public partial class FORM_POWER : Form
    {
        public FORM_POWER()
        {
            InitializeComponent();
        }

        //电池的总能量
        double BATTERY_CAP;

        private void FORM_POWER_Load(object sender, EventArgs e)
        {
            TB_POWER_RD.Text = "0.8";
            TB_POWER_RN.Text = "0.4";
            TB_POWER_SLEEP.Text = "0.01";
            textBox_gap.Text = "5";
            textBox_VOL.Text = "7.4";
            textBox_AH.Text = "3";
        }

        private void BTN_CALWH_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox_VOL.Text == "" || textBox_AH.Text == "")
                    MessageBox.Show("请先输入电池的规格");
                else
                {
                    //获取电池容量数据
                    double VOL = (double)Convert.ToDecimal(textBox_VOL.Text);
                    double AH = (double)Convert.ToDecimal(textBox_AH.Text);
                    BATTERY_CAP = VOL * AH;
                    textBox_CAP.Text = BATTERY_CAP.ToString();

                    //获取设备功耗
                    double POWER_RD = (double)Convert.ToDecimal(TB_POWER_RD.Text);
                    double POWER_RN = (double)Convert.ToDecimal(TB_POWER_RN.Text);
                    double POWER_MCU = (double)Convert.ToDecimal(TB_POWER_SLEEP.Text);
                    //
                    double POWER_TOTAL, hour_standby, day_standby;
                    /*****************************待机模式***********************/
                    //获取定时上报的分钟数
                    double MINUTE_SB = (double)Convert.ToDecimal(textBox_gap.Text);
                    //计算待机模式下的功耗和续航时间
                    POWER_TOTAL = POWER_RD + POWER_RN;
                    TB_POWER_STANDBY.Text = POWER_TOTAL.ToString();
                    hour_standby = BATTERY_CAP / POWER_TOTAL;
                    hour_standby = Math.Round(hour_standby, 3);
                    TB_STANDBY.Text = hour_standby.ToString();
                    day_standby = hour_standby / 24.0;
                    day_standby = Math.Round(day_standby, 3);
                    TB_DAY1.Text = day_standby.ToString();

                    /*****************************定时上报模式***********************/
                    //计算定时上报模式下的功耗和续航时间
                    POWER_TOTAL = POWER_MCU + ((POWER_RN * 30 + POWER_RD * 30 + 15 * 0.3) / (MINUTE_SB * 60));
                    TB_POWER_DSSB.Text = POWER_TOTAL.ToString();
                    hour_standby = BATTERY_CAP / POWER_TOTAL;
                    hour_standby = Math.Round(hour_standby, 3);
                    TB_DSSB.Text = hour_standby.ToString();
                    day_standby = hour_standby / 24.0;
                    day_standby = Math.Round(day_standby, 3);
                    TB_DAY2.Text = day_standby.ToString();

                    /*****************************定时上报模式***********************/
                    //计算定时上报模式下的功耗和续航时间
                    POWER_TOTAL = POWER_MCU + ((POWER_RN * 30 + POWER_RD * 60 + 15 * 0.6) / (MINUTE_SB * 60));
                    TB_POWER_DSSB_WAIT.Text = POWER_TOTAL.ToString();
                    hour_standby = BATTERY_CAP / POWER_TOTAL;
                    hour_standby = Math.Round(hour_standby, 3);
                    TB_DSSB_WAIT.Text = hour_standby.ToString();
                    day_standby = hour_standby / 24.0;
                    day_standby = Math.Round(day_standby, 3);
                    TB_DAY3.Text = day_standby.ToString();
                }
            }
            catch { }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
