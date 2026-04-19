using System.ComponentModel.Design;

namespace Dll
{
    public class Class1
    {
        public static double Skidka(double bookCount, double totalAmaunt)
        {
            double procent = 0;
            if (bookCount >= 10)
            {
                procent = 15;
            }
            else if (bookCount>=5)
            {
                    procent = 10;
            }
            else if(bookCount>=3)
            {
                procent = 5;
            }
            return procent;
        }

        public static double Rashet(double bookCount, double totalAmaunt)
        {
            double procent = Skidka(bookCount, totalAmaunt);
            double skidka = totalAmaunt * procent / 100;
            return skidka;
        }

        public static double Itog(double bookCount, double totalAmaunt)
        {
            double skidka= Rashet(bookCount, totalAmaunt);
            double itog = totalAmaunt - skidka;
            return itog;
        }
    }
}
