using Microsoft.Win32;
using Microsoft.Xaml.Behaviors.Core;
using System;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace ManageMyComputer
{
    public class MainViewModel
    {
        // 已安装程序列表（支持UI自动刷新）
        public ObservableCollection<InstalledProgram> InstalledPrograms { get; set; }

        // 选中的程序（用于卸载）
        public InstalledProgram? SelectedProgram { get; set; }

        // 加载状态提示
        public string StatusText { get; set; } = "点击下方按钮开始扫描已安装程序";

        // 命令定义
        // 加载程序的命令（绑定按钮点击）
        public ICommand ScanProgramsCommand { get; set; }
        public ICommand ExportToTxtCommand { get; set; }
        //public ICommand ExportToExcelCommand { get; set; }
        public ICommand UninstallProgramCommand { get; set; }

       

        public MainViewModel()
        {
            InstalledPrograms = [];
            // 绑定命令到扫描方法
            ScanProgramsCommand = new ActionCommand(ScanInstalledPrograms);
            ExportToTxtCommand = new ActionCommand(ExportToTxt);
            UninstallProgramCommand = new ActionCommand(UninstallProgram);
        }

        /// <summary>
        /// 核心方法：扫描注册表获取已安装程序
        /// </summary>
        private void ScanInstalledPrograms()
        {
            try
            {
                // 清空原有数据
                InstalledPrograms.Clear();
                StatusText = "正在扫描已安装程序，请稍候...";

                // 定义需要扫描的注册表路径（覆盖32/64位、当前用户/所有用户）
                var registryPaths = new[]
                {
                // 所有用户 - 64位程序
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
                // 所有用户 - 32位程序（64位系统）
                @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall",
                // 当前用户 - 64位程序
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
                // 当前用户 - 32位程序（64位系统）
                @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
            };

                // 遍历注册表路径（本地机器+当前用户）
                foreach (var path in registryPaths)
                {
                    // 扫描本地机器（所有用户）的注册表项
                    ScanRegistryKey(Registry.LocalMachine.OpenSubKey(path));
                    // 扫描当前用户的注册表项
                    ScanRegistryKey(Registry.CurrentUser.OpenSubKey(path));
                }

                // 去重（按程序名称）并排序
                var distinctPrograms = InstalledPrograms
                    .GroupBy(p => p.Name)
                    .Select(g => g.First())
                    .OrderBy(p => p.Name)
                    .ToList();

                InstalledPrograms.Clear();
                foreach (var program in distinctPrograms)
                {
                    InstalledPrograms.Add(program);
                }

                StatusText = $"扫描完成！共找到 {InstalledPrograms.Count} 个已安装程序";
            }
            catch (Exception ex)
            {
                StatusText = $"扫描失败：{ex.Message}";
                MessageBox.Show($"扫描过程中出错：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 扫描单个注册表项，提取程序信息
        /// </summary>
        /// <param name="key">注册表项</param>
        private void ScanRegistryKey(RegistryKey? key)
        {
            if (key == null) return;

            // 遍历所有子项（每个子项对应一个安装程序）
            foreach (var subKeyName in key.GetSubKeyNames())
            {
                using var subKey = key.OpenSubKey(subKeyName);
                if (subKey == null) continue;

                // 提取程序名称（核心字段，无名称则跳过）
                var programName = subKey.GetValue("DisplayName")?.ToString();
                if (string.IsNullOrWhiteSpace(programName)) continue;

                // 构建程序信息对象
                var program = new InstalledProgram
                {
                    Name = programName,
                    Version = subKey.GetValue("DisplayVersion")?.ToString() ?? "未知版本",
                    Publisher = subKey.GetValue("Publisher")?.ToString() ?? "未知发布者",
                    InstallLocation = subKey.GetValue("InstallLocation")?.ToString() ?? "未记录路径",
                    UninstallString = subKey.GetValue("UninstallString")?.ToString() ?? "无",
                    InstallDate = FormatInstallDate(subKey.GetValue("InstallDate")?.ToString())
                };

                InstalledPrograms.Add(program);
            }
        }

        /// <summary>
        /// 格式化安装日期（注册表中安装日期为YYYYMMDD格式）
        /// </summary>
        private static string FormatInstallDate(string? dateStr)
        {
            if (string.IsNullOrWhiteSpace(dateStr) || dateStr.Length != 8)
                return "未知时间";

            if (DateTime.TryParseExact(dateStr, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out var date))
                return date.ToString("yyyy-MM-dd");

            return "未知时间";
        }

        #region 新增：导出到TXT
        private void ExportToTxt()
        {
            if (InstalledPrograms.Count == 0)
            {
                MessageBox.Show("暂无程序数据可导出，请先扫描！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // 保存文件对话框
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "文本文件 (*.txt)|*.txt",
                Title = "导出程序列表到TXT",
                FileName = $"已安装程序列表_{DateTime.Now:yyyyMMddHHmmss}.txt",
                DefaultExt = ".txt"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    // 写入TXT文件
                    using var writer = new StreamWriter(saveFileDialog.FileName, false, System.Text.Encoding.UTF8);
                    // 写入表头
                    writer.WriteLine("程序名称\t版本号\t发布者\t安装路径\t安装时间\t卸载字符串");
                    writer.WriteLine("--------------------------------------------------------------------------------------------------------------------------------------");
                    // 写入数据
                    foreach (var program in InstalledPrograms)
                    {
                        writer.WriteLine($"{program.Name}\t{program.Version}\t{program.Publisher}\t{program.InstallLocation}\t{program.InstallDate}\t{program.UninstallString}");
                    }

                    StatusText = $"TXT导出成功：{saveFileDialog.FileName}";
                    MessageBox.Show($"已成功导出到：{saveFileDialog.FileName}", "导出成功", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    StatusText = $"TXT导出失败：{ex.Message}";
                    MessageBox.Show($"导出失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        #endregion

        #region 新增：卸载指定程序

        // 卸载程序核心逻辑
        private void UninstallProgram()
        {
            if (SelectedProgram == null) return;

            // 确认卸载
            var result = MessageBox.Show(
                $"确定要卸载【{SelectedProgram.Name}】吗？\n此操作将启动程序自带的卸载流程，请谨慎操作！",
                "卸载确认",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                // 解析卸载命令（处理带引号的路径）
                string uninstallCmd = SelectedProgram.UninstallString;
                string exePath = string.Empty;
                string arguments = string.Empty;

                // 拆分命令行（处理msiexec等卸载命令）
                if (uninstallCmd.StartsWith('\\'))
                {
                    // 带引号的可执行文件路径
                    int quoteIndex = uninstallCmd.IndexOf('\\', 1);
                    if (quoteIndex > 0)
                    {
                        exePath = uninstallCmd[1..quoteIndex];
                        arguments = uninstallCmd.Substring(quoteIndex + 1).Trim();
                    }
                }
                else
                {
                    // 无引号，按空格拆分
                    var parts = uninstallCmd.Split([' '], 2);
                    exePath = parts[0];
                    arguments = parts.Length > 1 ? parts[1] : string.Empty;
                }

                // 启动卸载进程
                var processStartInfo = new ProcessStartInfo
                {
                    FileName = uninstallCmd,
                    Verb = "runas", // 以管理员身份运行
                    CreateNoWindow = false,
                    WindowStyle = ProcessWindowStyle.Normal
                    //FileName = exePath,
                    //Arguments = arguments,
                    //Verb = "runas", // 以管理员身份运行
                    //UseShellExecute = true
                };

                Process.Start(processStartInfo);

                StatusText = $"已启动【{SelectedProgram.Name}】的卸载程序，请按提示操作";
                MessageBox.Show("已启动卸载程序，请按照弹出的卸载向导完成操作！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                StatusText = $"卸载程序启动失败：{ex.Message}";
                MessageBox.Show($"启动卸载程序失败：{ex.Message}\n可能原因：无管理员权限/卸载命令无效", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        #endregion
      
    }
}
