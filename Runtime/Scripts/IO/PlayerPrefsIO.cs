using UnityEngine;

namespace HHG.Common.Runtime
{
    public class PlayerPrefsIO : IIO
	{
		public void Delete(string fileName)
		{
			try
			{
				PlayerPrefs.DeleteKey(fileName);
			}
			catch (System.Exception e)
			{
                Debug.LogException(e);
			}
		}

		public bool Exists(string fileName)
		{
			try
			{
				return PlayerPrefs.HasKey(fileName);
			}
			catch (System.Exception e)
			{
				Debug.LogException(e);
				return false;
			}
		}

		public byte[] ReadAllBytes(string fileName)
		{
			try
			{
				string base64Tex = PlayerPrefs.GetString(fileName, null);
				return System.Convert.FromBase64String(base64Tex);
			}
			catch (System.Exception e)
			{
                Debug.LogException(e);
				return new byte[0];
			}
		}

		public void WriteAllBytes(string fileName, byte[] bytes)
		{
			try
			{
				string base64Tex = System.Convert.ToBase64String(bytes);
				PlayerPrefs.SetString(fileName, base64Tex);
				PlayerPrefs.Save();
			}
			catch (System.Exception e)
			{
                Debug.LogException(e);
			}
		}

		public void OnBeforeClose() { /* Do nothing */ }
		public void OnClose() { /* Do nothing */ }
	}

}