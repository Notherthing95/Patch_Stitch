using System.IO;
using System.Text;
using UnityEngine;

public class LogManager : MonoBehaviour
{

    public static void WriteLog(string eventName, string target)
    {
        // 正式にリリースする際はユーザーフォルダにログを入れる
        // string logPath = Path.Combine(Application.persistentDataPath, "log.csv");
        
        // .exe があるフォルダの中に「Logs」フォルダを作る
        string folder = Path.Combine(Application.dataPath, "..", "PlayLogs");
        Directory.CreateDirectory(folder);   // すでにあれば何もしない
        string logPath = Path.Combine(folder, "playlogs.csv");

        string line = $"{Time.time:F1},{eventName}, {target}\n";

        File.AppendAllText(logPath, line, Encoding.UTF8);
    }

}
