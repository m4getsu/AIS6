using System.Drawing;
using System.Windows.Forms;

namespace AIS6.UI
{
    /// <summary>
    /// Статический менеджер для управления темами оформления
    /// </summary>
    public static class ThemeManager
    {
        /// <summary>
        /// Применяет тему к контролу и всем его дочерним элементам рекурсивно
        /// </summary>
        /// <param name="control">Корневой контрол (обычно Form)</param>
        /// <param name="theme">Применяемая тема</param>
        public static void ApplyTheme(Control control, Theme theme)
        {
            if (control == null || theme == null)
                return;

            ApplyThemeToControl(control, theme);

            foreach (Control child in control.Controls)
            {
                ApplyTheme(child, theme);
            }
        }

        /// <summary>
        /// Применяет тему к конкретному контролу
        /// </summary>
        private static void ApplyThemeToControl(Control control, Theme theme)
        {
            switch (control)
            {
                case Form form:
                    form.BackColor = theme.FormBackColor;
                    form.ForeColor = theme.FormForeColor;
                    break;

                case GroupBox groupBox:
                    groupBox.BackColor = theme.PanelBackColor;
                    groupBox.ForeColor = theme.FormForeColor;
                    break;

                case Panel panel:
                    panel.BackColor = theme.PanelBackColor;
                    panel.ForeColor = theme.FormForeColor;
                    break;

                case Button button:
                    button.BackColor = theme.ButtonBackColor;
                    button.ForeColor = theme.ButtonForeColor;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 0;
                    break;

                case TextBox textBox:
                    textBox.BackColor = theme.TextBoxBackColor;
                    textBox.ForeColor = theme.TextBoxForeColor;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    break;

                case ListBox listBox:
                    listBox.BackColor = theme.ListBoxBackColor;
                    listBox.ForeColor = theme.ListBoxForeColor;
                    break;

                case RichTextBox richTextBox:
                    richTextBox.BackColor = theme.ListBoxBackColor;
                    richTextBox.ForeColor = theme.ListBoxForeColor;
                    break;

                case ComboBox comboBox:
                    comboBox.BackColor = theme.TextBoxBackColor;
                    comboBox.ForeColor = theme.TextBoxForeColor;
                    comboBox.FlatStyle = FlatStyle.Flat;
                    break;

                case Label label:
                    label.BackColor = Color.Transparent;
                    label.ForeColor = theme.FormForeColor;
                    break;

                case CheckBox checkBox:
                    checkBox.ForeColor = theme.FormForeColor;
                    break;

                case RadioButton radioButton:
                    radioButton.ForeColor = theme.FormForeColor;
                    break;

                case StatusStrip statusStrip:
                    statusStrip.BackColor = theme.PanelBackColor;
                    statusStrip.ForeColor = theme.FormForeColor;
                    break;

                case ToolStrip toolStrip:
                    toolStrip.BackColor = theme.PanelBackColor;
                    toolStrip.ForeColor = theme.FormForeColor;
                    break;

                case ProgressBar progressBar:
                    progressBar.BackColor = theme.PanelBackColor;
                    progressBar.ForeColor = theme.AccentColor;
                    break;
            }
        }

        /// <summary>
        /// Сохраняет выбранную тему в настройках приложения
        /// </summary>
        /// <param name="themeName">Название темы</param>
        public static void SaveTheme(string themeName)
        {
            try
            {
                Properties.Settings.Default.SelectedTheme = themeName;
                Properties.Settings.Default.Save();
            }
            catch
            {
            }
        }

        /// <summary>
        /// Загружает сохраненную тему из настроек
        /// </summary>
        /// <returns>Тема из настроек или Light по умолчанию</returns>
        public static Theme LoadTheme()
        {
            try
            {
                string themeName = Properties.Settings.Default.SelectedTheme;
                if (string.IsNullOrEmpty(themeName))
                    themeName = "Light";

                return Theme.GetThemeByName(themeName);
            }
            catch
            {
                return Theme.Light;
            }
        }
    }
}
