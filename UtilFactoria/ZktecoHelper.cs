using Entidades.Base;
using System;
using System.Collections.Generic;
using System.IO;
using UtilFactoria.Log;
using ZkSoftwareEU;

namespace UtilFactoria
{
    public class ZktecoHelper
    {
        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(ZktecoHelper));

        public static bool CanConnect(BEDevice device)
        {
            CZKEUEMNetClass zkDevice = new CZKEUEMNetClass();

            try
            {
                if (device.CommKey > 0)
                    zkDevice.SetCommPassword(device.CommKey);

                bool isConnected = zkDevice.Connect_Net(device.Ip, device.Port);

                if (isConnected)
                    zkDevice.Disconnect();

                return isConnected;
            }
            catch (Exception ex)
            {
                _logger.Error("Error while connecting: " + ex.Message, ex);
                return false;
            }
        }

        public static List<BEUserInfo> GetUsers(BEDevice device)
        {
            List<BEUserInfo> users = new List<BEUserInfo>();
            CZKEUEMNetClass zkDevice = new CZKEUEMNetClass();

            try
            {
                if (device.CommKey > 0)
                    zkDevice.SetCommPassword(device.CommKey);

                if (!zkDevice.Connect_Net(device.Ip, device.Port))
                {
                    _logger.Error("Cannot connect to the device.");
                    return users;
                }

                string enrollNumber = "";
                string name = "";
                string password = "";
                int privilege = 0;
                bool enabled = false;

                while (zkDevice.SSR_GetAllUserInfo(device.DeviceNumber, ref enrollNumber, ref name, ref password, ref privilege, ref enabled))
                {
                    users.Add(new BEUserInfo
                    {
                        EnrollNumber = enrollNumber,
                        Name = name,
                        Password = password,
                        Privilege = privilege,
                        Enabled = enabled
                    });
                }

                zkDevice.Disconnect();
            }
            catch (Exception ex)
            {
                _logger.Error("Error while retrieving users: " + ex.Message, ex);
            }
            return users;
        }

        public static bool SaveNewLogsToCsv(BEDevice device, string csvPath, ref List<BELogDevice> logs)
        {
            CZKEUEMNetClass zkDevice = new CZKEUEMNetClass();

            try
            {
                if (device.CommKey > 0)
                    zkDevice.SetCommPassword(device.CommKey);

                if (!zkDevice.Connect_Net(device.Ip, device.Port))
                {
                    _logger.Error("Cannot connect to the device.");
                    return false;
                }

                logs = ReadNewLogs(zkDevice, device.DeviceNumber);

                if (logs.Count == 0)
                {
                    _logger.Info("No new logs found.");
                    zkDevice.Disconnect();
                    return true;
                }

                AppendToCsv(csvPath, logs);

                zkDevice.Disconnect();
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error("Error saving logs: " + ex.Message, ex);
            }
            return false;
        }

        private static List<BELogDevice> ReadNewLogs(CZKEUEMNetClass zkDevice, int deviceNumber)
        {
            List<BELogDevice> logs = new List<BELogDevice>();

            if (zkDevice.ReadGeneralLogData(deviceNumber))
            {
                string enrollNumber = "";
                int verifyMode = 0;
                int inOutMode = 0;
                int year = 0;
                int month = 0;
                int day = 0;
                int hour = 0;
                int minute = 0;
                int second = 0;
                int workCode = 0;

                while (zkDevice.SSR_GetGeneralLogData(deviceNumber, ref enrollNumber, ref verifyMode, ref inOutMode, ref year, ref month, ref day, ref hour, ref minute, ref second, ref workCode))
                {
                    DateTime logTime = new DateTime(year, month, day, hour, minute, second);

                    logs.Add(new BELogDevice
                    {
                        EnrollNumber = enrollNumber.ToString(),
                        LogTime = logTime,
                        InOutMode = inOutMode,
                        VerifyMode = verifyMode,
                        WorkCode = workCode
                    });
                }
            }
            logs.Sort((a, b) => a.LogTime.CompareTo(b.LogTime));
            return logs;
        }

        private static void AppendToCsv(string csvPath, List<BELogDevice> logs)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(csvPath));
            using (StreamWriter sw = new StreamWriter(csvPath, true))
            {
                foreach (var log in logs)
                {
                    sw.WriteLine($"{log.EnrollNumber},{log.LogTime:yyyy-MM-dd HH:mm:ss},{log.InOutMode},{log.VerifyMode},{log.WorkCode}");
                }
            }
        }
    }
}
