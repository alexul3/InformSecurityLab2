using System;
using System.Linq;
using System.Text;

namespace InformSecurityLab2
{
    public class Sha1
    {
        // Константы для SHA-1
        private static readonly uint[] K = new uint[]
        {
            0x5A827999,
            0x6ED9EBA1,
            0x8F1BBCDC,
            0xCA62C1D6
        };

        private static readonly uint[] H0 = new uint[]
        {
            0x67452301,
            0xEFCDAB89,
            0x98BADCFE,
            0x10325476,
            0xC3D2E1F0
        };

        // Основная функция хэширования
        public static byte[] ComputeHash(byte[] input)
        {
            // Подготовка сообщения
            var paddedMessage = PadMessage(input);
            
            // Инициализация переменных хэша
            uint h0 = H0[0];
            uint h1 = H0[1];
            uint h2 = H0[2];
            uint h3 = H0[3];
            uint h4 = H0[4];

            // Обработка сообщения по блокам 512 бит (64 байта)
            for (int i = 0; i < paddedMessage.Length; i += 64)
            {
                // Получаем текущий блок
                var block = new byte[64];
                Array.Copy(paddedMessage, i, block, 0, 64);

                // Преобразуем блок в 16 слов по 32 бита
                uint[] w = new uint[80];
                
                for (int j = 0; j < 16; j++)
                {
                    w[j] = (uint)((block[j * 4] << 24) |
                                  (block[j * 4 + 1] << 16) |
                                  (block[j * 4 + 2] << 8) |
                                  (block[j * 4 + 3]));
                }

                // Расширяем до 80 слов
                for (int j = 16; j < 80; j++)
                {
                    w[j] = RotateLeft(w[j - 3] ^ w[j - 8] ^ w[j - 14] ^ w[j - 16], 1);
                }

                // Инициализация рабочих переменных
                uint a = h0;
                uint b = h1;
                uint c = h2;
                uint d = h3;
                uint e = h4;

                // Основной цикл (80 раундов)
                for (int j = 0; j < 80; j++)
                {
                    uint f, k;

                    if (j < 20)
                    {
                        f = (b & c) | ((~b) & d);
                        k = K[0];
                    }
                    else if (j < 40)
                    {
                        f = b ^ c ^ d;
                        k = K[1];
                    }
                    else if (j < 60)
                    {
                        f = (b & c) | (b & d) | (c & d);
                        k = K[2];
                    }
                    else
                    {
                        f = b ^ c ^ d;
                        k = K[3];
                    }

                    uint temp = RotateLeft(a, 5) + f + e + k + w[j];
                    e = d;
                    d = c;
                    c = RotateLeft(b, 30);
                    b = a;
                    a = temp;
                }

                // Обновление значений хэша
                h0 += a;
                h1 += b;
                h2 += c;
                h3 += d;
                h4 += e;
            }

            // Формирование итогового хэша (160 бит = 20 байт)
            byte[] hash = new byte[20];
            
            // Преобразуем uint в байты (big-endian)
            WriteUintToBytes(h0, hash, 0);
            WriteUintToBytes(h1, hash, 4);
            WriteUintToBytes(h2, hash, 8);
            WriteUintToBytes(h3, hash, 12);
            WriteUintToBytes(h4, hash, 16);

            return hash;
        }

        // Дополнение сообщения до длины, кратной 512 битам
        private static byte[] PadMessage(byte[] message)
        {
            // Длина исходного сообщения в битах
            ulong messageLength = (ulong)message.Length * 8;
            
            // Размер дополнения (в байтах)
            int paddingLength = 64 - ((message.Length + 9) % 64);
            if (paddingLength == 64) paddingLength = 0;
            
            // Создаем массив для дополненного сообщения
            byte[] padded = new byte[message.Length + 1 + paddingLength + 8];
            
            // Копируем исходное сообщение
            Array.Copy(message, 0, padded, 0, message.Length);
            
            // Добавляем бит "1" (байт 0x80)
            padded[message.Length] = 0x80;
            
            // Добавляем нули (уже инициализированы нулями)
            
            // Добавляем длину сообщения в битах (big-endian, 64 бита)
            for (int i = 0; i < 8; i++)
            {
                padded[padded.Length - 8 + i] = (byte)((messageLength >> (56 - i * 8)) & 0xFF);
            }

            return padded;
        }

        // Циклический сдвиг влево
        private static uint RotateLeft(uint value, int count)
        {
            return (value << count) | (value >> (32 - count));
        }

        // Запись uint в массив байт (big-endian)
        private static void WriteUintToBytes(uint value, byte[] array, int offset)
        {
            array[offset] = (byte)((value >> 24) & 0xFF);
            array[offset + 1] = (byte)((value >> 16) & 0xFF);
            array[offset + 2] = (byte)((value >> 8) & 0xFF);
            array[offset + 3] = (byte)(value & 0xFF);
        }

        // Хэш в виде шестнадцатеричной строки
        public static string ComputeHashString(byte[] input)
        {
            var hash = ComputeHash(input);
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }

        // Хэш строки
        public static byte[] ComputeHash(string input)
        {
            return ComputeHash(Encoding.UTF8.GetBytes(input));
        }

        // Хэш строки в виде шестнадцатеричной строки
        public static string ComputeHashString(string input)
        {
            return ComputeHashString(Encoding.UTF8.GetBytes(input));
        }
    }
}