using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;

public class ResourceManager : MonoBehaviour
{
	#region Instance
	public const string GAME_OBJECT_NAME = "ResourceManager";
	static private ResourceManager instance;

	static public ResourceManager Instance
	{
		get
		{
			if (instance == null)
			{
				GameObject gameObject = GameObject.Find(GAME_OBJECT_NAME);
				if (gameObject == null)
					instance = new GameObject(GAME_OBJECT_NAME).AddComponent<ResourceManager>();
				else
				{
					instance = gameObject.GetComponent<ResourceManager>();
					if (instance == null)
						instance = gameObject.AddComponent<ResourceManager>();
				}
			}
			return instance;
		}
	}
	#endregion

	// Start is called before the first frame update
	void Start()
    {
		DontDestroyOnLoad(gameObject);
    }

	public Texture2D GetTextureAuto(string path)
	{
		Texture2D texture = null;

		if (path.Contains(".sut"))
			texture = GetTextureSut(path);

		if (texture == null)
			texture = GetTextureNormal(path);

		return texture;
	}

	public Texture2D GetTextureNormal(string path)
	{
		if (path.ToLower().Contains(".jpg") == false && path.ToLower().Contains(".png") == false)
			return null;

		Texture2D texture = null;
		byte[] fileData;

		if (System.IO.File.Exists(path))
		{
			fileData = System.IO.File.ReadAllBytes(path);
			texture = new Texture2D(2, 2);
			texture.LoadImage(fileData); //..this will auto-resize the texture dimensions.

			if (texture.width <= 8 || texture.height <= 8)  // 이미지 크기가 커서 실패시 리사이징
			{
				Debug.Log("텍스쳐 크기가 너무 커서 실패 - " + path);
				//tex = LoadImageResize(path);
			}
		}
		else
			Debug.Log("이미지 파일 없음 - " + path);

		return texture;
	}

	// Load
	public Texture2D GetTextureSut(string file)
	{
		float start = Time.time;
		string path = file;// + ".sut";

		if (File.Exists(path) == false)
		{
			//Debug.Log("File does not exist : " + path);
			return null;
		}

		Texture2D texture = null;
		try
		{
			byte[] fileData = File.ReadAllBytes(path);
			//byte[] fileData = ResourceManager.instance.Decompress(readData);
			byte[] byLength = new byte[sizeof(long)];
			byte[] byWidth = new byte[sizeof(int)];
			byte[] byHeight = new byte[sizeof(int)];
			byte[] byFormat = new byte[sizeof(int)];
			byte[] byMipCount = new byte[sizeof(int)];
			byte[] byteRawData = new byte[fileData.Length - sizeof(long) - sizeof(int) * 4];

			int dataOffset = 0;
			Buffer.BlockCopy(fileData, dataOffset, byLength, 0, sizeof(long));
			dataOffset += sizeof(long);
			Buffer.BlockCopy(fileData, dataOffset, byWidth, 0, sizeof(int));
			dataOffset += sizeof(int);
			Buffer.BlockCopy(fileData, dataOffset, byHeight, 0, sizeof(int));
			dataOffset += sizeof(int);
			Buffer.BlockCopy(fileData, dataOffset, byFormat, 0, sizeof(int));
			dataOffset += sizeof(int);
			Buffer.BlockCopy(fileData, dataOffset, byMipCount, 0, sizeof(int));
			dataOffset += sizeof(int);
			Buffer.BlockCopy(fileData, dataOffset, byteRawData, 0, byteRawData.Length);
			int nWidth = BitConverter.ToInt32(byWidth, 0);
			int nHeight = BitConverter.ToInt32(byHeight, 0);
			int nFormat = BitConverter.ToInt32(byFormat, 0);
			int nMipCount = BitConverter.ToInt32(byMipCount, 0);
			//Debug.Log("Read : " + nWidth + " : " + nHeight + " : " + nFormat + " : " + nMipCount);
			texture = new Texture2D(nWidth, nHeight, (TextureFormat)nFormat, false);
			texture.LoadRawTextureData(byteRawData);
			//texture.Apply();
			texture.Apply(false, false);

			//TimeSpan ts = DateTime.Now - time;
			//Debug.Log("Normal load : " + ts.TotalMilliseconds);
		}
		catch (Exception e)
		{
			Debug.LogWarning(path + " : " + e.ToString());
			return null;
		}
		return texture;
	}

	// Save
	public void SaveTextureSut(string path, Texture2D texture, int maxSize)
	{
		float width = texture.width;
		float height = texture.height;
		float scaleRatio = 1f;

		if (width > height)
		{
			if (width > maxSize)
				scaleRatio = maxSize / width;
		}
		else
		{
			if (height > maxSize)
				scaleRatio = maxSize / height;
		}

		width *= scaleRatio;
		height *= scaleRatio;

		Texture2D tex = Resize(texture, (int)width, (int)height);

		byte[] byteRawData = tex.GetRawTextureData();
		byte[] byteData = new byte[sizeof(long) + sizeof(int) * 4 + byteRawData.Length];
		byte[] byLength = tex.EncodeToPNG();

		byte[] byWidth = BitConverter.GetBytes(tex.width);
		byte[] byHeight = BitConverter.GetBytes(tex.height);
		byte[] byFormat = BitConverter.GetBytes((int)tex.format);
		byte[] byMipCount = BitConverter.GetBytes(tex.mipmapCount);
		int dataOffset = 0;
		Debug.Log("Write : " + tex.width + " : " + tex.height + " : " + (int)tex.format + " : " + tex.mipmapCount);
		Buffer.BlockCopy(byLength, 0, byteData, dataOffset, byLength.Length);
		dataOffset += sizeof(long);
		Buffer.BlockCopy(byWidth, 0, byteData, dataOffset, byWidth.Length);
		dataOffset += sizeof(int);
		Buffer.BlockCopy(byHeight, 0, byteData, dataOffset, byHeight.Length);
		dataOffset += sizeof(int);
		Buffer.BlockCopy(byFormat, 0, byteData, dataOffset, byFormat.Length);
		dataOffset += sizeof(int);
		Buffer.BlockCopy(byMipCount, 0, byteData, dataOffset, byMipCount.Length);
		dataOffset += sizeof(int);
		Buffer.BlockCopy(byteRawData, 0, byteData, dataOffset, byteRawData.Length);

		Debug.Log("SaveFile : " + path);

		File.WriteAllBytes(path, byteData);

		DestroyImmediate(tex);
		DestroyImmediate(texture);
		tex = null;
		byteRawData = null;
		byteData = null;
	}

	public void SaveTextureSut(FileInfo fInfo, Texture2D texture, int maxSize, string savePath)
	{
		FileInfo fileinfo = new FileInfo(savePath);
		if (fileinfo.Directory.Exists == false)
			fileinfo.Directory.Create();

		float width = texture.width;
		float height = texture.height;

		float scaleRatio = 1f;
		if (width > height)
		{
			if (width > maxSize)
				scaleRatio = maxSize / width;
		}
		else
		{
			if (height > maxSize)
				scaleRatio = maxSize / height;
		}

		width *= scaleRatio;
		height *= scaleRatio;

		texture.Resize((int)width, (int)height);
		Texture2D resizeTexure = texture;
		//Texture2D resizeTexure = Resize(texture, (int)width, (int)height);

		byte[] byteRawData = resizeTexure.GetRawTextureData();
		byte[] byteData = new byte[sizeof(long) + sizeof(int) * 4 + byteRawData.Length];

		byte[] byLength = BitConverter.GetBytes(fInfo.Length);
		byte[] byWidth = BitConverter.GetBytes(resizeTexure.width);
		byte[] byHeight = BitConverter.GetBytes(resizeTexure.height);
		byte[] byFormat = BitConverter.GetBytes((int)resizeTexure.format);
		byte[] byMipCount = BitConverter.GetBytes(resizeTexure.mipmapCount);
		int dataOffset = 0;
		Debug.Log("Write : " + resizeTexure.width + " : " + resizeTexure.height + " : " + (int)resizeTexure.format + " : " + resizeTexure.mipmapCount);
		Buffer.BlockCopy(byLength, 0, byteData, dataOffset, byLength.Length);
		dataOffset += sizeof(long);
		Buffer.BlockCopy(byWidth, 0, byteData, dataOffset, byWidth.Length);
		dataOffset += sizeof(int);
		Buffer.BlockCopy(byHeight, 0, byteData, dataOffset, byHeight.Length);
		dataOffset += sizeof(int);
		Buffer.BlockCopy(byFormat, 0, byteData, dataOffset, byFormat.Length);
		dataOffset += sizeof(int);
		Buffer.BlockCopy(byMipCount, 0, byteData, dataOffset, byMipCount.Length);
		dataOffset += sizeof(int);
		Buffer.BlockCopy(byteRawData, 0, byteData, dataOffset, byteRawData.Length);

		File.WriteAllBytes(savePath, byteData);

		DestroyImmediate(resizeTexure);
		resizeTexure = null;
		byteRawData = null;
		byteData = null;

		Debug.Log("Save Path : " + savePath);
		//desc.text += "\nSave Path : " + savePath;
	}

	Texture2D Resize(Texture2D texture2D, int targetX, int targetY)
	{
		RenderTexture rt = new RenderTexture(targetX, targetY, 24);
		RenderTexture.active = rt;
		Graphics.Blit(texture2D, rt);
		Texture2D result = new Texture2D(targetX, targetY, texture2D.format, false);
		result.ReadPixels(new Rect(0, 0, targetX, targetY), 0, 0);
		result.Apply();

		RenderTexture.active = null;
		//DestroyImmediate(texture2D);
		DestroyImmediate(rt);

		return result;
	}

	public string ChangeFileExtend(string fileName, string ext)
	{
		if (fileName.IndexOf(".jpg") >= 0)
		{
			fileName = fileName.Replace(".jpg", ext);
		}
		else if (fileName.IndexOf(".JPG") >= 0)
		{
			fileName = fileName.Replace(".JPG", ext);
		}
		else if (fileName.IndexOf(".jpeg") >= 0)
		{
			fileName = fileName.Replace(".jpeg", ext);
		}
		else if (fileName.IndexOf(".JPEG") >= 0)
		{
			fileName = fileName.Replace(".JPEG", ext);
		}
		else if (fileName.IndexOf(".bmp") >= 0)
		{
			fileName = fileName.Replace(".bmp", ext);
		}
		else if (fileName.IndexOf(".BMP") >= 0)
		{
			fileName = fileName.Replace(".BMP", ext);
		}
		else if (fileName.IndexOf(".png") >= 0)
		{
			fileName = fileName.Replace(".png", ext);
		}
		else if (fileName.IndexOf(".PNG") >= 0)
		{
			fileName = fileName.Replace(".PNG", ext);
		}
		else if (fileName.IndexOf(".tif") >= 0)
		{
			fileName = fileName.Replace(".tif", ext);
		}
		else if (fileName.IndexOf(".TIF") >= 0)
		{
			fileName = fileName.Replace(".TIF", ext);
		}
		else if (fileName.IndexOf(".unity3d") >= 0)
		{
			fileName = fileName.Replace(".unity3d", ext);
		}
		else if (fileName.IndexOf(".MP4") >= 0)
		{
			fileName = fileName.Replace(".MP4", ext);
		}
		else if (fileName.IndexOf(".mp4") >= 0)
		{
			fileName = fileName.Replace(".mp4", ext);
		}
		else if (fileName.IndexOf(".pdf") >= 0)
		{
			fileName = fileName.Replace(".pdf", ext);
		}
		else if (fileName.IndexOf(".PDF") >= 0)
		{
			fileName = fileName.Replace(".PDF", ext);
		}

		if (fileName.IndexOf(ext) < 0)
			fileName += ext;

		return fileName;
	}
}
