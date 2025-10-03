namespace TrasnferBoy
{
    partial class frmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.btnStart = new System.Windows.Forms.Button();
            this.lstBox = new System.Windows.Forms.ListBox();
            this.lblTime = new System.Windows.Forms.Label();
            this.btnStop = new System.Windows.Forms.Button();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.listVwA = new System.Windows.Forms.ListView();
            this.ColSource = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDest = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnRun = new System.Windows.Forms.Button();
            this.lsvTimes = new System.Windows.Forms.ListView();
            this.colTimes = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cbx = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(345, 242);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // lstBox
            // 
            this.lstBox.BackColor = System.Drawing.SystemColors.WindowText;
            this.lstBox.ForeColor = System.Drawing.Color.Lime;
            this.lstBox.FormattingEnabled = true;
            this.lstBox.Location = new System.Drawing.Point(11, 271);
            this.lstBox.Name = "lstBox";
            this.lstBox.Size = new System.Drawing.Size(490, 134);
            this.lstBox.TabIndex = 5;
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(18, 247);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(13, 13);
            this.lblTime.TabIndex = 6;
            this.lblTime.Text = "0";
            // 
            // btnStop
            // 
            this.btnStop.Enabled = false;
            this.btnStop.Location = new System.Drawing.Point(426, 242);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(75, 23);
            this.btnStop.TabIndex = 7;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // timer
            // 
            this.timer.Interval = 1000;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // listVwA
            // 
            this.listVwA.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ColSource,
            this.colDest});
            this.listVwA.HideSelection = false;
            this.listVwA.Location = new System.Drawing.Point(12, 12);
            this.listVwA.Name = "listVwA";
            this.listVwA.Size = new System.Drawing.Size(325, 220);
            this.listVwA.TabIndex = 8;
            this.listVwA.UseCompatibleStateImageBehavior = false;
            this.listVwA.View = System.Windows.Forms.View.Details;
            // 
            // ColSource
            // 
            this.ColSource.Text = "Source";
            this.ColSource.Width = 150;
            // 
            // colDest
            // 
            this.colDest.Text = "Destination";
            this.colDest.Width = 150;
            // 
            // btnRun
            // 
            this.btnRun.Location = new System.Drawing.Point(149, 242);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(75, 23);
            this.btnRun.TabIndex = 11;
            this.btnRun.Text = "Trasnfer";
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // lsvTimes
            // 
            this.lsvTimes.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colTimes});
            this.lsvTimes.HideSelection = false;
            this.lsvTimes.Location = new System.Drawing.Point(343, 12);
            this.lsvTimes.Name = "lsvTimes";
            this.lsvTimes.Size = new System.Drawing.Size(159, 220);
            this.lsvTimes.TabIndex = 12;
            this.lsvTimes.UseCompatibleStateImageBehavior = false;
            this.lsvTimes.View = System.Windows.Forms.View.Details;
            // 
            // colTimes
            // 
            this.colTimes.Text = "Times";
            this.colTimes.Width = 150;
            // 
            // cbx
            // 
            this.cbx.AutoSize = true;
            this.cbx.Location = new System.Drawing.Point(244, 247);
            this.cbx.Margin = new System.Windows.Forms.Padding(2);
            this.cbx.Name = "cbx";
            this.cbx.Size = new System.Drawing.Size(94, 17);
            this.cbx.TabIndex = 13;
            this.cbx.Text = "Delete Source";
            this.cbx.UseVisualStyleBackColor = true;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(510, 411);
            this.Controls.Add(this.cbx);
            this.Controls.Add(this.lsvTimes);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.listVwA);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.lstBox);
            this.Controls.Add(this.btnStart);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(526, 450);
            this.MinimizeBox = false;
            this.Name = "frmMain";
            this.Text = "Transfer Boy V 1.2.0.1";
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.ListBox lstBox;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.ListView listVwA;
        private System.Windows.Forms.ColumnHeader ColSource;
        private System.Windows.Forms.ColumnHeader colDest;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.ListView lsvTimes;
        private System.Windows.Forms.ColumnHeader colTimes;
        private System.Windows.Forms.CheckBox cbx;
    }
}

