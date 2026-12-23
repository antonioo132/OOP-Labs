using System;
using System.Collections.Generic;
using System.Text;

namespace laba_oop_3_2
{
    internal class Model1
    {
        public const int Min = 0;
        public const int Max = 100;
        private int A = 0, B = 0, C = 0;
        public System.EventHandler observers;

        private int Clamp(int value)
        {
            if (value < Min) return Min;
            if (value > Max) return Max;
            return value;

        }
        public Model1()
        {

            Load();
        }
        public void SetValueA(int val)
        {

            int oldA = A, oldB = B, oldC = C;
            A = Clamp(val);
            if (A > B) B = A;
            if (B > C) C = B;

            NotifyAndSave();


        }
        public void SetValueB(int val)
        {

            B = Clamp(val);
            if (B > C) B = C;
            if (B < A) B = A;

            NotifyAndSave();



        }
        public void SetValueC(int val)
        {
            C = Clamp(val);

            if (C < B) B = C;
            if (B < A) A = B;
            NotifyAndSave();


        }
        public int GetA() { return A; }
        public int GetB() { return B; }
        public int GetC() { return C; }
        private void NotifyAndSave()
        {
            Save();
            observers.Invoke(this, null);
        }
        private void Save()
        {
            Properties.Settings.Default.ValA = A;
            Properties.Settings.Default.ValB = B;
            Properties.Settings.Default.ValC = C;

            Properties.Settings.Default.Save();
        }
        private void Load()
        {
            A = Properties.Settings.Default.ValA;
            B = Properties.Settings.Default.ValB;
            C = Properties.Settings.Default.ValC;
        }



    }
}
