using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using ns156;
using ns158;

namespace ns160;

public class GClass12
{
	private static readonly string string_0 = "http://103.167.89.105:7001/api";

	private static readonly string string_1 = "TbT2025SuperSecureKey_OnlyServerAndClientKnow_v1_DoNotShareThis_AutoVL_License__System_Key_2025X9f4K2mQ7vV1pL3tC6yN8bR5wH0aZ3sD7";

	public GClass10 method_0(string string_2)
	{
		try
		{
			GClass10 gClass = method_1(string_2);
			if (gClass != null && (gClass.Boolean_0 || gClass.Boolean_1))
			{
				return gClass;
			}
		}
		catch
		{
		}
		try
		{
			GClass8.smethod_0();
			using WebClient webClient = new WebClient();
			webClient.Headers[HttpRequestHeader.ContentType] = "application/json";
			webClient.Headers[HttpRequestHeader.Accept] = "application/json";
			string data = method_2(new Dictionary<string, object>
			{
				{ "machineId", string_2 },
				{ "productName", "TBTKeoxe" }
			});
			string string_3 = webClient.UploadString(string_0 + "/license/check", data);
			return method_3(string_3);
		}
		catch (Exception ex)
		{
			return new GClass10
			{
				Boolean_0 = false,
				Boolean_1 = false,
				String_0 = ex.Message
			};
		}
	}

	private GClass10 method_1(string string_2)
	{
		GClass8.smethod_0();
		using WebClient webClient = new WebClient();
		webClient.Headers[HttpRequestHeader.ContentType] = "application/json";
		webClient.Headers[HttpRequestHeader.Accept] = "application/json";
		long num = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
		string string_3 = method_2(new Dictionary<string, object>
		{
			{ "machineId", string_2 },
			{ "ts", num },
			{ "productName", "TBTKeoxe" }
		});
		string value = smethod_0(string_3, string_1);
		string data = method_2(new Dictionary<string, object> { { "Payload", value } });
		string string_4 = webClient.UploadString(string_0 + "/license/check-secure", data);
		string text = method_4(string_4, "Payload");
		if (string.IsNullOrEmpty(text))
		{
			return new GClass10
			{
				Boolean_0 = false,
				Boolean_1 = false,
				String_0 = "Invalid secure response"
			};
		}
		string string_5 = smethod_1(text, string_1);
		return method_3(string_5);
	}

	private string method_2(Dictionary<string, object> dictionary_0)
	{
		string text = "{";
		bool flag = true;
		foreach (KeyValuePair<string, object> item in dictionary_0)
		{
			if (!flag)
			{
				text += ",";
			}
			text += $"\"{item.Key}\":\"{item.Value}\"";
			flag = false;
		}
		return text + "}";
	}

	private GClass10 method_3(string string_2)
	{
		try
		{
			GClass10 gClass = new GClass10();
			if (!string_2.Contains("\"success\":true") && !string_2.Contains("\"isValid\":"))
			{
				gClass.Boolean_0 = false;
				gClass.Boolean_1 = false;
				gClass.String_0 = method_4(string_2, "message") ?? "License check failed";
			}
			else
			{
				gClass.Boolean_0 = string_2.Contains("\"success\":true");
				if (string_2.Contains("\"isValid\":true"))
				{
					gClass.Boolean_1 = true;
				}
				string text = method_4(string_2, "licenseKey");
				if (text != null)
				{
					gClass.String_1 = text;
				}
				string text2 = method_4(string_2, "expiryDate");
				if (text2 != null)
				{
					gClass.String_2 = text2;
				}
				gClass.String_0 = method_4(string_2, "message") ?? "OK";
			}
			return gClass;
		}
		catch (Exception ex)
		{
			return new GClass10
			{
				Boolean_0 = false,
				Boolean_1 = false,
				String_0 = "Parse error: " + ex.Message
			};
		}
	}

	private string method_4(string string_2, string string_3)
	{
		try
		{
			string text = "\"" + string_3 + "\":\"";
			int num = string_2.IndexOf(text);
			if (num >= 0)
			{
				num += text.Length;
				int num2 = string_2.IndexOf("\"", num);
				if (num2 >= 0)
				{
					return string_2.Substring(num, num2 - num);
				}
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private static string smethod_0(string string_2, string string_3)
	{
		if (string_2 == null)
		{
			string_2 = string.Empty;
		}
		byte[] key = smethod_2(string_3);
		using Aes aes = Aes.Create();
		aes.Key = key;
		aes.Mode = CipherMode.CBC;
		aes.Padding = PaddingMode.PKCS7;
		aes.GenerateIV();
		using MemoryStream memoryStream = new MemoryStream();
		memoryStream.Write(aes.IV, 0, aes.IV.Length);
		using (CryptoStream stream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
		{
			using StreamWriter streamWriter = new StreamWriter(stream, Encoding.UTF8);
			streamWriter.Write(string_2);
		}
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	private static string smethod_1(string string_2, string string_3)
	{
		byte[] array = Convert.FromBase64String(string_2);
		byte[] key = smethod_2(string_3);
		using Aes aes = Aes.Create();
		aes.Key = key;
		aes.Mode = CipherMode.CBC;
		aes.Padding = PaddingMode.PKCS7;
		byte[] array2 = new byte[16];
		Array.Copy(array, 0, array2, 0, array2.Length);
		aes.IV = array2;
		using MemoryStream stream = new MemoryStream(array, array2.Length, array.Length - array2.Length);
		using CryptoStream stream2 = new CryptoStream(stream, aes.CreateDecryptor(), CryptoStreamMode.Read);
		using StreamReader streamReader = new StreamReader(stream2, Encoding.UTF8);
		return streamReader.ReadToEnd();
	}

	private static byte[] smethod_2(string string_2)
	{
		using SHA256 sHA = SHA256.Create();
		return sHA.ComputeHash(Encoding.UTF8.GetBytes(string_2));
	}
}
