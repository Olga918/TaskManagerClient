using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static TaskManagerClient.Program;


namespace TaskManagerClient
{
    public partial class Form1 : Form
    {
        private TaskManagerClient _client;

        public Form1()
        {
            InitializeComponent();
            _client = new TaskManagerClient("127.0.0.1");  // Подключение к серверу
        }

        // Кнопка для подключения
        private void btnConnect_Click(object sender, EventArgs e)
        {
            _client = new TaskManagerClient(txtHost.Text.Trim());
            MessageBox.Show($"Подключение к серверу {txtHost.Text.Trim()} установлено.");
        }

        // Кнопка для обновления списка процессов
        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            string response = await _client.ConnectAndSendCommands("LIST");
            lstProcesses.Items.Clear();  // Очистка списка
            lstProcesses.Items.Add(response);  // Добавление ответа в список
        }

        // Кнопка для завершения процесса
        private async void btnKill_Click(object sender, EventArgs e)
        {
            if (lstProcesses.SelectedItem == null)
            {
                MessageBox.Show("Выберите процесс для завершения.");
                return;
            }

            string selectedProcess = lstProcesses.SelectedItem.ToString();
            string[] processParts = selectedProcess.Split(';');
            if (processParts.Length < 2)
            {
                MessageBox.Show("Некорректный формат строки процесса.");
                return;
            }

            int pid;
            if (!int.TryParse(processParts[0], out pid))
            {
                MessageBox.Show("Некорректный PID.");
                return;
            }

            string command = $"KILL {pid}";
            string response = await _client.ConnectAndSendCommands(command);
            MessageBox.Show(response);
        }

        // Кнопка для запуска нового процесса
        private async void btnStart_Click(object sender, EventArgs e)
        {
            string path = txtPath.Text.Trim();

            if (string.IsNullOrEmpty(path))
            {
                MessageBox.Show("Введите путь к EXE-файлу.");
                return;
            }

            string command = $"START {path}";
            string response = await _client.ConnectAndSendCommands(command);
            MessageBox.Show(response);
        }
    }

    public class TaskManagerClient
    {
        private string ipAddress;
        private int port = 12345;

        public TaskManagerClient(string ipAddress)
        {
            this.ipAddress = ipAddress;
        }

        public async Task<string> ConnectAndSendCommands(string command)
        {
            try
            {
                using (TcpClient client = new TcpClient(ipAddress, port))
                {
                    NetworkStream stream = client.GetStream();
                    StreamReader reader = new StreamReader(stream);
                    StreamWriter writer = new StreamWriter(stream) { AutoFlush = true };

                    await writer.WriteLineAsync(command);

                    string response = await reader.ReadLineAsync();
                    return response;
                }
            }
            catch (Exception ex)
            {
                return $"Ошибка: {ex.Message}";
            }
        }
    }
}
