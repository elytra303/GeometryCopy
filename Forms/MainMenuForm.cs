using System.Drawing;
using System.Windows.Forms;
using GeometryCopy.Models;

namespace GeometryCopy.Forms
{
    public class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            Text = "Geometry Copy";
            ClientSize = new Size(500, 420);
            BackColor = Color.FromArgb(20, 20, 30);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var title = new Label
            {
                Text = "GEOMETRY COPY",
                ForeColor = Color.FromArgb(0, 255, 170),
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Left = 0, Top = 40, Width = 500, Height = 60
            };
            Controls.Add(title);

            var subtitle = new Label
            {
                Text = "самодельный клон Geometry Dash",
                ForeColor = Color.Gainsboro,
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                TextAlign = ContentAlignment.MiddleCenter,
                Left = 0, Top = 95, Width = 500, Height = 25
            };
            Controls.Add(subtitle);

            var playBtn = MakeButton("▶  Играть", 160);
            var editorBtn = MakeButton("✎  Редактор уровней", 215);
            var customBtn = MakeButton("🎨  Настройка куба", 270);
            var exitBtn = MakeButton("Выход", 325);

            playBtn.Click += (s, e) => Open(new LevelSelectForm());
            editorBtn.Click += (s, e) => Open(new EditorForm(new LevelData { Name = "Без названия" }, null));
            customBtn.Click += (s, e) => Open(new CustomizeForm());
            exitBtn.Click += (s, e) => Close();

            Controls.Add(playBtn);
            Controls.Add(editorBtn);
            Controls.Add(customBtn);
            Controls.Add(exitBtn);
        }

        private Button MakeButton(string text, int top)
        {
            return new Button
            {
                Text = text,
                Left = 120,
                Top = top,
                Width = 260,
                Height = 42,
                Font = new Font("Segoe UI", 11),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(45, 45, 60),
                ForeColor = Color.White
            };
        }

        private void Open(Form child)
        {
            Hide();
            child.FormClosed += (s, e) => Show();
            child.Show();
        }
    }
}
