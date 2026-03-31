using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace modul5_103082400027
{
    class Penjumlahan
    {
        public T JumlahTigaAngka<T>(T a, T b, T c)
        {
            dynamic x = a;
            dynamic y = b;
            dynamic z = c;

            return x + y + z;
        }

        static void Main(string[] args)
        {
            Penjumlahan p = new Penjumlahan();

            int a = 10;
            int b = 30;
            int c = 82;

            var hasil = p.JumlahTigaAngka(a, b, c);

            Console.WriteLine("Hasil: " + hasil);
        }
    }
}
