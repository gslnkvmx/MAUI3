using System.Reflection;
using System.Text;

namespace Lab3_5_MAUI
{
    public class NamedColor
    {
        public string Name { private set; get; } = string.Empty;
        public string FriendlyName { private set; get; } = string.Empty;
        public Color Color { private set; get; } = Colors.Transparent;
        // Отображать цветовые поля в качестве свойств
        public float Red => Color.Red;
        public float Green => Color.Green;
        public float Blue => Color.Blue;
        public static IEnumerable<NamedColor> All { private set; get; }
        // Статические члены класса
        static NamedColor()
        {
            List<NamedColor> all = new List<NamedColor>();
            StringBuilder stringBuilder = new StringBuilder();
            // Перебор общедоступных статических полей класса Colors
            foreach (FieldInfo fieldInfo in typeof(Colors).GetRuntimeFields())
            {
                if (fieldInfo.IsPublic &&
                    fieldInfo.IsStatic &&
                    fieldInfo.FieldType == typeof(Color))
                {
                    // Преобразование имени цвета в понятное для пользователя
                    string name = fieldInfo.Name;
                    stringBuilder.Clear();
                    int index = 0;
                    foreach (char ch in name)
                    {
                        if (index != 0 && Char.IsUpper(ch))
                        {
                            stringBuilder.Append(' ');
                        }
                        stringBuilder.Append(ch);
                        index++;
                    }
                    // Создание объекта NamedColor
                    NamedColor namedColor = new NamedColor
                    {
                        Name = name,
                        FriendlyName = stringBuilder.ToString(),
                        Color = (Color)fieldInfo.GetValue(null)!
                    };
                    // Добавление в коллекцию
                    all.Add(namedColor);
                }
            }
            all.TrimExcess();
            All = all;
        }
    }
}
