using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GeometryCopy.Models;
using GeometryCopy.Utils;

namespace GeometryCopy.Forms
{
    public class EditorForm : Form
    {
        private const int GridSize = 40;
        private const int GroundYCanvas = 490;
        private const int CanvasWidth = 900;
        private const int CanvasHeight = 550;

        private readonly List<TileData> _tiles;
        private string _levelName;
        private string? _savePath;
        private string _selectedType = "block";
        private float _camX;

        private readonly Button _blockBtn;
        private readonly Button _spikeBtn;
        private readonly Button _orbBtn;
        private readonly Button _eraseBtn;
        private readonly Panel _canvas;

        public EditorForm(LevelData level, string? savePath)
        {
            _tiles = new List<TileData>(level.Tiles);
            _levelName = level.Name;
            _savePath = savePath;

            Text = "Geometry Copy - Редактор: " + _levelName;
            ClientSize = new Size(CanvasWidth, 50 + CanvasHeight);
            BackColor = Color.FromArgb(20, 20, 30);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;

            var toolbar = new Panel { Left = 0, Top = 0, Width = CanvasWidth, Height = 50, BackColor = Color.FromArgb(35, 35, 48) };
            Controls.Add(toolbar);

            _blockBtn = MakeToolButton("Блок", 10);
            _spikeBtn = MakeToolButton("Шип", 90);
            _orbBtn = MakeToolButton("Шар-прыжок", 170);
            _eraseBtn = MakeToolButton("Ластик", 290);

            _blockBtn.Click += (s, e) => SelectType("block");
            _spikeBtn.Click += (s, e) => SelectType("spike");
            _orbBtn.Click += (s, e) => SelectType("orb");
            _eraseBtn.Click += (s, e) => SelectType("erase");

            toolbar.Controls.Add(_blockBtn);
            toolbar.Controls.Add(_spikeBtn);
            toolbar.Controls.Add(_orbBtn);
            toolbar.Controls.Add(_eraseBtn);

            var clearBtn = new Button { Text = "Очистить", Left = 380, Top = 8, Width = 80, Height = 34 };
            clearBtn.Click += (s, e) =>
            {
                if (MessageBox.Show("Очистить весь уровень?", "Geometry Copy", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _tiles.Clear();
                    _canvas.Invalidate();
                }
            };
            toolbar.Controls.Add(clearBtn);

            var testBtn = new Button { Text = "▶ Тест", Left = 470, Top = 8, Width = 75, Height = 34 };
            testBtn.Click += (s, e) => TestLevel();
            toolbar.Controls.Add(testBtn);

            var saveBtn = new Button { Text = "Сохранить", Left = 555, Top = 8, Width = 90, Height = 34 };
            saveBtn.Click += (s, e) => SaveLevel(false);
            toolbar.Controls.Add(saveBtn);

            var saveAsBtn = new Button { Text = "Сохранить как", Left = 655, Top = 8, Width = 110, Height = 34 };
            saveAsBtn.Click += (s, e) => SaveLevel(true);
            toolbar.Controls.Add(saveAsBtn);

            var backBtn = new Button { Text = "Назад", Left = 795, Top = 8, Width = 90, Height = 34 };
            backBtn.Click += (s, e) => Close();
            toolbar.Controls.Add(backBtn);

            _canvas = new Panel { Left = 0, Top = 50, Width = CanvasWidth, Height = CanvasHeight, BackColor = Color.FromArgb(30, 30, 45) };
            _canvas.Paint += DrawCanvas;
            _canvas.MouseClick += CanvasClick;
            Controls.Add(_canvas);

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Left) { _camX = Math.Max(0, _camX - 80); _canvas.Invalidate(); }
                if (e.KeyCode == Keys.Right) { _camX += 80; _canvas.Invalidate(); }
            };

            HighlightSelected();
        }

        private Button MakeToolButton(string text, int left)
        {
            return new Button { Text = text, Left = left, Top = 8, Width = 75, Height = 34, FlatStyle = FlatStyle.Flat };
        }

        private void SelectType(string type)
        {
            _selectedType = type;
            HighlightSelected();
        }

        private void HighlightSelected()
        {
            _blockBtn.BackColor = _selectedType == "block" ? Color.FromArgb(80, 90, 200) : SystemColors.Control;
            _spikeBtn.BackColor = _selectedType == "spike" ? Color.FromArgb(220, 60, 90) : SystemColors.Control;
            _orbBtn.BackColor = _selectedType == "orb" ? Color.FromArgb(255, 210, 60) : SystemColors.Control;
            _eraseBtn.BackColor = _selectedType == "erase" ? Color.LightGray : SystemColors.Control;
        }

        private void CanvasClick(object? sender, MouseEventArgs e)
        {
            int col = (int)Math.Floor((e.X + _camX) / (double)GridSize);
            int row = (int)Math.Floor((GroundYCanvas - e.Y) / (double)GridSize);
            if (col < 0 || row < 0) return;

            if (e.Button == MouseButtons.Right)
            {
                _tiles.RemoveAll(t => t.X == col && t.Y == row);
            }
            else if (e.Button == MouseButtons.Left)
            {
                _tiles.RemoveAll(t => t.X == col && t.Y == row);
                if (_selectedType != "erase")
                {
                    _tiles.Add(new TileData { X = col, Y = row, Type = _selectedType });
                }
            }
            _canvas.Invalidate();
        }

        private void DrawCanvas(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var gridPen = new Pen(Color.FromArgb(50, 50, 65)))
            {
                for (float x = -(_camX % GridSize); x < CanvasWidth; x += GridSize)
                    g.DrawLine(gridPen, x, 0, x, GroundYCanvas);
                for (int y = GroundYCanvas; y > 0; y -= GridSize)
                    g.DrawLine(gridPen, 0, y, CanvasWidth, y);
            }

            using (var groundBrush = new SolidBrush(Color.FromArgb(25, 25, 35)))
                g.FillRectangle(groundBrush, 0, GroundYCanvas, CanvasWidth, CanvasHeight - GroundYCanvas);
            using (var linePen = new Pen(Color.FromArgb(90, 200, 255), 3))
                g.DrawLine(linePen, 0, GroundYCanvas, CanvasWidth, GroundYCanvas);

            foreach (var t in _tiles)
            {
                float x = t.X * GridSize - _camX;
                float y = GroundYCanvas - (t.Y + 1) * GridSize;
                if (x < -GridSize || x > CanvasWidth) continue;
                var rect = new RectangleF(x, y, GridSize, GridSize);
                DrawTile(g, rect, t.Type);
            }

            using var font = new Font("Segoe UI", 10);
            using var textBrush = new SolidBrush(Color.White);
            g.DrawString("ЛКМ - поставить, ПКМ - стереть, ←/→ - прокрутка карты", font, textBrush, 10, GroundYCanvas + 10);
        }

        internal static void DrawTile(Graphics g, RectangleF rect, string type)
        {
            if (type == "block")
            {
                using var b = new SolidBrush(Color.FromArgb(80, 90, 200));
                g.FillRectangle(b, rect);
                using var p = new Pen(Color.FromArgb(150, 170, 255), 2);
                g.DrawRectangle(p, rect.X, rect.Y, rect.Width, rect.Height);
            }
            else if (type == "spike")
            {
                using var b = new SolidBrush(Color.FromArgb(220, 60, 90));
                PointF[] pts =
                {
                    new PointF(rect.X, rect.Bottom),
                    new PointF(rect.X + rect.Width / 2, rect.Top),
                    new PointF(rect.Right, rect.Bottom)
                };
                g.FillPolygon(b, pts);
            }
            else if (type == "orb")
            {
                using var b = new SolidBrush(Color.FromArgb(255, 210, 60));
                g.FillEllipse(b, rect.X + 6, rect.Y + 6, rect.Width - 12, rect.Height - 12);
            }
        }

        private void TestLevel()
        {
            var level = new LevelData { Name = _levelName, Tiles = new List<TileData>(_tiles) };
            var settings = SettingsManager.Load();
            Hide();
            var gf = new GameForm(level, settings);
            gf.FormClosed += (s, e) => Show();
            gf.Show();
        }

        private void SaveLevel(bool forceAsk)
        {
            if (_savePath == null || forceAsk)
            {
                var name = InputDialogForm.Show("Название уровня:", _levelName);
                if (string.IsNullOrWhiteSpace(name)) return;
                _levelName = name;
                _savePath = LevelManager.SuggestNewPath(name);
                Text = "Geometry Copy - Редактор: " + _levelName;
            }

            var level = new LevelData { Name = _levelName, Tiles = new List<TileData>(_tiles) };
            LevelManager.Save(level, _savePath!);
            MessageBox.Show("Уровень сохранён!", "Geometry Copy");
        }
    }
}
