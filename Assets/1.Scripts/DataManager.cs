using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;
using System.IO;
using System;
using System.Linq;
using System.Text.RegularExpressions;

public class ItemData
{
	public int DATA_SEQ;
	public string TITLE;
	public string DERPN;
}

public class CategoryData
{
	public int CATE_SEQ;
	public string CATE_NM;
	public int CATE_PARENT_SEQ;
}

public class KeywordData
{
	public int KEYWORD_SEQ;
	public string KEYWORD_NM;
	public string TITLE;
	public string DERPN;

	public int category;
}

public class FileData
{
	public int DATA_SEQ;
	public string TITLE;
	public string KEYWORD;
	public string FILE_TP;
	public string STRG_FILE_NM;
}

/**
 * @brief db data manager
 * @details load data from database
 */
public class DataManager : MonoBehaviour
{
	#region Instance
	public const string GAME_OBJECT_NAME = "DataManager";

	static private DataManager instance;
	static public DataManager Instance
	{
		get
		{
			if (instance == null)
			{
				GameObject gameObject = GameObject.Find(GAME_OBJECT_NAME);
				if (gameObject == null)
					instance = new GameObject(GAME_OBJECT_NAME).AddComponent<DataManager>();
				else
				{
					instance = gameObject.GetComponent<DataManager>();
					if (instance == null)
						instance = gameObject.AddComponent<DataManager>();
				}
			}
			return instance;
		}
	}
	#endregion

	public string RootPath;
	public string dbFile;

	SqliteConnection _dbConnection;

	// Use this for initialization
	void Start()
	{
		DontDestroyOnLoad(gameObject);
	}

	private void OnDestroy()
	{
		CloseDB();
	}

	/**
	 * @brief initialize function
	 * @details load data from db
	 */
	public void Initialize()
	{
		if (Application.isEditor)
		{
			if (string.IsNullOrEmpty(RootPath))
				Debug.LogError("RootPath is null");
		}
		else
		{
			RootPath = Application.dataPath;
			RootPath = Directory.GetParent(RootPath).FullName;
		}

		RootPath += "/Data/";

		//SaveUnityLog();
		StartDB();
		LoadDB();
	}

	void LoadDB()
	{
		//for (int i = 0; i < keywords.Count; i++)
		//{
		//	List<string> links = GetKeyLinks(keywords[i].key_id);
		//	keywords[i].link_nich_ids = links;
		//}
	}

	void StartDB()
	{
		string dbPath = Path.Combine(RootPath, dbFile);
		string connectionStr = "URI=file:" + dbPath + ";Pooling=false;FailIfMissing=false";

		_dbConnection = new SqliteConnection(connectionStr);
		if (_dbConnection == null)
		{
			Debug.LogError("DBConnection is null");
			Application.Quit();
		}

		_dbConnection.Open();
	}

	public void CloseDB()
	{
		if (_dbConnection != null)
			_dbConnection.Close();

		_dbConnection = null;
	}

	void SaveUnityLog()
	{
		string logPath = Application.persistentDataPath + "/Player-prev.log";
		Debug.Log("UnityLogFile : " + logPath);

		if (File.Exists(logPath))
		{
			string Path = DataManager.Instance.RootPath;
			string savePath = Path + "Log/";

			if (Directory.Exists(savePath) == false)
				Directory.CreateDirectory(savePath);

			savePath += "UnityLog-" + System.DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ".txt";
			File.Copy(logPath, savePath);
		}
	}

	public List<CategoryData> GetCategoryList(int index)
	{
		List<CategoryData> list = new List<CategoryData>();

		try
		{
			string query = string.Format("select cate_seq, cate_parent_seq, cate_nm from tb_category where cate_parent_seq={0}", index);

			SqliteCommand command = new SqliteCommand(query, _dbConnection);
			SqliteDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				CategoryData data = new CategoryData();

				data.CATE_SEQ = int.Parse(reader["CATE_SEQ"].ToString());
				data.CATE_NM = reader["CATE_NM"].ToString();
				data.CATE_PARENT_SEQ = int.Parse(reader["CATE_PARENT_SEQ"].ToString());

				list.Add(data);
			}

			reader.Close();
		}
		catch (System.Exception e)
		{
			Debug.LogError(e.Message);
		}

		return list;
	}

	public List<FileData> GetFileList(int index)
	{
		List<FileData> list = new List<FileData>();

		try
		{
			string query = string.Format("select d.* from tb_data d join tb_data_category_map m on d.data_seq=m.data_seq where m.cate_seq='{0}'", index);

			SqliteCommand command = new SqliteCommand(query, _dbConnection);
			SqliteDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				FileData data = new FileData();

				data.DATA_SEQ = int.Parse(reader["DATA_SEQ"].ToString());
				data.TITLE = reader["TITLE"].ToString();
				data.KEYWORD = reader["KEYWORD"].ToString();
				data.FILE_TP = reader["FILE_TP"].ToString();
				data.STRG_FILE_NM = reader["STRG_FILE_NM"].ToString();

				list.Add(data);
			}

			reader.Close();
		}
		catch (System.Exception e)
		{
			Debug.LogError(e.Message);
		}

		return list;
	}

	public List<FileData> GetKeywordFileList(string keys)
	{
		List<FileData> list = new List<FileData>();

		try
		{
			//select* from TB_DATA where(KEYWORD like '%붓%' OR KEYWORD like '%재료준비%')

			string[] klist = keys.Split(',');

			string query = "select* from TB_DATA where(";

			for (int i = 0; i < klist.Length; i++)
			{
				if (i > 0)
					query += " OR ";

				query += string.Format("KEYWORD like '%{0}%'", klist[i]);
			}
			query += ")";

			SqliteCommand command = new SqliteCommand(query, _dbConnection);
			SqliteDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				FileData data = new FileData();

				data.DATA_SEQ = int.Parse(reader["DATA_SEQ"].ToString());
				data.TITLE = reader["TITLE"].ToString();
				data.KEYWORD = reader["KEYWORD"].ToString();
				data.FILE_TP = reader["FILE_TP"].ToString();
				data.STRG_FILE_NM = reader["STRG_FILE_NM"].ToString();

				list.Add(data);
			}

			reader.Close();
		}
		catch (System.Exception e)
		{
			Debug.LogError(e.Message);
		}

		return list;
	}

	public List<KeywordData> GetKeywordList(int index)
	{
		List<KeywordData> list = new List<KeywordData>();

		try
		{
			string query = string.Format("select * from TB_KEYWORD where KEYWORD_SEQ in (" +
				"select M.KEYWORD_SEQ_1 from TB_KEYWORD K join TB_KEYWORD_MAP M on K.KEYWORD_SEQ = M.KEYWORD_SEQ_2 where M.KEYWORD_SEQ_2 = '{0}' AND M.PARENT_YN = 'Y' )", index);

			SqliteCommand command = new SqliteCommand(query, _dbConnection);
			SqliteDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				KeywordData data = new KeywordData();

				data.KEYWORD_SEQ = int.Parse(reader["KEYWORD_SEQ"].ToString());
				data.KEYWORD_NM = reader["KEYWORD_NM"].ToString();
				data.TITLE = reader["TITLE"].ToString();
				data.DERPN = reader["DERPN"].ToString();

				list.Add(data);
			}

			reader.Close();
		}
		catch (System.Exception e)
		{
			Debug.LogError(e.Message);
		}

		return list;
	}

	//public List<FileData> GetFileList(int index)
	//{
	//	List<FileData> list = new List<FileData>();

	//	try
	//	{
	//		string query = string.Format("select F.*, D.TITLE, D.DERPN from TB_DATA D join TB_DATA_MAP M on D.DATA_SEQ = M.DATA_SEQ left outer join TB_FILE F on D.DATA_SEQ = F.DATA_SEQ where M.KEYWORD_SEQ = '{0}'", index);

	//		SqliteCommand command = new SqliteCommand(query, _dbConnection);
	//		SqliteDataReader reader = command.ExecuteReader();

	//		while (reader.Read())
	//		{
	//			FileData data = new FileData();

	//			data.FILE_SEQ = int.Parse(reader["FILE_SEQ"].ToString());
	//			data.DATA_SEQ = int.Parse(reader["DATA_SEQ"].ToString());
	//			data.FILE_TP = reader["FILE_TP"].ToString();
	//			data.FILE_NM = reader["FILE_NM"].ToString();
	//			data.STRG_FILE_NM = reader["STRG_FILE_NM"].ToString();
	//			data.FILE_PATH = reader["FILE_PATH"].ToString();
	//			data.FILE_SZ = int.Parse(reader["FILE_SZ"].ToString());

	//			data.TITLE = reader["TITLE"].ToString();
	//			data.DERPN = reader["DERPN"].ToString();

	//			list.Add(data);
	//		}

	//		reader.Close();
	//	}
	//	catch (System.Exception e)
	//	{
	//		Debug.LogError(e.Message);
	//	}

	//	return list;
	//}

	// Query -----------------------------------------
	//public List<string> GetKeyLinks(string keyworkd)
	//{
	//	List<string> list = new List<string>();
	//	try
	//	{
	//		string query = string.Format("select * from keylinks where key_id ='{0}'", keyworkd);

	//		SqliteCommand command = new SqliteCommand(query, _dbConnection);
	//		SqliteDataReader reader = command.ExecuteReader();

	//		while (reader.Read())
	//		{
	//			string nich_id = reader["nich_id"].ToString();
	//			list.Add(nich_id);
	//		}
	//		reader.Close();
	//	}
	//	catch (System.Exception e)
	//	{
	//		Debug.LogError(e.Message);
	//	}

	//	return list;
	//}

	public bool ExecuteNonQuery(string query)
	{
		Debug.Log("ExecuteNonQuery : " + query);
		try
		{
			SqliteCommand command = new SqliteCommand(query, _dbConnection);
			command.ExecuteNonQuery();

		}
		catch (System.Exception e)
		{
			Debug.Log(e.Message);
			return false;
		}

		return true;
	}

	// Load ------------------------------
	List<T> ListFromDatabase<T>(string tableName) where T : new()
	{
		List<T> container = new List<T>();
		string lastField = "";

		try
		{
			string query = string.Format("select * from {0}", tableName);
			SqliteCommand command = new SqliteCommand(query, _dbConnection);
			SqliteDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				T data = new T();
				foreach (System.Reflection.FieldInfo info in data.GetType().GetFields())
				{
					lastField = string.Format("{0}[{1}]", tableName, info.Name);

					int num = reader.GetOrdinal(info.Name);
					if (num < 0)
						continue;

					if (info.FieldType == typeof(int))
					{
						int value = 0;
						int.TryParse(reader[info.Name].ToString(), out value);
						info.SetValue(data, value);
					}
					else if (info.FieldType == typeof(string))
					{
						info.SetValue(data, reader[info.Name].ToString());
					}
					else if (info.FieldType == typeof(float))
					{
						float value = 0f;
						float.TryParse(reader[info.Name].ToString(), out value);
						info.SetValue(data, value);
					}
					else if (info.FieldType == typeof(bool))
					{
						int value = 0;
						int.TryParse(reader[info.Name].ToString(), out value);
						info.SetValue(data, value == 0 ? false : true);
					}
				}

				container.Add(data);
			}
		}
		catch (System.Exception e)
		{
			Debug.LogError(e.Message + ",[" + lastField + "]");
		}

		return container;
	}

	Dictionary<int, T> LoadFromDatabase<T>(string tableName, string srnoName = "srno", string orderField = null, string queryValue = "") where T : new()
	{
		Dictionary<int, T> container = new Dictionary<int, T>();

		string lastField = "";

		try
		{
			string query = queryValue;

			if (string.IsNullOrEmpty(query))
			{
				query = string.Format("select * from {0}", tableName);
				if (orderField != null && orderField.Length > 0)
					query = string.Format("select * from [{0}] order by [{1}]", tableName, orderField);
			}

			SqliteCommand command = new SqliteCommand(query, _dbConnection);
			SqliteDataReader reader = command.ExecuteReader();

			int Srno = 0;
			int Order = 0;
			while (reader.Read())
			{
				T data = new T();
				foreach (System.Reflection.FieldInfo info in data.GetType().GetFields())
				{
					lastField = string.Format("{0}[{1}]", tableName, info.Name);

					int num = reader.GetOrdinal(info.Name);
					if (num < 0)
						continue;

					if (info.FieldType == typeof(int))
					{
						int value = 0;
						int.TryParse(reader[info.Name].ToString(), out value);
						info.SetValue(data, value);

					}
					else if (info.FieldType == typeof(string))
					{
						info.SetValue(data, reader[info.Name].ToString());
					}
					else if (info.FieldType == typeof(float))
					{
						float value = 0f;
						float.TryParse(reader[info.Name].ToString(), out value);
						info.SetValue(data, value);
					}
					else if (info.FieldType == typeof(bool))
					{
						int value = 0;
						int.TryParse(reader[info.Name].ToString(), out value);
						info.SetValue(data, value == 0 ? false : true);
					}

					if (info.Name.Equals(srnoName))
						Srno = (int)info.GetValue(data);

					if (orderField != null && orderField.Length > 0 && info.Name.Equals(orderField))
						Order = (int)info.GetValue(data);
				}

				if (Srno > 0 && (orderField == null || Order > 0))
				{
					//Debug.Log("Add " + Srno);
					if (!container.ContainsKey(Srno))
						container.Add(Srno, data);
					else
						Debug.Log("Same srno - " + Srno);
				}
			}
		}
		catch (System.Exception e)
		{
			Debug.LogError(lastField + ", " + e.Message);
		}

		return container;
	}

	Dictionary<string, T> LoadFromTable<T>(string tableName, string srnoName = "srno", string orderField = null, string queryValue = "") where T : new()
	{
		Dictionary<string, T> container = new Dictionary<string, T>();

		string lastField = "";

		try
		{
			string query = queryValue;

			if (string.IsNullOrEmpty(query))
			{
				query = string.Format("select * from {0}", tableName);
				if (orderField != null && orderField.Length > 0)
					query = string.Format("select * from [{0}] order by [{1}]", tableName, orderField);
			}

			SqliteCommand command = new SqliteCommand(query, _dbConnection);
			SqliteDataReader reader = command.ExecuteReader();

			string Srno = string.Empty;
			int Order = 0;
			while (reader.Read())
			{
				T data = new T();
				foreach (System.Reflection.FieldInfo info in data.GetType().GetFields())
				{
					lastField = string.Format("{0}[{1}]", tableName, info.Name);

					int num = reader.GetOrdinal(info.Name);
					if (num < 0)
						continue;

					if (info.FieldType == typeof(int))
					{
						int value = 0;
						int.TryParse(reader[info.Name].ToString(), out value);
						info.SetValue(data, value);

					}
					else if (info.FieldType == typeof(string))
					{
						info.SetValue(data, reader[info.Name].ToString());
					}
					else if (info.FieldType == typeof(float))
					{
						float value = 0f;
						float.TryParse(reader[info.Name].ToString(), out value);
						info.SetValue(data, value);
					}
					else if (info.FieldType == typeof(bool))
					{
						int value = 0;
						int.TryParse(reader[info.Name].ToString(), out value);
						info.SetValue(data, value == 0 ? false : true);
					}

					if (info.Name.Equals(srnoName))
						Srno = info.GetValue(data).ToString();

					if (orderField != null && orderField.Length > 0 && info.Name.Equals(orderField))
						Order = (int)info.GetValue(data);
				}

				if (string.IsNullOrEmpty(Srno) == false && (orderField == null || Order > 0))
				{
					//Debug.Log("Add " + Srno);
					if (!container.ContainsKey(Srno))
						container.Add(Srno, data);
				}
			}
		}
		catch (System.Exception e)
		{
			Debug.LogError(lastField + ", " + e.Message);
		}

		return container;
	}

	T GetTableData<T>(string query) where T : new()
	{
		T data = new T();

		try
		{
			//string query = string.Format("select * from nich where nich_id ='{0}'", id);
			SqliteCommand command = new SqliteCommand(query, _dbConnection);
			SqliteDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				foreach (System.Reflection.FieldInfo info in data.GetType().GetFields())
				{
					int num = reader.GetOrdinal(info.Name);
					if (num < 0)
						continue;

					if (info.FieldType == typeof(int))
					{
						int value = 0;
						int.TryParse(reader[info.Name].ToString(), out value);
						info.SetValue(data, value);
					}
					else if (info.FieldType == typeof(string))
					{
						info.SetValue(data, reader[info.Name].ToString());
					}
					else if (info.FieldType == typeof(float))
					{
						float value = 0f;
						float.TryParse(reader[info.Name].ToString(), out value);
						info.SetValue(data, value);
					}
					else if (info.FieldType == typeof(bool))
					{
						int value = 0;
						int.TryParse(reader[info.Name].ToString(), out value);
						info.SetValue(data, value == 0 ? false : true);
					}
				}
			}
			reader.Close();
		}
		catch (System.Exception e)
		{
			Debug.LogError(e.Message);
		}

		return data;
	}

	List<T> GetTableDataList<T>(string query) where T : new()
	{
		List<T> container = new List<T>();
		string lastField = "";

		try
		{
			SqliteCommand command = new SqliteCommand(query, _dbConnection);
			SqliteDataReader reader = command.ExecuteReader();

			while (reader.Read())
			{
				T data = new T();
				foreach (System.Reflection.FieldInfo info in data.GetType().GetFields())
				{
					lastField = string.Format("{0}[{1}]", query, info.Name);

					int num = reader.GetOrdinal(info.Name);
					if (num < 0)
						continue;

					if (info.FieldType == typeof(int))
					{
						int value = 0;
						int.TryParse(reader[info.Name].ToString(), out value);
						info.SetValue(data, value);
					}
					else if (info.FieldType == typeof(string))
					{
						info.SetValue(data, reader[info.Name].ToString());
					}
					else if (info.FieldType == typeof(float))
					{
						float value = 0f;
						float.TryParse(reader[info.Name].ToString(), out value);
						info.SetValue(data, value);
					}
					else if (info.FieldType == typeof(bool))
					{
						int value = 0;
						int.TryParse(reader[info.Name].ToString(), out value);
						info.SetValue(data, value == 0 ? false : true);
					}
				}

				container.Add(data);
			}
		}
		catch (System.Exception e)
		{
			Debug.LogError(e.Message + ",[" + lastField + "]");
		}

		return container;
	}
}
