using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ManageMyComputer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // 1. 获取当前选中的行数据（单选场景）
            InstalledProgram selectedProgram = dg.SelectedItem as InstalledProgram;

            // 2. 判空，避免未选中时出现空引用异常
            if (selectedProgram != null)
            {
                // 3. 显示选中数据
                _ = $"选中：版本={selectedProgram.Version}，名称={selectedProgram.Name}，路径={selectedProgram.UninstallString}";
            }
            else
            {
                MessageBox.Show("未选中任何行");
            }

            // 【多选场景】如果设置SelectionMode="Extended"，获取所有选中项
            // var selectedItems = dgStudent.SelectedItems;
            // foreach (var item in selectedItems)
            // {
            //     Student stu = item as Student;
            //     // 处理每个选中项
            // }
        }
    }
}