using System;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Windows.Forms;

namespace TrasnferBoy
{
    public partial class frmMain : Form
    {
        NameValueCollection pathListA;

        NameValueCollection timeList;
        public frmMain()
        {
            InitializeComponent();
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                // Start the timer when the button is clicked
                timer.Start();
                LogMessage("Timer Started");

                // Optionally, disable the button to prevent multiple clicks
                btnStart.Enabled = false;
                btnStop.Enabled = true;
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void CopyProcess()
        {
            try
            {
                LoopListViews(listVwA);
            }
            catch (Exception ex)
            {
                lstBox.Items.Add("An error occurred: " + ex.Message);
                LogMessage("An error occurred: " + ex.Message);
            }
        }

        private void LoopListViews(ListView lsv)
        {
            foreach (ListViewItem item in lsv.Items)
            {
                string source = item.Text;
                string dest = item.SubItems[1].Text;

                // Check if the source file exists
                if (File.Exists(source))
                {
                    if (File.Exists(dest))
                    {
                        // Read the content of text1.txt
                        string sourceFileName = Path.GetFileName(source);
                        string content = File.ReadAllText(source);

                        // Append a new line and then the content to txt2.txt
                        File.AppendAllText(dest, content.TrimEnd() + Environment.NewLine);

                        if (cbx.Checked)
                        {
                            // Delete the source file after appending
                            File.Delete(source);
                            lstBox.Items.Add("File Detected => " + sourceFileName + " Transferred and Source Deleted");
                            LogMessage("File Detected => " + sourceFileName + " Transferred and Source Deleted");
                        }
                        else
                        {
                            lstBox.Items.Add("File Detected => " + sourceFileName + " Transferred and Source Not Deleted");
                            LogMessage("File Detected => " + sourceFileName + " Transferred and Source Not Deleted");
                        }
                    }
                    else
                    {
                        lstBox.Items.Add(dest + " The Destination file does not exist.");
                        LogMessage(dest + " The Destination file does not exist.");
                    }
                }
                else
                {
                    lstBox.Items.Add(source + " The source file does not exist.");
                    LogMessage(source + " The source file does not exist.");
                }
            }

        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer.Stop();
            LogMessage("Timer Stopped");

            btnStop.Enabled = false;
            btnStart.Enabled = true;
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
            lstBox.SelectedIndex = lstBox.Items.Count - 1;
            foreach (ListViewItem item in lsvTimes.Items)
            {
                if (DateTime.TryParse(item.Text, out DateTime result))
                {
                    if (DateTime.Now.ToString("HH:mm:ss") == result.ToString("HH:mm:ss"))
                    {
                        lstBox.Items.Add("Coping Task Started...");
                        LogMessage("Coping Task Started...");

                        CopyProcess();

                        lstBox.Items.Add("Coping Task Finished...");
                        LogMessage("Coping Task Finished...");
                    }
                }
            }
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            // Access the fruitList section from App.config
            pathListA = (NameValueCollection)ConfigurationManager.GetSection("pathListA");

            timeList = (NameValueCollection)ConfigurationManager.GetSection("timeList");

            if (pathListA != null)
            {
                foreach (string key in pathListA)
                {
                    ListViewItem item = new ListViewItem(key);
                    item.SubItems.Add(pathListA[key]);
                    listVwA.Items.Add(item);
                }
            }          


            if (timeList != null)
            {
                foreach (string key in timeList)
                {
                    lsvTimes.Items.Add(timeList[key]);
                }
            }

            if (lsvTimes.Items.Count <= 0)
            {
                lstBox.Items.Add("Eror - Hour Cannot Be Empty!!!");
                LogMessage("Eror - Hour Cannot Be Empty!!!");

                timer.Stop();
                LogMessage("Timer Stopped");

                btnStop.Enabled = false;
                btnStart.Enabled = true;
                return;
            }

            //Check time is valid
            foreach (ListViewItem item in lsvTimes.Items)
            {
                if (DateTime.TryParse(item.Text, out DateTime result))
                {
                    lstBox.Items.Add("Time Check Passed - " + result.ToString("HH:mm:ss"));
                    LogMessage("Time Check Passed - " + result.ToString("HH:mm:ss"));
                }
                else
                {
                    lstBox.Items.Add("Eror - Invalid Hour Found  !!!" + result.ToString("HH:mm:ss"));
                    LogMessage("Eror - Invalid Hour Found  !!!" + result.ToString("HH:mm:ss"));

                    timer.Stop();
                    btnStop.Enabled = false;
                    btnStart.Enabled = true;
                    return;
                }
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                // Prevent the key press if it's not a valid integer character
                e.Handled = true;
            }
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            CopyProcess();
        }

        static void LogMessage(string message)
        {
            string exeDirectory = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);

            // Define log file path (log file will be created in the same directory as EXE)
            string logFilePath = Path.Combine(exeDirectory, "Logger.txt");

            // Append to the log file
            using (var writer = new StreamWriter(logFilePath, append: true))
            {
                writer.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
            }
        }
    }
}
