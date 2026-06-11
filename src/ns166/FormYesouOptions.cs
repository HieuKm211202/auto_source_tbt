using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using ns167;
using ns168;
using ns169;
using ns170;
using ns171;

namespace ns166;

public class FormYesouOptions : Form
{
	private GClass14 gclass14_0 = new GClass14();

	private GClass15 gclass15_0 = new GClass15();

	private GClass16 gclass16_0 = new GClass16();

	private GClass17 gclass17_0 = new GClass17();

	private string[] string_0 = new string[7] { "Phượng Tường", "Tương Dương", "Biện Kinh", "Thành Đô", "Đại Lý", "Dương Châu", "Lâm An" };

	private string[] string_1 = new string[7] { "Nhẫn", "Ngọc bội / Dây chuyền", "Trang bị khác", "Phúc Duyên (tiểu)", "Phúc Duyên (trung)", "Phúc Duyên (đại)", "Sát thủ giản" };

	private string[] string_2 = new string[9] { "Cán Viên động", "Tiến Cúc động", "Khỏa Lang động", "Dược Vương động 4", "Trường Bạch Sơn nam", "Trường Bạch Sơn bắc", "Sa Mạc Sơn động 1", "Sa Mạc Sơn động 2", "Sa Mạc Sơn động 3" };

	private string[] string_3 = new string[29]
	{
		"Hoàng Kim môn phái", "Nhu Tình (áo)", "Nhu Tình (ngọc bội)", "Nhu Tình (khác)", "Hiệp Cốt (ngọc bội)", "Hiệp Cốt (khác)", "An Bang (dây chuyền)", "An Bang (khác)", "Định Quốc (nón)", "Định Quốc (khác)",
		"Thủy Tinh / Tinh Hồng Bảo Thạch", "Huyền tinh cấp xx (+1 cấp x3)", "Võ Lâm Mật Tịch / Tẩy Tủy Kinh", "Thiết La Hán / Bàn Nhược Tâm Kinh", "Bí kíp môn phái", "Tiên Thảo Lộ", "Kinh nghiệm (1 triệu)", "Phúc duyên tiểu (x2, x3)", "Dấu hỏi (?)", "Cơ hội hủy bỏ nhiệm vụ",
		"Nguyên Khoáng", "Nguyên Thạch", "Thiên Sơn Bảo Lộ", "Bách Quả Lộ", "Dược hoàn", "Pháo Hoa", "Tâm Tâm phù", "Chỉ nhận HT cấp xx >", "Vật phẩm khác"
	};

	private IContainer icontainer_0 = null;

	private TabControl tabYESOUOPTIONS;

	private TabPage tabPRIZESEL;

	private ListView listViewPrize;

	private ColumnHeader columnHeader_0;

	private ColumnHeader columnHeader_1;

	private Button buttonReset;

	private Button buttonLoad;

	private Button buttonSave;

	private TabPage tabADDPOINT;

	private GroupBox groupBoxKinhNghiem;

	private ListView listViewUseItem;

	private ColumnHeader columnHeader_2;

	private ComboBox comboBoxUseItem;

	private Button buttonAddItem;

	private Button buttonDelItem;

	private CheckBox checkBoxCancelJY;

	private Label labelDiemLess;

	private TextBox textBoxCancelJY;

	private CheckBox checkBoxUseTTL;

	private GroupBox groupBoxPhucDuyen;

	private CheckBox checkBoxBuyFY;

	private TextBox textBoxFY01;

	private TextBox textBoxFY02;

	private TextBox textBoxFY03;

	private GroupBox groupBoxDanhVong;

	private CheckBox checkBoxCancelMW;

	private TextBox textBoxCancelMW;

	private CheckBox checkBoxPCKOnly;

	private CheckBox checkBoxPCKNoClick;

	private CheckBox checkBoxCancelSJ;

	private TextBox textBoxCancelSJ;

	private TabPage tabTUZHI;

	private ListView listViewTuZhi;

	private ColumnHeader columnHeader_3;

	private ListView listViewMiZhi;

	private ColumnHeader columnHeader_4;

	private CheckBox checkBoxCancelNoMap;

	private CheckBox checkBoxCancelLong;

	private TextBox textBoxTuZhiTime;

	private Label labelTuZhiTime;

	private TabPage tabBUYITEM;

	private Label labelCityVisit;

	private ListView listViewCity;

	private ColumnHeader columnHeader_5;

	private Label labelItemPrice;

	private ListView listViewItemPrice;

	private ColumnHeader columnHeader_6;

	private ColumnHeader columnHeader_7;

	private Label labelNoReturn;

	private CheckBox checkBoxNoReturn;

	private CheckBox checkBoxItemFilter;

	private CheckBox checkBoxAllRep;

	private CheckBox checkBoxDontBuy;

	private CheckBox checkBoxNotFound;

	public GClass14 GClass14_0 => gclass14_0;

	public GClass15 GClass15_0 => gclass15_0;

	public GClass16 GClass16_0 => gclass16_0;

	public GClass17 GClass17_0 => gclass17_0;

	public FormYesouOptions()
	{
		InitializeComponent();
		gclass14_0.method_0();
		gclass15_0.method_0();
		gclass16_0.method_0();
		gclass17_0.method_0();
		method_2();
		method_5();
		method_8();
		method_11();
		method_0();
	}

	private void method_0()
	{
		method_3();
		method_6();
		method_9();
		method_12();
	}

	public void method_1()
	{
		method_4();
		method_7();
		method_10();
		method_13();
	}

	private void method_2()
	{
		listViewCity.Items.Clear();
		string[] array = string_0;
		foreach (string text in array)
		{
			ListViewItem listViewItem = new ListViewItem(text);
			listViewItem.Checked = false;
			listViewCity.Items.Add(listViewItem);
		}
		listViewItemPrice.Items.Clear();
		string[] array2 = string_1;
		foreach (string text2 in array2)
		{
			ListViewItem listViewItem2 = new ListViewItem(text2);
			listViewItem2.SubItems.Add("0");
			listViewItemPrice.Items.Add(listViewItem2);
		}
		listViewItemPrice.LabelEdit = false;
		listViewItemPrice.DoubleClick += listViewItemPrice_DoubleClick;
	}

	private void method_3()
	{
		for (int i = 0; i < Math.Min(listViewCity.Items.Count, 7); i++)
		{
			listViewCity.Items[i].Checked = (gclass14_0.int_2[i] & 0xFFFF) != 0;
		}
		for (int j = 0; j < Math.Min(listViewItemPrice.Items.Count, 7); j++)
		{
			listViewItemPrice.Items[j].SubItems[1].Text = gclass14_0.int_3[j].ToString();
		}
		checkBoxNoReturn.Checked = gclass14_0.bool_0;
		checkBoxItemFilter.Checked = gclass14_0.bool_4;
		checkBoxAllRep.Checked = gclass14_0.bool_3;
		checkBoxDontBuy.Checked = gclass14_0.bool_1;
		checkBoxNotFound.Checked = gclass14_0.bool_2;
	}

	private void method_4()
	{
		int[] array = new int[7] { 1, 2, 3, 4, 5, 6, 7 };
		for (int i = 0; i < Math.Min(listViewCity.Items.Count, 7); i++)
		{
			int num = array[i] << 16;
			gclass14_0.int_2[i] = (listViewCity.Items[i].Checked ? (num + 1) : num);
		}
		for (int j = 0; j < Math.Min(listViewItemPrice.Items.Count, 7); j++)
		{
			if (listViewItemPrice.Items[j].SubItems.Count > 1 && int.TryParse(listViewItemPrice.Items[j].SubItems[1].Text, out var result))
			{
				gclass14_0.int_3[j] = result;
			}
		}
		gclass14_0.bool_0 = checkBoxNoReturn.Checked;
		gclass14_0.bool_4 = checkBoxItemFilter.Checked;
		gclass14_0.bool_3 = checkBoxAllRep.Checked;
		gclass14_0.bool_1 = checkBoxDontBuy.Checked;
		gclass14_0.bool_2 = checkBoxNotFound.Checked;
	}

	private void listViewItemPrice_DoubleClick(object sender, EventArgs e)
	{
		if (listViewItemPrice.SelectedItems.Count <= 0)
		{
			return;
		}
		ListViewItem listViewItem = listViewItemPrice.SelectedItems[0];
		if (listViewItem.SubItems.Count <= 1)
		{
			return;
		}
		string text = listViewItem.SubItems[1].Text;
		using GForm1 gForm = new GForm1("Nhập giá (vạn):", text);
		if (gForm.ShowDialog() == DialogResult.OK)
		{
			if (int.TryParse(gForm.String_0, out var result))
			{
				listViewItem.SubItems[1].Text = result.ToString();
			}
			else
			{
				MessageBox.Show("Vui lòng nhập số hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
	}

	private void method_5()
	{
		listViewTuZhi.Items.Clear();
		string[] array = string_2;
		foreach (string text in array)
		{
			ListViewItem listViewItem = new ListViewItem(text);
			listViewItem.Checked = false;
			listViewTuZhi.Items.Add(listViewItem);
		}
		listViewMiZhi.Items.Clear();
		string[] array2 = string_2;
		foreach (string text2 in array2)
		{
			ListViewItem listViewItem2 = new ListViewItem(text2);
			listViewItem2.Checked = false;
			listViewMiZhi.Items.Add(listViewItem2);
		}
		textBoxTuZhiTime.Text = "0";
	}

	private void method_6()
	{
		for (int i = 0; i < Math.Min(listViewTuZhi.Items.Count, 9); i++)
		{
			listViewTuZhi.Items[i].Checked = gclass15_0.bool_0[i];
		}
		for (int j = 0; j < Math.Min(listViewMiZhi.Items.Count, 9); j++)
		{
			listViewMiZhi.Items[j].Checked = gclass15_0.bool_1[j];
		}
		checkBoxCancelNoMap.Checked = gclass15_0.bool_2;
		checkBoxCancelLong.Checked = gclass15_0.bool_3;
		textBoxTuZhiTime.Text = gclass15_0.int_1.ToString();
	}

	private void method_7()
	{
		for (int i = 0; i < Math.Min(listViewTuZhi.Items.Count, 9); i++)
		{
			gclass15_0.bool_0[i] = listViewTuZhi.Items[i].Checked;
		}
		for (int j = 0; j < Math.Min(listViewMiZhi.Items.Count, 9); j++)
		{
			gclass15_0.bool_1[j] = listViewMiZhi.Items[j].Checked;
		}
		gclass15_0.bool_2 = checkBoxCancelNoMap.Checked;
		gclass15_0.bool_3 = checkBoxCancelLong.Checked;
		if (int.TryParse(textBoxTuZhiTime.Text, out var result))
		{
			gclass15_0.int_1 = result;
		}
	}

	private void method_8()
	{
		listViewUseItem.Items.Clear();
		textBoxCancelJY.Text = "0";
		textBoxFY01.Text = "0";
		textBoxFY02.Text = "0";
		textBoxFY03.Text = "0";
		textBoxCancelMW.Text = "0";
		textBoxCancelSJ.Text = "0";
		buttonAddItem.Click += buttonAddItem_Click;
		buttonDelItem.Click += buttonDelItem_Click;
	}

	private void method_9()
	{
		listViewUseItem.Items.Clear();
		for (int i = 0; i < 8; i++)
		{
			if (!string.IsNullOrEmpty(gclass16_0.string_0[i]))
			{
				listViewUseItem.Items.Add(new ListViewItem(gclass16_0.string_0[i]));
			}
		}
		checkBoxCancelJY.Checked = gclass16_0.bool_0;
		textBoxCancelJY.Text = gclass16_0.int_1.ToString();
		checkBoxBuyFY.Checked = gclass16_0.bool_1;
		textBoxFY01.Text = gclass16_0.int_2.ToString();
		textBoxFY02.Text = gclass16_0.int_3.ToString();
		textBoxFY03.Text = gclass16_0.int_4.ToString();
		checkBoxCancelMW.Checked = gclass16_0.bool_2;
		textBoxCancelMW.Text = gclass16_0.int_6.ToString();
		checkBoxCancelSJ.Checked = gclass16_0.bool_3;
		textBoxCancelSJ.Text = gclass16_0.int_5.ToString();
		checkBoxUseTTL.Checked = gclass16_0.bool_4;
		checkBoxPCKOnly.Checked = gclass16_0.bool_5;
		checkBoxPCKNoClick.Checked = gclass16_0.bool_6;
	}

	private void method_10()
	{
		for (int i = 0; i < Math.Min(listViewUseItem.Items.Count, 8); i++)
		{
			gclass16_0.string_0[i] = listViewUseItem.Items[i].Text;
		}
		for (int j = listViewUseItem.Items.Count; j < 8; j++)
		{
			gclass16_0.string_0[j] = "";
		}
		gclass16_0.bool_0 = checkBoxCancelJY.Checked;
		if (int.TryParse(textBoxCancelJY.Text, out var result))
		{
			gclass16_0.int_1 = result;
		}
		gclass16_0.bool_1 = checkBoxBuyFY.Checked;
		if (int.TryParse(textBoxFY01.Text, out result))
		{
			gclass16_0.int_2 = result;
		}
		if (int.TryParse(textBoxFY02.Text, out result))
		{
			gclass16_0.int_3 = result;
		}
		if (int.TryParse(textBoxFY03.Text, out result))
		{
			gclass16_0.int_4 = result;
		}
		gclass16_0.bool_2 = checkBoxCancelMW.Checked;
		if (int.TryParse(textBoxCancelMW.Text, out result))
		{
			gclass16_0.int_6 = result;
		}
		gclass16_0.bool_3 = checkBoxCancelSJ.Checked;
		if (int.TryParse(textBoxCancelSJ.Text, out result))
		{
			gclass16_0.int_5 = result;
		}
		gclass16_0.bool_4 = checkBoxUseTTL.Checked;
		gclass16_0.bool_5 = checkBoxPCKOnly.Checked;
		gclass16_0.bool_6 = checkBoxPCKNoClick.Checked;
	}

	private void buttonAddItem_Click(object sender, EventArgs e)
	{
		if (listViewUseItem.Items.Count >= 8)
		{
			MessageBox.Show("Chỉ được đặt dùng tối đa 8 vật phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		if (comboBoxUseItem.SelectedItem == null)
		{
			MessageBox.Show("Vui lòng chọn vật phẩm từ danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		string text = comboBoxUseItem.SelectedItem.ToString();
		foreach (ListViewItem item in listViewUseItem.Items)
		{
			if (item.Text == text)
			{
				MessageBox.Show("Vật phẩm này đã có trong danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
		}
		listViewUseItem.Items.Add(new ListViewItem(text));
	}

	private void buttonDelItem_Click(object sender, EventArgs e)
	{
		if (listViewUseItem.SelectedItems.Count > 0)
		{
			listViewUseItem.Items.Remove(listViewUseItem.SelectedItems[0]);
		}
		else
		{
			MessageBox.Show("Vui lòng chọn vật phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void method_11()
	{
		listViewPrize.Items.Clear();
		string[] array = string_3;
		foreach (string text in array)
		{
			ListViewItem listViewItem = new ListViewItem(text);
			listViewItem.SubItems.Add("0");
			listViewPrize.Items.Add(listViewItem);
		}
		listViewPrize.LabelEdit = false;
		listViewPrize.DoubleClick += listViewPrize_DoubleClick;
		buttonReset.Click += buttonReset_Click;
		buttonLoad.Click += buttonLoad_Click;
		buttonSave.Click += buttonSave_Click;
	}

	private void method_12()
	{
		for (int i = 0; i < Math.Min(listViewPrize.Items.Count, 29); i++)
		{
			if (listViewPrize.Items[i].SubItems.Count > 1)
			{
				listViewPrize.Items[i].SubItems[1].Text = gclass17_0.int_1[i].ToString();
			}
		}
	}

	private void method_13()
	{
		for (int i = 0; i < Math.Min(listViewPrize.Items.Count, 29); i++)
		{
			if (listViewPrize.Items[i].SubItems.Count <= 1 || !int.TryParse(listViewPrize.Items[i].SubItems[1].Text, out var result))
			{
				continue;
			}
			switch (i)
			{
			case 11:
				if (result < 1)
				{
					result = 1;
				}
				if (result > 10)
				{
					result = 10;
				}
				break;
			case 16:
				if (result > 10000)
				{
					result = 10000;
				}
				break;
			case 17:
				if (result < 1)
				{
					result = 1;
				}
				break;
			case 27:
				if (result > 8)
				{
					result = 8;
				}
				break;
			default:
				if (result < 0)
				{
					result = 0;
				}
				if (result > 100000)
				{
					result = 100000;
				}
				break;
			}
			gclass17_0.int_1[i] = result;
		}
	}

	private void listViewPrize_DoubleClick(object sender, EventArgs e)
	{
		if (listViewPrize.SelectedItems.Count <= 0)
		{
			return;
		}
		ListViewItem listViewItem = listViewPrize.SelectedItems[0];
		if (listViewItem.SubItems.Count <= 1)
		{
			return;
		}
		string text = listViewItem.SubItems[1].Text;
		using GForm1 gForm = new GForm1("Nhập giá (vạn):", text);
		if (gForm.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		if (int.TryParse(gForm.String_0, out var result))
		{
			switch (listViewItem.Index)
			{
			case 11:
				if (result < 1)
				{
					result = 1;
				}
				if (result > 10)
				{
					result = 10;
				}
				break;
			case 16:
				if (result > 10000)
				{
					result = 10000;
				}
				break;
			case 17:
				if (result < 1)
				{
					result = 1;
				}
				break;
			case 27:
				if (result > 8)
				{
					result = 8;
				}
				break;
			default:
				if (result < 0)
				{
					result = 0;
				}
				if (result > 100000)
				{
					result = 100000;
				}
				break;
			}
			listViewItem.SubItems[1].Text = result.ToString();
		}
		else
		{
			MessageBox.Show("Vui lòng nhập số hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void buttonReset_Click(object sender, EventArgs e)
	{
		gclass17_0.method_0();
		method_12();
	}

	private void buttonLoad_Click(object sender, EventArgs e)
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Da Tau Configuration (*.dtc)|*.dtc|All files (*.*)|*.*";
		openFileDialog.FilterIndex = 1;
		openFileDialog.RestoreDirectory = true;
		if (openFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		try
		{
			method_13();
			using (BinaryReader binaryReader = new BinaryReader(File.Open(openFileDialog.FileName, FileMode.Open)))
			{
				byte[] bytes = binaryReader.ReadBytes(12);
				Encoding.ASCII.GetString(bytes).TrimEnd(default(char));
				for (int i = 0; i < 29; i++)
				{
					gclass17_0.int_1[i] = binaryReader.ReadInt32();
				}
			}
			method_12();
			MessageBox.Show("Đọc file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi đọc file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void buttonSave_Click(object sender, EventArgs e)
	{
		using SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "Da Tau Configuration (*.dtc)|*.dtc|All files (*.*)|*.*";
		saveFileDialog.FilterIndex = 1;
		saveFileDialog.RestoreDirectory = true;
		if (saveFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		try
		{
			method_13();
			using (BinaryWriter binaryWriter = new BinaryWriter(File.Open(saveFileDialog.FileName, FileMode.Create)))
			{
				string s = "VLAuto6.0";
				byte[] array = new byte[12];
				Encoding.ASCII.GetBytes(s).CopyTo(array, 0);
				binaryWriter.Write(array);
				for (int i = 0; i < 29; i++)
				{
					binaryWriter.Write(gclass17_0.int_1[i]);
				}
			}
			MessageBox.Show("Ghi file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi ghi file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		if (base.DialogResult == DialogResult.OK)
		{
			method_1();
		}
		base.OnFormClosing(e);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ns166.FormYesouOptions));
		this.tabYESOUOPTIONS = new System.Windows.Forms.TabControl();
		this.tabBUYITEM = new System.Windows.Forms.TabPage();
		this.checkBoxNotFound = new System.Windows.Forms.CheckBox();
		this.checkBoxDontBuy = new System.Windows.Forms.CheckBox();
		this.checkBoxAllRep = new System.Windows.Forms.CheckBox();
		this.checkBoxItemFilter = new System.Windows.Forms.CheckBox();
		this.checkBoxNoReturn = new System.Windows.Forms.CheckBox();
		this.labelNoReturn = new System.Windows.Forms.Label();
		this.listViewItemPrice = new System.Windows.Forms.ListView();
		this.columnHeader_6 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader_7 = new System.Windows.Forms.ColumnHeader();
		this.labelItemPrice = new System.Windows.Forms.Label();
		this.listViewCity = new System.Windows.Forms.ListView();
		this.columnHeader_5 = new System.Windows.Forms.ColumnHeader();
		this.labelCityVisit = new System.Windows.Forms.Label();
		this.tabTUZHI = new System.Windows.Forms.TabPage();
		this.labelTuZhiTime = new System.Windows.Forms.Label();
		this.textBoxTuZhiTime = new System.Windows.Forms.TextBox();
		this.checkBoxCancelLong = new System.Windows.Forms.CheckBox();
		this.checkBoxCancelNoMap = new System.Windows.Forms.CheckBox();
		this.listViewMiZhi = new System.Windows.Forms.ListView();
		this.columnHeader_4 = new System.Windows.Forms.ColumnHeader();
		this.listViewTuZhi = new System.Windows.Forms.ListView();
		this.columnHeader_3 = new System.Windows.Forms.ColumnHeader();
		this.tabADDPOINT = new System.Windows.Forms.TabPage();
		this.checkBoxCancelSJ = new System.Windows.Forms.CheckBox();
		this.textBoxCancelSJ = new System.Windows.Forms.TextBox();
		this.groupBoxDanhVong = new System.Windows.Forms.GroupBox();
		this.checkBoxPCKNoClick = new System.Windows.Forms.CheckBox();
		this.checkBoxPCKOnly = new System.Windows.Forms.CheckBox();
		this.textBoxCancelMW = new System.Windows.Forms.TextBox();
		this.checkBoxCancelMW = new System.Windows.Forms.CheckBox();
		this.groupBoxPhucDuyen = new System.Windows.Forms.GroupBox();
		this.textBoxFY03 = new System.Windows.Forms.TextBox();
		this.textBoxFY02 = new System.Windows.Forms.TextBox();
		this.textBoxFY01 = new System.Windows.Forms.TextBox();
		this.checkBoxBuyFY = new System.Windows.Forms.CheckBox();
		this.groupBoxKinhNghiem = new System.Windows.Forms.GroupBox();
		this.checkBoxUseTTL = new System.Windows.Forms.CheckBox();
		this.textBoxCancelJY = new System.Windows.Forms.TextBox();
		this.labelDiemLess = new System.Windows.Forms.Label();
		this.checkBoxCancelJY = new System.Windows.Forms.CheckBox();
		this.buttonDelItem = new System.Windows.Forms.Button();
		this.buttonAddItem = new System.Windows.Forms.Button();
		this.comboBoxUseItem = new System.Windows.Forms.ComboBox();
		this.listViewUseItem = new System.Windows.Forms.ListView();
		this.columnHeader_2 = new System.Windows.Forms.ColumnHeader();
		this.tabPRIZESEL = new System.Windows.Forms.TabPage();
		this.buttonSave = new System.Windows.Forms.Button();
		this.buttonLoad = new System.Windows.Forms.Button();
		this.buttonReset = new System.Windows.Forms.Button();
		this.listViewPrize = new System.Windows.Forms.ListView();
		this.columnHeader_0 = new System.Windows.Forms.ColumnHeader();
		this.columnHeader_1 = new System.Windows.Forms.ColumnHeader();
		this.tabYESOUOPTIONS.SuspendLayout();
		this.tabBUYITEM.SuspendLayout();
		this.tabTUZHI.SuspendLayout();
		this.tabADDPOINT.SuspendLayout();
		this.groupBoxDanhVong.SuspendLayout();
		this.groupBoxPhucDuyen.SuspendLayout();
		this.groupBoxKinhNghiem.SuspendLayout();
		this.tabPRIZESEL.SuspendLayout();
		base.SuspendLayout();
		this.tabYESOUOPTIONS.Controls.Add(this.tabBUYITEM);
		this.tabYESOUOPTIONS.Controls.Add(this.tabTUZHI);
		this.tabYESOUOPTIONS.Controls.Add(this.tabADDPOINT);
		this.tabYESOUOPTIONS.Controls.Add(this.tabPRIZESEL);
		this.tabYESOUOPTIONS.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
		this.tabYESOUOPTIONS.Location = new System.Drawing.Point(9, 10);
		this.tabYESOUOPTIONS.Name = "tabYESOUOPTIONS";
		this.tabYESOUOPTIONS.SelectedIndex = 0;
		this.tabYESOUOPTIONS.Size = new System.Drawing.Size(481, 411);
		this.tabYESOUOPTIONS.TabIndex = 0;
		this.tabBUYITEM.Controls.Add(this.checkBoxNotFound);
		this.tabBUYITEM.Controls.Add(this.checkBoxDontBuy);
		this.tabBUYITEM.Controls.Add(this.checkBoxAllRep);
		this.tabBUYITEM.Controls.Add(this.checkBoxItemFilter);
		this.tabBUYITEM.Controls.Add(this.checkBoxNoReturn);
		this.tabBUYITEM.Controls.Add(this.labelNoReturn);
		this.tabBUYITEM.Controls.Add(this.listViewItemPrice);
		this.tabBUYITEM.Controls.Add(this.labelItemPrice);
		this.tabBUYITEM.Controls.Add(this.listViewCity);
		this.tabBUYITEM.Controls.Add(this.labelCityVisit);
		this.tabBUYITEM.Location = new System.Drawing.Point(4, 24);
		this.tabBUYITEM.Name = "tabBUYITEM";
		this.tabBUYITEM.Size = new System.Drawing.Size(473, 383);
		this.tabBUYITEM.TabIndex = 3;
		this.tabBUYITEM.Text = "Vật Phẩm";
		this.tabBUYITEM.UseVisualStyleBackColor = true;
		this.checkBoxNotFound.AutoSize = true;
		this.checkBoxNotFound.Location = new System.Drawing.Point(5, 336);
		this.checkBoxNotFound.Name = "checkBoxNotFound";
		this.checkBoxNotFound.Size = new System.Drawing.Size(282, 19);
		this.checkBoxNotFound.TabIndex = 9;
		this.checkBoxNotFound.Text = "Hủy nhiệm vụ nếu tìm hết các thành không thấy";
		this.checkBoxNotFound.UseVisualStyleBackColor = true;
		this.checkBoxDontBuy.AutoSize = true;
		this.checkBoxDontBuy.Location = new System.Drawing.Point(5, 312);
		this.checkBoxDontBuy.Name = "checkBoxDontBuy";
		this.checkBoxDontBuy.Size = new System.Drawing.Size(322, 19);
		this.checkBoxDontBuy.TabIndex = 8;
		this.checkBoxDontBuy.Text = "Không tự đi mua, hủy nhiệm vụ nếu bản thân không có";
		this.checkBoxDontBuy.UseVisualStyleBackColor = true;
		this.checkBoxAllRep.AutoSize = true;
		this.checkBoxAllRep.Location = new System.Drawing.Point(5, 287);
		this.checkBoxAllRep.Name = "checkBoxAllRep";
		this.checkBoxAllRep.Size = new System.Drawing.Size(270, 19);
		this.checkBoxAllRep.TabIndex = 7;
		this.checkBoxAllRep.Text = "Lấy vật phẩm từ mọi rương nếu Dã Tẩu trả lại";
		this.checkBoxAllRep.UseVisualStyleBackColor = true;
		this.checkBoxItemFilter.AutoSize = true;
		this.checkBoxItemFilter.Location = new System.Drawing.Point(366, 247);
		this.checkBoxItemFilter.Name = "checkBoxItemFilter";
		this.checkBoxItemFilter.Size = new System.Drawing.Size(63, 19);
		this.checkBoxItemFilter.TabIndex = 6;
		this.checkBoxItemFilter.Text = "Lọc đồ";
		this.checkBoxItemFilter.UseVisualStyleBackColor = true;
		this.checkBoxNoReturn.AutoSize = true;
		this.checkBoxNoReturn.Location = new System.Drawing.Point(220, 247);
		this.checkBoxNoReturn.Name = "checkBoxNoReturn";
		this.checkBoxNoReturn.Size = new System.Drawing.Size(128, 19);
		this.checkBoxNoReturn.TabIndex = 5;
		this.checkBoxNoReturn.Text = "Không lấy từ rương";
		this.checkBoxNoReturn.UseVisualStyleBackColor = true;
		this.labelNoReturn.AutoSize = true;
		this.labelNoReturn.Location = new System.Drawing.Point(5, 247);
		this.labelNoReturn.Name = "labelNoReturn";
		this.labelNoReturn.Size = new System.Drawing.Size(143, 15);
		this.labelNoReturn.TabIndex = 4;
		this.labelNoReturn.Text = "Nếu Dã Tẩu không trả lại";
		this.listViewItemPrice.Columns.AddRange(new System.Windows.Forms.ColumnHeader[2] { this.columnHeader_6, this.columnHeader_7 });
		this.listViewItemPrice.FullRowSelect = true;
		this.listViewItemPrice.GridLines = true;
		this.listViewItemPrice.HideSelection = false;
		this.listViewItemPrice.Location = new System.Drawing.Point(220, 22);
		this.listViewItemPrice.MultiSelect = false;
		this.listViewItemPrice.Name = "listViewItemPrice";
		this.listViewItemPrice.Size = new System.Drawing.Size(240, 198);
		this.listViewItemPrice.TabIndex = 3;
		this.listViewItemPrice.UseCompatibleStateImageBehavior = false;
		this.listViewItemPrice.View = System.Windows.Forms.View.Details;
		this.columnHeader_6.Text = "Trang bị / Vật phẩm";
		this.columnHeader_6.Width = 180;
		this.columnHeader_7.Text = "Giá (vạn)";
		this.columnHeader_7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.labelItemPrice.AutoSize = true;
		this.labelItemPrice.Location = new System.Drawing.Point(220, 7);
		this.labelItemPrice.Name = "labelItemPrice";
		this.labelItemPrice.Size = new System.Drawing.Size(112, 15);
		this.labelItemPrice.TabIndex = 2;
		this.labelItemPrice.Text = "Mức giá chấp nhận";
		this.listViewCity.CheckBoxes = true;
		this.listViewCity.Columns.AddRange(new System.Windows.Forms.ColumnHeader[1] { this.columnHeader_5 });
		this.listViewCity.FullRowSelect = true;
		this.listViewCity.GridLines = true;
		this.listViewCity.HideSelection = false;
		this.listViewCity.Location = new System.Drawing.Point(5, 22);
		this.listViewCity.MultiSelect = false;
		this.listViewCity.Name = "listViewCity";
		this.listViewCity.Size = new System.Drawing.Size(200, 198);
		this.listViewCity.TabIndex = 1;
		this.listViewCity.UseCompatibleStateImageBehavior = false;
		this.listViewCity.View = System.Windows.Forms.View.Details;
		this.columnHeader_5.Text = "Thành thị";
		this.columnHeader_5.Width = 180;
		this.labelCityVisit.AutoSize = true;
		this.labelCityVisit.Location = new System.Drawing.Point(5, 7);
		this.labelCityVisit.Name = "labelCityVisit";
		this.labelCityVisit.Size = new System.Drawing.Size(113, 15);
		this.labelCityVisit.TabIndex = 0;
		this.labelCityVisit.Text = "Thành thị ghé thăm";
		this.tabTUZHI.Controls.Add(this.labelTuZhiTime);
		this.tabTUZHI.Controls.Add(this.textBoxTuZhiTime);
		this.tabTUZHI.Controls.Add(this.checkBoxCancelLong);
		this.tabTUZHI.Controls.Add(this.checkBoxCancelNoMap);
		this.tabTUZHI.Controls.Add(this.listViewMiZhi);
		this.tabTUZHI.Controls.Add(this.listViewTuZhi);
		this.tabTUZHI.Location = new System.Drawing.Point(4, 24);
		this.tabTUZHI.Name = "tabTUZHI";
		this.tabTUZHI.Size = new System.Drawing.Size(473, 383);
		this.tabTUZHI.TabIndex = 2;
		this.tabTUZHI.Text = "Đồ Chí/ Mật Chí";
		this.tabTUZHI.UseVisualStyleBackColor = true;
		this.labelTuZhiTime.AutoSize = true;
		this.labelTuZhiTime.Location = new System.Drawing.Point(306, 246);
		this.labelTuZhiTime.Name = "labelTuZhiTime";
		this.labelTuZhiTime.Size = new System.Drawing.Size(39, 15);
		this.labelTuZhiTime.TabIndex = 5;
		this.labelTuZhiTime.Text = "(phút)";
		this.textBoxTuZhiTime.Location = new System.Drawing.Point(250, 243);
		this.textBoxTuZhiTime.Name = "textBoxTuZhiTime";
		this.textBoxTuZhiTime.Size = new System.Drawing.Size(50, 21);
		this.textBoxTuZhiTime.TabIndex = 4;
		this.textBoxTuZhiTime.Text = "0";
		this.textBoxTuZhiTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.checkBoxCancelLong.AutoSize = true;
		this.checkBoxCancelLong.Location = new System.Drawing.Point(5, 245);
		this.checkBoxCancelLong.Name = "checkBoxCancelLong";
		this.checkBoxCancelLong.Size = new System.Drawing.Size(227, 19);
		this.checkBoxCancelLong.TabIndex = 3;
		this.checkBoxCancelLong.Text = "Hủy nhiệm vụ khi không đạt 50% sau";
		this.checkBoxCancelLong.UseVisualStyleBackColor = true;
		this.checkBoxCancelNoMap.AutoSize = true;
		this.checkBoxCancelNoMap.Location = new System.Drawing.Point(5, 220);
		this.checkBoxCancelNoMap.Name = "checkBoxCancelNoMap";
		this.checkBoxCancelNoMap.Size = new System.Drawing.Size(220, 19);
		this.checkBoxCancelNoMap.TabIndex = 2;
		this.checkBoxCancelNoMap.Text = "Hủy nhiệm vụ khi không có file MAP";
		this.checkBoxCancelNoMap.UseVisualStyleBackColor = true;
		this.listViewMiZhi.CheckBoxes = true;
		this.listViewMiZhi.Columns.AddRange(new System.Windows.Forms.ColumnHeader[1] { this.columnHeader_4 });
		this.listViewMiZhi.FullRowSelect = true;
		this.listViewMiZhi.GridLines = true;
		this.listViewMiZhi.HideSelection = false;
		this.listViewMiZhi.Location = new System.Drawing.Point(240, 7);
		this.listViewMiZhi.MultiSelect = false;
		this.listViewMiZhi.Name = "listViewMiZhi";
		this.listViewMiZhi.Size = new System.Drawing.Size(220, 200);
		this.listViewMiZhi.TabIndex = 1;
		this.listViewMiZhi.UseCompatibleStateImageBehavior = false;
		this.listViewMiZhi.View = System.Windows.Forms.View.Details;
		this.columnHeader_4.Text = "Mật chí - Bỏ qua bản đồ";
		this.columnHeader_4.Width = 200;
		this.listViewTuZhi.CheckBoxes = true;
		this.listViewTuZhi.Columns.AddRange(new System.Windows.Forms.ColumnHeader[1] { this.columnHeader_3 });
		this.listViewTuZhi.FullRowSelect = true;
		this.listViewTuZhi.GridLines = true;
		this.listViewTuZhi.HideSelection = false;
		this.listViewTuZhi.Location = new System.Drawing.Point(5, 7);
		this.listViewTuZhi.MultiSelect = false;
		this.listViewTuZhi.Name = "listViewTuZhi";
		this.listViewTuZhi.Size = new System.Drawing.Size(220, 200);
		this.listViewTuZhi.TabIndex = 0;
		this.listViewTuZhi.UseCompatibleStateImageBehavior = false;
		this.listViewTuZhi.View = System.Windows.Forms.View.Details;
		this.columnHeader_3.Text = "Đồ chí - Bỏ qua bản đồ";
		this.columnHeader_3.Width = 200;
		this.tabADDPOINT.Controls.Add(this.checkBoxCancelSJ);
		this.tabADDPOINT.Controls.Add(this.textBoxCancelSJ);
		this.tabADDPOINT.Controls.Add(this.groupBoxDanhVong);
		this.tabADDPOINT.Controls.Add(this.groupBoxPhucDuyen);
		this.tabADDPOINT.Controls.Add(this.groupBoxKinhNghiem);
		this.tabADDPOINT.Location = new System.Drawing.Point(4, 24);
		this.tabADDPOINT.Name = "tabADDPOINT";
		this.tabADDPOINT.Padding = new System.Windows.Forms.Padding(3);
		this.tabADDPOINT.Size = new System.Drawing.Size(473, 383);
		this.tabADDPOINT.TabIndex = 1;
		this.tabADDPOINT.Text = "Nâng Điểm";
		this.tabADDPOINT.UseVisualStyleBackColor = true;
		this.checkBoxCancelSJ.AutoSize = true;
		this.checkBoxCancelSJ.Location = new System.Drawing.Point(10, 235);
		this.checkBoxCancelSJ.Name = "checkBoxCancelSJ";
		this.checkBoxCancelSJ.Size = new System.Drawing.Size(242, 19);
		this.checkBoxCancelSJ.TabIndex = 3;
		this.checkBoxCancelSJ.Text = "Tống Kim - Hủy nhiệm vụ nếu yêu cầu <";
		this.checkBoxCancelSJ.UseVisualStyleBackColor = true;
		this.textBoxCancelSJ.Location = new System.Drawing.Point(258, 235);
		this.textBoxCancelSJ.Name = "textBoxCancelSJ";
		this.textBoxCancelSJ.Size = new System.Drawing.Size(40, 21);
		this.textBoxCancelSJ.TabIndex = 4;
		this.textBoxCancelSJ.Text = "0";
		this.textBoxCancelSJ.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.groupBoxDanhVong.Controls.Add(this.checkBoxPCKNoClick);
		this.groupBoxDanhVong.Controls.Add(this.checkBoxPCKOnly);
		this.groupBoxDanhVong.Controls.Add(this.textBoxCancelMW);
		this.groupBoxDanhVong.Controls.Add(this.checkBoxCancelMW);
		this.groupBoxDanhVong.Location = new System.Drawing.Point(215, 149);
		this.groupBoxDanhVong.Name = "groupBoxDanhVong";
		this.groupBoxDanhVong.Size = new System.Drawing.Size(250, 79);
		this.groupBoxDanhVong.TabIndex = 2;
		this.groupBoxDanhVong.TabStop = false;
		this.groupBoxDanhVong.Text = "Danh vọng";
		this.checkBoxPCKNoClick.AutoSize = true;
		this.checkBoxPCKNoClick.Location = new System.Drawing.Point(110, 40);
		this.checkBoxPCKNoClick.Name = "checkBoxPCKNoClick";
		this.checkBoxPCKNoClick.Size = new System.Drawing.Size(87, 19);
		this.checkBoxPCKNoClick.TabIndex = 3;
		this.checkBoxPCKNoClick.Text = "Ko click TĐ";
		this.checkBoxPCKNoClick.UseVisualStyleBackColor = true;
		this.checkBoxPCKOnly.AutoSize = true;
		this.checkBoxPCKOnly.Location = new System.Drawing.Point(10, 40);
		this.checkBoxPCKOnly.Name = "checkBoxPCKOnly";
		this.checkBoxPCKOnly.Size = new System.Drawing.Size(96, 19);
		this.checkBoxPCKOnly.TabIndex = 2;
		this.checkBoxPCKOnly.Text = "Chỉ chạy PKỳ";
		this.checkBoxPCKOnly.UseVisualStyleBackColor = true;
		this.textBoxCancelMW.Location = new System.Drawing.Point(160, 18);
		this.textBoxCancelMW.Name = "textBoxCancelMW";
		this.textBoxCancelMW.Size = new System.Drawing.Size(30, 21);
		this.textBoxCancelMW.TabIndex = 1;
		this.textBoxCancelMW.Text = "0";
		this.textBoxCancelMW.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.checkBoxCancelMW.AutoSize = true;
		this.checkBoxCancelMW.Location = new System.Drawing.Point(10, 20);
		this.checkBoxCancelMW.Name = "checkBoxCancelMW";
		this.checkBoxCancelMW.Size = new System.Drawing.Size(156, 19);
		this.checkBoxCancelMW.TabIndex = 0;
		this.checkBoxCancelMW.Text = "Hủy nếu hết giờ TS, yc <";
		this.checkBoxCancelMW.UseVisualStyleBackColor = true;
		this.groupBoxPhucDuyen.Controls.Add(this.textBoxFY03);
		this.groupBoxPhucDuyen.Controls.Add(this.textBoxFY02);
		this.groupBoxPhucDuyen.Controls.Add(this.textBoxFY01);
		this.groupBoxPhucDuyen.Controls.Add(this.checkBoxBuyFY);
		this.groupBoxPhucDuyen.Location = new System.Drawing.Point(5, 148);
		this.groupBoxPhucDuyen.Name = "groupBoxPhucDuyen";
		this.groupBoxPhucDuyen.Size = new System.Drawing.Size(200, 79);
		this.groupBoxPhucDuyen.TabIndex = 1;
		this.groupBoxPhucDuyen.TabStop = false;
		this.groupBoxPhucDuyen.Text = "Phúc duyên";
		this.textBoxFY03.Location = new System.Drawing.Point(98, 40);
		this.textBoxFY03.Name = "textBoxFY03";
		this.textBoxFY03.Size = new System.Drawing.Size(30, 21);
		this.textBoxFY03.TabIndex = 3;
		this.textBoxFY03.Text = "0";
		this.textBoxFY03.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.textBoxFY02.Location = new System.Drawing.Point(62, 40);
		this.textBoxFY02.Name = "textBoxFY02";
		this.textBoxFY02.Size = new System.Drawing.Size(30, 21);
		this.textBoxFY02.TabIndex = 2;
		this.textBoxFY02.Text = "0";
		this.textBoxFY02.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.textBoxFY01.Location = new System.Drawing.Point(26, 40);
		this.textBoxFY01.Name = "textBoxFY01";
		this.textBoxFY01.Size = new System.Drawing.Size(30, 21);
		this.textBoxFY01.TabIndex = 1;
		this.textBoxFY01.Text = "0";
		this.textBoxFY01.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.checkBoxBuyFY.AutoSize = true;
		this.checkBoxBuyFY.Location = new System.Drawing.Point(10, 20);
		this.checkBoxBuyFY.Name = "checkBoxBuyFY";
		this.checkBoxBuyFY.Size = new System.Drawing.Size(153, 19);
		this.checkBoxBuyFY.TabIndex = 0;
		this.checkBoxBuyFY.Text = "Đổi dự trữ lọ PD (3 loại)";
		this.checkBoxBuyFY.UseVisualStyleBackColor = true;
		this.groupBoxKinhNghiem.Controls.Add(this.checkBoxUseTTL);
		this.groupBoxKinhNghiem.Controls.Add(this.textBoxCancelJY);
		this.groupBoxKinhNghiem.Controls.Add(this.labelDiemLess);
		this.groupBoxKinhNghiem.Controls.Add(this.checkBoxCancelJY);
		this.groupBoxKinhNghiem.Controls.Add(this.buttonDelItem);
		this.groupBoxKinhNghiem.Controls.Add(this.buttonAddItem);
		this.groupBoxKinhNghiem.Controls.Add(this.comboBoxUseItem);
		this.groupBoxKinhNghiem.Controls.Add(this.listViewUseItem);
		this.groupBoxKinhNghiem.Location = new System.Drawing.Point(5, 7);
		this.groupBoxKinhNghiem.Name = "groupBoxKinhNghiem";
		this.groupBoxKinhNghiem.Size = new System.Drawing.Size(460, 136);
		this.groupBoxKinhNghiem.TabIndex = 0;
		this.groupBoxKinhNghiem.TabStop = false;
		this.groupBoxKinhNghiem.Text = "Kinh nghiệm";
		this.checkBoxUseTTL.AutoSize = true;
		this.checkBoxUseTTL.Location = new System.Drawing.Point(297, 97);
		this.checkBoxUseTTL.Name = "checkBoxUseTTL";
		this.checkBoxUseTTL.Size = new System.Drawing.Size(131, 19);
		this.checkBoxUseTTL.TabIndex = 7;
		this.checkBoxUseTTL.Text = "Dùng Tiên Thảo Lộ";
		this.checkBoxUseTTL.UseVisualStyleBackColor = true;
		this.textBoxCancelJY.Location = new System.Drawing.Point(345, 62);
		this.textBoxCancelJY.Name = "textBoxCancelJY";
		this.textBoxCancelJY.Size = new System.Drawing.Size(50, 21);
		this.textBoxCancelJY.TabIndex = 6;
		this.textBoxCancelJY.Text = "0";
		this.textBoxCancelJY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.labelDiemLess.AutoSize = true;
		this.labelDiemLess.Location = new System.Drawing.Point(294, 61);
		this.labelDiemLess.Name = "labelDiemLess";
		this.labelDiemLess.Size = new System.Drawing.Size(45, 15);
		this.labelDiemLess.TabIndex = 5;
		this.labelDiemLess.Text = "điểm <";
		this.checkBoxCancelJY.AutoSize = true;
		this.checkBoxCancelJY.Location = new System.Drawing.Point(297, 20);
		this.checkBoxCancelJY.Name = "checkBoxCancelJY";
		this.checkBoxCancelJY.Size = new System.Drawing.Size(124, 19);
		this.checkBoxCancelJY.TabIndex = 4;
		this.checkBoxCancelJY.Text = "Hủy nhiệm vụ nếu";
		this.checkBoxCancelJY.UseVisualStyleBackColor = true;
		this.buttonDelItem.Location = new System.Drawing.Point(256, 97);
		this.buttonDelItem.Name = "buttonDelItem";
		this.buttonDelItem.Size = new System.Drawing.Size(25, 23);
		this.buttonDelItem.TabIndex = 3;
		this.buttonDelItem.Text = "-";
		this.buttonDelItem.UseVisualStyleBackColor = true;
		this.buttonAddItem.Location = new System.Drawing.Point(225, 98);
		this.buttonAddItem.Name = "buttonAddItem";
		this.buttonAddItem.Size = new System.Drawing.Size(25, 23);
		this.buttonAddItem.TabIndex = 2;
		this.buttonAddItem.Text = "+";
		this.buttonAddItem.UseVisualStyleBackColor = true;
		this.comboBoxUseItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBoxUseItem.FormattingEnabled = true;
		this.comboBoxUseItem.Location = new System.Drawing.Point(10, 98);
		this.comboBoxUseItem.Name = "comboBoxUseItem";
		this.comboBoxUseItem.Size = new System.Drawing.Size(200, 23);
		this.comboBoxUseItem.Sorted = true;
		this.comboBoxUseItem.TabIndex = 1;
		this.listViewUseItem.Columns.AddRange(new System.Windows.Forms.ColumnHeader[1] { this.columnHeader_2 });
		this.listViewUseItem.FullRowSelect = true;
		this.listViewUseItem.GridLines = true;
		this.listViewUseItem.HideSelection = false;
		this.listViewUseItem.Location = new System.Drawing.Point(10, 17);
		this.listViewUseItem.MultiSelect = false;
		this.listViewUseItem.Name = "listViewUseItem";
		this.listViewUseItem.Size = new System.Drawing.Size(270, 75);
		this.listViewUseItem.TabIndex = 0;
		this.listViewUseItem.UseCompatibleStateImageBehavior = false;
		this.listViewUseItem.View = System.Windows.Forms.View.Details;
		this.columnHeader_2.Text = "Vật phẩm tăng Kinh nghiệm";
		this.columnHeader_2.Width = 250;
		this.tabPRIZESEL.Controls.Add(this.buttonSave);
		this.tabPRIZESEL.Controls.Add(this.buttonLoad);
		this.tabPRIZESEL.Controls.Add(this.buttonReset);
		this.tabPRIZESEL.Controls.Add(this.listViewPrize);
		this.tabPRIZESEL.Location = new System.Drawing.Point(4, 24);
		this.tabPRIZESEL.Name = "tabPRIZESEL";
		this.tabPRIZESEL.Padding = new System.Windows.Forms.Padding(3);
		this.tabPRIZESEL.Size = new System.Drawing.Size(473, 383);
		this.tabPRIZESEL.TabIndex = 0;
		this.tabPRIZESEL.Text = "Phần Thưởng";
		this.tabPRIZESEL.UseVisualStyleBackColor = true;
		this.buttonSave.Location = new System.Drawing.Point(385, 65);
		this.buttonSave.Name = "buttonSave";
		this.buttonSave.Size = new System.Drawing.Size(80, 23);
		this.buttonSave.TabIndex = 3;
		this.buttonSave.Text = "Ghi File";
		this.buttonSave.UseVisualStyleBackColor = true;
		this.buttonLoad.Location = new System.Drawing.Point(385, 36);
		this.buttonLoad.Name = "buttonLoad";
		this.buttonLoad.Size = new System.Drawing.Size(80, 23);
		this.buttonLoad.TabIndex = 2;
		this.buttonLoad.Text = "Đọc File";
		this.buttonLoad.UseVisualStyleBackColor = true;
		this.buttonReset.Location = new System.Drawing.Point(385, 7);
		this.buttonReset.Name = "buttonReset";
		this.buttonReset.Size = new System.Drawing.Size(80, 23);
		this.buttonReset.TabIndex = 1;
		this.buttonReset.Text = "Mặc định";
		this.buttonReset.UseVisualStyleBackColor = true;
		this.listViewPrize.Columns.AddRange(new System.Windows.Forms.ColumnHeader[2] { this.columnHeader_0, this.columnHeader_1 });
		this.listViewPrize.FullRowSelect = true;
		this.listViewPrize.GridLines = true;
		this.listViewPrize.HideSelection = false;
		this.listViewPrize.Location = new System.Drawing.Point(5, 7);
		this.listViewPrize.MultiSelect = false;
		this.listViewPrize.Name = "listViewPrize";
		this.listViewPrize.Size = new System.Drawing.Size(381, 360);
		this.listViewPrize.TabIndex = 0;
		this.listViewPrize.UseCompatibleStateImageBehavior = false;
		this.listViewPrize.View = System.Windows.Forms.View.Details;
		this.columnHeader_0.Text = "Phần thưởng nhiệm vụ";
		this.columnHeader_0.Width = 260;
		this.columnHeader_1.Text = "Giá (vạn)";
		this.columnHeader_1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.columnHeader_1.Width = 100;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(502, 433);
		base.Controls.Add(this.tabYESOUOPTIONS);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "FormYesouOptions";
		this.Text = "Nhiệm Vụ - OPTION";
		this.tabYESOUOPTIONS.ResumeLayout(false);
		this.tabBUYITEM.ResumeLayout(false);
		this.tabBUYITEM.PerformLayout();
		this.tabTUZHI.ResumeLayout(false);
		this.tabTUZHI.PerformLayout();
		this.tabADDPOINT.ResumeLayout(false);
		this.tabADDPOINT.PerformLayout();
		this.groupBoxDanhVong.ResumeLayout(false);
		this.groupBoxDanhVong.PerformLayout();
		this.groupBoxPhucDuyen.ResumeLayout(false);
		this.groupBoxPhucDuyen.PerformLayout();
		this.groupBoxKinhNghiem.ResumeLayout(false);
		this.groupBoxKinhNghiem.PerformLayout();
		this.tabPRIZESEL.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
