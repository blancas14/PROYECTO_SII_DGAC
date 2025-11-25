using System;

namespace UtilFactoria
{
    public class ColorAttribute : Attribute
    {
        public string Color;

        public ColorAttribute(string color)
        {
            Color = color;
        }
    }
}
