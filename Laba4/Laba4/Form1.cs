using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Runtime.CompilerServices;

namespace Laba4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string[] mapData;
        private int[] startPoint;
        private int[] finishPoint;
        private bool pathFound = false;  // Флаг нахождения пути
        bool[,] visited;
        (int, int)[,] parent;

        private void loadButton_Click(object sender, EventArgs e)//загрузка файла 
        {
            checkBox.Checked = false;
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text files (*.txt)|*.txt";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    mapData = File.ReadAllLines(openFileDialog.FileName);
                    pictureBox.Invalidate(); // Перерисовать карту
                    PictureBox_Paint();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке карты: " + ex.Message);
                }
            }
        }

        private void PictureBox_Paint()//отрисовка карты
        {
            if (mapData == null) return;

            Bitmap mapBitmap = new Bitmap(640, 400);
            using (Graphics g = Graphics.FromImage(mapBitmap))
            {
                for (int y = 0; y < mapData.Length; y++)
                {
                    for (int x = 0; x < mapData[y].Length; x++)
                    {
                        char cell = mapData[y][x];
                        Brush brush;

                        if (cell == '.' || char.IsDigit(cell))
                        {
                            brush = Brushes.White; // Проходимая ячейка
                        }
                        else if (cell == '#')
                        {
                            brush = Brushes.Black; // Препятствие
                        }
                        else if (cell == 'P')
                        {
                            brush = Brushes.Blue; // Путь
                        }
                        else
                        {
                            brush = Brushes.Red; // Недоступная ячейка
                        }
                        g.FillRectangle(brush, x * 10, y * 10, 10, 10);
                    }
                }

                if (checkBox.Checked)
                {
                    for (int y = 0; y < mapData.Length; y++)
                    {
                        for (int x = 0; x < mapData[0].Length; x++)
                        {
                            Brush brush;
                            char cell = mapData[y][x];
                            if (visited[y, x] && cell != '#')
                            {
                                brush = Brushes.LightGray;
                                g.FillRectangle(brush, x * 10, y * 10, 10, 10);
                                g.DrawRectangle(Pens.Gray, x * 10, y * 10, 10, 10);
                            }
                            if (cell == 'P')
                            {
                                brush = Brushes.Blue; // Путь
                                g.FillRectangle(brush, x * 10, y * 10, 10, 10);
                            }
                        }
                    }
                }

                if (startPoint != null)
                {
                    g.FillEllipse(Brushes.Green, startPoint[0] * 10, startPoint[1] * 10, 10, 10);
                }

                // Отрисовка финишной позиции
                if (finishPoint != null)
                {
                    g.FillEllipse(Brushes.Blue, finishPoint[0] * 10, finishPoint[1] * 10, 10, 10);
                }
                pictureBox.Image = mapBitmap;
            }
        }

        private void setStartButton_Click(object sender, EventArgs e)
        {
            if (int.TryParse(startX.Text, out int resultX) && int.TryParse(startY.Text, out int resultY))
            {
                if (resultX >= 10 && resultX <= 630 && resultY >= 10 && resultY <= 390)
                {
                    if (mapData[resultY / 10][resultX / 10] == '.' || char.IsDigit(mapData[resultY / 10][resultX / 10]))
                    {
                        startPoint = new int[] { resultX / 10, resultY / 10 };
                        PictureBox_Paint();
                    }
                    else { MessageBox.Show("Клетка занята."); }
                }
                else { MessageBox.Show("Некорректные координаты старта. Координаты должны входить в интервал [10,630]"); }
            }
            else
            {
                MessageBox.Show("Некорректные координаты старта.");
            }
        }

        private void setFinishButton_Click(object sender, EventArgs e)
        {
            if (int.TryParse(finishX.Text, out int resultX) && int.TryParse(finishY.Text, out int resultY))
            {
                if (resultX >= 10 && resultX <= 630 && resultY >= 10 && resultY <= 390)
                {
                    if (mapData[resultY / 10][resultX / 10] == '.' || char.IsDigit(mapData[resultY / 10][resultX / 10]))
                    {
                        finishPoint = new int[] { resultX / 10, resultY / 10 };
                        PictureBox_Paint();
                    }
                    else { MessageBox.Show("Клетка занята."); }
                }
                else { MessageBox.Show("Некорректные координаты финиша или клетка занята. Координаты должны входить в интервал [10,630]"); }
            }
            else
            {
                MessageBox.Show("Некорректные координаты финиша.");
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text files (*.txt)|*.txt";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllLines(saveFileDialog.FileName, mapData);
                    MessageBox.Show("Карта успешно сохранена.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении карты: " + ex.Message);
                }
            }
        }

        private void pictureBox_MouseClick(object sender, MouseEventArgs e)
        {
            if (mapData == null) return;

            int cellSize = 10; // Размер ячейки 10x10 пикселей
            int x = e.X / cellSize;
            int y = e.Y / cellSize;

            if (x >= 1 && x < mapData[0].Length - 1 && y >= 1 && y < mapData.Length - 1)
            {
                char cell = mapData[y][x];
                if (startPoint == null && finishPoint != null && (finishPoint[0] == x && finishPoint[1] == y))
                {
                    MessageBox.Show("Клетка занята.");
                }
                else if (finishPoint == null && startPoint != null && (startPoint[0] == x && startPoint[1] == y))
                {
                    MessageBox.Show("Клетка занята.");
                }
                else if (finishPoint != null && startPoint != null && (startPoint[0] == x && startPoint[1] == y || finishPoint[0] == x && finishPoint[1] == y))
                {
                    MessageBox.Show("Клетка занята.");
                }
                else
                {
                    if (cell == '.' || char.IsDigit(cell)) { mapData[y] = mapData[y].Remove(x, 1).Insert(x, "#"); } // Занята
                    else if (cell == '#') { mapData[y] = mapData[y].Remove(x, 1).Insert(x, "."); }
                    PictureBox_Paint();
                }
            }
        }

        private void startSimulationButton_Click(object sender, EventArgs e)
        {
            RunBFS();
        }
        private void RunBFS()
        {
            if (startPoint == null || finishPoint == null)
            {
                MessageBox.Show("Укажите стартовую и конечную точки!");
                return;
            }

            // Инициализация
            Queue<(int, int)> queue = new Queue<(int, int)>();
            visited = new bool[40, 64];
            int[,] distance = new int[40, 64];
            parent = new (int, int)[40, 64];

            // Задаем стартовые значения
            queue.Enqueue((startPoint[0], startPoint[1]));
            visited[startPoint[1], startPoint[0]] = true;
            distance[startPoint[1], startPoint[0]] = 0;

            // Направления для перемещения (вверх, вниз, влево, вправо)
            int[] dx = { 0, 0, -1, 1 };
            int[] dy = { -1, 1, 0, 0 };

            // BFS-цикл
            while (queue.Count > 0)
            {
                (int x, int y) = queue.Dequeue();

                // Если достигли финиша, останавливаем поиск
                if (x == finishPoint[0] && y == finishPoint[1])
                {
                    HighlightPath(parent, startPoint[0], startPoint[1], finishPoint[0], finishPoint[1]);
                    return;
                }

                // Проверяем соседей
                for (int i = 0; i < 4; i++)
                {
                    int newX = x + dx[i];
                    int newY = y + dy[i];

                    // Проверяем, что сосед внутри карты, не препятствие и не посещен
                    if (newX >= 1 && newX < 63 && newY >= 1 && newY < 40 && mapData[y][x] != '#' && !visited[newY, newX])
                    {
                        textBox1.Text = mapData[y][x].ToString();
                        queue.Enqueue((newX, newY));
                        visited[newY, newX] = true;
                        distance[newY, newX] = distance[y, x] + 1;
                        parent[newY, newX] = (x, y);
                        AnimateCell(x, y);
                    }
                }
            }
            MessageBox.Show("Путь не найден!");
        }

        // Подсветка пути на карте
        private void HighlightPath((int, int)[,] parent, int startX, int startY, int finishX, int finishY)
        {
            int x = finishX, y = finishY;
            while ((x, y) != (startX, startY))
            {
                mapData[y] = mapData[y].Remove(x, 1).Insert(x, "P");// Обозначение пути
                (x, y) = parent[y, x];
            }
            PictureBox_Paint();
        }

        private void AnimateCell(int x, int y)
        {
            using (Graphics g = pictureBox.CreateGraphics())
            {
                Brush brush = Brushes.LightGray;
                g.FillRectangle(brush, x * 10, y * 10, 10, 10);
                g.DrawRectangle(Pens.Gray, x * 10, y * 10, 10, 10);
            }
            System.Threading.Thread.Sleep(10);

        }

        private void checkBox_CheckedChanged(object sender, EventArgs e)
        {
            PictureBox_Paint();
        }

        private void csvButton_Click(object sender, EventArgs e)
        {
            if (parent == null)
            {
                MessageBox.Show("Маршрут не найден. Сохранение невозможно.");
                return;
            }

            // Список для хранения строк в формате CSV
            List<string> commands = new List<string>();

            // Текущая позиция в конце пути
            int x = finishPoint[0], y = finishPoint[1];
            (int, int) current = (x, y);
            (int, int) previous;
            // Определяем направление
            int direction; // 0 - стоп (на случай ошибки)

            // Восстанавливаем путь от конца к началу
            while ((x, y) != (startPoint[0], startPoint[1]))
            {
                previous = parent[y, x];

                if (previous.Item2 == y - 1) direction = 1; // Север
                else if (previous.Item1 == x + 1) direction = 2; // Восток
                else if (previous.Item2 == y + 1) direction = 3; // Юг
                else if (previous.Item1 == x - 1) direction = 4; // Запад
                else direction = 0; // Стоп (например, начальная точка)

                commands.Add($"{direction};{x};{y}");

                // Переходим к следующей точке пути
                (x, y) = previous;
            }

            // Добавляем стартовую точку (стоп)
            commands.Add($"0;{startPoint[0]};{startPoint[1]}");

            // Инвертируем команды, так как мы шли от конца к началу
            commands.Reverse();

            // Выбор файла для сохранения
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV files (*.csv)|*.csv";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Сохраняем команды в файл
                    File.WriteAllLines(saveFileDialog.FileName, commands);
                    MessageBox.Show("Маршрут успешно сохранён в CSV файл.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении маршрута: " + ex.Message);
                }
            }
        }
    }
}
