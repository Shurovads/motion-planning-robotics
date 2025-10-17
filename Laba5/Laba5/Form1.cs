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

namespace Laba5
{
    public partial class Form1 : Form
    {
        private List<List<PointF>> obstacles = new List<List<PointF>>(); // Список препятствий
        private PointF? startPosition = null; // Стартовая позиция
        private PointF? finishPosition = null; // Финишная позиция
        private List<Tuple<PointF, PointF>> visibilityGraph = new List<Tuple<PointF, PointF>>(); // Граф видимости
        private List<Tuple<PointF, PointF>> filteredLongGraph = new List<Tuple<PointF, PointF>>(); // Отфильтрованный граф
        private List<Tuple<PointF, PointF>> filteredGraph = new List<Tuple<PointF, PointF>>(); // Отфильтрованный граф
        private List<PointF> path = new List<PointF>(); // Найденный маршрут
        private float maxDistance = 400; // Максимальная длина линии связи (по умолчанию)
        Bitmap bitmap = new Bitmap(640, 400);
        Boolean allLines = false;
        Boolean longLines = false;
        Boolean deleteLines = false;
        Boolean Line = false;
        Boolean orange = false;
        public Form1()
        {
            InitializeComponent();
            txtMaxDistance.Text = "400";
        }

        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "TXT Files (*.txt)|*.txt",
                Title = "Выберите файл с картой препятствий"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                obstacles.Clear();
                listBoxFileContent.Items.Clear();

                LoadFromTXT(filePath);
                
                DrawMap();
            }
        }

        private void LoadFromTXT(string filePath)
        {
            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                listBoxFileContent.Items.Add(line);
                var points = line.Split(';') // Каждая строка представляет полигон
                    .Select(pair => pair.Split(','))
                    .Select(coords => new PointF(float.Parse(coords[0]), float.Parse(coords[1])))
                    .ToList();
                obstacles.Add(points);
            }
        }
        private void DrawMap()
        {
            int panelWidth = pictureBox.Width;
            int panelHeight = pictureBox.Height;
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.White); // Свободное пространство - белый цвет

                foreach (var obstacle in obstacles)
                {
                    var points = obstacle.Select(p => new PointF(
                        p.X * panelWidth / 16, // Пропорциональное масштабирование по X
                        panelHeight - p.Y * panelHeight / 10 // Пропорциональное масштабирование по Y
                    )).ToArray();

                    g.FillPolygon(Brushes.Gray, points); // Закрашивание полигона препятствия
                }

                // Отрисовка стартовой позиции
                if (startPosition!=null)
                {
                    var startPoint = TransformCoordinates(startPosition.Value, panelWidth, panelHeight);
                    g.FillEllipse(Brushes.Green, startPoint.X - 5, startPoint.Y - 5, 10, 10);
                }

                // Отрисовка финишной позиции
                if (finishPosition!=null)
                {
                    var finishPoint = TransformCoordinates(finishPosition.Value, panelWidth, panelHeight);
                    g.FillEllipse(Brushes.Blue, finishPoint.X - 5, finishPoint.Y - 5, 10, 10);
                }

                // Отрисовка графа видимости
                if (allLines)
                {
                    foreach (var edge in visibilityGraph)
                    {
                        var p1 = TransformCoordinates(edge.Item1, panelWidth, panelHeight);
                        var p2 = TransformCoordinates(edge.Item2, panelWidth, panelHeight);
                        g.DrawLine(Pens.Yellow, p1, p2);
                    }
                }

                if (longLines)
                {
                    // Отрисовка фильтрованного графа
                    foreach (var edge in filteredLongGraph)
                    {
                        var p1 = TransformCoordinates(edge.Item1, panelWidth, panelHeight);
                        var p2 = TransformCoordinates(edge.Item2, panelWidth, panelHeight);
                        g.DrawLine(Pens.Blue, p1, p2);
                    }
                }

                if (deleteLines)
                {
                    // Отрисовка фильтрованного графа
                    foreach (var edge in filteredGraph)
                    {
                        var p1 = TransformCoordinates(edge.Item1, panelWidth, panelHeight);
                        var p2 = TransformCoordinates(edge.Item2, panelWidth, panelHeight);
                        g.DrawLine(Pens.Red, p1, p2);
                    }
                }

                if (Line)
                {
                    for (int i = 0; i < path.Count - 1; i++)
                    {
                        var start = TransformCoordinates(path[i], pictureBox.Width, pictureBox.Height);
                        var end = TransformCoordinates(path[i + 1], pictureBox.Width, pictureBox.Height);

                        // Рисуем путь красным цветом
                        g.DrawLine(new Pen(Color.Green, 2), start, end);
                    }
                }

                if (orange)
                {
                    foreach (var polygon in obstacles)
                    {
                        for (int i = 0; i < path.Count - 1; i++)
                        {
                            int index1 = polygon.IndexOf(path[i]);
                            if (polygon.IndexOf(path[i])!=-1)
                            {
                                var points = polygon.Select(p => new PointF(
                                p.X * panelWidth / 16, // Пропорциональное масштабирование по X
                                panelHeight - p.Y * panelHeight / 10 // Пропорциональное масштабирование по Y
                                )).ToArray();

                                g.FillPolygon(Brushes.Orange, points); // Закрашивание полигона препятствия
                            }
                        }
                        
                    }
                }
            }
            pictureBox.Image = bitmap;
        }

        private PointF TransformCoordinates(PointF coord, int panelWidth, int panelHeight)
        {
            return new PointF(
                coord.X * panelWidth / 16,
                panelHeight - coord.Y * panelHeight / 10
            );
        }

        private void pictureBox_MouseClick(object sender, MouseEventArgs e)
        {
            int panelWidth = pictureBox.Width;
            int panelHeight = pictureBox.Height;

            PointF clickedPoint = new PointF(e.X, e.Y);         

            if (e.Button == MouseButtons.Left)
            {
                // Левая кнопка мыши — стартовая позиция 
                if (!IsPointValid(clickedPoint))
                {
                    MessageBox.Show("Стартовая позиция находится внутри препятствия или пересекается с ним.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    PointF startPoint = new PointF(clickedPoint.X * 16f / panelWidth, 10f - clickedPoint.Y * 10f / panelHeight);
                    startPosition = startPoint;
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                // Правая кнопка мыши — финишная позиция 
                if (!IsPointValid(clickedPoint))
                {
                    MessageBox.Show("Финишная позиция находится внутри препятствия или пересекается с ним.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    PointF finishPoint = new PointF(clickedPoint.X * 16f / panelWidth, 10f - clickedPoint.Y * 10f / panelHeight);
                    finishPosition = finishPoint;
                    DrawMap();
                }
            }

            DrawMap();
        }

        private void setStart_Click(object sender, EventArgs e)
        {
            if (int.TryParse(startX.Text, out int resultX) && int.TryParse(startY.Text, out int resultY))
            {
                if (resultX >= 10 && resultX <= 630 && resultY >= 10 && resultY <= 390)
                {
                    PointF startPoint = new PointF(resultX, resultY);
                    if (!IsPointValid(startPoint))
                    {
                        MessageBox.Show("Стартовая позиция находится внутри препятствия или пересекается с ним.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else 
                    {
                        startPoint = new PointF(resultX * 16f / pictureBox.Width, 10f - resultY * 10f / pictureBox.Height);
                        startPosition = startPoint;
                        DrawMap(); 
                    }
                }
                else { MessageBox.Show("Некорректные координаты старта. Координаты должны входить в интервал [10,630]"); }
            }
            else
            {
                MessageBox.Show("Некорректные координаты старта.");
            }
        }

        private void setFinish_Click(object sender, EventArgs e)
        {
            if (int.TryParse(finishX.Text, out int resultX) && int.TryParse(finishY.Text, out int resultY))
            {
                if (resultX >= 10 && resultX <= 630 && resultY >= 10 && resultY <= 390)
                {
                    PointF finishPoint = new PointF(resultX, resultY);
                    if (!IsPointValid(finishPoint))
                    {
                        MessageBox.Show("Финишная позиция находится внутри препятствия или пересекается с ним.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }                   
                    else 
                    {
                        finishPoint = new PointF(resultX * 16f / pictureBox.Width, 10f - resultY * 10f / pictureBox.Height);
                        finishPosition = finishPoint;
                        DrawMap(); 
                    }
                }
                else { MessageBox.Show("Некорректные координаты финиша или клетка занята. Координаты должны входить в интервал [10,630]"); }
            }
            else
            {
                MessageBox.Show("Некорректные координаты финиша.");
            }
        }

        private bool IsPointValid(PointF point)
        {
            for (int i = 0; i < 11; i++)
            {
                for (int j = 0; j < 11; j++)
                {
                    Color pixelColor = bitmap.GetPixel((int)point.X+i, (int)point.Y + j);
                    if (pixelColor.R == 128 && pixelColor.G == 128 && pixelColor.B == 128)
                    {
                        return false;
                    }

                }
            }
            return true; // Точка вне всех полигонов
        }

        private void checkBoxAllLines_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxAllLines.Checked)
            {
                if (startPosition != null && finishPosition != null)
                {
                    GenerateVisibilityGraph();
                    allLines = true;
                    DrawMap();
                }
                else 
                { 
                    MessageBox.Show("Введите старт и финиш!");
                    checkBoxAllLines.Checked = false;
                }
            }
            else
            {
                allLines = false;
                DrawMap();
            }

        }

        private void checkBoxLongLines_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxLongLines.Checked)
            {
                if (float.TryParse(txtMaxDistance.Text, out float inputDistance) && inputDistance > 0)
                {
                    if (startPosition != null && finishPosition != null)
                    {
                        maxDistance = inputDistance;
                        FilterLongLines();
                        longLines = true;
                        DrawMap();
                    }
                    else
                    {
                        MessageBox.Show("Введите старт и финиш!");
                        checkBoxLongLines.Checked = false;
                    }
                }
                else
                {
                    MessageBox.Show("Введите корректное положительное число для длины связи!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    checkBoxLongLines.Checked = false;
                }
            }
            else 
            { 
                longLines = false;
                DrawMap();
            }
        }

        private void checkBoxDeleteLines_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxDeleteLines.Checked)
            {
                if (startPosition != null && finishPosition != null)
                {
                    FilterGraphByObstacles();
                    deleteLines = true;
                    DrawMap();
                }
                else
                {
                    MessageBox.Show("Укажите старт и финиш!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    checkBoxDeleteLines.Checked = false;
                }
            }
            else
            {
                deleteLines = false;
                DrawMap();
            }
        }

        private void checkBoxFindLines_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxFindLines.Checked)
            {
                if (float.TryParse(txtMaxDistance.Text, out float inputDistance) && inputDistance > 0)
                {
                    maxDistance = inputDistance;
                    if (startPosition != null && finishPosition != null)
                    {
                        FilterGraphByObstacles();
                        path = FindPathDijkstra(startPosition.Value, finishPosition.Value, filteredGraph);
                        Line = true;
                        DrawMap();
                    }
                    else
                    {
                        MessageBox.Show("Укажите старт и финиш!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        checkBoxFindLines.Checked = false;
                    }
                }
                else
                {
                    MessageBox.Show("Введите корректное положительное число для длины связи!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    checkBoxLongLines.Checked = false;
                }
            }
            else
            {
                Line = false;
                DrawMap();
            }
        }
        private void GenerateVisibilityGraph()
        {
            visibilityGraph.Clear();
            List<PointF> allPoints = obstacles.SelectMany(p => p).ToList();
            if (startPosition != null) allPoints.Add(startPosition.Value);
            if (finishPosition != null) allPoints.Add(finishPosition.Value);

            foreach (var p1 in allPoints)
            {
                foreach (var p2 in allPoints)
                {
                    if (p1 != p2)
                    {
                        visibilityGraph.Add(Tuple.Create(p1, p2));
                    }
                }
            }
        }

        private void FilterLongLines()
        {
            filteredLongGraph.Clear();
            List<PointF> allPoints = obstacles.SelectMany(p => p).ToList();
            if (startPosition != null) allPoints.Add(startPosition.Value);
            if (finishPosition != null) allPoints.Add(finishPosition.Value);

            foreach (var p1 in allPoints)
            {
                foreach (var p2 in allPoints)
                {
                    if (p1 != p2)
                    {
                        double distance = Math.Sqrt(Math.Pow((int)Math.Abs(p1.X - p2.X)*40,2) + Math.Pow((int)Math.Abs(p1.Y - p2.Y)*40, 2));
                        if (distance <= maxDistance)
                        {
                            filteredLongGraph.Add(Tuple.Create(p1, p2));
                        }
                    }
                }
            }
        }

        private bool AreSegmentsIntersecting(PointF p1, PointF p2, PointF q1, PointF q2)
        {
            // Вычисление векторного произведения
            float CrossProduct(PointF a, PointF b, PointF c)
            {
                return (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
            }

            // Проверяем, находятся ли точки по разные стороны
            float d1 = CrossProduct(q1, q2, p1);
            float d2 = CrossProduct(q1, q2, p2);
            float d3 = CrossProduct(p1, p2, q1);
            float d4 = CrossProduct(p1, p2, q2);

            // Основное условие пересечения
            if (d1 * d2 < 0 && d3 * d4 < 0)
                return true;

            return false;
        }

        private bool IsEdgeIntersectingPolygon(PointF p1, PointF p2, List<List<PointF>> polygons)
        {
            foreach (var polygon in polygons)
            {
                int index1 = polygon.IndexOf(p1);
                int index2 = polygon.IndexOf(p2);
                // Если одна из точек не найдена в полигоне
                if (index1 == -1 || index2 == -1)
                {
                    for (int i = 0; i < polygon.Count; i++)
                    {
                        // Определяем текущую сторону полигона
                        PointF q1 = polygon[i];
                        PointF q2 = polygon[(i + 1) % polygon.Count]; // Замкнутый контур

                        if (AreSegmentsIntersecting(p1, p2, q1, q2))
                            return true;
                    }
                }
                else// polygon has p1 and p2
                {
                    // Проверяем, соседние ли точки
                    if ((Math.Abs(index1 - index2)) == 1 || (index1 == 0 && index2 == polygon.Count - 1) || (index2 == 0 && index1 == polygon.Count - 1))
                    {
                        return false;
                    }
                    else { return true; }
                }
            }
            return false;
        }

        private void FilterGraphByObstacles()
        {
            if (checkBoxLongLines.Checked || checkBoxFindLines.Checked)
            {
                FilterLongLines();
                filteredGraph = filteredLongGraph.Where(edge =>
            !IsEdgeIntersectingPolygon(edge.Item1, edge.Item2, obstacles)).ToList();
            }
            else
            {
                if (visibilityGraph.Count!=0)
                {
                    filteredGraph = visibilityGraph.Where(edge =>
                !IsEdgeIntersectingPolygon(edge.Item1, edge.Item2, obstacles)).ToList();
                }
                else
                {
                    GenerateVisibilityGraph();
                    filteredGraph = visibilityGraph.Where(edge =>
                !IsEdgeIntersectingPolygon(edge.Item1, edge.Item2, obstacles)).ToList();
                }
            }
        }

        // Метод для поиска кратчайшего пути (алгоритм Дейкстры)
        private List<PointF> FindPathDijkstra(PointF start, PointF finish, List<Tuple<PointF, PointF>> filteredGraph)
        {
            // Словарь для хранения минимальных расстояний до каждой точки
            var distances = new Dictionary<PointF, float>();

            // Словарь для отслеживания предшественников (для восстановления пути)
            var predecessors = new Dictionary<PointF, PointF?>();

            // Множество всех точек графа
            var points = new HashSet<PointF>();

            // Инициализация расстояний
            foreach (var edge in filteredGraph)
            {
                points.Add(edge.Item1);
                points.Add(edge.Item2);
                distances[edge.Item1] = float.MaxValue;
                distances[edge.Item2] = float.MaxValue;
                predecessors[edge.Item1] = null;
                predecessors[edge.Item2] = null;
            }

            // Расстояние до начальной точки равно 0
            distances[start] = 0;

            // Множество непосещенных точек
            var unvisited = new HashSet<PointF>(points);

            // Пока есть непосещенные точки
            while (unvisited.Count > 0)
            {
                // Находим точку с минимальным расстоянием из непосещенных
                var current = unvisited.OrderBy(p => distances[p]).FirstOrDefault();

                // Если текущая точка равна конечной или расстояние до неё бесконечно, прерываем цикл
                if (current.Equals(finish) || distances[current] == float.MaxValue)
                {
                    break;
                }

                // Удаляем текущую точку из непосещенных
                unvisited.Remove(current);

                // Обрабатываем соседей текущей точки
                var neighbors = filteredGraph
                    .Where(edge => edge.Item1.Equals(current) || edge.Item2.Equals(current))
                    .Select(edge => edge.Item1.Equals(current) ? edge.Item2 : edge.Item1)
                    .Where(neighbor => unvisited.Contains(neighbor));

                foreach (var neighbor in neighbors)
                {
                    // Вычисляем расстояние до соседа через текущую точку
                    float distance = distances[current] + CalculateDistance1(current, neighbor);

                    // Если найдено более короткое расстояние, обновляем его
                    if (distance < distances[neighbor])
                    {
                        distances[neighbor] = distance;
                        predecessors[neighbor] = current;
                    }
                }
            }

            // Восстанавливаем путь
            var path = new List<PointF>();
            PointF? step = finish; // Используем nullable тип
            while (step != null)
            {
                path.Insert(0, step.Value); // Так как step может быть null, обращаемся к Value
                if (predecessors.ContainsKey(step.Value))
                {
                    step = predecessors[step.Value]; // Обновляем текущую точку
                }
                else
                {
                    step = null; // Завершаем цикл, если предшественник отсутствует
                }
            }


            // Если путь не начинается с начальной точки, возвращаем пустой список
            if (path.FirstOrDefault() != start)
            {
                return new List<PointF>();
            }

            return path;
        }

        // Метод для вычисления расстояния между двумя точками
        private float CalculateDistance1(PointF pointA, PointF pointB)
        {
            return (float)Math.Sqrt(Math.Pow(pointB.X - pointA.X, 2) + Math.Pow(pointB.Y - pointA.Y, 2));
        }

        private List<(int Index, float Angle, float Distance, PointF Coordinates, float Course)> ConvertPathToPlannerData(List<PointF> path)
        {
            var data = new List<(int, float, float, PointF, float)>();
            float angle = 0; // Угол поворота
            float distance = 0; // Расстояние до следующей точки
            float course = 0; // Текущий курс

            for (int i = 0; i < path.Count; i++)
            {
                if (i > 0 && i<path.Count-1)
                {
                    angle = course;
                    
                    if (i < path.Count - 1)
                    {
                        // Вычисляем угол поворота
                        course = CalculateAngleUsingArcsin(path[i], path[i + 1]);
                    }
                }
                else if (i == path.Count-1)
                {
                    angle = course;
                    // Угол для первой точки отсчитывается от направления на север (Y+)
                    course = 0;
                }
                else
                {
                    // Угол для первой точки отсчитывается от направления на север (Y+)
                    course = CalculateAngleUsingArcsin(path[i], path[i+1]);
                    angle = 0;
                    distance = 0;
                }

                if (i >0)
                {
                    // Вычисляем расстояние до следующей точки
                    distance = CalculateDistance(path[i-1], path[i]);
                }

                // Добавляем данные для текущей точки
                data.Add((i + 1, angle, distance, path[i], course));
            }

            return data;
        }

        
        private float CalculateAngleUsingArcsin(PointF from, PointF to)
        {
            float dx = to.X - from.X;
            float dy = to.Y - from.Y;

            // Длина вектора
            float distance = (float)Math.Sqrt(dx * dx + dy * dy);

            // Нормализуем вектор
            float nx = dx / distance;
            float ny = dy / distance;

            // Угол в радианах через арксинус
            float angleRad = (float)Math.Asin(ny); // Используем только y-компоненту
            float angleDeg = angleRad * 180.0f / (float)Math.PI;

            // Коррекция угла на основе знака x-компоненты
            if (nx < 0)
            {
                angleDeg = 180 - angleDeg; // Левый полукруг
            }
            else if (ny < 0)
            {
                angleDeg += 360; // Углы в четвертой четверти
            }

            return ((360-angleDeg)+90)%360; // Убедимся, что угол лежит в диапазоне [0, 360)
        }


        private float CalculateDistance(PointF a, PointF b)
        {
            return (float)Math.Sqrt(Math.Pow(b.X - a.X, 2) + Math.Pow(b.Y - a.Y, 2));
        }

        private void SavePlannerDataToCSV(List<(int Index, float Angle, float Distance, PointF Coordinates, float Course)> plannerData)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                Title = "Сохранить маршрут в CSV"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName))
                {
                    // Записываем данные
                    foreach (var entry in plannerData)
                    {
                        writer.WriteLine($"{entry.Index};{entry.Angle:F2};{entry.Distance:F2};{entry.Coordinates.X:F2};{entry.Coordinates.Y:F2};{entry.Course:F2}");
                    }
                }

                MessageBox.Show("Маршрут успешно сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonCSV_Click(object sender, EventArgs e)
        {
            if (path.Count!=0)
            {
                var plannerData = ConvertPathToPlannerData(path);
                SavePlannerDataToCSV(plannerData);
            }
        }

        private void checkBoxOrange_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxOrange.Checked)
            {
                if (path.Count!=0)
                {
                    orange = true;
                    DrawMap();
                }
                else
                {
                    checkBoxOrange.Checked = false;
                    MessageBox.Show("Сначала найдите путь!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                orange = false;
                DrawMap();
            }
        }
    }
}
