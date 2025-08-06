using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

public static class TimezoneSetter
{
    public static void SetTimezoneForActiveUser()
    {
        try
        {
            // Run 'quser' and get output
            var psi = new ProcessStartInfo("quser")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var process = Process.Start(psi);

            if (process == null)
            {
                File.AppendAllText(@"D:\Misc\AppsNeeded\Scripts\timezone_debug.log", $"{DateTime.Now}: ERROR - Failed to start 'quser' process\n");
                return;
            }

            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            // Find the line with '>' marker (active session)
            string? sessionLine = null;
            foreach (var line in output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (line.Contains(">"))
                {
                    sessionLine = line;
                    break;
                }
            }

            if (!string.IsNullOrEmpty(sessionLine))
            {
                // Use regex to extract the username (first word)
                var match = Regex.Match(sessionLine, @"^\s*>?\s*(\S+)");
                if (match.Success)
                {
                    var loggedInUser = match.Groups[1].Value.ToLower();

                    // Log for debugging
                    File.AppendAllText(@"D:\Misc\AppsNeeded\Scripts\timezone_debug.log", $"{DateTime.Now}: Detected user '{loggedInUser}'\n");

                    string timezone = (loggedInUser == "eclincher") ? "Pacific Standard Time" : "Singapore Standard Time";

                    // Set the timezone
                    using var tzProcess = Process.Start(new ProcessStartInfo("tzutil", $"/s \"{timezone}\"")
                    {
                        CreateNoWindow = true,
                        UseShellExecute = false
                    });
                    if (tzProcess == null)
                    {
                        File.AppendAllText(@"D:\Misc\AppsNeeded\Scripts\timezone_debug.log", $"{DateTime.Now}: ERROR - Failed to start 'tzutil' process\n");
                    }
                }
                else
                {
                    File.AppendAllText(@"D:\Misc\AppsNeeded\Scripts\timezone_debug.log", $"{DateTime.Now}: Failed to parse user from session line: {sessionLine}\n");
                }
            }
            else
            {
                File.AppendAllText(@"D:\Misc\AppsNeeded\Scripts\timezone_debug.log", $"{DateTime.Now}: Failed to detect active session line from quser output: {output}\n");
            }
        }
        catch (Exception ex)
        {
            File.AppendAllText(@"D:\Misc\AppsNeeded\Scripts\timezone_debug.log", $"{DateTime.Now}: ERROR - {ex.Message}\n");
        }
    }
}
