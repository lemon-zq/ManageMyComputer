using System;
using System.Collections.Generic;
using System.Text;

namespace ManageMyComputer
{
    // 存储单个已安装程序的信息
    public class InstalledProgram
    {
        /// <summary>
        /// 程序名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 版本号
        /// </summary>
        public string Version { get; set; } = string.Empty;

        /// <summary>
        /// 发布者
        /// </summary>
        public string Publisher { get; set; } = string.Empty;

        /// <summary>
        /// 安装路径
        /// </summary>
        public string InstallLocation { get; set; } = string.Empty;

        /// <summary>
        /// 卸载字符串
        /// </summary>
        public string UninstallString { get; set; } = string.Empty;

        /// <summary>
        /// 安装时间（部分程序无此信息）
        /// </summary>
        public string InstallDate { get; set; } = string.Empty;
    }
}
