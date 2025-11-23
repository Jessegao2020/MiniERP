using MiniERP.Models;

namespace MiniERP.Views
{
    public partial class UserSettings : UserControl
    {
        private string configFilePath = Path.Combine(Application.StartupPath, "userConfig.json");
        private UserConfig userConfig;

        public UserSettings()
        {
            InitializeComponent();
            // 加载配置文件
            userConfig = UserConfig.LoadConfig(configFilePath);

            userNameTextBox.Text = userConfig.UserName ?? string.Empty;
            userEmailTextBox.Text = userConfig.UserEmail ?? string.Empty;
            userPhoneTextBox.Text = userConfig.UserPhone ?? string.Empty;
            userCodeComboBox.SelectedItem = userConfig.UserCode ?? string.Empty;
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            userConfig.UserName = userNameTextBox.Text;
            userConfig.UserEmail = userEmailTextBox.Text;
            userConfig.UserPhone = userPhoneTextBox.Text;
            userConfig.UserCode = userCodeComboBox.SelectedItem.ToString();
            UserConfig.SaveConfig(userConfig, configFilePath);
            MessageBox.Show("Settings Saved!");
        }
    }
}
