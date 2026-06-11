using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using ns103;
using ns158;
using ns159;
using ns160;

namespace ns102;

public class Dangky : Form
{
	private IContainer icontainer_0 = null;

	private Button btnRegisterNew;

	private Label lblMachineId;

	private Label lblStatus;

	public static int int_0 = 0;

	private IContainer icontainer_1;

	private string string_0;

	private string string_1 = "http://103.167.89.105:7001/api";

	private LinkLabel linkLabel1;

	private Label label1;

	private string string_2 = "TbT2025SuperSecureKeyForAESEncryption";

	public Dangky()
	{
		int_0 = 1;
		InitializeComponent();
		base.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		base.TopMost = true;
		method_0();
	}

	private void method_0()
	{
		try
		{
			string_0 = GClass1.smethod_0();
			lblMachineId.Text = "Mã máy: " + string_0;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khởi tạo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void btnRegisterNew_Click(object sender, EventArgs e)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_0))
			{
				Clipboard.SetText(string_0);
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_1(object sender, EventArgs e)
	{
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ns102.Dangky));
		this.btnRegisterNew = new System.Windows.Forms.Button();
		this.lblMachineId = new System.Windows.Forms.Label();
		this.lblStatus = new System.Windows.Forms.Label();
		this.linkLabel1 = new System.Windows.Forms.LinkLabel();
		this.label1 = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this.btnRegisterNew.BackColor = System.Drawing.Color.LightGreen;
		this.btnRegisterNew.Enabled = false;
		this.btnRegisterNew.ForeColor = System.Drawing.Color.Black;
		this.btnRegisterNew.Location = new System.Drawing.Point(256, 7);
		this.btnRegisterNew.Name = "btnRegisterNew";
		this.btnRegisterNew.Size = new System.Drawing.Size(74, 62);
		this.btnRegisterNew.TabIndex = 0;
		this.btnRegisterNew.Text = "Copy";
		this.btnRegisterNew.UseVisualStyleBackColor = false;
		this.btnRegisterNew.Click += new System.EventHandler(btnRegisterNew_Click);
		this.lblMachineId.AutoSize = true;
		this.lblMachineId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Bold);
		this.lblMachineId.ForeColor = System.Drawing.Color.Blue;
		this.lblMachineId.Location = new System.Drawing.Point(5, 19);
		this.lblMachineId.Name = "lblMachineId";
		this.lblMachineId.Size = new System.Drawing.Size(154, 17);
		this.lblMachineId.TabIndex = 2;
		this.lblMachineId.Text = "Mã máy: Đang tạo...";
		this.lblStatus.AutoSize = true;
		this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f);
		this.lblStatus.ForeColor = System.Drawing.Color.Green;
		this.lblStatus.Location = new System.Drawing.Point(5, 52);
		this.lblStatus.Name = "lblStatus";
		this.lblStatus.Size = new System.Drawing.Size(181, 17);
		this.lblStatus.TabIndex = 3;
		this.lblStatus.Text = "Trạng thái: Đang kiểm tra...";
		this.linkLabel1.AutoSize = true;
		this.linkLabel1.Location = new System.Drawing.Point(50, 97);
		this.linkLabel1.Name = "linkLabel1";
		this.linkLabel1.Size = new System.Drawing.Size(244, 15);
		this.linkLabel1.TabIndex = 5;
		this.linkLabel1.TabStop = true;
		this.linkLabel1.Text = "Mọi Trục Trặc Lỗi xin vui long liên hệ Admin";
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f);
		this.label1.Location = new System.Drawing.Point(10, 78);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(317, 17);
		this.label1.TabIndex = 6;
		this.label1.Text = "Vui Lòng Ấn Copy và kích hoạt thiết bị tại website";
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Control;
		base.ClientSize = new System.Drawing.Size(342, 119);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.linkLabel1);
		base.Controls.Add(this.btnRegisterNew);
		base.Controls.Add(this.lblMachineId);
		base.Controls.Add(this.lblStatus);
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.Name = "Dangky";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "ĐĂNG KÝ SỬ DỤNG";
		base.TopMost = true;
		base.Load += new System.EventHandler(Dangky_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void Dangky_Load(object sender, EventArgs e)
	{
		try
		{
			method_0();
			method_2();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khởi tạo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void method_2()
	{
		try
		{
			GClass10 registryLicense = GClass11.smethod_1();
			if (registryLicense.Boolean_0 && registryLicense.Boolean_1)
			{
				Invoke((MethodInvoker)delegate
				{
					lblStatus.Text = "✓ Đã kích hoạt - Hết hạn: " + registryLicense.String_2;
					lblStatus.ForeColor = Color.Green;
					btnRegisterNew.Enabled = false;
				});
			}
			else
			{
				Invoke((MethodInvoker)delegate
				{
					lblStatus.Text = "? Chưa kích hoạt";
					lblStatus.ForeColor = Color.Orange;
					btnRegisterNew.Enabled = true;
				});
			}
			Thread thread = new Thread((ThreadStart)delegate
			{
				try
				{
					GClass12 gClass = new GClass12();
					GClass10 status = gClass.method_0(string_0);
					Invoke((MethodInvoker)delegate
					{
						if (status != null && status.Boolean_1)
						{
							lblStatus.Text = "✓ Đã kích hoạt - Hết hạn: " + status.String_2;
							lblStatus.ForeColor = Color.Green;
							btnRegisterNew.Enabled = false;
							if (!string.IsNullOrEmpty(status.String_1))
							{
								GClass11.smethod_0(string_0, status.String_1, status.String_2);
							}
						}
					});
				}
				catch
				{
				}
			});
			thread.IsBackground = true;
			thread.Start();
		}
		catch (Exception)
		{
		}
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		int_0 = 0;
	}
}
