/**
 * Projekt Języki Asemblerowe Semestr 5 Rok 2024/25
 * Temat: Postarzanie obrazu
 * Autor: Marcin Wiertel
 * Ten plik zawiera realizację algorytmów projektu w języku wysokiego poziomu.
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PostarzaczCs
{
    public class Postarzacz
    {
        static private byte[] MakeSepia(int strength, int widthOffset, int heightOffset, int widthEnd, int heightEnd, int width, int height, byte[] pixels)
        {
            if (strength == 0) return pixels;

            double[] factors = new double[9];

            factors[0] = 1 - 0.0607 * strength;
            factors[1] = 0.0769 * strength;
            factors[2] = 0.0189 * strength;

            factors[3] = 0.0349 * strength;
            factors[4] = 1 - 0.0314 * strength;
            factors[5] = 0.0168 * strength;

            factors[6] = 0.0272 * strength;
            factors[7] = 0.0534 * strength;
            factors[8] = 1 - 0.0869 * strength;


            for (int y = heightOffset; y < heightEnd; y++)
            {
                int i = (width * y + widthOffset) * 4;
                for (int x = widthOffset; x < widthEnd; x++)
                {
                    i++;

                    byte r = (byte)Math.Min(pixels[i] * factors[0] + pixels[i + 1] * factors[1] + pixels[i + 2] * factors[2], 255);
                    byte g = (byte)Math.Min(pixels[i] * factors[3] + pixels[i + 1] * factors[4] + pixels[i + 2] * factors[5], 255);
                    byte b = (byte)Math.Min(pixels[i] * factors[6] + pixels[i + 1] * factors[7] + pixels[i + 2] * factors[8], 255);

                    pixels[i] = r;
                    pixels[i + 1] = g;
                    pixels[i + 2] = b;

                    i += 3;
                }
            }

            return pixels;
        }

        static private byte[] MakeGreyscaleNoise(int strength, byte value, int heightOffset, int heightEnd, int width, byte[] pixels, byte[] chanceTable)
        {
            if (strength == 0) return pixels;

            int i = heightOffset * width;
            int end = heightEnd * width;
            int a = i * 4;

            while (i < end)
            {
                if (chanceTable[i] > strength)
                {
                    a += 4;
                    i++;
                    continue;
                }
                a++; //pomijamy alfę
                for (int j = 0; j < 3; j++) pixels[a++] = value;
                i++;
            }
            return pixels;
        }

        public static byte[] MakeAll(int threads, int sepia, int salt, int pepper, int tear, int width, int height, byte[] pixels, byte[] saltPattern, byte[] pepperPattern)
        {
            int modulo = height % threads;
            int portion = height / threads;
            List<Thread> threadList = new List<Thread>();
            int[] y = new int[threads + 1];
            y[0] = 0;
            for(int i = 0; i < threads; i++)
            {
                int index = i;
                int size = portion + (index < modulo ? 1 : 0);
                y[i + 1] = y[i] + size;
                Thread thread = new Thread(() => {
                    Thread.BeginThreadAffinity();
                    MakeSepia(sepia, 0, y[index], width, y[index + 1], width, height, pixels);
                    MakeGreyscaleNoise(salt, 255, y[index], y[index + 1], width, pixels, saltPattern); //sól
                    MakeGreyscaleNoise(pepper, 0, y[index], y[index + 1], width, pixels, pepperPattern); //pieprz
                    Thread.EndThreadAffinity();
                }
                );
                threadList.Add(thread);
                thread.Start();
            }

            foreach(Thread t in threadList)
            {
                t.Join();
            }

            return pixels;
        }
        
    }
}
