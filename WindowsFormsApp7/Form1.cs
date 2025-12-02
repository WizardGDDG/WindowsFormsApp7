using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace SimpleProcessMonitor
{
    public partial class MainForm : Form
    {
        private Timer refreshTimer; 
        private int interval = 3000;

        public MainForm()
        {
            InitializeComponent();
            LoadProcesses();
            SetupTimer();
        }

        private void InitializeComponent()
        {
            this.Text = "Монитор процессов";
            this.Size = new System.Drawing.Size(700, 400);

            
            var btnRefresh = new Button { Text = "Обновить", Location = new System.Drawing.Point(10, 10) };
            btnRefresh.Click += (s, e) => LoadProcesses();

            var txtInterval = new TextBox { Text = interval.ToString(), Location = new System.Drawing.Point(100, 12), Width = 60 };

            var btnSetInterval = new Button { Text = "Установить интервал", Location = new System.Drawing.Point(170, 10) };
            btnSetInterval.Click += (s, e) =>
            {
                if (int.TryParse(txtInterval.Text, out int newInterval) && newInterval > 0)
                {
                    interval = newInterval;
                    refreshTimer.Interval = newInterval;
                }
            };

            listBox = new ListBox
            {
                Location = new System.Drawing.Point(10, 40),
                Size = new System.Drawing.Size(660, 320),
                Font = new System.Drawing.Font("Consolas", 9)
            };

            this.Controls.AddRange(new Control[] { btnRefresh, txtInterval, btnSetInterval, listBox });
        }

        private ListBox listBox;

        private void SetupTimer()
        {
            refreshTimer = new Timer();
            refreshTimer.Interval = interval;
            refreshTimer.Tick += (s, e) => LoadProcesses();
            refreshTimer.Start();
        }

        private void LoadProcesses()
        {
            listBox.Items.Clear();

            foreach (var process in Process.GetProcesses())
            {
                try
                {
                    listBox.Items.Add($"{process.ProcessName} (ID: {process.Id})");
                }
                catch { }
            }

            this.Text = $"Процессы: {listBox.Items.Count}";
        }
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new MainForm());
        }
    }
}