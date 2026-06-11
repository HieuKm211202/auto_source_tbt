using System;
using System.IO;
using System.Net;
using System.Text;
using ns103;
using ns104;
using ns108;
using ns156;

namespace ns107;

public class GClass5
{
	private static readonly string string_0 = "http://103.167.89.105:7001/api";

	private static readonly string string_1 = "TbT2025SuperSecureKey_OnlyServerAndClientKnow_v1_DoNotShareThis_AutoVL_License__System_Key_2025X9f4K2mQ7vV1pL3tC6yN8bR5wH0aZ3sD7";

	public static GClass6 smethod_0(string string_2)
	{
		try
		{
			GClass8.smethod_0();
			using WebClient webClient = new WebClient();
			try
			{
				webClient.Headers[HttpRequestHeader.ContentType] = "application/json";
				webClient.Headers[HttpRequestHeader.UserAgent] = "AutoVL/1.0";
				webClient.Headers[HttpRequestHeader.Accept] = "application/json";
				long num = smethod_1();
				string string_3 = smethod_2(string_2, num);
				GClass2 object_ = new GClass2
				{
					String_0 = string_2,
					String_1 = Environment.UserName,
					String_2 = Environment.MachineName,
					String_3 = Environment.OSVersion.ToString(),
					Int64_0 = num,
					String_4 = string_3,
					String_5 = "TBTKeoxe"
				};
				string s = GClass1.smethod_6(object_);
				byte[] bytes = Encoding.UTF8.GetBytes(s);
				byte[] bytes2 = webClient.UploadData(string_0 + "/machine/register", "POST", bytes);
				string string_4 = Encoding.UTF8.GetString(bytes2);
				return smethod_3(string_4);
			}
			catch (WebException ex)
			{
				if (ex.Response != null)
				{
					try
					{
						using StreamReader streamReader = new StreamReader(ex.Response.GetResponseStream());
						streamReader.ReadToEnd();
					}
					catch
					{
					}
				}
				return new GClass6
				{
					Boolean_0 = false,
					String_0 = "Lỗi kết nối: " + ex.Message
				};
			}
			catch (Exception ex2)
			{
				return new GClass6
				{
					Boolean_0 = false,
					String_0 = "Lỗi: " + ex2.Message
				};
			}
		}
		catch (Exception ex3)
		{
			return new GClass6
			{
				Boolean_0 = false,
				String_0 = "Lỗi kết nối: " + ex3.Message
			};
		}
	}

	private static long smethod_1()
	{
		return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
	}

	private static string smethod_2(string string_2, long long_0)
	{
		string text = $"{string_2}|{long_0}|{string_1}";
		return GClass1.smethod_1(text);
	}

	private static GClass6 smethod_3(string string_2)
	{
		try
		{
			if (string_2.Contains("\"success\":true"))
			{
				string text = smethod_4(string_2, "machineCode");
				string string_3 = smethod_4(string_2, "status");
				string text2 = smethod_4(string_2, "message");
				return new GClass6
				{
					Boolean_0 = true,
					String_1 = text,
					String_2 = string_3,
					String_0 = text2
				};
			}
			string text3 = smethod_4(string_2, "message");
			return new GClass6
			{
				Boolean_0 = false,
				String_0 = text3
			};
		}
		catch
		{
			return new GClass6
			{
				Boolean_0 = false,
				String_0 = "Lỗi parse response"
			};
		}
	}

	private static string smethod_4(string string_2, string string_3)
	{
		try
		{
			int num = string_2.IndexOf("\"" + string_3 + "\":\"") + string_3.Length + 4;
			int num2 = string_2.IndexOf("\"", num);
			if (num > string_3.Length + 3 && num2 > num)
			{
				return string_2.Substring(num, num2 - num);
			}
		}
		catch
		{
		}
		return "";
	}
}
