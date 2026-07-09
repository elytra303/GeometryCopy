using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GeometryCopy.Models;
using GeometryCopy.Utils;

namespace GeometryCopy.Forms
{
    public class LevelSelectForm : Form
    {
        private readonly ListBox _list;
        private readonly List<string> _paths = new();

        public LevelSelectForm()
        {
            Text = "Geometry Copy - Выбор уровня";
            ClientSize = new Size(500, 450);
            BackColor = Color.FromArgb(25, 25, 35);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var title = new Label
            {
                Text = "Уровни",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Left = 20, Top = 15, Width = 300
            };
            Controls.Add(title);

            _list = new ListBox { Left = 20, Top = 55, Width = 460, Height = 280, Font = new Font("Segoe UI", 11) };
            Controls.Add(_list);

            var playBtn = new Button { Text = "▶ Играть", Left = 20, Top = 350, Width = 105, Height = 40 };
            var editBtn = new Button { Text = "✎ Редактировать", Left = 135, Top = 350, Width = 135, Height = 40 };
            var newBtn = new Button { Text = "+ Новый", Left = 280, Top = 350, Width = 95, Height = 40 };
            var backBtn = new Button { Text = "Назад", Left = 375, Top = 350, Width = 105, Height = 40 };
            var delBtn = new Button { Text = "Удалить уровень", Left = 20, Top = 395, Width = 150, Height = 35 };

            playBtn.Click += (s, e) => PlaySelected();
            editBtn.Click += (s, e) => EditSelected();
            newBtn.Click += (s, e) => CreateNew();
            backBtn.Click += (s, e) => Close();
            delBtn.Click += (s, e) => DeleteSelected();

            Controls.Add(playBtn);
            Controls.Add(editBtn);
            Controls.Add(newBtn);
            Controls.Add(backBtn);
            Controls.Add(delBtn);

            Load += (s, e) => RefreshList();
        }

        private void RefreshList()
        {
            _list.Items.Clear();
            _paths.Clear();
            foreach (var path in LevelManager.GetLevelFiles())
            {
                _paths.Add(path);
                _list.Items.Add(Path.GetFileNameWithoutExtension(path));
            }
            if (_list.Items.Count > 0) _list.SelectedIndex = 0;
        }

        private string? GetSelectedPath()
        {
            if (_list.SelectedIndex < 0 || _list.SelectedIndex >= _paths.Count) return null;
            return _paths[_list.SelectedIndex];
        }

        private void PlaySelected()
        {
            var path = GetSelectedPath();
            if (path == null) { MessageBox.Show("Выбери уровень из списка."); return; }
            var level = LevelManager.Load(path);
            var settings = SettingsManager.Load();
            Hide();
            var gf = new GameForm(level, settings);
            gf.FormClosed += (s, e) => { RefreshList(); Show(); };
            gf.Show();
        }

        private void EditSelected()
        {
            var path = GetSelectedPath();
            if (path == null) { MessageBox.Show("Выбери уровень из списка."); return; }
            var level = LevelManager.Load(path);
            Hide();
            var ef = new EditorForm(level, path);
            ef.FormClosed += (s, e) => { RefreshList(); Show(); };
            ef.Show();
        }

        private void CreateNew()
        {
            var name = InputDialogForm.Show("Название уровня:", "Новый уровень");
            if (string.IsNullOrWhiteSpace(name)) return;
            var level = new LevelData { Name = name };
            var path = LevelManager.SuggestNewPath(name);
            LevelManager.Save(level, path);
            Hide();
            var ef = new EditorForm(level, path);
            ef.FormClosed += (s, e) => { RefreshList(); Show(); };
            ef.Show();
        }

        private void DeleteSelected()
        {
            var path = GetSelectedPath();
            if (path == null) return;
            if (MessageBox.Show("Удалить этот уровень?", "Geometry Copy", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                File.Delete(path);
                RefreshList();
            }
        }
    }
}
