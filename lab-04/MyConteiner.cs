using System;
using System.Collections.Generic;
using System.Text;

namespace laba_oop_4
{
    internal class MyContainer
    {
        private List<Figure> Items = new List<Figure>();
        private int currentIndex = 0;
        public void add(Figure item)
        {
            Items.Add(item);
        }
        public bool eol()
        {
            return currentIndex >= Items.Count;
        }
        public void first()
        {
            currentIndex = 0;
        }
        public void next()
        {
            if (!eol())
            {
                currentIndex++;
            }
        }
        public Figure getObject()
        {
            if (!eol())
            {
                return Items[currentIndex];
            }
            return default;
        }
        public void removeCurrent()
        {
            if (!eol())
            {
                Items.RemoveAt(currentIndex);
            }
        }
        public int Getcount()
        {
            return Items.Count;
        }
        public void Save(StreamWriter writer)
        {
            writer.WriteLine(Getcount());

            first();

            while (!eol())
            {
                Figure figure = getObject();

                if (figure != null)
                {
                    figure.Save(writer);
                }

                next();
            }
        }
        public void Load(StreamReader reader, FigureFactory factory)
        {
            string line = reader.ReadLine()
                ?? throw new InvalidDataException("Нет количества объектов");

            int count = int.Parse(line);

            if (count < 0)
            {
                throw new InvalidDataException("Неверное количество объектов");
            }

            List<Figure> loaded = new List<Figure>();

            for (int i = 0; i < count; i++)
            {
                string name = reader.ReadLine()
                    ?? throw new InvalidDataException("Нет названия фигуры");

                Figure figure = factory.Create(name, 0, 0);

                figure.Load(reader, factory);

                loaded.Add(figure);
            }

            Items = loaded;
            first();
        }
    }
}
