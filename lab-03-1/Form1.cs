namespace laba3_1_oop
{

    public partial class Form1 : Form
    {
        private MyStorage<CCircle> storage = new MyStorage<CCircle>();
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.KeyPreview = true;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            for (storage.first(); !storage.eol(); storage.next())
            {
                storage.getObject().draw(e.Graphics);
            }
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                int mx = e.X;
                int my = e.Y;
                bool ctrlPressed = ModifierKeys.HasFlag(Keys.Control);
                List<CCircle> hitCircles = new List<CCircle>();
                for (storage.first(); !storage.eol(); storage.next())
                    if (storage.getObject().isClicked(mx, my))
                    {
                        hitCircles.Add(storage.getObject());
                    }
                if (hitCircles.Count > 0)
                {

                    if (!ctrlPressed)
                    {
                        for (storage.first(); !storage.eol(); storage.next())
                        {
                            if (hitCircles.Contains(storage.getObject()))
                            {
                                storage.getObject().SetSelected(true);
                            }
                            else
                            {
                                storage.getObject().SetSelected(false);
                            }

                        }

                    }
                    else
                    {
                        foreach (var circle in hitCircles)
                        {
                            circle.ToggleSelected();
                        }
                    }

                }
                else
                {
                    for (storage.first(); !storage.eol(); storage.next())
                    {
                        storage.getObject().SetSelected(false);
                    }
                    storage.add(new CCircle(mx, my));
                }
                this.Invalidate();
            }
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Delete)
            {
                storage.first();
                while (!storage.eol())
                {
                    if (storage.getObject().IsSelected())
                    {
                        storage.removeCurrent();

                    }
                    else
                    {
                        storage.next();
                    }
                }

            }
            this.Invalidate();

        }
    }
}
