using System.Drawing;

namespace AIS6.UI
{
    /// <summary>
    /// Класс темы оформления приложения
    /// </summary>
    public class Theme
    {
        /// <summary>
        /// Название темы
        /// </summary>
        public string Name { get; set; } = "Light";

        /// <summary>
        /// Основной цвет фона формы
        /// </summary>
        public Color FormBackColor { get; set; }

        /// <summary>
        /// Цвет текста формы
        /// </summary>
        public Color FormForeColor { get; set; }

        /// <summary>
        /// Цвет фона панелей и GroupBox
        /// </summary>
        public Color PanelBackColor { get; set; }

        /// <summary>
        /// Цвет фона кнопок
        /// </summary>
        public Color ButtonBackColor { get; set; }

        /// <summary>
        /// Цвет текста кнопок
        /// </summary>
        public Color ButtonForeColor { get; set; }

        /// <summary>
        /// Цвет фона полей ввода
        /// </summary>
        public Color TextBoxBackColor { get; set; }

        /// <summary>
        /// Цвет текста полей ввода
        /// </summary>
        public Color TextBoxForeColor { get; set; }

        /// <summary>
        /// Цвет фона ListBox и RichTextBox
        /// </summary>
        public Color ListBoxBackColor { get; set; }

        /// <summary>
        /// Цвет текста ListBox и RichTextBox
        /// </summary>
        public Color ListBoxForeColor { get; set; }

        /// <summary>
        /// Акцентный цвет для выделений
        /// </summary>
        public Color AccentColor { get; set; }

        /// <summary>
        /// Светлая тема (по умолчанию)
        /// </summary>
        public static Theme Light => new Theme
        {
            Name = "Light",
            FormBackColor = Color.White,
            FormForeColor = Color.Black,
            PanelBackColor = Color.FromArgb(240, 240, 240),
            ButtonBackColor = Color.FromArgb(0, 120, 215),
            ButtonForeColor = Color.White,
            TextBoxBackColor = Color.White,
            TextBoxForeColor = Color.Black,
            ListBoxBackColor = Color.White,
            ListBoxForeColor = Color.Black,
            AccentColor = Color.FromArgb(0, 120, 215)
        };

        /// <summary>
        /// Темная тема
        /// </summary>
        public static Theme Dark => new Theme
        {
            Name = "Dark",
            FormBackColor = Color.FromArgb(45, 45, 48),
            FormForeColor = Color.White,
            PanelBackColor = Color.FromArgb(37, 37, 38),
            ButtonBackColor = Color.FromArgb(62, 62, 64),
            ButtonForeColor = Color.White,
            TextBoxBackColor = Color.FromArgb(30, 30, 30),
            TextBoxForeColor = Color.White,
            ListBoxBackColor = Color.FromArgb(30, 30, 30),
            ListBoxForeColor = Color.White,
            AccentColor = Color.FromArgb(0, 122, 204)
        };

        /// <summary>
        /// Корпоративная тема (деловой стиль)
        /// </summary>
        public static Theme Corporate => new Theme
        {
            Name = "Corporate",
            FormBackColor = Color.FromArgb(230, 240, 250),
            FormForeColor = Color.FromArgb(30, 30, 30),
            PanelBackColor = Color.FromArgb(210, 230, 245),
            ButtonBackColor = Color.FromArgb(41, 128, 185),
            ButtonForeColor = Color.White,
            TextBoxBackColor = Color.White,
            TextBoxForeColor = Color.Black,
            ListBoxBackColor = Color.White,
            ListBoxForeColor = Color.Black,
            AccentColor = Color.FromArgb(52, 152, 219)
        };

        /// <summary>
        /// Яркая тема (теплые цвета)
        /// </summary>
        public static Theme Vibrant => new Theme
        {
            Name = "Vibrant",
            FormBackColor = Color.FromArgb(255, 250, 240),
            FormForeColor = Color.FromArgb(50, 30, 20),
            PanelBackColor = Color.FromArgb(255, 235, 205),
            ButtonBackColor = Color.FromArgb(255, 127, 80),
            ButtonForeColor = Color.White,
            TextBoxBackColor = Color.White,
            TextBoxForeColor = Color.Black,
            ListBoxBackColor = Color.FromArgb(255, 248, 220),
            ListBoxForeColor = Color.Black,
            AccentColor = Color.FromArgb(255, 140, 0)
        };

        /// <summary>
        /// Получить тему по имени
        /// </summary>
        public static Theme GetThemeByName(string name)
        {
            return name switch
            {
                "Light" => Light,
                "Dark" => Dark,
                "Corporate" => Corporate,
                "Vibrant" => Vibrant,
                _ => Light
            };
        }

        /// <summary>
        /// Получить все доступные темы
        /// </summary>
        public static Theme[] GetAllThemes()
        {
            return new[] { Light, Dark, Corporate, Vibrant };
        }
    }
}
