
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace shape_mouse_event
{
    public partial class Form1 : Form
    {
        Panel canvas;
        Panel leftPanel;
        ComboBox cmbShapes;
        Button btnColor, btnBackground;
        Button btnClear, btnUndo, btnRedo;
        Button btnSave, btnEraser;
        NumericUpDown numWidth;
        CheckBox chkFill;
        Label lblColor;

        bool drawing = false;
        bool erasing = false;

        Point startPoint;
        Point currentPoint;

        string selectedShape = "Тэгш өнцөгт";
        Color selectedColor = Color.Black;
        Color backgroundColor = Color.White;

        List<ShapeItem> shapes = new List<ShapeItem>();

        Stack<List<ShapeItem>> undoStack =
            new Stack<List<ShapeItem>>();

        Stack<List<ShapeItem>> redoStack =
            new Stack<List<ShapeItem>>();

        class ShapeItem
        {
            public string Type;
            public Rectangle Area;
            public Color Color;
            public float Width;
            public bool Fill;
        }

        public Form1()
        {
            InitializeComponent();
            CreateInterface();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // ҮНДСЭН ИНТЕРФЕЙС
        private void CreateInterface()
        {
            Text = "Paint Mouse Event - Б.Мөнхжин";
            Size = new Size(1200, 750);
            MinimumSize = new Size(900, 550);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            // ДЭЭД TOOLBAR
            FlowLayoutPanel toolbar = new FlowLayoutPanel();
            toolbar.Dock = DockStyle.Top;
            toolbar.Height = 48;
            toolbar.BackColor = Color.FromArgb(235, 240, 245);
            toolbar.Padding = new Padding(5);
            toolbar.WrapContents = false;

            btnUndo = CreateButton("↶ Буцаах", 85);
            btnRedo = CreateButton("↷ Сэргээх", 85);
            btnSave = CreateButton("Хадгалах", 90);
            btnClear = CreateButton("Цэвэрлэх", 85);

            btnUndo.Click += (s, e) => Undo();
            btnRedo.Click += (s, e) => Redo();
            btnSave.Click += (s, e) => SaveImage();
            btnClear.Click += (s, e) => ClearCanvas();

            toolbar.Controls.Add(btnUndo);
            toolbar.Controls.Add(btnRedo);
            toolbar.Controls.Add(btnSave);
            toolbar.Controls.Add(btnClear);

            // ЗҮҮН САМБАР
            leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 220;
            leftPanel.BackColor = Color.FromArgb(245, 245, 245);
            leftPanel.Padding = new Padding(10);

            int y = 15;

            AddLabel("PAINT MOUSE EVENT", y, 190, 13, true);
            y += 45;

            AddLabel("Дүрс сонгох:", y, 190, 10, true);
            y += 25;

            cmbShapes = new ComboBox();
            cmbShapes.Location = new Point(10, y);
            cmbShapes.Width = 190;
            cmbShapes.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbShapes.Items.AddRange(new object[]
            {
                "Тэгш өнцөгт",
                "Дугуй",
                "Шугам",
                "Гурвалжин"
            });

            cmbShapes.SelectedIndex = 0;

            cmbShapes.SelectedIndexChanged += (s, e) =>
            {
                selectedShape = cmbShapes.SelectedItem.ToString();
                erasing = false;
            };

            leftPanel.Controls.Add(cmbShapes);
            y += 45;

            AddLabel("Өнгө сонгох:", y, 190, 10, true);
            y += 25;

            btnColor = CreateButton("Өнгө сонгох", 190);
            btnColor.Location = new Point(10, y);
            btnColor.Click += BtnColor_Click;
            leftPanel.Controls.Add(btnColor);
            y += 42;

            lblColor = new Label();
            lblColor.Text = "Сонгосон өнгө";
            lblColor.Location = new Point(10, y);
            lblColor.Size = new Size(190, 28);
            lblColor.BackColor = selectedColor;
            lblColor.ForeColor = Color.White;
            lblColor.TextAlign = ContentAlignment.MiddleCenter;
            leftPanel.Controls.Add(lblColor);
            y += 42;

            chkFill = new CheckBox();
            chkFill.Text = "Дүрсийг дүүргэж будах";
            chkFill.Location = new Point(10, y);
            chkFill.Size = new Size(200, 25);
            chkFill.Checked = false;
            leftPanel.Controls.Add(chkFill);
            y += 40;

            AddLabel("Үзэгний хэмжээ:", y, 190, 10, true);
            y += 25;

            numWidth = new NumericUpDown();
            numWidth.Location = new Point(10, y);
            numWidth.Size = new Size(190, 25);
            numWidth.Minimum = 1;
            numWidth.Maximum = 30;
            numWidth.Value = 3;
            leftPanel.Controls.Add(numWidth);
            y += 45;

            AddLabel("Бусад хэрэгсэл:", y, 190, 10, true);
            y += 28;

            btnEraser = CreateButton("Баллуур", 190);
            btnEraser.Location = new Point(10, y);
            btnEraser.Click += (s, e) =>
            {
                erasing = true;
                drawing = false;
                canvas.Cursor = Cursors.Cross;
            };
            leftPanel.Controls.Add(btnEraser);
            y += 42;

            btnBackground = CreateButton("Дэвсгэр өнгө", 190);
            btnBackground.Location = new Point(10, y);
            btnBackground.Click += BtnBackground_Click;
            leftPanel.Controls.Add(btnBackground);
            y += 42;

            Label info = new Label();
            info.Text = "Оюутан: Б.Мөнхжин\nКод: M.IT24D019";
            info.Location = new Point(10, y + 20);
            info.Size = new Size(190, 50);
            info.Font = new Font("Arial", 9);
            leftPanel.Controls.Add(info);

            // ЗУРАХ ТАЛБАР
            canvas = new Panel();
            canvas.Dock = DockStyle.Fill;
            canvas.BackColor = backgroundColor;
            canvas.BorderStyle = BorderStyle.FixedSingle;
            canvas.Cursor = Cursors.Cross;

            canvas.MouseDown += Canvas_MouseDown;
            canvas.MouseMove += Canvas_MouseMove;
            canvas.MouseUp += Canvas_MouseUp;
            canvas.Paint += Canvas_Paint;

            // STATUS BAR
            StatusStrip status = new StatusStrip();
            status.Items.Add("Ready");
            status.Items.Add(" | Paint Mouse Event");
            status.Items.Add(" | Б.Мөнхжин - M.IT24D019");

            Controls.Add(canvas);
            Controls.Add(leftPanel);
            Controls.Add(toolbar);
            Controls.Add(status);
        }

        // ТОВЧ ҮҮСГЭХ
        private Button CreateButton(string text, int width)
        {
            Button button = new Button();
            button.Text = text;
            button.Width = width;
            button.Height = 32;
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = Color.White;
            button.Cursor = Cursors.Hand;
            return button;
        }

        private void AddLabel(
            string text, int y, int width, int size, bool bold)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(10, y);
            label.Size = new Size(width, 25);
            label.Font = new Font(
                "Arial", size,
                bold ? FontStyle.Bold : FontStyle.Regular);

            leftPanel.Controls.Add(label);
        }

        // ТҮҮХ ХАДГАЛАХ
        private List<ShapeItem> CopyShapes()
        {
            List<ShapeItem> copy = new List<ShapeItem>();

            foreach (ShapeItem shape in shapes)
            {
                copy.Add(new ShapeItem
                {
                    Type = shape.Type,
                    Area = shape.Area,
                    Color = shape.Color,
                    Width = shape.Width,
                    Fill = shape.Fill
                });
            }

            return copy;
        }

        private void SaveHistory()
        {
            undoStack.Push(CopyShapes());
            redoStack.Clear();
        }

        // UNDO
        private void Undo()
        {
            if (undoStack.Count > 0)
            {
                redoStack.Push(CopyShapes());
                shapes = undoStack.Pop();
                canvas.Invalidate();
            }
        }

        // REDO
        private void Redo()
        {
            if (redoStack.Count > 0)
            {
                undoStack.Push(CopyShapes());
                shapes = redoStack.Pop();
                canvas.Invalidate();
            }
        }

        // ӨНГӨ СОНГОХ
        private void BtnColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog dialog = new ColorDialog())
            {
                dialog.Color = selectedColor;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    selectedColor = dialog.Color;

                    lblColor.BackColor = selectedColor;
                    lblColor.ForeColor =
                        selectedColor.GetBrightness() < 0.5
                        ? Color.White : Color.Black;

                    lblColor.Text = selectedColor.Name;
                    erasing = false;
                }
            }
        }

        // ДЭВСГЭР ӨНГӨ
        private void BtnBackground_Click(
            object sender, EventArgs e)
        {
            using (ColorDialog dialog = new ColorDialog())
            {
                dialog.Color = backgroundColor;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    backgroundColor = dialog.Color;
                    canvas.BackColor = backgroundColor;
                    canvas.Invalidate();
                }
            }
        }

        // ХУЛГАНА ДАРАХ
        private void Canvas_MouseDown(
            object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            if (erasing)
            {
                EraseShape(e.Location);
                return;
            }

            drawing = true;
            startPoint = e.Location;
            currentPoint = e.Location;
        }

        // ХУЛГАНА ХӨДӨЛГӨХ
        private void Canvas_MouseMove(
            object sender, MouseEventArgs e)
        {
            if (drawing)
            {
                currentPoint = e.Location;
                canvas.Invalidate();
            }
        }

        // ХУЛГАНА ТАВИХ
        private void Canvas_MouseUp(
            object sender, MouseEventArgs e)
        {
            if (!drawing)
                return;

            if (e.Button == MouseButtons.Left)
            {
                currentPoint = e.Location;

                Rectangle rect =
                    GetRectangle(startPoint, currentPoint);

                if (rect.Width > 2 || rect.Height > 2)
                {
                    SaveHistory();

                    shapes.Add(new ShapeItem
                    {
                        Type = selectedShape,
                        Area = rect,
                        Color = selectedColor,
                        Width = (float)numWidth.Value,
                        Fill = chkFill.Checked
                    });
                }

                drawing = false;
                canvas.Invalidate();
            }
        }

        // БАЛЛУУР
        private void EraseShape(Point point)
        {
            for (int i = shapes.Count - 1; i >= 0; i--)
            {
                Rectangle area = shapes[i].Area;
                area.Inflate(5, 5);

                if (area.Contains(point))
                {
                    SaveHistory();
                    shapes.RemoveAt(i);
                    canvas.Invalidate();
                    break;
                }
            }
        }

        // ДҮРСНИЙ ХЭМЖЭЭ
        private Rectangle GetRectangle(Point p1, Point p2)
        {
            return new Rectangle(
                Math.Min(p1.X, p2.X),
                Math.Min(p1.Y, p2.Y),
                Math.Abs(p2.X - p1.X),
                Math.Abs(p2.Y - p1.Y));
        }

        // ДҮРС ЗУРАХ
        private void DrawShape(
            Graphics g, ShapeItem shape)
        {
            using (Pen pen = new Pen(shape.Color, shape.Width))
            using (Brush brush = new SolidBrush(shape.Color))
            {
                pen.LineJoin = LineJoin.Round;

                switch (shape.Type)
                {
                    case "Тэгш өнцөгт":
                        if (shape.Fill)
                            g.FillRectangle(brush, shape.Area);

                        g.DrawRectangle(pen, shape.Area);
                        break;

                    case "Дугуй":
                        if (shape.Fill)
                            g.FillEllipse(brush, shape.Area);

                        g.DrawEllipse(pen, shape.Area);
                        break;

                    case "Шугам":
                        g.DrawLine(
                            pen,
                            shape.Area.Left,
                            shape.Area.Top,
                            shape.Area.Right,
                            shape.Area.Bottom);
                        break;

                    case "Гурвалжин":
                        Point p1 = new Point(
                            shape.Area.Left + shape.Area.Width / 2,
                            shape.Area.Top);

                        Point p2 = new Point(
                            shape.Area.Left,
                            shape.Area.Bottom);

                        Point p3 = new Point(
                            shape.Area.Right,
                            shape.Area.Bottom);

                        Point[] points = { p1, p2, p3 };

                        if (shape.Fill)
                            g.FillPolygon(brush, points);

                        g.DrawPolygon(pen, points);
                        break;
                }
            }
        }

        // ДЭЛГЭЦЭНД ЗУРАХ
        private void Canvas_Paint(
            object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode =
                SmoothingMode.AntiAlias;

            foreach (ShapeItem shape in shapes)
            {
                DrawShape(e.Graphics, shape);
            }

            if (drawing)
            {
                ShapeItem preview = new ShapeItem
                {
                    Type = selectedShape,
                    Area = GetRectangle(startPoint, currentPoint),
                    Color = selectedColor,
                    Width = (float)numWidth.Value,
                    Fill = chkFill.Checked
                };

                DrawShape(e.Graphics, preview);
            }
        }

        // БҮГДИЙГ ЦЭВЭРЛЭХ
        private void ClearCanvas()
        {
            if (shapes.Count == 0)
                return;

            DialogResult result = MessageBox.Show(
                "Бүх дүрсийг устгах уу?",
                "Баталгаажуулах",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SaveHistory();
                shapes.Clear();
                canvas.Invalidate();
            }
        }

        // ЗУРАГ ХАДГАЛАХ
        private void SaveImage()
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter =
                    "PNG Image (*.png)|*.png|" +
                    "JPEG Image (*.jpg)|*.jpg";

                dialog.FileName = "MyDrawing.png";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string extension =
                        System.IO.Path.GetExtension(dialog.FileName)
                        .ToLower();

                    using (Bitmap bitmap = new Bitmap(
                        Math.Max(1, canvas.ClientSize.Width),
                        Math.Max(1, canvas.ClientSize.Height)))
                    {
                        using (Graphics g = Graphics.FromImage(bitmap))
                        {
                            g.Clear(backgroundColor);
                            g.SmoothingMode =
                                SmoothingMode.AntiAlias;

                            foreach (ShapeItem shape in shapes)
                            {
                                DrawShape(g, shape);
                            }
                        }

                        ImageFormat format =
                            extension == ".jpg"
                            ? ImageFormat.Jpeg
                            : ImageFormat.Png;

                        bitmap.Save(dialog.FileName, format);
                    }

                    MessageBox.Show(
                        "Зураг амжилттай хадгалагдлаа!",
                        "Мэдээлэл",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        // FORM LOAD
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
        }
    }
}
// mouse