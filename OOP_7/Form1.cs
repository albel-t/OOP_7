using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace OOP_7
{
    public partial class Form1 : Form
    {
        // Рисуемые фигуры
        private List<Figure> figures = new List<Figure>();
        private Figure currentFigure = null;
        private Point startPoint;
        private bool isDrawing = false;

        // Инструменты рисования
        private enum DrawingTool { Line, Rectangle, Ellipse }
        private DrawingTool currentTool = DrawingTool.Line;

        // Атрибуты рисования
        private Color outlineColor = Color.Black;
        private Color fillColor = Color.Yellow;
        private float penWidth = 2.0f;
        private bool isFilled = false;

        // Режимы работы
        private bool isTransforming = false;
        private enum TransformMode { None, Move, Scale, Rotate }
        private TransformMode currentTransform = TransformMode.None;
        private Point transformStartPoint;

        // Изображение
        private Bitmap canvasBitmap;
        private Graphics canvasGraphics;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents();
            InitializeCanvas();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Графический редактор";
            this.ClientSize = new Size(1024, 768);
            this.BackColor = Color.White;
            this.DoubleBuffered = true;

            // Создание панели инструментов
            CreateToolbar();
            CreatePropertyPanel();
        }

        private void CreateToolbar()
        {
            ToolStrip toolStrip = new ToolStrip();
            toolStrip.Dock = DockStyle.Top;

            // Кнопки выбора фигур
            ToolStripButton btnLine = new ToolStripButton("Линия");
            btnLine.Click += (s, e) => { currentTool = DrawingTool.Line; UpdateStatus(); };

            ToolStripButton btnRect = new ToolStripButton("Прямоугольник");
            btnRect.Click += (s, e) => { currentTool = DrawingTool.Rectangle; UpdateStatus(); };

            ToolStripButton btnEllipse = new ToolStripButton("Окружность");
            btnEllipse.Click += (s, e) => { currentTool = DrawingTool.Ellipse; UpdateStatus(); };

            toolStrip.Items.Add(btnLine);
            toolStrip.Items.Add(btnRect);
            toolStrip.Items.Add(btnEllipse);
            toolStrip.Items.Add(new ToolStripSeparator());

            // Кнопки преобразований
            ToolStripButton btnMove = new ToolStripButton("Сдвиг");
            btnMove.Click += (s, e) => { currentTransform = TransformMode.Move; isTransforming = true; UpdateStatus(); };

            ToolStripButton btnScale = new ToolStripButton("Масштаб");
            btnScale.Click += (s, e) => { currentTransform = TransformMode.Scale; isTransforming = true; UpdateStatus(); };

            ToolStripButton btnRotate = new ToolStripButton("Поворот");
            btnRotate.Click += (s, e) => { currentTransform = TransformMode.Rotate; isTransforming = true; UpdateStatus(); };

            toolStrip.Items.Add(btnMove);
            toolStrip.Items.Add(btnScale);
            toolStrip.Items.Add(btnRotate);
            toolStrip.Items.Add(new ToolStripSeparator());

            // Кнопки работы с файлами
            ToolStripButton btnOpen = new ToolStripButton("Открыть");
            btnOpen.Click += BtnOpen_Click;

            ToolStripButton btnSave = new ToolStripButton("Сохранить");
            btnSave.Click += BtnSave_Click;

            ToolStripButton btnClear = new ToolStripButton("Очистить");
            btnClear.Click += (s, e) => { ClearCanvas(); };

            toolStrip.Items.Add(btnOpen);
            toolStrip.Items.Add(btnSave);
            toolStrip.Items.Add(btnClear);

            this.Controls.Add(toolStrip);
        }

        private void CreatePropertyPanel()
        {
            Panel propertyPanel = new Panel();
            propertyPanel.Dock = DockStyle.Right;
            propertyPanel.Width = 200;
            propertyPanel.BackColor = Color.LightGray;

            // Цвет контура
            Label lblOutline = new Label();
            lblOutline.Text = "Цвет контура:";
            lblOutline.Location = new Point(10, 10);
            lblOutline.Size = new Size(100, 25);

            Button btnOutlineColor = new Button();
            btnOutlineColor.Text = "Выбрать";
            btnOutlineColor.Location = new Point(110, 10);
            btnOutlineColor.Size = new Size(80, 25);
            btnOutlineColor.BackColor = outlineColor;
            btnOutlineColor.Click += (s, e) =>
            {
                ColorDialog cd = new ColorDialog();
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    outlineColor = cd.Color;
                    btnOutlineColor.BackColor = outlineColor;
                    UpdateStatus();
                }
            };

            // Цвет заливки
            Label lblFill = new Label();
            lblFill.Text = "Цвет заливки:";
            lblFill.Location = new Point(10, 45);
            lblFill.Size = new Size(100, 25);

            Button btnFillColor = new Button();
            btnFillColor.Text = "Выбрать";
            btnFillColor.Location = new Point(110, 45);
            btnFillColor.Size = new Size(80, 25);
            btnFillColor.BackColor = fillColor;
            btnFillColor.Click += (s, e) =>
            {
                ColorDialog cd = new ColorDialog();
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    fillColor = cd.Color;
                    btnFillColor.BackColor = fillColor;
                    UpdateStatus();
                }
            };

            // Толщина линии
            Label lblWidth = new Label();
            lblWidth.Text = "Толщина линии:";
            lblWidth.Location = new Point(10, 80);
            lblWidth.Size = new Size(100, 25);

            NumericUpDown nudWidth = new NumericUpDown();
            nudWidth.Location = new Point(110, 80);
            nudWidth.Size = new Size(80, 25);
            nudWidth.Minimum = 1;
            nudWidth.Maximum = 20;
            nudWidth.Value = (decimal)penWidth;
            nudWidth.ValueChanged += (s, e) =>
            {
                penWidth = (float)nudWidth.Value;
                UpdateStatus();
            };

            // Заливка
            CheckBox chkFilled = new CheckBox();
            chkFilled.Text = "Заливка фигур";
            chkFilled.Location = new Point(10, 115);
            chkFilled.Size = new Size(120, 25);
            chkFilled.Checked = isFilled;
            chkFilled.CheckedChanged += (s, e) =>
            {
                isFilled = chkFilled.Checked;
                UpdateStatus();
            };

            propertyPanel.Controls.Add(lblOutline);
            propertyPanel.Controls.Add(btnOutlineColor);
            propertyPanel.Controls.Add(lblFill);
            propertyPanel.Controls.Add(btnFillColor);
            propertyPanel.Controls.Add(lblWidth);
            propertyPanel.Controls.Add(nudWidth);
            propertyPanel.Controls.Add(chkFilled);

            this.Controls.Add(propertyPanel);
        }

        private void InitializeCanvas()
        {
            canvasBitmap = new Bitmap(this.ClientSize.Width, this.ClientSize.Height);
            canvasGraphics = Graphics.FromImage(canvasBitmap);
            canvasGraphics.Clear(Color.White);
            canvasGraphics.SmoothingMode = SmoothingMode.AntiAlias;

            this.Paint += Form1_Paint;
            this.MouseDown += Form1_MouseDown;
            this.MouseMove += Form1_MouseMove;
            this.MouseUp += Form1_MouseUp;
            this.Resize += Form1_Resize;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            // Отрисовка всех фигур
            foreach (var figure in figures)
            {
                figure.Draw(e.Graphics);
            }

            // Отрисовка текущей фигуры во время рисования
            if (isDrawing && currentFigure != null)
            {
                currentFigure.Draw(e.Graphics);
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (isTransforming && figures.Count > 0)
                {
                    // Начало преобразования последней фигуры
                    transformStartPoint = e.Location;
                }
                else
                {
                    // Начало рисования новой фигуры
                    startPoint = e.Location;
                    isDrawing = true;

                    // Создание новой фигуры
                    switch (currentTool)
                    {
                        case DrawingTool.Line:
                            currentFigure = new LineFigure(startPoint, startPoint, outlineColor, penWidth);
                            break;
                        case DrawingTool.Rectangle:
                            currentFigure = new RectangleFigure(startPoint, startPoint, outlineColor, fillColor, penWidth, isFilled);
                            break;
                        case DrawingTool.Ellipse:
                            currentFigure = new EllipseFigure(startPoint, startPoint, outlineColor, fillColor, penWidth, isFilled);
                            break;
                    }
                }
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing && currentFigure != null)
            {
                // Обновление текущей фигуры
                currentFigure.UpdateEndPoint(e.Location);
                this.Invalidate();
            }
            else if (isTransforming && figures.Count > 0 && e.Button == MouseButtons.Left)
            {
                // Применение преобразования к последней фигуре
                Figure lastFigure = figures[figures.Count - 1];
                Point delta = new Point(e.X - transformStartPoint.X, e.Y - transformStartPoint.Y);

                switch (currentTransform)
                {
                    case TransformMode.Move:
                        lastFigure.Move(delta.X, delta.Y);
                        break;
                    case TransformMode.Scale:
                        float scale = 1.0f + delta.X / 100.0f;
                        if (scale > 0.1f && scale < 10.0f) // Ограничиваем масштабирование
                        {
                            lastFigure.Scale(scale);
                        }
                        break;
                    case TransformMode.Rotate:
                        // Поворот: движение мыши по горизонтали = угол поворота
                        float angle = delta.X / 2.0f;
                        lastFigure.Rotate(angle);
                        break;
                }

                transformStartPoint = e.Location;
                this.Invalidate();
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (isDrawing && currentFigure != null)
            {
                currentFigure.UpdateEndPoint(e.Location);
                figures.Add(currentFigure);
                currentFigure = null;
                isDrawing = false;
                this.Invalidate();
            }
            else if (isTransforming)
            {
                isTransforming = false;
                currentTransform = TransformMode.None;
                UpdateStatus();
            }
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            ResizeCanvas();
        }

        private void ResizeCanvas()
        {
            Bitmap newBitmap = new Bitmap(this.ClientSize.Width, this.ClientSize.Height);
            Graphics g = Graphics.FromImage(newBitmap);
            g.Clear(Color.White);
            g.DrawImage(canvasBitmap, 0, 0);
            canvasBitmap = newBitmap;
            canvasGraphics = Graphics.FromImage(canvasBitmap);
            canvasGraphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Перерисовка всех фигур
            foreach (var figure in figures)
            {
                figure.Draw(canvasGraphics);
            }

            this.Invalidate();
        }

        private void ClearCanvas()
        {
            figures.Clear();
            canvasGraphics.Clear(Color.White);
            this.Invalidate();
        }

        private void BtnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Bitmap loadedImage = new Bitmap(openFileDialog.FileName);
                    figures.Clear();
                    canvasGraphics.Clear(Color.White);
                    canvasGraphics.DrawImage(loadedImage, 0, 0);
                    this.Invalidate();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при открытии файла: " + ex.Message);
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Создание битмапа для сохранения
                    Bitmap saveBitmap = new Bitmap(this.ClientSize.Width, this.ClientSize.Height);
                    Graphics g = Graphics.FromImage(saveBitmap);
                    g.Clear(Color.White);

                    // Отрисовка всех фигур
                    foreach (var figure in figures)
                    {
                        figure.Draw(g);
                    }

                    // Сохранение в зависимости от формата
                    ImageFormat format = ImageFormat.Png;
                    if (saveFileDialog.FilterIndex == 2)
                        format = ImageFormat.Jpeg;
                    else if (saveFileDialog.FilterIndex == 3)
                        format = ImageFormat.Bmp;

                    saveBitmap.Save(saveFileDialog.FileName, format);
                    MessageBox.Show("Изображение сохранено успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении файла: " + ex.Message);
                }
            }
        }

        private void UpdateStatus()
        {
            string status = $"Инструмент: {currentTool} | ";
            if (isTransforming)
                status += $"Преобразование: {currentTransform}";
            this.Text = $"Графический редактор - {status}";
        }
    }

    // Абстрактный класс фигуры
    public abstract class Figure
    {
        public abstract void Draw(Graphics g);
        public abstract void UpdateEndPoint(Point endPoint);
        public abstract void Move(int dx, int dy);
        public abstract void Scale(float scale);
        public abstract void Rotate(float angle);
        public abstract Point GetCenter();
    }

    // Класс линии
    public class LineFigure : Figure
    {
        private Point start, end;
        private Color color;
        private float penWidth;
        private float rotationAngle = 0;

        public LineFigure(Point start, Point end, Color color, float penWidth)
        {
            this.start = start;
            this.end = end;
            this.color = color;
            this.penWidth = penWidth;
        }

        public override void Draw(Graphics g)
        {
            Point center = GetCenter();
            Matrix transform = new Matrix();
            transform.RotateAt(rotationAngle, center);
            g.Transform = transform;

            using (Pen pen = new Pen(color, penWidth))
            {
                g.DrawLine(pen, start, end);
            }

            g.ResetTransform();
        }

        public override void UpdateEndPoint(Point endPoint)
        {
            end = endPoint;
        }

        public override void Move(int dx, int dy)
        {
            start.Offset(dx, dy);
            end.Offset(dx, dy);
        }

        public override void Scale(float scale)
        {
            int centerX = (start.X + end.X) / 2;
            int centerY = (start.Y + end.Y) / 2;

            start.X = centerX + (int)((start.X - centerX) * scale);
            start.Y = centerY + (int)((start.Y - centerY) * scale);
            end.X = centerX + (int)((end.X - centerX) * scale);
            end.Y = centerY + (int)((end.Y - centerY) * scale);
        }

        public override void Rotate(float angle)
        {
            rotationAngle += angle;
        }

        public override Point GetCenter()
        {
            return new Point((start.X + end.X) / 2, (start.Y + end.Y) / 2);
        }
    }

    // Класс прямоугольника
    public class RectangleFigure : Figure
    {
        private Point start, end;
        private Color outlineColor, fillColor;
        private float penWidth;
        private bool filled;
        private float rotationAngle = 0;

        public RectangleFigure(Point start, Point end, Color outlineColor, Color fillColor, float penWidth, bool filled)
        {
            this.start = start;
            this.end = end;
            this.outlineColor = outlineColor;
            this.fillColor = fillColor;
            this.penWidth = penWidth;
            this.filled = filled;
        }

        public override void Draw(Graphics g)
        {
            int x = Math.Min(start.X, end.X);
            int y = Math.Min(start.Y, end.Y);
            int width = Math.Abs(end.X - start.X);
            int height = Math.Abs(end.Y - start.Y);
            Rectangle rect = new Rectangle(x, y, width, height);

            Point center = GetCenter();
            Matrix transform = new Matrix();
            transform.RotateAt(rotationAngle, center);
            g.Transform = transform;

            if (filled)
            {
                using (SolidBrush brush = new SolidBrush(fillColor))
                {
                    g.FillRectangle(brush, rect);
                }
            }

            using (Pen pen = new Pen(outlineColor, penWidth))
            {
                g.DrawRectangle(pen, rect);
            }

            g.ResetTransform();
        }

        public override void UpdateEndPoint(Point endPoint)
        {
            end = endPoint;
        }

        public override void Move(int dx, int dy)
        {
            start.Offset(dx, dy);
            end.Offset(dx, dy);
        }

        public override void Scale(float scale)
        {
            int centerX = (start.X + end.X) / 2;
            int centerY = (start.Y + end.Y) / 2;

            start.X = centerX + (int)((start.X - centerX) * scale);
            start.Y = centerY + (int)((start.Y - centerY) * scale);
            end.X = centerX + (int)((end.X - centerX) * scale);
            end.Y = centerY + (int)((end.Y - centerY) * scale);
        }

        public override void Rotate(float angle)
        {
            rotationAngle += angle;
        }

        public override Point GetCenter()
        {
            int x = (Math.Min(start.X, end.X) + Math.Max(start.X, end.X)) / 2;
            int y = (Math.Min(start.Y, end.Y) + Math.Max(start.Y, end.Y)) / 2;
            return new Point(x, y);
        }
    }

    // Класс окружности/эллипса
    public class EllipseFigure : Figure
    {
        private Point start, end;
        private Color outlineColor, fillColor;
        private float penWidth;
        private bool filled;
        private float rotationAngle = 0;

        public EllipseFigure(Point start, Point end, Color outlineColor, Color fillColor, float penWidth, bool filled)
        {
            this.start = start;
            this.end = end;
            this.outlineColor = outlineColor;
            this.fillColor = fillColor;
            this.penWidth = penWidth;
            this.filled = filled;
        }

        public override void Draw(Graphics g)
        {
            int x = Math.Min(start.X, end.X);
            int y = Math.Min(start.Y, end.Y);
            int width = Math.Abs(end.X - start.X);
            int height = Math.Abs(end.Y - start.Y);
            Rectangle rect = new Rectangle(x, y, width, height);

            Point center = GetCenter();
            Matrix transform = new Matrix();
            transform.RotateAt(rotationAngle, center);
            g.Transform = transform;

            if (filled)
            {
                using (SolidBrush brush = new SolidBrush(fillColor))
                {
                    g.FillEllipse(brush, rect);
                }
            }

            using (Pen pen = new Pen(outlineColor, penWidth))
            {
                g.DrawEllipse(pen, rect);
            }

            g.ResetTransform();
        }

        public override void UpdateEndPoint(Point endPoint)
        {
            end = endPoint;
        }

        public override void Move(int dx, int dy)
        {
            start.Offset(dx, dy);
            end.Offset(dx, dy);
        }

        public override void Scale(float scale)
        {
            int centerX = (start.X + end.X) / 2;
            int centerY = (start.Y + end.Y) / 2;

            start.X = centerX + (int)((start.X - centerX) * scale);
            start.Y = centerY + (int)((start.Y - centerY) * scale);
            end.X = centerX + (int)((end.X - centerX) * scale);
            end.Y = centerY + (int)((end.Y - centerY) * scale);
        }

        public override void Rotate(float angle)
        {
            rotationAngle += angle;
        }

        public override Point GetCenter()
        {
            int x = (Math.Min(start.X, end.X) + Math.Max(start.X, end.X)) / 2;
            int y = (Math.Min(start.Y, end.Y) + Math.Max(start.Y, end.Y)) / 2;
            return new Point(x, y);
        }
    }
}