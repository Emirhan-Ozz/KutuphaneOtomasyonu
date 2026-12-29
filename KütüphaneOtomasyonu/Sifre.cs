using System;
using System.Security.Cryptography;

namespace KütüphaneOtomasyonu
{
    // Şifreleri PBKDF2 ile saklar. Biçim: pbkdf2$tekrar$tuz$özet
    public static class Sifre
    {
        private const string Onek = "pbkdf2";
        private const int Tekrar = 100000;

        public static string Hashle(string sifre)
        {
            byte[] tuz = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(tuz);
            }

            return string.Join("$", Onek, Tekrar.ToString(), Convert.ToBase64String(tuz),
                Convert.ToBase64String(Ozet(sifre, tuz, Tekrar)));
        }

        public static bool HashliMi(string kayit)
        {
            return kayit.StartsWith(Onek + "$", StringComparison.Ordinal);
        }

        public static bool Dogrula(string sifre, string kayit)
        {
            // Eski kayıtlarda şifre düz metin duruyor.
            if (!HashliMi(kayit))
            {
                return string.Equals(sifre, kayit, StringComparison.Ordinal);
            }

            string[] parca = kayit.Split('$');
            byte[] beklenen = Convert.FromBase64String(parca[3]);
            byte[] gelen = Ozet(sifre, Convert.FromBase64String(parca[2]), int.Parse(parca[1]));

            int fark = beklenen.Length ^ gelen.Length;
            for (int i = 0; i < beklenen.Length && i < gelen.Length; i++)
            {
                fark |= beklenen[i] ^ gelen[i];
            }
            return fark == 0;
        }

        private static byte[] Ozet(string sifre, byte[] tuz, int tekrar)
        {
            using (var kdf = new Rfc2898DeriveBytes(sifre, tuz, tekrar, HashAlgorithmName.SHA256))
            {
                return kdf.GetBytes(32);
            }
        }
    }
}
