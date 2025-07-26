using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;

public class AirScriptAPI : MonoBehaviour
{
    private const string FILE_ID = "424204065465";
    private const string SCRIPT_ID = "V2-yvWeGPDs1veYP3RFFmuJI";

    public TestConfig testConfigSheet1;
    public TestConfig testConfigSheet2;

    [System.Serializable]
    public class PersonData
    {
        public string age;
        public string name;
    }

    [System.Serializable]
    public class Person
    {
        public int id;
        public string name;
        public int age;
    }

    [System.Serializable]
    public class SheetData
    {
        public Dictionary<string, PersonData> Sheet1;
        public Dictionary<string, PersonData> Sheet2;
    }

    [System.Serializable]
    public class ScriptResultObject
    {
        public SheetData data;
        public string status;
    }

    [System.Serializable]
    public class ApiResponse
    {
        public ResponseData data;
        public string error;
        public string status;
    }

    [System.Serializable]
    public class ResponseData
    {
        public List<LogEntry> logs;
        public ScriptResultObject result; 
    }

    [System.Serializable]
    public class LogEntry
    {
        public string filename;
        public string timestamp;
        public long unix_time;
        public string level;
        public List<string> args;
    }

    private void Start()
    {
        StartCoroutine(ExecuteAirScriptCoroutine());
    }

    private string GetApiUrl()
    {
        return $"https://www.kdocs.cn/api/v3/ide/file/{FILE_ID}/script/{SCRIPT_ID}/sync_task";
    }

    IEnumerator ExecuteAirScriptCoroutine()
    {
        string apiToken = System.Environment.GetEnvironmentVariable("WPS_AIRSCRIPT_TOKEN");
        if (string.IsNullOrWhiteSpace(apiToken))
        {
            Debug.LogWarning("WPS_AIRSCRIPT_TOKEN is not set. Skipping AirScript.");
            yield break;
        }

        string requestData = "{\"Context\":{\"argv\":{}}}";

        UnityWebRequest request = new UnityWebRequest(GetApiUrl(), "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(requestData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("AirScript-Token", apiToken);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            try
            {
                Debug.Log(request.downloadHandler.text);
                ApiResponse response = JsonConvert.DeserializeObject<ApiResponse>(request.downloadHandler.text);

                if (response.status == "finished" && string.IsNullOrEmpty(response.error))
                {
                    // 处理result字段
                    if (response.data.result != null)
                    {
            
                        ScriptResultObject result = response.data.result;

                        if (result.data != null)
                        {
                            if (result.data.Sheet1 != null)
                            {
                                UpdateTestConfig(testConfigSheet1, result.data.Sheet1);

                                Debug.Log("=== Sheet1 Data ===");
                                foreach (var entry in result.data.Sheet1)
                                {
                                    string id = entry.Key;
                                    PersonData person = entry.Value;
                                    Debug.Log($"ID: {id}, Name: {person.name}, Age: {person.age}");
                                }
                            }

                            if (result.data.Sheet2 != null)
                            {
                                UpdateTestConfig(testConfigSheet2, result.data.Sheet2);

                                Debug.Log("=== Sheet2 Data ===");
                                foreach (var entry in result.data.Sheet2)
                                {
                                    string id = entry.Key;
                                    PersonData person = entry.Value;
                                    Debug.Log($"ID: {id}, Name: {person.name}, Age: {person.age}");
                                }
                            }
                        }

                    }
                    else
                    {
                        Debug.LogWarning("未找到结果返回");
                    }
                }
                else
                {
                    Debug.LogError($"API 错误: {response.error}");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"JSON 解析错误: {e.Message}\nResponse: {request.downloadHandler.text}");
            }
        }
        else
        {
            Debug.LogError("响应出错: " + request.error);
        }
    }

    private void UpdateTestConfig(TestConfig config, Dictionary<string, PersonData> sheetData)
    {
        if (config == null)
        {
            Debug.LogError("TestConfig 未分配！");
            return;
        }

        config.dataEntries.Clear(); // 清空旧数据

        foreach (var entry in sheetData)
        {
            if (int.TryParse(entry.Key, out int id)) 
            {
                var newEntry = new TestConfig.TestDataEntry
                {
                    id = id,
                    data = new TestConfig.TestData
                    {
                        age = int.Parse(entry.Value.age), 
                        name = entry.Value.name
                    }
                };
                config.dataEntries.Add(newEntry);
            }
            else
            {
                Debug.LogWarning($"无法解析 ID: {entry.Key}");
            }
        }

        config.OnValidate(); 
    }
}