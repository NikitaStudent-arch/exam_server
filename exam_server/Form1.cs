using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace exam_server
{
    public partial class Form1 : Form
    {
        string _ip_address = "127.0.0.1";
        int _port = 5000;
        private string PathPhoto = "";

        TcpListener _listener;
        TcpClient _client;
        NetworkStream _stream;

        public Form1()
        {
            InitializeComponent();
            _listener = new TcpListener(IPAddress.Parse(_ip_address), _port);
            StartListener();
        }


        private async void StartListener()
        {
            try
            {
                _listener.Start();
                tb_logs.AppendText($"Server listening port: {_port}\r\n");
                while (true)
                {
                    TcpClient client = await _listener.AcceptTcpClientAsync();
                    tb_logs.AppendText("Client connected...\r\n");
                    _client = client;
                    _stream = client.GetStream();
                    Task.Run(() => { HandleClient(client); });
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed && IsHandleCreated) Invoke((MethodInvoker)(() => { tb_logs.AppendText(ex.Message + "\r\n"); }));
            }
        }


        private void HandleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();
            while (client.Connected)
            {
                try
                {
                    byte[] type_buffer = new byte[1];
                    int bytes_read = stream.Read(type_buffer, 0, 1);
                    if (bytes_read == 0) break;
                    if (type_buffer[0] == 2)
                    {
                        byte[] size_header = new byte[8];
                        int offset = 0;
                        while (offset < 8)
                        {
                            bytes_read = stream.Read(size_header, offset, 8 - offset);
                            if (bytes_read == 0) tb_logs.AppendText($"The client disconnected\r\n");
                            offset += bytes_read;
                        }
                        long file_size = BitConverter.ToInt64(size_header, 0);
                        string folder_path = Path.Combine(Application.StartupPath, "Images");
                        Directory.CreateDirectory(folder_path);
                        string file_path = Path.Combine(folder_path, "photo.jpg");
                        FileStream fileStream = new FileStream(
                            file_path,
                            FileMode.Create,
                            FileAccess.Write
                        );
                        byte[] buffer = new byte[64 * 1024];
                        long total_read = 0;
                        while (total_read < file_size)
                        {
                            int to_read = (int)Math.Min(buffer.Length, file_size - total_read);
                            bytes_read = stream.Read(buffer, 0, to_read);
                            if (bytes_read == 0) tb_logs.AppendText($"The client disconnected\r\n");
                            fileStream.Write(buffer, 0, bytes_read);
                            total_read += bytes_read;
                        }
                        fileStream.Close();
                        Invoke((MethodInvoker)(() =>
                        {
                            if (pb.Image != null) pb.Image.Dispose();
                            using (Image image = Image.FromFile(file_path)) pb.Image = new Bitmap(image);
                            pb.SizeMode = PictureBoxSizeMode.Zoom;
                        }));

                        continue;
                    }

                    if (type_buffer[0] == 1)
                    {
                        byte[] size_buffer = new byte[4];
                        int offset = 0;
                        while (offset < 4)
                        {
                            bytes_read = stream.Read(size_buffer, offset, 4 - offset);
                            if (bytes_read == 0) return;
                            offset += bytes_read;
                        }
                        int message_size = BitConverter.ToInt32(size_buffer, 0);
                        byte[] buffer = new byte[message_size];
                        offset = 0;
                        while (offset < message_size)
                        {
                            bytes_read = stream.Read(buffer, offset, message_size - offset);
                            if (bytes_read == 0) return;
                            offset += bytes_read;
                        }
                        string message = Encoding.UTF8.GetString(buffer);
                        Invoke((MethodInvoker)(() => { tb_print.AppendText($"Client: {message}\r\n"); }));
                    }
                }
                catch (Exception ex)
                {
                    if (!IsDisposed && IsHandleCreated)
                    {
                        Invoke((MethodInvoker)(() =>
                        {
                            tb_logs.AppendText(ex.Message + "\r\n");
                        }));
                    }

                    break;
                }
            }

            client.Close();
        }


        private void btn_send_text_Click(object sender, EventArgs e)
        {
            if (_stream == null || !_stream.CanWrite) return;
            string message = tb_input.Text;
            if (string.IsNullOrWhiteSpace(message)) return;
            byte[] type_buffer = new byte[1];
            type_buffer[0] = 1;
            byte[] message_bytes = Encoding.UTF8.GetBytes(message);
            _stream.Write(type_buffer, 0, type_buffer.Length);
            _stream.Write(message_bytes, 0, message_bytes.Length);
            tb_print.AppendText($"You: {message}\r\n");
            tb_input.Clear();
        }

        private async void btn_send_file_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Оберіть зображення";
            openFileDialog.Filter = "Зображення (*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp|" +
                        "JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
                        "PNG (*.png)|*.png|" +
                        "BMP (*.bmp)|*.bmp|" +
                        "GIF (*.gif)|*.gif|" +
                        "WebP (*.webp)|*.webp|" +
                        "Усі файли (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                PathPhoto = filePath;
                if (pb.Image != null) pb.Image.Dispose();
                using (Image image = Image.FromFile(filePath))
                {
                    pb.Image = new Bitmap(image);
                }
                pb.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                return;
            }
            if (_stream == null || !_stream.CanWrite) return;
            byte[] type_buffer = new byte[1];
            type_buffer[0] = 2;
            await _stream.WriteAsync(type_buffer, 0, type_buffer.Length);
            FileInfo fileInfo = new FileInfo(PathPhoto);
            long file_size = fileInfo.Length;
            byte[] size_header = BitConverter.GetBytes(file_size);
            await _stream.WriteAsync(size_header, 0, size_header.Length);
            byte[] buffer = new byte[64 * 1024];
            using (FileStream fileStream = new FileStream(
                PathPhoto,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: buffer.Length))
            {
                int bytes_read = 0;
                while ((bytes_read = fileStream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    await _stream.WriteAsync(buffer, 0, bytes_read);
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _listener.Stop();
            _client?.Close();
        }
    }
}