using System;
using System.Collections.Generic;
using System.Text;

namespace laba_oop_4
{
    internal class EditorFactory : FigureFactory
    {
        public override Figure Create(string name, int x, int y)
        {
            if (name == "Circle")
            {
                return new CCircle(x, y);
            }

            if (name == "Rectangle")
            {
                return new CRectangle(x, y);
            }

            if (name == "Triangle")
            {
                return new CTriangle(x, y);
            }

            if (name == "Group")
            {
                return new Group();
            }

            throw new ArgumentException("Неизвестный тип фигуры");
        }
    }

}
