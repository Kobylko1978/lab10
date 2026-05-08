using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Kobylkolab10
{
    public partial class Form1 : Form
    {

        RichTextBox rtb1, rtb2, rtb3;
        Button btnStart1, btnStart2, btnStart3;
        Button btnPause1, btnPause2, btnPause3;
        Button btnStartAll, btnPauseAll;


        Thread thread1, thread2, thread3;

        bool pause1 = true, pause2 = true, pause3 = true;


        bool isRunning = true;

        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
            SetupUI();


            thread1 = new Thread(Madryga_Method) { IsBackground = true };
            thread2 = new Thread(MD4_Method) { IsBackground = true };
            thread3 = new Thread(Rabin_Method) { IsBackground = true };

            thread1.Start();
            thread2.Start();
            thread3.Start();

            this.FormClosed += Form1_FormClosed;
        }


        private void Madryga_Method()
        {
            while (isRunning)
            {
                if (!pause1)
                {
                    string dataBlock = GetRandomString(4);
                    string encrypted = BitConverter.ToString(Encoding.UTF8.GetBytes(dataBlock)).Replace("-", "");

                    SafeAppendText(rtb1, $"[MADRYGA] Блок '{dataBlock}' -> шифр: {encrypted}\n");
                    Thread.Sleep(300);
                }
                else Thread.Sleep(50);
            }
        }


        private void MD4_Method()
        {
            while (isRunning)
            {
                if (!pause2)
                {

                    string data = GetRandomString(6);
                    using (MD5 md5 = MD5.Create())
                    {
                        byte[] hashBytes = md5.ComputeHash(Encoding.UTF8.GetBytes(data));
                        string hash = BitConverter.ToString(hashBytes).Replace("-", "").Substring(0, 16);

                        SafeAppendText(rtb2, $"[MD-4] Дані '{data}' -> хеш: {hash}...\n");
                    }
                    Thread.Sleep(300);
                }
                else Thread.Sleep(50);
            }
        }


        private void Rabin_Method()
        {
            while (isRunning)
            {
                if (!pause3)
                {

                    int p = rnd.Next(100, 999);
                    int q = rnd.Next(100, 999);
                    int n = p * q;
                    int m = rnd.Next(10, 99);
                    int c = (m * m) % n;

                    SafeAppendText(rtb3, $"[RABIN] Ключ n={n} (p={p},q={q}). Повідомлення={m} -> Шифр={c}\n");
                    Thread.Sleep(400);
                }
                else Thread.Sleep(50);
            }
        }


        private void SafeAppendText(RichTextBox rtb, string text)
        {
            if (rtb.InvokeRequired)
            {
                rtb.Invoke(new Action(() => {
                    rtb.AppendText(text);
                    rtb.ScrollToCaret();
                }));
            }
        }

        private string GetRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            char[] stringChars = new char[length];
            for (int i = 0; i < stringChars.Length; i++)
                stringChars[i] = chars[rnd.Next(chars.Length)];
            return new string(stringChars);
        }



        private void BtnStart1_Click(object sender, EventArgs e) { pause1 = false; }
        private void BtnPause1_Click(object sender, EventArgs e) { pause1 = true; }

        private void BtnStart2_Click(object sender, EventArgs e) { pause2 = false; }
        private void BtnPause2_Click(object sender, EventArgs e) { pause2 = true; }

        private void BtnStart3_Click(object sender, EventArgs e) { pause3 = false; }
        private void BtnPause3_Click(object sender, EventArgs e) { pause3 = true; }

        private void BtnStartAll_Click(object sender, EventArgs e)
        {
            pause1 = false; pause2 = false; pause3 = false;
        }

        private void BtnPauseAll_Click(object sender, EventArgs e)
        {
            pause1 = true; pause2 = true; pause3 = true;
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            isRunning = false;
        }

        private void SetupUI()
        {
            this.Text = "3 потокова програма (Варіант 3)";
            this.Size = new Size(820, 500);
            rtb1 = new RichTextBox() { Location = new Point(10, 10), Size = new Size(250, 300) };
            rtb2 = new RichTextBox() { Location = new Point(270, 10), Size = new Size(250, 300) };
            rtb3 = new RichTextBox() { Location = new Point(530, 10), Size = new Size(250, 300) };

            btnStart1 = new Button() { Text = "Запустити 1 Потік", Location = new Point(10, 320), Size = new Size(250, 30) };
            btnPause1 = new Button() { Text = "Зупинити 1 потік", Location = new Point(10, 355), Size = new Size(250, 30), ForeColor = Color.Red };
            btnStart1.Click += BtnStart1_Click; btnPause1.Click += BtnPause1_Click;


            btnStart2 = new Button() { Text = "Запустити 2 Потік", Location = new Point(270, 320), Size = new Size(250, 30) };
            btnPause2 = new Button() { Text = "Зупинити 2 потік", Location = new Point(270, 355), Size = new Size(250, 30), ForeColor = Color.Red };
            btnStart2.Click += BtnStart2_Click; btnPause2.Click += BtnPause2_Click;


            btnStart3 = new Button() { Text = "Запустити 3 Потік", Location = new Point(530, 320), Size = new Size(250, 30) };
            btnPause3 = new Button() { Text = "Зупинити 3 потік", Location = new Point(530, 355), Size = new Size(250, 30), ForeColor = Color.Red };
            btnStart3.Click += BtnStart3_Click; btnPause3.Click += BtnPause3_Click;
            btnStartAll = new Button() { Text = "Запустити всі потоки", Location = new Point(10, 390), Size = new Size(770, 30) };
            btnPauseAll = new Button() { Text = "Зупинити всі потоки", Location = new Point(10, 425), Size = new Size(770, 30), ForeColor = Color.Red };
            btnStartAll.Click += BtnStartAll_Click; btnPauseAll.Click += BtnPauseAll_Click;
            this.Controls.AddRange(new Control[] {
                rtb1, rtb2, rtb3,
                btnStart1, btnPause1, btnStart2, btnPause2, btnStart3, btnPause3,
                btnStartAll, btnPauseAll
            });
        }
    }
}
