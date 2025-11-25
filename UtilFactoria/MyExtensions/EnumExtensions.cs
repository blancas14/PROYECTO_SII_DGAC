using System;
using System.ComponentModel;
using System.Reflection;

namespace UtilFactoria.MyExtensions
{
    public static class EnumExtensions
    {
        public static string GetDisplayName(this Enum enumValue)
        {
            FieldInfo field = enumValue.GetType().GetField(enumValue.ToString());

            if (field != null)
            {
                DescriptionAttribute[] attributes = (DescriptionAttribute[])field.GetCustomAttributes(typeof(DescriptionAttribute), false);

                if (attributes != null && attributes.Length > 0)
                {
                    return attributes[0].Description;
                }
            }
            return enumValue.ToString();
        }

        public static string GetDisplayColor(this Enum enumValue)
        {
            FieldInfo field = enumValue.GetType().GetField(enumValue.ToString());

            if (field != null)
            {
                ColorAttribute[] attributes = (ColorAttribute[])field.GetCustomAttributes(typeof(ColorAttribute), false);

                if (attributes != null && attributes.Length > 0)
                {
                    return attributes[0].Color;
                }
            }
            return "#FFFFFF";
        }
    }
}
