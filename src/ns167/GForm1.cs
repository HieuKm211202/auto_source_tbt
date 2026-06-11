using System.Drawing;
using System.Windows.Forms;

namespace ns167;

public class GForm1 : Form
{
	private TextBox textBox_0;

	private Button button_0;

	private Button button_1;

	private Label label_0;

	public string String_0 { get; private set; }

	public GForm1(string string_0, string string_1 = "")
	{
		Text = "Nhập giá";
		base.Size = new Size(300, 120);
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.StartPosition = FormStartPosition.CenterParent;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		label_0 = new Label();
		label_0.Text = string_0;
		label_0.Location = new System.Drawing.Point(10, 10);
		label_0.Size = new Size(260, 20);
		base.Controls.Add(label_0);
		textBox_0 = new TextBox();
		textBox_0.Text = string_1;
		textBox_0.Location = new System.Drawing.Point(10, 35);
		textBox_0.Size = new Size(260, 20);
		base.Controls.Add(textBox_0);
		button_0 = new Button();
		button_0.Text = "OK";
		button_0.DialogResult = DialogResult.OK;
		button_0.Location = new System.Drawing.Point(110, 60);
		button_0.Size = new Size(75, 23);
		base.Controls.Add(button_0);
		button_1 = new Button();
		button_1.Text = "Hủy";
		button_1.DialogResult = DialogResult.Cancel;
		button_1.Location = new System.Drawing.Point(195, 60);
		button_1.Size = new Size(75, 23);
		base.Controls.Add(button_1);
		base.AcceptButton = button_0;
		base.CancelButton = button_1;
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		if (base.DialogResult == DialogResult.OK)
		{
			String_0 = textBox_0.Text;
		}
		base.OnFormClosing(e);
	}
}
