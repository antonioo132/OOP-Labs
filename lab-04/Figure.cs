using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.IO;


namespace laba_oop_4
{
    abstract class Figure
    {
        protected int x;
        protected int y;

        public Color Color = Color.Gray;
        public bool IsSelected = false;

        protected int width = 50;
        protected int height = 50;
        public Figure(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        public abstract void Draw(Graphics g);
        public abstract bool Contains(int x, int y);

        public virtual void Move(int dx, int dy, Rectangle bounds)
        {
            x += dx;
            y += dy;
            ClampToBounds(bounds);

        }
        public virtual void ChangeSize(int dw, int dh, Rectangle bounds)
        {

            resizes(width + dw, height + dh, bounds);

        }
        public virtual void resizes(int width, int height, Rectangle bounds)
        {

            if (width < 10)
            {
                width = 10;
            }
            if (height < 10)
            {
                height = 10;
            }
            this.width = width;
            this.height = height;
            ClampToBounds(bounds);

        }
        public virtual void ClampToBounds(Rectangle bounds)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0) { return; }
            if (width > bounds.Width) { width = bounds.Width; }

            if (height > bounds.Height) { height = bounds.Height; }
            if (x < bounds.X) { x = bounds.X; }
            if (y < bounds.Y) { y = bounds.Y; }
            if (x + width > bounds.Right) { x = bounds.Right - width; }
            if (y + height > bounds.Bottom) { y = bounds.Bottom - height; }

        }
        public virtual Rectangle GetBounds()
        {
            return new Rectangle(x, y, width, height);
        }
        public virtual void SetColor(Color color)
        {
            this.Color = color;
        }
        public virtual void Scale(double scale, int groupX, int groupY)
        {
            x = groupX + (int)Math.Round((x - groupX) * scale);
            y = groupY + (int)Math.Round((y - groupY) * scale);

            width = Math.Max(1, (int)Math.Round(width * scale));
            height = Math.Max(1, (int)Math.Round(height * scale));
        }
        public abstract string GetName();
        public virtual void Save(StreamWriter writer)
        {
            writer.WriteLine(GetName());
            writer.WriteLine($"{x} {y} {width} {height} #{Color.ToArgb():X8}");
        }
        public virtual void Load(StreamReader reader, FigureFactory factory)
        {
            string line = reader.ReadLine()
                ?? throw new InvalidDataException("Нет данных фигуры");

            string[] data = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (data.Length != 5)
            {
                throw new InvalidDataException("Неверные данные фигуры");
            }

            x = int.Parse(data[0]);
            y = int.Parse(data[1]);
            width = int.Parse(data[2]);
            height = int.Parse(data[3]);

            Color = Color.FromArgb(Convert.ToInt32(data[4].Substring(1), 16));
        }

    }
    class CCircle : Figure
    {
        public double Radius()
        {

            return width / 2.0;

        }

        public CCircle(int x, int y) : base(x, y)
        {
            height = width;

        }
        public override void Draw(Graphics g)
        {


            SolidBrush brush = new SolidBrush(Color);

            g.FillEllipse(brush, x, y, width, width);
            brush.Dispose();
            if (IsSelected)
            {
                g.DrawEllipse(Pens.Blue, x, y, width, height);
            }


        }
        public override void resizes(int width, int height, Rectangle bounds)
        {


            base.resizes(width, width, bounds);


        }
        public override void ClampToBounds(Rectangle bounds)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            if (width > bounds.Width) { width = bounds.Width; }

            if (width > bounds.Height) { width = bounds.Height; }
            height = width;

            base.ClampToBounds(bounds);

        }

        public override bool Contains(int x, int y)
        {
            double radius = Radius();
            double dx = x - (this.x + radius);
            double dy = y - (this.y + radius);
            return dx * dx + dy * dy <= radius * radius;
        }
        public override string GetName()
        {
            return "Circle";
        }
    }
    class CRectangle : Figure

    {
        public CRectangle(int x, int y) : base(x, y)
        {
            width = 50;
            height = 80;

        }

        public override void Draw(Graphics g)
        {
            SolidBrush brush = new SolidBrush(Color);
            g.FillRectangle(brush, x, y, width, height);
            brush.Dispose();
            if (IsSelected)
            {
                g.DrawRectangle(Pens.Blue, x, y, width, height);
            }

        }
        public override bool Contains(int x, int y)
        {
            if (x >= this.x && x <= this.x + width && y >= this.y && y <= this.y + height)
            {
                return true;
            }
            return false;

        }
        public override string GetName()
        {
            return "Rectangle";
        }



    }
    class CTriangle : Figure
    {
        public CTriangle(int x, int y) : base(x, y)
        {
            width = 60;
            height = 60;
        }

        private Point[] GetPoints()
        {
            return new Point[]
            {
            new Point(x + width / 2, y),
            new Point(x, y + height),
            new Point(x + width, y + height)
            };
        }

        public override void Draw(Graphics g)
        {
            Point[] points = GetPoints();

            using SolidBrush brush = new SolidBrush(Color);

            g.FillPolygon(brush, points);

            if (IsSelected)
            {
                g.DrawPolygon(Pens.Blue, points);
            }
        }

        public override bool Contains(int x, int y)
        {
            using GraphicsPath path = new GraphicsPath();

            path.AddPolygon(GetPoints());

            return path.IsVisible(x, y);
        }

        public override string GetName()
        {
            return "Triangle";
        }
    }
}
    
