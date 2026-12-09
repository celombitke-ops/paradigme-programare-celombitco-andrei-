using System;

namespace ComplexNumbers
{
    public class NumarComplex
    {
        private double re; // partea reală
        private double im; // partea imaginară

        public NumarComplex(double real, double imaginar)
        {
            this.re = real;
            this.im = imaginar;
        }

        // Calcularea modulului |z| = sqrt(a^2 + b^2)
        public double Modul()
        {
            return Math.Sqrt(re * re + im * im);
        }

        // Returnează conjugatul z = a - bi
        public NumarComplex Conjugat()
        {
            return new NumarComplex(this.re, -this.im);
        }

        // Metodă pentru adunare: (a + bi) + (c + di) = (a + c) + (b + d)i
        public NumarComplex Aduna(NumarComplex alt)
        {
            return new NumarComplex(this.re + alt.re, this.im + alt.im);
        }

        // Metodă pentru înmulțire: (a + bi)(c + di) = (ac - bd) + (ad + bc)i
        public NumarComplex Inmulteste(NumarComplex alt)
        {
            double realPart = (this.re * alt.re) - (this.im * alt.im);
            double imagPart = (this.re * alt.im) + (this.im * alt.re);
            return new NumarComplex(realPart, imagPart);
        }

        // Suprascrierea operatorului + (Opțional, dar recomandat de cerință)
        public static NumarComplex operator +(NumarComplex x, NumarComplex y)
        {
            return x.Aduna(y);
        }

        // Suprascrierea operatorului * (Opțional, dar recomandat de cerință)
        public static NumarComplex operator *(NumarComplex x, NumarComplex y)
        {
            return x.Inmulteste(y);
        }

        // Reprezentare: Metodă de afișare într-un format lizibil
        public override string ToString()
        {
            // Dacă partea imaginară este negativă, semnul '-' este inclus automat în valoarea lui b
            if (im < 0)
                return $"{re} - {Math.Abs(im)}i";
            else
                return $"{re} + {im}i";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Creare instanțe
            NumarComplex z1 = new NumarComplex(3, 4);
            NumarComplex z2 = new NumarComplex(1, -2);

            Console.WriteLine($"z1 = {z1}");
            Console.WriteLine($"z2 = {z2}");
            Console.WriteLine("-------------------------------------------------");

            // Testare Modul
            Console.WriteLine($"Modulul lui z1: |z1| = {z1.Modul():F2}"); // Ar trebui să fie 5

            // Testare Conjugat
            NumarComplex conjZ1 = z1.Conjugat();
            Console.WriteLine($"Conjugatul lui z1: {conjZ1}");

            // Testare Adunare (Metodă)
            NumarComplex suma = z1.Aduna(z2);
            Console.WriteLine($"Suma (metodă): z1 + z2 = {suma}");

            // Testare Adunare (Operator supraîncărcat)
            NumarComplex sumaOp = z1 + z2;
            Console.WriteLine($"Suma (operator): z1 + z2 = {sumaOp}");

            // Testare Înmulțire (Metodă)
            NumarComplex produs = z1.Inmulteste(z2);
            Console.WriteLine($"Produsul (metodă): z1 * z2 = {produs}");

            // Testare Înmulțire (Operator supraîncărcat)
            NumarComplex produsOp = z1 * z2;
            Console.WriteLine($"Produsul (operator): z1 * z2 = {produsOp}");
        }
    }
}