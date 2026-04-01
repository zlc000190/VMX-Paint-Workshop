using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VMX_Paint_Workshop
{
    internal class Utilities
    {
        public static string savegamesPath = Path.Combine(
Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
"VMX",
"Saved",
"SaveGames");

        public static string savedPath = Path.Combine(
Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
"VMX",
"Saved"
);

        public static string vertexpaintPath = Path.Combine(
Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
"VMX",
"Saved",
"vertexpaint"
);

        public static bool CheckVMXPath()
        {
            return Directory.Exists(savegamesPath);
        }
        public static bool ShowAskMessage(string message)
        {
            System.Windows.Forms.DialogResult result = System.Windows.Forms.MessageBox.Show(
                message,
                "Confirm",
                System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Question
            );

            return result == System.Windows.Forms.DialogResult.Yes;
        }
    }
}
