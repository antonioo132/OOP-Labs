using System;
using System.Collections.Generic;
using System.Text;

namespace laba3_1_oop
{
    public class CCircle
    {
        private int x;
        private int y;
        private int radius;
        private bool selected;
        public CCircle(int x,int y,int radius=25)
        {
            this.x = x;
            this.y = y;
            this.radius = radius;
            this.selected = false;
        }
        public bool isClicked(int clickx,int clicky)
        {
            int dx = clickx - x;
            int dy =clicky - y;
            return (dx * dx + dy * dy) <= (radius * radius);


        }
        public void draw(Graphics g)
        {
            int drawx = x - radius;
            int drawy = y - radius;
            int diametr = radius * 2;
            if (selected)
            {
                g.FillEllipse(Brushes.Pink, drawx, drawy, diametr, diametr);
                g.DrawEllipse(Pens.Black, drawx, drawy, diametr, diametr);

            }
            else
            {
                g.FillEllipse(Brushes.LightGray, drawx, drawy, diametr, diametr);
                g.DrawEllipse(Pens.Black, drawx, drawy, diametr, diametr);
            }

        }
        public void SetSelected(bool state) => selected = state;
        public void ToggleSelected() => selected = !selected;
        public bool IsSelected() => selected;


    }
    
}
