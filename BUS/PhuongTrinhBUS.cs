namespace _20233801_nguyenhangiang_lab11.BUS
{
    public class PhuongTrinhBUS
    {
        public string GiaiPTBac1(double a, double b)
        {
            if (a == 0 && b == 0)
                return "Phương trình vô số nghiệm";

            if (a == 0)
                return "Phương trình vô nghiệm";

            double x = -b / a;
            return "x = " + x.ToString("0.##");
        }
    }
}