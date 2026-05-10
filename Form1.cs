using System;
using System.Drawing;
using System.Windows.Forms;



namespace RememberGod
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        sbyte _index = -1;

        string GetWord()
        {
            string[] arr = { "الله اكبر", "الحمد لله", "سبحان الله", "لا اله الا الله", "لا حول ولا قوة الا بالله", "سبحان الله وبحمده", "سبحان الله العظيم" };

            _index++;
            
            if (_index == 7)
            {
                _index = 0;
            }
           
            return arr[_index];
        }

        byte _Seconds = 0;
        byte _Minutes = 0;

        byte _ReminderPeriod = 5;

        private void timer1_Tick(object sender, EventArgs e)
        {
            _Seconds++;

            if (_Seconds == 60)
            {
                _Seconds = 0;
                _Minutes++;

                if (_Minutes == _ReminderPeriod)
                {
                    _Minutes = 0;

                    notifyIcon1.Icon = SystemIcons.Application;

                    notifyIcon1.ShowBalloonTip(10000, "Time To Remember God", GetWord(), ToolTipIcon.Warning);
                }
            }
        }

        void SetCorrectRadioButton()
        {
            if (_ReminderPeriod == byte.Parse(rbFiveMinutes.Tag.ToString()))
            {
                rbFiveMinutes.Checked = true;
            }
            else if (_ReminderPeriod == byte.Parse(rbTenMinutes.Tag.ToString()))
            {
                rbTenMinutes.Checked = true;
            }
            else if (_ReminderPeriod == byte.Parse(rbFifteenMinutes.Tag.ToString()))
            {
                rbFifteenMinutes.Checked = true;
            }
            else if (_ReminderPeriod == byte.Parse(rbTwentyMinutes.Tag.ToString()))
            {
                rbTwentyMinutes.Checked = true;
            }
            else if (_ReminderPeriod == byte.Parse(rbThirtyMinutes.Tag.ToString()))
            {
                rbThirtyMinutes.Checked = true;
            }
            else if (_ReminderPeriod == byte.Parse(rbSixtyMinutes.Tag.ToString()))
            {
                rbSixtyMinutes.Checked = true;
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Hide();
            this.ShowInTaskbar = false;

            _ReminderPeriod = Properties.Settings.Default.LastPeriod;

            SetCorrectRadioButton();

            _Minutes = 0;
            _Seconds = 0;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.WindowsShutDown)
            {
                Properties.Settings.Default.LastPeriod = _ReminderPeriod;

                Properties.Settings.Default.Save();

                e.Cancel = false;
            }
            else
            {
                e.Cancel = true;
                this.Hide();
                this.ShowInTaskbar = false;
            }
        }

        void SetCheckedRadioButton(RadioButton rb)
        {
            if (rb.Checked)
            {
                _ReminderPeriod = byte.Parse(rb.Tag.ToString());
                _Seconds = 0;
                _Minutes = 0;
            }
        }

        private void HandelAllRadioButtons_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckedRadioButton((RadioButton)sender);
        }

        private void notifyIcon1_BalloonTipClicked(object sender, EventArgs e)
        {
            this.Visible = false;
            this.Show();
            this.ShowInTaskbar = true;
        }
    }
}
