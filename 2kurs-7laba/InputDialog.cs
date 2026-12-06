using System.Windows.Forms;

namespace _2kurs_7laba {
  public class InputDialog : Form {
    public string InputText { get; private set; }

    public InputDialog(string prompt, string title)
    {
      Text = title;
      Width = 520;
      Height = 150;
      FormBorderStyle = FormBorderStyle.FixedDialog;
      StartPosition = FormStartPosition.CenterParent;
      MaximizeBox = false;
      MinimizeBox = false;

      var lbl = new Label { Left = 10, Top = 10, Width = 480, Text = prompt };
      var txt = new TextBox { Left = 10, Top = 35, Width = 480 };
      var ok = new Button { Text = "OK", Left = 330, Top = 70, Width = 75, DialogResult = DialogResult.OK };
      var cancel = new Button { Text = "Отмена", Left = 415, Top = 70, Width = 75, DialogResult = DialogResult.Cancel };

      ok.Click += (s, e) => { InputText = txt.Text; DialogResult = DialogResult.OK; Close(); };
      cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

      Controls.Add(lbl);
      Controls.Add(txt);
      Controls.Add(ok);
      Controls.Add(cancel);
      AcceptButton = ok;
      CancelButton = cancel;
    }
  }
}