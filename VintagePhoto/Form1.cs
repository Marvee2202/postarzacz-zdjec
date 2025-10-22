/**
 * Projekt Języki Asemblerowe Semestr 5 Rok 2024/25
 * Temat: Postarzanie obrazu
 * Autor: Marcin Wiertel
*/

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using PostarzaczCs;
namespace VintagePhoto
{
    public unsafe partial class Form1 : Form
    {
        //Funkcje Asemblerowe
        [DllImport("PostarzaczAsm.dll")]
        public static extern void MakeSepia(float[] factors, int strength, byte[] pixelArray, int pixels, int skip);

        [DllImport("PostarzaczAsm.dll")]
        static extern void MakeGreyscaleNoise(int strength, byte value, byte[] pixelArray, byte[] chanceTable, int pixels, int skip);

        private byte[] saltChanceTable;
        private byte[] pepperChanceTable;

        private static readonly Random randomizer = new Random();

        private float[] factorArray =
        {   0, 0.0607f, 0.0314f, 0.0869f, //osłabienie nasycenia kolorów(ARGB) na punkt nasycenia sepii(1-10)
            0, 0.0769f, 0.0168f, 0.0272f, //drugi przebieg - dodanie g->r b->g r->b
            0, 0.0189f, 0.0349f, 0.0534f, //trzeci przebieg - dodanie b->r r->g g->b
        };

        public Form1()
        {
            InitializeComponent();
            threadSlider.Value = Environment.ProcessorCount;
            threadCounter.Text = Environment.ProcessorCount.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Wczytaj plik z obrazem
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Obrazy PNG|*.png|Bitmapy|*.bmp|Wszystkie pliki|*.*";
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                Bitmap img = new Bitmap(ofd.FileName);
                loadedImage.Image = img;
                long pixelCount = loadedImage.Image.Width * loadedImage.Image.Height;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (generatedImage.Image == null) return;
            //Zapisz obraz wynikowy
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Obrazy PNG|*.png|Obrazy JPG|*.jpg|Bitmapy|*.bmp";
            if(sfd.ShowDialog() == DialogResult.OK)
            {
                var format = ImageFormat.Bmp;
                switch(sfd.FilterIndex)
                {
                    case 1:
                        format = ImageFormat.Png;
                        break;
                    case 2:
                        format = ImageFormat.Jpeg;
                        break;
                    case 3:
                        format = ImageFormat.Bmp;
                        break;
                }
                generatedImage.Image.Save(sfd.FileName, format);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (loadedImage.Image == null) return;

            int width = loadedImage.Image.Width;
            int height = loadedImage.Image.Height;

            Bitmap img = new Bitmap(loadedImage.Image);

            int pixelCount = width * height;

            byte[] pixels = new byte[pixelCount * 4];

            long a = 0;
                for (int i = 0; i < img.Width; i++)
                {
                    for (int j = 0; j < img.Height; j++)
                    {
                        Color pixel = img.GetPixel(i, j);
                        pixels[a++] = pixel.A;
                        pixels[a++] = pixel.R;
                        pixels[a++] = pixel.G;
                        pixels[a++] = pixel.B;
                    }
                }
            
            int threads = threadSlider.Value;
            int sepia = sepiaSwitch.Checked ? sepiaStrengthSlider.Value : 0;
            int salt = saltSwitch.Checked ? saltStrengthSlider.Value : 0;
            int pepper = pepperSwitch.Checked ? pepperStrengthSlider.Value : 0;
            int tear = 0;

            if(salt > 0)
            {
                saltChanceTable = new byte[pixelCount];

                for(int i = 0; i < pixelCount; i++)
                {
                    saltChanceTable[i] = (byte)randomizer.Next(1, 101);
                }
            }

            if (pepper > 0)
            {
                pepperChanceTable = new byte[pixelCount];

                for (int i = 0; i < pixelCount; i++)
                {
                    pepperChanceTable[i] = (byte)randomizer.Next(1, 101);
                }
            }

            var watch = System.Diagnostics.Stopwatch.StartNew();

            //Uruchom program przetwarzający
            if (optionCs.Checked)
            {
                pixels = Postarzacz.MakeAll(threads, sepia, salt, pepper, tear, width, height, pixels, saltChanceTable, pepperChanceTable);
            }
            else if (optionAsm.Checked)
            {
                //Asm
                DoAsm(threads, pixels, pixelCount, sepia, salt, pepper);
            }
            watch.Stop();

            a = 0;
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    Color pixel = Color.FromArgb(pixels[a++], pixels[a++], pixels[a++], pixels[a++]);
                    img.SetPixel(i, j, pixel);
                }
            }
            generatedImage.Image = img;
            var timeElapsed = watch.Elapsed.TotalMilliseconds;
            timerLabel.Visible = true;
            timerValue.Visible = true;
            timerValue.Text = timeElapsed.ToString();
        }

        private void threadSlider_Scroll(object sender, EventArgs e)
        {
            threadCounter.Text = threadSlider.Value.ToString();
        }

        private void TestRun()
        {
            Bitmap currentImg;

            string[] filenames = { "s.png", "m.png", "l.png" };

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Pliki CSV|*.csv|Wszystkie pliki|*.*";

            if (sfd.ShowDialog() != DialogResult.OK) return;

            testLabel.Visible = true;

            StreamWriter sw = new StreamWriter(sfd.FileName);

            sw.WriteLine("Wątki maszyny: " + Environment.ProcessorCount.ToString());

            for (byte file = 0; file < filenames.Length; file++)
            {
                //Ładuj plik i potrzebne tablice
                currentImg = (Bitmap)Image.FromFile("testImg/" + filenames[file]);
                int size = currentImg.Width * currentImg.Height;
                byte[] pixels = new byte[size * 4];
                saltChanceTable = new byte[size];
                pepperChanceTable = new byte[size];

                sw.WriteLine(filenames[file] + ": " + currentImg.Width + "x" + currentImg.Height + "pikseli");

                int a = 0, b = 0;
                for(int i = 0; i < currentImg.Height; i++)
                {
                    for(int j = 0; j < currentImg.Width; j++)
                    {
                        Color pixel = currentImg.GetPixel(j, i);
                        pixels[a++] = pixel.A;
                        pixels[a++] = pixel.R;
                        pixels[a++] = pixel.G;
                        pixels[a++] = pixel.B;
                        saltChanceTable[b] = (byte)randomizer.Next(1, 101);
                        pepperChanceTable[b++] = (byte)randomizer.Next(1, 101);
                    }
                }

                Dictionary<int, double[]> resultsCs = new Dictionary<int, double[]>();
                Dictionary<int, double[]> resultsAsm = new Dictionary<int, double[]>();

                //Wykonaj testy
                int times = 6;
                for (byte threads = 1; threads <= 64; threads *= 2)
                {
                    double[] timersCs = new double[times];
                    for (int i = 0; i < times; i++)
                    {
                        var CsWatch = System.Diagnostics.Stopwatch.StartNew();
                        Postarzacz.MakeAll(threads, 10, 5, 5, 0, currentImg.Width, currentImg.Height, pixels, saltChanceTable, pepperChanceTable);
                        CsWatch.Stop();

                        timersCs[i] = CsWatch.Elapsed.TotalMilliseconds;
                    }
                    resultsCs[threads] = timersCs;
                }

                for (byte threads = 1; threads <= 64; threads *= 2)
                {
                    double[] timersAsm = new double[times];
                    for (int i = 0; i < times; i++)
                    {
                        var AsmWatch = System.Diagnostics.Stopwatch.StartNew();
                        DoAsm(threads, pixels, size, 10, 5, 5);
                        AsmWatch.Stop();

                        timersAsm[i] = AsmWatch.Elapsed.TotalMilliseconds;
                    }
                    resultsAsm[threads] = timersAsm;
                }

                //Zapisz wyniki testów
                sw.WriteLine("C#");
                sw.WriteLine("watki;Przebiegi");
                foreach(var result in resultsCs)
                {
                    sw.Write(result.Key + ";");
                    foreach(var val in result.Value) sw.Write(val + ";");
                    sw.WriteLine();
                }
                sw.WriteLine("Asm");
                sw.WriteLine("watki;Przebiegi");
                foreach (var result in resultsAsm)
                {
                    sw.Write(result.Key + ";");
                    foreach (var val in result.Value) sw.Write(val + ";");
                    sw.WriteLine();
                }
                sw.WriteLine();
            }
            sw.Close();
            testLabel.Visible = false;
        }

        private void DoAsm(int threads, byte[] pixels, int pixelCount, int sepia, int salt, int pepper)
        {
            if (threads == 1)
            {
                if (sepia > 0) MakeSepia(factorArray, sepia, pixels, pixelCount, 0);
                if (salt > 0) MakeGreyscaleNoise(salt, 255, pixels, saltChanceTable, pixelCount, 0);
                if (pepper > 0) MakeGreyscaleNoise(pepper, 0, pixels, pepperChanceTable, pixelCount, 0);
                return;
            }

            int modulo = pixelCount % threads;
            int portion = pixelCount / threads;
            int[] skip = new int[threads + 1];
            skip[0] = 0;
            List<Thread> threadList = new List<Thread>();
            
            for (int i = 0; i < threads; i++)
            {
                int index = i;
                skip[index + 1] = skip[index] + portion;
                if (index < modulo) skip[index + 1]++;

                Thread thread = new Thread(() =>
                {
                    Thread.BeginThreadAffinity();
                    if (sepia > 0) MakeSepia(factorArray, sepia, pixels, skip[index + 1], skip[index]);
                    if (salt > 0) MakeGreyscaleNoise(salt, 255, pixels, saltChanceTable, skip[index + 1], skip[index]);
                    if (pepper > 0) MakeGreyscaleNoise(pepper, 0, pixels, pepperChanceTable, skip[index + 1], skip[index]);
                    Thread.BeginThreadAffinity();
                });
                threadList.Add(thread);
                thread.Start();                                
            }
            foreach (Thread t in threadList)
            {
                t.Join();
            }
        }

        private void testRunButton_Click(object sender, EventArgs e)
        {
            TestRun();
        }
    }
}