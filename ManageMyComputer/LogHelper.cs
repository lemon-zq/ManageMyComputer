using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ManageMyComputer
{
    internal class LogHelper
    {
        /// <summary>
        /// 日志记录方法
        /// </summary>
        /// <param name="patientName">日志文件名称 用患者姓名+患者id</param>
        /// <param name="txt">日志内容</param>
        public static void WriteLog(string patientName, string txt)
        {
            object lockerForLog = new object();
            //创建日志
            var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Log");
            if (!Directory.Exists(logPath))
            {
                Directory.CreateDirectory(logPath);
            }
            var logPath2 = Path.Combine(logPath, DateTime.Now.ToString("yyyyMMdd"));
            if (!Directory.Exists(logPath2))
            {
                Directory.CreateDirectory(logPath2);

            }
            var logPath3 = Path.Combine(logPath2, patientName);
            if (!Directory.Exists(logPath3))
            {
                Directory.CreateDirectory(logPath3);
            }
            try
            {
                lock (lockerForLog)
                {
                    FileStream fs = new FileStream(Path.Combine(logPath3, patientName + DateTime.Now.ToString("yyyy-MM-dd") + ".log"), FileMode.OpenOrCreate);
                    StreamWriter streamwriter = new StreamWriter(fs);
                    streamwriter.BaseStream.Seek(0, SeekOrigin.End);
                    streamwriter.WriteLine("【日志时间】：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    streamwriter.WriteLine("【日志信息】：" + txt);
                    streamwriter.WriteLine("");
                    streamwriter.Flush();
                    streamwriter.Close();
                    fs.Close();
                }
            }
            catch { }
        }
    }
}
