using InformSecurityLab2;
using System;
using System.IO;
using System.Windows.Forms;

namespace InformSecurityLab2
{
    public partial class MainForm : Form
    {
        private string selectedFilePath;

        public MainForm()
        {
            InitializeComponent();
            InitializeComponentt();
            InitializeMenu();
        }

        private void InitializeMenu()
        {
            var menuStrip = new MenuStrip();

            var infoMenu = new ToolStripMenuItem("Справка");

            var studentInfoItem = new ToolStripMenuItem("Данные студента");
            studentInfoItem.Click += (s, e) => ShowStudentInfo();

            var variantItem = new ToolStripMenuItem("Вариант");
            variantItem.Click += (s, e) => ShowVariantInfo();

            infoMenu.DropDownItems.AddRange(new[] {
                studentInfoItem, variantItem
            });

            menuStrip.Items.Add(infoMenu);
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);
        }

        private void InitializeComponentt()
        {
            this.Text = "Хэш-функция SHA-1";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Заголовок
            var titleLabel = new Label
            {
                Text = "Хэш-функция SHA-1",
                Font = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(500, 30)
            };

            // Кнопка выбора файла
            var chooseFileButton = new Button
            {
                Text = "Выбрать файл",
                Location = new System.Drawing.Point(20, 70),
                Size = new System.Drawing.Size(150, 40),
                Font = new System.Drawing.Font("Arial", 10)
            };

            var fileLabel = new Label
            {
                Text = "Файл не выбран",
                Location = new System.Drawing.Point(180, 80),
                Size = new System.Drawing.Size(500, 30),
                Font = new System.Drawing.Font("Arial", 10)
            };

            // Кнопка вычисления хэша
            var processButton = new Button
            {
                Text = "Вычислить и сохранить хэш",
                Location = new System.Drawing.Point(20, 120),
                Size = new System.Drawing.Size(200, 40),
                Enabled = false,
                Font = new System.Drawing.Font("Arial", 10),
                BackColor = System.Drawing.Color.LightGreen
            };

            // Группа для отображения хэша
            var hashGroupBox = new GroupBox
            {
                Text = "Результат хэширования",
                Location = new System.Drawing.Point(20, 180),
                Size = new System.Drawing.Size(750, 150),
                Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold)
            };

            var hashLabel = new Label
            {
                Text = "Хэш SHA-1:",
                Location = new System.Drawing.Point(20, 30),
                Size = new System.Drawing.Size(100, 30),
                Font = new System.Drawing.Font("Arial", 10)
            };

            var hashTextBox = new TextBox
            {
                Location = new System.Drawing.Point(130, 30),
                Size = new System.Drawing.Size(600, 30),
                Font = new System.Drawing.Font("Consolas", 10),
                ReadOnly = true
            };

            var hashHexLabel = new Label
            {
                Text = "Хэш (HEX):",
                Location = new System.Drawing.Point(20, 70),
                Size = new System.Drawing.Size(100, 30),
                Font = new System.Drawing.Font("Arial", 10)
            };

            var hashHexTextBox = new TextBox
            {
                Location = new System.Drawing.Point(130, 70),
                Size = new System.Drawing.Size(600, 30),
                ReadOnly = true,
                Font = new System.Drawing.Font("Consolas", 10)
            };

            // Добавляем элементы в GroupBox
            hashGroupBox.Controls.Add(hashLabel);
            hashGroupBox.Controls.Add(hashTextBox);
            hashGroupBox.Controls.Add(hashHexLabel);
            hashGroupBox.Controls.Add(hashHexTextBox);

            // Панель с кнопками
            var buttonPanel = new Panel
            {
                Location = new System.Drawing.Point(20, 350),
                Size = new System.Drawing.Size(750, 50)
            };

            var testHashButton = new Button
            {
                Text = "Тестовые данные",
                Location = new System.Drawing.Point(190, 0),
                Size = new System.Drawing.Size(180, 40),
                Font = new System.Drawing.Font("Arial", 10),
                BackColor = System.Drawing.Color.Yellow
            };

            // Добавляем кнопки на панель
            buttonPanel.Controls.Add(testHashButton);

            // Информационная панель внизу
            var infoPanel = new Panel
            {
                Location = new System.Drawing.Point(20, 420),
                Size = new System.Drawing.Size(750, 100),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = System.Drawing.Color.AliceBlue
            };

            var infoLabel = new Label
            {
                Text = "Лабораторная работа по криптографии\nХэш-функция SHA-1\nВыполнил: Разживин А.С. (ПИбд-42)",
                Location = new System.Drawing.Point(10, 10),
                Size = new System.Drawing.Size(730, 80),
                Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Italic),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            infoPanel.Controls.Add(infoLabel);

            // Обработчики событий
            chooseFileButton.Click += (s, e) =>
            {
                using (var openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "Все файлы (*.*)|*.*";
                    openFileDialog.Title = "Выберите файл для хэширования";

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        selectedFilePath = openFileDialog.FileName;
                        fileLabel.Text = $"Выбран файл: {Path.GetFileName(selectedFilePath)}";
                        processButton.Enabled = true;

                        // Показываем информацию о файле
                        try
                        {
                            var fileInfo = new FileInfo(selectedFilePath);
                            var sizeKB = fileInfo.Length / 1024.0;
                            hashLabel.Text = $"Хэш SHA-1 ({fileInfo.Length} байт, {sizeKB:F2} КБ):";
                        }
                        catch { }
                    }
                }
            };

            processButton.Click += (s, e) =>
            {
                if (string.IsNullOrEmpty(selectedFilePath))
                    return;

                using (var saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.FileName = Path.GetFileNameWithoutExtension(selectedFilePath) + "_sha1_hash.txt";
                    saveFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                    saveFileDialog.Title = "Сохранить хэш как...";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            // Читаем исходный файл
                            var inputData = File.ReadAllBytes(selectedFilePath);

                            // Вычисляем хэш
                            var hash = Sha1.ComputeHash(inputData);
                            var hashString = BitConverter.ToString(hash).Replace("-", "").ToLower();

                            // Записываем хэш в текстовый файл
                            File.WriteAllText(saveFileDialog.FileName, hashString);

                            // Отображаем хэш
                            hashHexTextBox.Text = hashString;

                            // Отображаем хэш в более читаемом виде
                            hashTextBox.Text = FormatHashForDisplay(hash);

                            // Показываем подтверждение
                            var result = MessageBox.Show(
                                $"Хэш успешно вычислен!\n\n" +
                                $"Файл: {Path.GetFileName(selectedFilePath)}\n" +
                                $"Хэш: {hashString.Substring(0, 32)}...\n\n" +
                                $"Хэш сохранен в файл:\n{saveFileDialog.FileName}\n\n" +
                                $"Хотите скопировать хэш в буфер обмена?",
                                "Готово",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Information);

                            if (result == DialogResult.Yes)
                            {
                                Clipboard.SetText(hashString);
                                MessageBox.Show("Хэш скопирован в буфер обмена!",
                                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            };

                        testHashButton.Click += (s, e) =>
            {
                // Показываем тестовые данные
                var testForm = new TestDataForm();
                testForm.ShowDialog();
            };

            // Добавляем обработчик для двойного клика по полю с хэшем (для копирования)
            hashHexTextBox.DoubleClick += (s, e) =>
            {
                if (!string.IsNullOrEmpty(hashHexTextBox.Text))
                {
                    Clipboard.SetText(hashHexTextBox.Text);
                    MessageBox.Show("Хэш скопирован в буфер обмена!",
                        "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            // Добавляем все элементы на форму
            this.Controls.AddRange(new Control[]
            {
                titleLabel,
                chooseFileButton,
                fileLabel,
                processButton,
                hashGroupBox,
                buttonPanel,
                infoPanel
            });
        }

        private string FormatHashForDisplay(byte[] hash)
        {
            var hex = BitConverter.ToString(hash).Replace("-", " ");
            // Форматируем в группы по 4 байта
            var result = "";
            for (int i = 0; i < hex.Length; i += 12)
            {
                if (i > 0) result += " ";
                result += hex.Substring(i, Math.Min(11, hex.Length - i));
            }
            return result;
        }

        private void ShowStudentInfo()
        {
            // Более подробная информация о студенте с форматированием
            string studentInfo =
                "ИНФОРМАЦИЯ О СТУДЕНТЕ\n" +
                "ФИО: Разживин Александр Сргеевич\n" +
                "Группа: ПИбд-42\n" +
                "Факультет: ФИСТ\n" +
                "Университет: УлГТУ\n" +
                "Лабораторная работа: №2\n" +
                "Алгоритм: SHA-1\n" +

                "Описание работы:\n" +
                "Разработана программа для вычисления хэш-функции\n" +
                "SHA-1 для файлов любого формата. Программа имеет\n" +
                "графический интерфейс, возможность сохранения\n" +
                "результатов и проверки корректности работы.\n\n";

            MessageBox.Show(studentInfo,
                "Данные студента - Разживин А.С.",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ShowVariantInfo()
        {
            string variantInfo =
                "▶ Номер варианта: 3\n" +
                "▶ Алгоритм: SHA-1 (Secure Hash Algorithm 1)\n";

            MessageBox.Show(variantInfo,
                "Вариант задания",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ShowAlgorithmInfo()
        {
            
        }

        private void ShowProgramInfo()
        {
            
        }
    }
}