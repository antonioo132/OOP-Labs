using System;
using System.Collections.Generic;
using System.Text;

namespace laba_oop_4
{
    internal abstract class FigureFactory
    {
        public abstract Figure Create(string name, int x, int y);
    }
}
