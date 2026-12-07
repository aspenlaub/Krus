using System;
using System.IO;
using Aspenlaub.Net.GitHub.CSharp.Krus.Interfaces;
using Aspenlaub.Net.GitHub.CSharp.Pegh.Entities;
using Aspenlaub.Net.GitHub.CSharp.Pegh.Extensions;
using Aspenlaub.Net.GitHub.CSharp.Pegh.Helpers;
using Aspenlaub.Net.GitHub.CSharp.Pegh.Interfaces;

namespace Aspenlaub.Net.GitHub.CSharp.Krus.Components;

public class BugChaser : IBugChaser {
    public void MakeChaseLogEntry(string s) {
        bool entryMade = false;
        Wait.Until(() => {
            try {
                TryMakeChaseLogEntry(s);
                entryMade = true;
                return true;
            } catch {
                return false;
            }
        }, TimeSpan.FromMinutes(1));

        if (entryMade) {
            return;
        }

        throw new Exception("Could not make chase log entry: " + s);
    }


    private void TryMakeChaseLogEntry(string s) {
        IFolder logFolder = new Folder(Path.GetTempPath()).SubFolder("AspenlaubLogs").SubFolder("Bug Chase Log");
        logFolder.CreateIfNecessary();
        string logFileName = logFolder.FullName + @"\ChaseLog.txt";
        if (File.Exists(logFileName)) {
            File.AppendAllText(logFileName, "\r\n" + s);
        } else {
            File.WriteAllText(logFileName, s);
        }
    }
}
