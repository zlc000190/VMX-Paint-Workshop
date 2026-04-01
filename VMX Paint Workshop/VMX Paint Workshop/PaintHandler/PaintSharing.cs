using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static VMX_Paint_Workshop.MainWindow;
using static VMX_Paint_Workshop.Utilities;

namespace VMX_Paint_Workshop.PaintHandler
{
    internal class PaintSharing
    {

        private static string paintPath = vertexpaintPath;

        private static bool errored = false;
        private static string FindColorVertex()
        {
            string selected = selectedSavePaint;

            string selectedColorPath = string.Empty;

            if (selectedSavePaint == "bmx")
            {
                if (File.Exists(Path.Combine(paintPath, "vertexPaint_color_1.dat")))
                    selectedColorPath = Path.Combine(paintPath, "vertexPaint_color_1.dat");
                else
                {
                    errored = true;
                    MessageBox.Show("Couldnt Find BMX Color!");
                }
            }
            else if (selectedSavePaint == "mtb")
            {
                if (File.Exists(Path.Combine(paintPath, "vertexPaint_color_2.dat")))
                    selectedColorPath = Path.Combine(paintPath, "vertexPaint_color_2.dat");
                else
                {
                    errored = true;
                    MessageBox.Show("Couldnt Find MTB Color!");
                }
            } else if (selectedSavePaint == "sct")
            {
                if (File.Exists(Path.Combine(paintPath, "vertexPaint_color_3.dat")))
                    selectedColorPath = Path.Combine(paintPath, "vertexPaint_color_3.dat");
                else
                {
                    errored = true;
                    MessageBox.Show("Couldnt Find Scooter Color!");
                }
            }

            return selectedColorPath;
        }

        private static string FindRoughnessVertex()
        {
            string selected = selectedSavePaint;

            string selectedColorPath = string.Empty;

            if (selectedSavePaint == "bmx")
            {
                if (File.Exists(Path.Combine(paintPath, "vertexPaint_roughness_1.dat")))
                    selectedColorPath = Path.Combine(paintPath, "vertexPaint_roughness_1.dat");
                else
                {
                    errored = true;
                    MessageBox.Show("Couldnt Find BMX Roughess!");
                }
            }
            else if (selectedSavePaint == "mtb")
            {
                if (File.Exists(Path.Combine(paintPath, "vertexPaint_roughness_2.dat")))
                    selectedColorPath = Path.Combine(paintPath, "vertexPaint_roughness_2.dat");
                else
                {
                    errored = true;
                    MessageBox.Show("Couldnt Find MTB Roughess!");
                }
            }
            else if (selectedSavePaint == "sct")
            {
                if (File.Exists(Path.Combine(paintPath, "vertexPaint_roughness_3.dat")))
                    selectedColorPath = Path.Combine(paintPath, "vertexPaint_roughness_3.dat");
                else
                {
                    errored = true;
                    MessageBox.Show("Couldnt Find Scooter Roughess!");
                }
            }

            return selectedColorPath;
        }

        public static void SavePaint(string paintName, string finished)
        {
            /*
             * 1: bmx
             * 2: mtb
             * 3: scooter
             */

            if (selectedSavePaint == string.Empty)
            {
                MessageBox.Show("Please select the kind of paint you want to save!");
                return;
            }

            try
            {
                string roughness = FindRoughnessVertex();
                string color = FindColorVertex();

                if (!errored)
                {
                    paintName = Path.Combine("Paint", paintName);
                    Directory.CreateDirectory(paintName);

                    string settingsPath = Path.Combine(savegamesPath, "Settings.sav");
                    File.Copy(settingsPath, Path.Combine(paintName, Path.GetFileName(settingsPath)));

                    File.Copy(color, Path.Combine(paintName, Path.GetFileName(color))); // copy color to folder
                    File.Copy(roughness, Path.Combine(paintName, Path.GetFileName(roughness))); // copy roughness to folder

                    string sourceFolder = paintName;
                    string zipPath = paintName + ".zip";

                    using (ZipArchive archive = ZipFile.Open(zipPath, ZipArchiveMode.Create)) // zip everytihng
                    {
                        foreach (string file in Directory.GetFiles(sourceFolder))
                        {
                            string fileName = Path.GetFileName(file);
                            archive.CreateEntryFromFile(file, fileName);
                        }
                    }

                    foreach (string file in Directory.GetFiles(finished)) // i do this cause you cant delete a directory when it has stuff in it
                        File.Delete(file);

                    Directory.Delete(finished);
                }
            } catch (Exception exc) { errored = true; MessageBox.Show($"Error: {exc.Message.ToString()}"); }

            if (!errored)
            {
                MessageBox.Show("Successfully saved paint!");

                try
                {
                    Process.Start("Paint");
                } catch (Exception exc) { MessageBox.Show($"Error: {exc.Message}"); }
            }

            errored = false;
        }
    }
}
