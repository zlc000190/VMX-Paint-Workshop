using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static VMX_Paint_Workshop.Utilities;

namespace VMX_Paint_Workshop.PaintHandler
{
    internal class PaintImporter
    {
        private static string paintPath = vertexpaintPath;

        public static void ImportPaint(string zipPath)
        {
            if (zipPath == string.Empty || zipPath == null)
            {
                MessageBox.Show("Please select a valid path!");
                return;
            }

            bool option = ShowAskMessage("Are you sure you want to import this paint? It will overwrite your current in-game settings and current in-game paint. (It is recommended to save your paint first so you don't lose it.)");

            if (!option)
                return;

            try
            {

                using (ZipArchive archive = ZipFile.OpenRead(zipPath))
                {
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        string filePath = Path.Combine(paintPath, entry.FullName);

                        string directory = Path.GetDirectoryName(filePath);
                        if (!string.IsNullOrEmpty(directory))
                            Directory.CreateDirectory(directory);

                        if (!string.IsNullOrEmpty(entry.Name))
                            entry.ExtractToFile(filePath, true);
                    }
                }

                string saveGameSettingsPath = Path.Combine(savegamesPath, "Settings.sav");

                if (File.Exists(saveGameSettingsPath))
                    File.Delete(saveGameSettingsPath);

                File.Move(Path.Combine(paintPath, "Settings.sav"), saveGameSettingsPath);

                MessageBox.Show("Succesfully imported selected paint!");
            }
            catch (Exception exc) { MessageBox.Show(exc.Message);}
        }
    }
}
