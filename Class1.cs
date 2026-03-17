using System;

namespace _3._17
{
    public class Test
    {
        public int Mid;
        public int Final;

        public double GetAvg()
        {
            return (Mid + Final) / 2.0;
        }

        public void SetGrade(int m, int f)
        {
            Mid = m;
            Final = f;
        }
    }
}
