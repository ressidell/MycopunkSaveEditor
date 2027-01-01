using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;

#pragma warning disable SYSLIB0011 // BinaryFormatter is obsolete

class Program
{
    static void Main(string[] args)
    {
        //string profileDirPrefix = "/home/testusr";
        string profileDirPrefix = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        // Update this path to your exact profile folder
        string profileDir = Path.Combine(
            profileDirPrefix,
            "Disk/SteamLibrary/steamapps/compatdata/3247750/pfx/drive_c/users/steamuser/AppData/LocalLow/Pigeons at Play/Mycopunk/Profiles"
        );

        string[] saveFiles = Directory.GetFiles(profileDir, "PlayerData.saxon", SearchOption.AllDirectories);
        if (saveFiles.Length == 0)
        {
            Console.WriteLine("Could not find PlayerData.saxon!");
            return;
        }

        string savePath = saveFiles[0];
        var formatter = new BinaryFormatter();
        PlayerData data;

        using (var fs = new FileStream(savePath, FileMode.Open, FileAccess.Read))
        {
            data = (PlayerData)formatter.Deserialize(fs);
        }

        FieldInfo resourcesField = typeof(PlayerData).GetField("resources", BindingFlags.NonPublic | BindingFlags.Instance);
        var resources = (Dictionary<string, int>)resourcesField.GetValue(data);

        // Known standard resource IDs (adds them if not yet discovered in your save)
        string[] knownIds = { "romphus", "beezia", "gussula", "yeuco"};
        //string[] knownIds = { "scrip"};
        foreach (string id in knownIds)
        {
            if (!resources.ContainsKey(id))
            {
                resources[id] = 0;
            }
        }

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Mycopunk Resource Editor ===");
            Console.WriteLine($"Save: {savePath}\n");

            var keys = new List<string>(resources.Keys);
            for (int i = 0; i < keys.Count; i++)
            {
                Console.WriteLine($"  [{i + 1}] {keys[i],-12} : {resources[keys[i]]}");
            }

            Console.WriteLine("\n  [A] Set ALL resources to a specific amount");
            Console.WriteLine("  [S] Save changes and exit");
            Console.WriteLine("  [Q] Quit without saving");
            Console.Write("\nSelect an option: ");

            string choice = Console.ReadLine()?.Trim().ToLower();

            if (choice == "q")
            {
                Console.WriteLine("Exited without saving.");
                return;
            }

            if (choice == "s")
            {
                string backupPath = savePath + $".bak_{DateTime.Now:yyyyMMdd_HHmmss}";
                File.Copy(savePath, backupPath, overwrite: true);
                Console.WriteLine($"Backup created: {backupPath}");

                using (var fs = new FileStream(savePath, FileMode.Create, FileAccess.Write))
                {
                    formatter.Serialize(fs, data);
                }

                Console.WriteLine("Saved successfully!");
                return;
            }

            if (choice == "a")
            {
                Console.Write("Enter new amount for ALL resources: ");
                if (int.TryParse(Console.ReadLine(), out int allVal) && allVal >= 0)
                {
                    foreach (string key in keys)
                        resources[key] = allVal;
                }
                continue;
            }

            if (int.TryParse(choice, out int index) && index >= 1 && index <= keys.Count)
            {
                string selectedKey = keys[index - 1];
                Console.Write($"Enter new amount for '{selectedKey}' (current: {resources[selectedKey]}): ");
                if (int.TryParse(Console.ReadLine(), out int newVal) && newVal >= 0)
                {
                    resources[selectedKey] = newVal;
                }
            }
        }
    }
}