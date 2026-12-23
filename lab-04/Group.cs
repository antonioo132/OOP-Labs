using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace laba_oop_4
{
    internal class Group: Figure
    {
        private MyContainer children = new MyContainer();
        public Group() : base(0, 0)
        {


        }
        public override void Draw(Graphics g)
        {
            children.first();
            while (!children.eol())
            {
                Figure figure = children.getObject();
                if (figure != null)
                {
                    figure.Draw(g);
                }
                children.next();
            }
            if (IsSelected)
            {
                Rectangle bounds = GetBounds();
                g.DrawRectangle(Pens.Blue, bounds);
            }


        }
        public override bool Contains(int x, int y)
        {
            children.first();
            while (!children.eol())
            {
                Figure figure = children.getObject();
                if (figure != null && figure.Contains(x, y))
                {
                    return true;
                }
                children.next();
            }
            return false;

        }
        public void Add(Figure figure)
        {
            children.add(figure);
        }
        public override Rectangle GetBounds()
        {
            children.first();

            if (children.eol())
            {
                return Rectangle.Empty;
            }

            Rectangle bounds = children.getObject().GetBounds();

            children.next();

            while (!children.eol())
            {
                Figure figure = children.getObject();

                bounds = Rectangle.Union(bounds, figure.GetBounds());

                children.next();
            }

            return bounds;
        }
        public override void Move(int dx, int dy, Rectangle bounds)
        {
            Rectangle groupBounds = GetBounds();

            // Правая граница
            if (groupBounds.Right + dx > bounds.Right)
            {
                dx = bounds.Right - groupBounds.Right;
            }

            // Левая граница
            if (groupBounds.Left + dx <bounds.Left)
            {
                dx = bounds.Left - groupBounds.Left;
            }


            // Верхняя граница
            if (groupBounds.Top + dy < bounds.Top)
            {
                dy = bounds.Top - groupBounds.Top;
            }

            // Нижняя граница
            if (groupBounds.Bottom + dy > bounds.Bottom)
            {
                dy = bounds.Bottom - groupBounds.Bottom;
            }

            // Перебрать children и переместить каждую фигуру
            children.first();
            while (!children.eol())
            {
                Figure figure = children.getObject();
                if (figure != null)
                {
                    figure.Move(dx, dy, bounds);
                }
                children.next();
            }
        }
        public override void SetColor(Color color)
        {
            children.first();
            while (!children.eol())
            {
                Figure figure = children.getObject();
                if (figure != null)
                {
                    figure.SetColor(color);
                }
                children.next();
            }
        }
        public void Ungroup(MyContainer container)
        {
            children.first();

            while (!children.eol())
            {
                Figure figure = children.getObject();

                if (figure != null)
                {
                    figure.IsSelected = true;
                    container.add(figure);
                }

                children.removeCurrent();
            }
        }
        public override void ClampToBounds(Rectangle bounds)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            Move(0, 0, bounds);
        }
        public override void Scale(double scale, int groupX, int groupY)
        {
            children.first();
            while (!children.eol())
            {
                Figure figure = children.getObject();
                if (figure != null)
                {
                    figure.Scale(scale, groupX, groupY);
                }
                children.next();
            }

        }
        public override void ChangeSize(int dw, int dh, Rectangle bounds)
        {
            Rectangle groupBounds = GetBounds();

            if (groupBounds.Width <= 0)
            {
                return;
            }

            int newWidth = groupBounds.Width + dw;

            if (newWidth < 10)
            {
                return;
            }

            double scale = (double)newWidth / groupBounds.Width;

            if (newWidth > bounds.Width ||
                groupBounds.Height * scale > bounds.Height)
            {
                return;
            }

            Scale(scale, groupBounds.X, groupBounds.Y);

            ClampToBounds(bounds);
        }
        public override string GetName()
        {
            return "Group";
        }
        public override void Save(StreamWriter writer)
        {
            writer.WriteLine(GetName());
            children.Save(writer);
        }
        public override void Load(StreamReader reader, FigureFactory factory)
        {
            children.Load(reader, factory);
        }

    }
}
