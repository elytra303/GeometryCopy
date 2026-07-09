using System.Drawing;
using System.Windows.Forms;
using GeometryCopy.Models;
using GeometryCopy.Utils;

namespace GeometryCopy.Forms
{
    public class CustomizeForm : Form
    {
        private static readonly string[] Palette =
        {
            "#00FFAA", "#FF4D6D", "#FFD166", "#4CC9F0",
            "#B983FF", "#F4A261", "#06D6A0", "#EF476F",
            "#FFFFFF", "#FFB703"
        };

        private readonly Panel _preview;
        private string _selectedColor;

        public CustomizeForm()
        {
            var settings = SettingsManager.Load();
            _selectedColor = settings.ColorHex;

            Text = "Geometry Copy - Настройка куба";
            ClientSize = new Size(500, 380);
            BackColor = Color.FromArgb(25, 25, 35);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var title = new Label
            {
                Text = "Выбери цвет куба",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Left = 20, Top = 15, Width = 400
            };
            Controls.Add(title);

            _preview = new Panel
            {
                Left = 190, Top = 55, Width = 120, Height = 120,
                BackColor = ColorTranslator.FromHtml(_selectedColor),
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(_preview);

            int x = 30, y = 200;
            foreach (var hex in Palette)
            {
                var btn = new Button
                {
                    Width = 45, Height = 45,
                    Left = x, Top = y,
                    BackColor = ColorTranslator.FromHtml(hex),
                    FlatStyle = FlatStyle.Flat,
                    Tag = hex
                };
                btn.FlatAppearance.BorderSize = 2;
                btn.Click += (s, e) =>
                {
                    _selectedColor = (string)((Button)s!).Tag!;
                    _preview.BackColor = ColorTranslator.FromHtml(_selectedColor);
                };
                Controls.Add(btn);
                x += 55;
                if (x > 430) { x = 30; y += 55; }
            }

            var customBtn = new Button { Text = "Свой цвет...", Left = 30, Top = 320, Width = 140, Height = 35 };
            customBtn.Click += (s, e) =>
            {
                using var dlg = new ColorDialog();
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _selectedColor = ColorTranslator.ToHtml(dlg.Color);
                    _preview.BackColor = dlg.Color;
                }
            };
            Controls.Add(customBtn);

            var saveBtn = new Button { Text = "Сохранить", Left = 200, Top = 320, Width = 130, Height = 35 };
            saveBtn.Click += (s, e) =>
            {
                SettingsManager.Save(new PlayerSettings { ColorHex = _selectedColor });
                MessageBox.Show("Сохранено!", "Geometry Copy");
            };
            Controls.Add(saveBtn);

            var backBtn = new Button { Text = "Назад", Left = 350, Top = 320, Width = 110, Height = 35 };
            backBtn.Click += (s, e) => Close();
            Controls.Add(backBtn);
        }
    }
}
