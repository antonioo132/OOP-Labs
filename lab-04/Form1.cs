using System.Diagnostics.Eventing.Reader;
using System.Drawing.Drawing2D;
using System.Text;
using System.IO;


namespace laba_oop_4
{
    public partial class Form1 : Form
    {
        private readonly MyContainer figures = new MyContainer();
        private readonly FigureFactory factory = new EditorFactory();

        public Form1()
        {

            InitializeComponent();
            comboBoxFigure.SelectedIndex = 0;
            KeyPreview = true;
            MinimumSize = new Size(400, 300);

        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            figures.first();

            while (!figures.eol())
            {
                Figure figure = figures.getObject();
                if (figure != null)
                {
                    figure.Draw(e.Graphics);
                }
                figures.next();
            }
        }

        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            bool ctrlPressed = (ModifierKeys & Keys.Control) == Keys.Control;

            if (e.Button == MouseButtons.Left)
            {
                bool found = false;
                figures.first();
                while (!figures.eol())
                {
                    Figure figura = figures.getObject();
                    if (figura != null)
                    {
                        if (figura.Contains(e.X, e.Y))
                        {
                            if (ctrlPressed)
                            {
                                figura.IsSelected = !figura.IsSelected;
                            }
                            else
                            {
                                figura.IsSelected = true;

                            }


                            found = true;
                        }
                        else
                        {
                            if (!ctrlPressed)
                            {
                                figura.IsSelected = false;

                            }

                        }

                    }

                    figures.next();
                }
                if (!found)
                {
                    Figure figure = null;

                    if (comboBoxFigure.SelectedIndex == 0)
                    {
                        figure = new CCircle(e.X, e.Y);


                    }
                    if (comboBoxFigure.SelectedIndex == 1)
                    {
                        figure = new CRectangle(e.X, e.Y);

                    }
                    else if (comboBoxFigure.SelectedIndex == 2)
                    {
                        figure = new CTriangle(e.X, e.Y);
                    }
                    if (figure != null)
                    {
                        figure.ClampToBounds(panel2.ClientRectangle);
                        figures.add(figure);
                    }

                }
                panel2.Invalidate();
            }

        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            int dx = 0;
            int dy = 0;
            if (e.KeyCode == Keys.Left)
            {
                dx = -5;
            }
            else if (e.KeyCode == Keys.Right)
            {
                dx = 5;
            }
            else if (e.KeyCode == Keys.Up)
            {
                dy = -5;
            }
            else if (e.KeyCode == Keys.Down)
            {
                dy = 5;
            }
            else if (e.KeyCode == Keys.Delete)
            {
                Delete();
                return;
            }
            else if (e.KeyCode == Keys.Add || e.KeyCode == Keys.Oemplus)
            {
                ResizeSelected(5);
                return;
            }
            else if (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus)
            {
                ResizeSelected(-5);
                return;
            }
            else if (e.Control && e.KeyCode == Keys.G)
            {
                GroupSelected();
                return;
            }
            else if (e.Control && e.KeyCode == Keys.U)
            {
                UngroupSelected();
                return;
            }
            else if (e.Control && e.KeyCode == Keys.S)
            {
                SaveFile();
                return;
            }
            else if (e.Control && e.KeyCode == Keys.O)
            {
                LoadFile();
                return;
            }
            else
            {
                return;
            }




            figures.first();
            while (!figures.eol())
            {
                Figure figura = figures.getObject();

                if (figura != null && figura.IsSelected)
                {
                    figura.Move(dx, dy, panel2.ClientRectangle);
                }
                figures.next();
            }
            panel2.Invalidate();

        }
        private void Delete()
        {
            figures.first();
            while (!figures.eol())
            {
                Figure figura = figures.getObject();

                if (figura != null && figura.IsSelected)
                {

                    figures.removeCurrent();

                }
                else
                {
                    figures.next();
                }
            }

            panel2.Invalidate();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            
            using ColorDialog dialog = new ColorDialog();

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                figures.first();
                while (!figures.eol())
                {
                    Figure figura = figures.getObject();
                    if (figura != null && figura.IsSelected)
                    {
                        figura.SetColor(dialog.Color);
                    }
                    figures.next();
                }
                panel2.Invalidate();

            }
           
        }
        private void ResizeSelected(int delta)
        {
            figures.first();
            while (!figures.eol())
            {
                Figure figura = figures.getObject();
                if (figura != null && figura.IsSelected)
                {
                    figura.ChangeSize(delta, delta, panel2.ClientRectangle);
                }
                figures.next();
            }
            panel2.Invalidate();


        }
        private void panel2_Resize(object sender, EventArgs e)
        {
            figures.first();
            while (!figures.eol())
            {
                Figure figura = figures.getObject();
                if (figura != null)
                {
                    figura.ClampToBounds(panel2.ClientRectangle);

                }
                figures.next();
            }
            panel2.Invalidate();
        }
        private int CountSelected()
        {
            int count = 0;

            figures.first();
            while (!figures.eol())
            {
                Figure figura = figures.getObject();
                if (figura != null && figura.IsSelected)
                {
                    count++;
                }
                figures.next();
            }

            return count;
        }
        private void GroupSelected()
        {
            if (CountSelected() < 2)
            {
                return;
            }
            Group group = new Group();
            figures.first();
            while (!figures.eol())
            {
                Figure figure = figures.getObject();
                if (figure != null && figure.IsSelected)
                {
                    figure.IsSelected = false;
                    group.Add(figure);
                    figures.removeCurrent();

                }
                else
                {
                    figures.next();
                }


            }
            group.IsSelected = true;
            figures.add(group);
            panel2.Invalidate();


              
        }
        private void UngroupSelected()
        {
            int count = figures.Getcount();

            figures.first();

            for (int i = 0; i < count; i++)
            {
                Figure figure = figures.getObject();

                Group group = figure as Group;

                if (group != null && group.IsSelected)
                {
                    group.Ungroup(figures);
                    figures.removeCurrent();
                }
                else
                {
                    figures.next();
                }
            }

            panel2.Invalidate();
        }
        private void SaveFile()
        {
            using SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "Текстовые файлы (*.txt)|*.txt";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                using StreamWriter writer = new StreamWriter(dialog.FileName);

                figures.Save(writer);
            }
        }
        private void LoadFile()
        {
            using OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "Текстовые файлы (*.txt)|*.txt";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using StreamReader reader =
                        new StreamReader(dialog.FileName);

                    figures.Load(reader, factory);

                    figures.first();

                    while (!figures.eol())
                    {
                        Figure figure = figures.getObject();

                        if (figure != null)
                        {
                            figure.ClampToBounds(panel2.ClientRectangle);
                        }

                        figures.next();
                    }

                    panel2.Invalidate();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки: " + ex.Message);
                }
            }
        }


    }
}

      