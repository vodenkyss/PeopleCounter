using System;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Windows;

namespace PeopleCounter
{
    public partial class MainWindow : Window
    {
        private SerialPort port = new SerialPort("COM4", 9600);
        private string filePath = "data.txt"; 

       
        public ObservableCollection<int> GrafData { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            
            GrafData = NactiData();
            SimpleChart.ItemsSource = GrafData;

            port.DataReceived += Port_DataReceived;
            try
            {
                port.Open();
            }
            catch
            {
                MessageBox.Show("Arduino na COM4 nenalezeno. Graf bude fungovat v demo režimu.");
            }
        }

        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string data = port.ReadLine().Trim();
                Dispatcher.Invoke(() =>
                {
                    string digits = "";
                    foreach (char c in data) if (char.IsDigit(c)) digits += c;

                    if (int.TryParse(digits, out int pocet))
                    {
                        countText.Text = pocet.ToString();

                        int dnesIndex = (int)DateTime.Now.DayOfWeek;

                        
                        GrafData[dnesIndex] = pocet * 2;

                        
                        UlozData();
                    }
                });
            }
            catch { }
        }

        
        private void UlozData()
        {
            try
            {
                File.WriteAllLines(filePath, GrafData.Select(x => x.ToString()));
            }
            catch { }
        }

        
        private ObservableCollection<int> NactiData()
        {
            if (File.Exists(filePath))
            {
                try
                {
                    var radky = File.ReadAllLines(filePath);
                    if (radky.Length == 7)
                    {
                        var list = radky.Select(int.Parse).ToList();
                        return new ObservableCollection<int>(list);
                    }
                }
                catch { }
            }
            
            return new ObservableCollection<int> { 0, 0, 0, 0, 0, 0, 0 };
        }

        protected override void OnClosed(EventArgs e)
        {
            if (port != null && port.IsOpen) port.Close();
            base.OnClosed(e);
        }
    }
}