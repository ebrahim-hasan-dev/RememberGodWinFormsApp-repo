namespace RememberGod
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.rbTwentyMinutes = new System.Windows.Forms.RadioButton();
            this.rbThirtyMinutes = new System.Windows.Forms.RadioButton();
            this.rbFiveMinutes = new System.Windows.Forms.RadioButton();
            this.rbTenMinutes = new System.Windows.Forms.RadioButton();
            this.rbSixtyMinutes = new System.Windows.Forms.RadioButton();
            this.rbFifteenMinutes = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Text = "notifyIcon1";
            this.notifyIcon1.Visible = true;
            this.notifyIcon1.BalloonTipClicked += new System.EventHandler(this.notifyIcon1_BalloonTipClicked);
            // 
            // rbTwentyMinutes
            // 
            this.rbTwentyMinutes.AutoSize = true;
            this.rbTwentyMinutes.BackColor = System.Drawing.Color.Black;
            this.rbTwentyMinutes.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbTwentyMinutes.ForeColor = System.Drawing.Color.Blue;
            this.rbTwentyMinutes.Location = new System.Drawing.Point(288, 122);
            this.rbTwentyMinutes.Name = "rbTwentyMinutes";
            this.rbTwentyMinutes.Size = new System.Drawing.Size(162, 25);
            this.rbTwentyMinutes.TabIndex = 1;
            this.rbTwentyMinutes.Tag = "20";
            this.rbTwentyMinutes.Text = "Twenty Minutes";
            this.rbTwentyMinutes.UseVisualStyleBackColor = false;
            this.rbTwentyMinutes.CheckedChanged += new System.EventHandler(this.HandelAllRadioButtons_CheckedChanged);
            // 
            // rbThirtyMinutes
            // 
            this.rbThirtyMinutes.AutoSize = true;
            this.rbThirtyMinutes.BackColor = System.Drawing.Color.Black;
            this.rbThirtyMinutes.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbThirtyMinutes.ForeColor = System.Drawing.Color.Blue;
            this.rbThirtyMinutes.Location = new System.Drawing.Point(288, 202);
            this.rbThirtyMinutes.Name = "rbThirtyMinutes";
            this.rbThirtyMinutes.Size = new System.Drawing.Size(156, 25);
            this.rbThirtyMinutes.TabIndex = 2;
            this.rbThirtyMinutes.Tag = "30";
            this.rbThirtyMinutes.Text = "Thirty Minutes";
            this.rbThirtyMinutes.UseVisualStyleBackColor = false;
            this.rbThirtyMinutes.CheckedChanged += new System.EventHandler(this.HandelAllRadioButtons_CheckedChanged);
            // 
            // rbFiveMinutes
            // 
            this.rbFiveMinutes.AutoSize = true;
            this.rbFiveMinutes.BackColor = System.Drawing.Color.Black;
            this.rbFiveMinutes.Checked = true;
            this.rbFiveMinutes.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbFiveMinutes.ForeColor = System.Drawing.Color.Blue;
            this.rbFiveMinutes.Location = new System.Drawing.Point(51, 122);
            this.rbFiveMinutes.Name = "rbFiveMinutes";
            this.rbFiveMinutes.Size = new System.Drawing.Size(138, 25);
            this.rbFiveMinutes.TabIndex = 3;
            this.rbFiveMinutes.TabStop = true;
            this.rbFiveMinutes.Tag = "5";
            this.rbFiveMinutes.Text = "Five Minutes";
            this.rbFiveMinutes.UseVisualStyleBackColor = false;
            this.rbFiveMinutes.CheckedChanged += new System.EventHandler(this.HandelAllRadioButtons_CheckedChanged);
            // 
            // rbTenMinutes
            // 
            this.rbTenMinutes.AutoSize = true;
            this.rbTenMinutes.BackColor = System.Drawing.Color.Black;
            this.rbTenMinutes.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbTenMinutes.ForeColor = System.Drawing.Color.Blue;
            this.rbTenMinutes.Location = new System.Drawing.Point(51, 202);
            this.rbTenMinutes.Name = "rbTenMinutes";
            this.rbTenMinutes.Size = new System.Drawing.Size(133, 25);
            this.rbTenMinutes.TabIndex = 4;
            this.rbTenMinutes.Tag = "10";
            this.rbTenMinutes.Text = "Ten Minutes";
            this.rbTenMinutes.UseVisualStyleBackColor = false;
            this.rbTenMinutes.CheckedChanged += new System.EventHandler(this.HandelAllRadioButtons_CheckedChanged);
            // 
            // rbSixtyMinutes
            // 
            this.rbSixtyMinutes.AutoSize = true;
            this.rbSixtyMinutes.BackColor = System.Drawing.Color.Black;
            this.rbSixtyMinutes.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbSixtyMinutes.ForeColor = System.Drawing.Color.Blue;
            this.rbSixtyMinutes.Location = new System.Drawing.Point(288, 282);
            this.rbSixtyMinutes.Name = "rbSixtyMinutes";
            this.rbSixtyMinutes.Size = new System.Drawing.Size(145, 25);
            this.rbSixtyMinutes.TabIndex = 5;
            this.rbSixtyMinutes.Tag = "60";
            this.rbSixtyMinutes.Text = "Sixty Minutes";
            this.rbSixtyMinutes.UseVisualStyleBackColor = false;
            this.rbSixtyMinutes.CheckedChanged += new System.EventHandler(this.HandelAllRadioButtons_CheckedChanged);
            // 
            // rbFifteenMinutes
            // 
            this.rbFifteenMinutes.AutoSize = true;
            this.rbFifteenMinutes.BackColor = System.Drawing.Color.Black;
            this.rbFifteenMinutes.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbFifteenMinutes.ForeColor = System.Drawing.Color.Blue;
            this.rbFifteenMinutes.Location = new System.Drawing.Point(51, 282);
            this.rbFifteenMinutes.Name = "rbFifteenMinutes";
            this.rbFifteenMinutes.Size = new System.Drawing.Size(162, 25);
            this.rbFifteenMinutes.TabIndex = 6;
            this.rbFifteenMinutes.Tag = "15";
            this.rbFifteenMinutes.Text = "Fifteen Minutes";
            this.rbFifteenMinutes.UseVisualStyleBackColor = false;
            this.rbFifteenMinutes.CheckedChanged += new System.EventHandler(this.HandelAllRadioButtons_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Lime;
            this.label1.Location = new System.Drawing.Point(84, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(273, 34);
            this.label1.TabIndex = 7;
            this.label1.Text = "Remind Me Every";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(496, 365);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.rbFifteenMinutes);
            this.Controls.Add(this.rbSixtyMinutes);
            this.Controls.Add(this.rbTenMinutes);
            this.Controls.Add(this.rbFiveMinutes);
            this.Controls.Add(this.rbThirtyMinutes);
            this.Controls.Add(this.rbTwentyMinutes);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(514, 412);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(514, 412);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Remember God";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.RadioButton rbTwentyMinutes;
        private System.Windows.Forms.RadioButton rbThirtyMinutes;
        private System.Windows.Forms.RadioButton rbFiveMinutes;
        private System.Windows.Forms.RadioButton rbTenMinutes;
        private System.Windows.Forms.RadioButton rbSixtyMinutes;
        private System.Windows.Forms.RadioButton rbFifteenMinutes;
        private System.Windows.Forms.Label label1;
    }
}

