using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TaskManagerClient
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the applicaion.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }

    // Класс, который будет работать с сервером
    public class TaskClient
    {
        private string ipAddress;  // Адрес сервера
        private int port = 12345; // Порт сервера
        private TcpClient client;
        private StreamReader reader;
        private StreamWriter writer;

        // Конструктор для задания IP-адреса
        public TaskClient(string ipAddress)
        {
            this.ipAddress = ipAddress;
        }

        // Метод для подключения и отправки команды
        public async Task<string> ConnectAndSendCommands(string command)
        {
            try
            {
                using (TcpClient client = new TcpClient(ipAddress, port))
                {
                    NetworkStream stream = client.GetStream();
                    StreamReader reader = new StreamReader(stream);
                    StreamWriter writer = new StreamWriter(stream) { AutoFlush = true };

                    // Отправляем команду
                    await writer.WriteLineAsync(command);

                    // Получаем ответ от сервера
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