using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace StorageSpace
{
    public class JsonStorage
    {
        private readonly string _folder;

        public string Folder
        {
            get { return _folder; }
        }

        public JsonStorage(string folder)
        {
            _folder = folder;
        }

        public bool TryLoad<T>(string fileName, out List<T> items, out string errMsg)
        {
            items = new List<T>();
            errMsg = "";
            string path = Path.Combine(_folder, fileName);
            if (!File.Exists(path))
                return true;
            try
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                List<T> loaded = JsonConvert.DeserializeObject<List<T>>(json, new StringEnumConverter());
                if (loaded != null)
                    items = loaded;
            }
            catch (JsonException)
            {
                items = new List<T>();
                errMsg = "Файл " + fileName + " повреждён (неверный формат JSON)";
                return false;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                items = new List<T>();
                errMsg = "Не удалось прочитать файл " + fileName + ": " + ex.Message;
                return false;
            }
            return true;
        }

        public bool TrySave<T>(string fileName, List<T> items, out string errMsg)
        {
            errMsg = "";
            string path = Path.Combine(_folder, fileName);
            string tempPath = path + ".tmp";
            try
            {
                Directory.CreateDirectory(_folder);
                string json = JsonConvert.SerializeObject(items, Formatting.Indented, new StringEnumConverter());
                File.WriteAllText(tempPath, json, new UTF8Encoding(false));
                File.Copy(tempPath, path, true);
                File.Delete(tempPath);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                errMsg = "Не удалось сохранить файл " + fileName + ": " + ex.Message;
                return false;
            }
            return true;
        }
    }
}
