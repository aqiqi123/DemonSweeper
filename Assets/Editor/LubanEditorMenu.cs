using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class LubanEditorMenu
{
    [MenuItem("Tools/Luban/Generate Configs %&g")]
    public static void GenerateConfigs()
    {
        string projectRoot = Directory.GetParent(Application.dataPath)!.FullName;
        string configsDir = Path.Combine(projectRoot, "Configs");
        string batPath = Path.Combine(configsDir, "gen.bat");

        if (!File.Exists(batPath))
        {
            UnityEngine.Debug.LogError($"未找到导表脚本: {batPath}");
            return;
        }

        var startInfo = new ProcessStartInfo
        {
            FileName = batPath,
            WorkingDirectory = configsDir,
            UseShellExecute = true
        };

        using var process = Process.Start(startInfo);
        process?.WaitForExit();

        AssetDatabase.Refresh();
        UnityEngine.Debug.Log("Luban 导表完成！");
    }
}
