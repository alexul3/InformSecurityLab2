using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InformSecurityLab2
{
    public partial class TestDataForm : Form
    {
        public TestDataForm()
        {
            InitializeComponent();
            InitializeComponentt();
        }


        private void InitializeComponentt()
        {
            this.Text = "Тестовые данные SHA-1";
            this.Size = new System.Drawing.Size(600, 400);
            this.StartPosition = FormStartPosition.CenterParent;

            var titleLabel = new Label
            {
                Text = "Тестовые векторы SHA-1",
                Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(300, 25)
            };

            // Тест 1: Пустая строка
            var test1Label = new Label
            {
                Text = "1. Пустая строка:",
                Location = new System.Drawing.Point(20, 60),
                Size = new System.Drawing.Size(150, 20)
            };

            var test1Input = new TextBox
            {
                Text = "(пустая строка)",
                Location = new System.Drawing.Point(170, 60),
                Size = new System.Drawing.Size(200, 20),
                ReadOnly = true
            };

            var test1Hash = new TextBox
            {
                Text = "da39a3ee5e6b4b0d3255bfef95601890afd80709",
                Location = new System.Drawing.Point(170, 85),
                Size = new System.Drawing.Size(400, 20),
                ReadOnly = true,
                Font = new System.Drawing.Font("Consolas", 9)
            };

            // Тест 2: "abc"
            var test2Label = new Label
            {
                Text = "2. Строка 'abc':",
                Location = new System.Drawing.Point(20, 120),
                Size = new System.Drawing.Size(150, 20)
            };

            var test2Input = new TextBox
            {
                Text = "abc",
                Location = new System.Drawing.Point(170, 120),
                Size = new System.Drawing.Size(200, 20),
                ReadOnly = true
            };

            var test2Hash = new TextBox
            {
                Text = "a9993e364706816aba3e25717850c26c9cd0d89d",
                Location = new System.Drawing.Point(170, 145),
                Size = new System.Drawing.Size(400, 20),
                ReadOnly = true,
                Font = new System.Drawing.Font("Consolas", 9)
            };

            // Тест 3: Длинная строка
            var test3Label = new Label
            {
                Text = "3. 'abcdbcde...':",
                Location = new System.Drawing.Point(20, 180),
                Size = new System.Drawing.Size(150, 20)
            };

            var test3Input = new TextBox
            {
                Text = "abcdbcdecdefdefgefghfghighijhijkijkljklmklmnlmnomnopnopq",
                Location = new System.Drawing.Point(170, 180),
                Size = new System.Drawing.Size(400, 20),
                ReadOnly = true
            };

            var test3Hash = new TextBox
            {
                Text = "84983e441c3bd26ebaae4aa1f95129e5e54670f1",
                Location = new System.Drawing.Point(170, 205),
                Size = new System.Drawing.Size(400, 20),
                ReadOnly = true,
                Font = new System.Drawing.Font("Consolas", 9)
            };

            // Тест 4: "1234567890" повторенная 8 раз
            var test4Label = new Label
            {
                Text = "4. '1234567890' ×8:",
                Location = new System.Drawing.Point(20, 240),
                Size = new System.Drawing.Size(150, 20)
            };

            var test4Input = new TextBox
            {
                Text = "12345678901234567890123456789012345678901234567890123456789012345678901234567890",
                Location = new System.Drawing.Point(170, 240),
                Size = new System.Drawing.Size(400, 20),
                ReadOnly = true
            };

            var test4Hash = new TextBox
            {
                Text = "50abf5706a150990a08b2c5ea40fa0e585554732",
                Location = new System.Drawing.Point(170, 265),
                Size = new System.Drawing.Size(400, 20),
                ReadOnly = true,
                Font = new System.Drawing.Font("Consolas", 9)
            };

            // Кнопка для проверки
            var verifyButton = new Button
            {
                Text = "Проверить векторы",
                Location = new System.Drawing.Point(20, 310),
                Size = new System.Drawing.Size(150, 30)
            };

            verifyButton.Click += (s, e) =>
            {
                try
                {
                    // Проверяем все тестовые векторы
                    bool allCorrect = true;
                    string results = "";

                    // Тест 1
                    var hash1 = Sha1.ComputeHashString("");
                    bool test1 = hash1 == "da39a3ee5e6b4b0d3255bfef95601890afd80709";
                    results += $"Тест 1 (пустая строка): {(test1 ? "ПРОЙДЕН" : "НЕ ПРОЙДЕН")}\n";

                    // Тест 2
                    var hash2 = Sha1.ComputeHashString("abc");
                    bool test2 = hash2 == "a9993e364706816aba3e25717850c26c9cd0d89d";
                    results += $"Тест 2 ('abc'): {(test2 ? "ПРОЙДЕН" : "НЕ ПРОЙДЕН")}\n";

                    // Тест 3
                    var hash3 = Sha1.ComputeHashString("abcdbcdecdefdefgefghfghighijhijkijkljklmklmnlmnomnopnopq");
                    bool test3 = hash3 == "84983e441c3bd26ebaae4aa1f95129e5e54670f1";
                    results += $"Тест 3 (длинная): {(test3 ? "ПРОЙДЕН" : "НЕ ПРОЙДЕН")}\n";

                    // Тест 4
                    var hash4 = Sha1.ComputeHashString("12345678901234567890123456789012345678901234567890123456789012345678901234567890");
                    bool test4 = hash4 == "50abf5706a150990a08b2c5ea40fa0e585554732";
                    results += $"Тест 4 (числа): {(test4 ? "ПРОЙДЕН" : "НЕ ПРОЙДЕН")}";

                    MessageBox.Show(results, "Результаты проверки",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при проверке: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            this.Controls.AddRange(new Control[]
            {
                titleLabel,
                test1Label, test1Input, test1Hash,
                test2Label, test2Input, test2Hash,
                test3Label, test3Input, test3Hash,
                test4Label, test4Input, test4Hash,
                verifyButton
            });
        }

    }
}
