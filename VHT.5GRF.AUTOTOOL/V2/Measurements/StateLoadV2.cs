using System;
using System.IO;
using _5GAutoTool.V2.Vsg;

namespace _5GAutoTool.V2.Measurements
{
    internal static class StateLoadV2
    {
        internal static string ConfigFilePath
        {
            get
            {
                return Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "StateConfigV2.ini");
            }
        }

        //====================================
        // GET STATE PATH FROM CONFIG
        //====================================

        internal static string GetStatePath(
            string model,
            string bandwidth,
            string testcase)
        {
            if (!File.Exists(ConfigFilePath))
            {
                throw new FileNotFoundException(
                    "State configuration file not found.",
                    ConfigFilePath);
            }

            string targetSection =
                $"{model.Trim()}_{bandwidth.Trim()}MHz";

            string currentSection = "";
            string statePath = null;

            foreach (string rawLine in
                File.ReadLines(ConfigFilePath))
            {
                string line = rawLine.Trim();

                if (string.IsNullOrWhiteSpace(line) ||
                    line.StartsWith("#") ||
                    line.StartsWith(";"))
                {
                    continue;
                }

                // Read section
                if (line.StartsWith("[") &&
                    line.EndsWith("]"))
                {
                    currentSection = line.Substring(
                        1, line.Length - 2).Trim();

                    continue;
                }

                if (!string.Equals(
                    currentSection,
                    targetSection,
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                // Read key and value
                int index = line.IndexOf('=');

                if (index <= 0)
                    continue;

                string key = line.Substring(
                    0, index).Trim();

                if (!string.Equals(
                    key,
                    testcase,
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (statePath != null)
                {
                    throw new Exception(
                        $"Duplicate state configuration: " +
                        $"[{targetSection}] {testcase}");
                }

                statePath = line.Substring(
                    index + 1).Trim();
            }

            if (string.IsNullOrWhiteSpace(statePath))
            {
                throw new Exception(
                    $"State path not configured: " +
                    $"[{targetSection}] {testcase}");
            }

            return statePath;
        }

        //====================================
        // PREPARE STATE
        //====================================

        internal static void Prepare(
            IVsg driver,
            bool manual,
            string statePath,
            string description,
            Func<string, bool> confirm,
            Action<string> log)
        {
            if (manual)
            {
                log("[V2][STATE] Manual");

                if (!confirm(description))
                    throw new OperationCanceledException();

                log("[V2][STATE] User confirmed.");

                return;
            }

            log("[V2][STATE] Auto");

            if (string.IsNullOrWhiteSpace(statePath))
            {
                throw new InvalidOperationException(
                    "State path is empty.");
            }

            if (driver is RsVsg rs)
            {
                log("[V2][STATE] Recalling: " +
                    statePath);

                rs.RecallState(statePath);

                log("[V2][STATE] Recall completed.");
            }
            else
            {
                throw new NotSupportedException(
                    "Auto state is not supported for " +
                    driver.Model);
            }
        }
    }
}