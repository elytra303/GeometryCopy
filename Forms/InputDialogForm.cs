using System.Drawing;
using System.Windows.Forms;

namespace GeometryCopy.Forms
{
    public class InputDialogForm : Form
    {
        private readonly TextBox _textBox;
        public string Value => _textBox.Text;

        public InputDialogForm(string prompt, string defaultValue)
        {
            Text = "Geometry Copy";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(360, 130);
            MaximizeBox = false;
            MinimizeBox = false;

            var label = new Label { Text = prompt, Left = 15, Top = 15, Width = 330 };
            _textBox = new TextBox { Left = 15, Top = 40, Width = 330, Text = defaultValue };
            var okButton = new Button { Text = "ОК", Left = 175, Width = 80, Top = 80, DialogResult = DialogResult.OK };
            var cancelButton = new Button { Text = "Отмена", Left = 265, Width = 80, Top = 80, DialogResult = DialogResult.Cancel };

            Controls.Add(label);
            Controls.Add(_textBox);
            Controls.Add(okButton);
            Controls.Add(cancelButton);

            AcceptButton = okButton;
            CancelButton = cancelButton;
        }

        public static string? Show(string prompt, string defaultValue = "")
        {
            using var dlg = new InputDialogForm(prompt, defaultValue);
            return dlg.ShowDialog() == DialogResult.OK ? dlg.Value : null;
        }
    }
}
