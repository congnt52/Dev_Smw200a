using System;
using System.IO;
using _5GAutoTool.V2.Vsg;
using System.Globalization;
using System.Collections.Generic;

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

        private static string GetValue(
     string model,
     string bandwidth,
     string key)
        {
            if (!File.Exists(ConfigFilePath))
            {
                throw new FileNotFoundException(
                    "State configuration file not found: " +
                    ConfigFilePath);
            }

            string targetSection =
                $"{model.Trim()}_{bandwidth.Trim()}MHz";

            string currentSection = "";
            string result = null;

            foreach (string rawLine in File.ReadLines(ConfigFilePath))
            {
                string line = rawLine.Trim();

                if (string.IsNullOrWhiteSpace(line) ||
                    line.StartsWith("#") ||
                    line.StartsWith(";"))
                {
                    continue;
                }

                if (line.StartsWith("[") && line.EndsWith("]"))
                {
                    currentSection =
                        line.Substring(1, line.Length - 2).Trim();

                    continue;
                }

                if (!string.Equals(
                    currentSection,
                    targetSection,
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                int index = line.IndexOf('=');

                if (index <= 0)
                    continue;

                string currentKey = line.Substring(0, index).Trim();

                if (!string.Equals(
                    currentKey,
                    key,
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (result != null)
                {
                    throw new InvalidOperationException(
                        $"Duplicate configuration: [{targetSection}] {key}");
                }

                result = line.Substring(index + 1).Trim();
            }

            if (string.IsNullOrWhiteSpace(result))
            {
                throw new InvalidOperationException(
                    $"Missing configuration: [{targetSection}] {key}");
            }

            return result;
        }

        internal static string GetStatePath(
    string model,
    string bandwidth,
    string testcase)
        {
            return GetValue(model, bandwidth, testcase);
        }

        internal static bool GetAutoSetPower(
    string model,
    string bandwidth,
    string testcase)
        {
            string value = GetValue(
                model,
                bandwidth,
                testcase + "_SetPower");

            if (!bool.TryParse(value, out bool result))
            {
                throw new InvalidOperationException(
                    $"Invalid SetPower configuration: {testcase}");
            }

            return result;
        }

        internal static double GetMaxPower(
    string model,
    string bandwidth,
    string testcase)
        {
            string value = GetValue(
                model,
                bandwidth,
                testcase + "_MaxPower");

            if (!double.TryParse(
                value,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double result) ||
                double.IsNaN(result) ||
                double.IsInfinity(result))
            {
                throw new InvalidOperationException(
                    $"Invalid MaxPower configuration: {testcase}");
            }

            return result;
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