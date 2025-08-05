using System.Drawing;

namespace WCA_KosuMesafesiOlcer
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Tursuz Hali
            //Login();
            //Console.WriteLine("Toplam Kosulan Mesafe => {0}", KosulanMesafeyiHesapla
            //(
            //    AdimOlcusuAl(), BirDakikadaAtilanAdimSayisi(), SaatBilgisiniAl(0, 24), DakikaBilgisiniAl()
            //));

            #endregion
           
            Login();
            double toplamMesafe = MesafeOlcerUygulamasi();
            Console.WriteLine("Tüm Tempolarda Toplam Koşulan Mesafe => {0}", toplamMesafe);
        }
        private static double MesafeOlcerUygulamasi()
        {
            double toplamMesafe = 0;
            do
            {
                toplamMesafe += KosulanMesafeyiHesapla
               (
                   AdimOlcusuAl(), BirDakikadaAtilanAdimSayisi(), SaatBilgisiniAl(0, 24), DakikaBilgisiniAl()
               );
            } while (DevamEtmekİstiyormuSor());
            return toplamMesafe;
        }
        static bool DevamEtmekİstiyormuSor()
        {
            Console.WriteLine("Veri Girişi Yapmaya Devam Etmek İstiyor musunuz?(E/H)");
            if (Console.ReadKey().Key==ConsoleKey.E)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private static void Login()

        {

            Console.WriteLine("Günlük Koşu Mesafesi Ölçme Programına Hoşgeldiniz");

            Console.WriteLine("------------------------------------------------------------------------------");

            Console.WriteLine("Program sayesinde sizden aşağıdaki bilgiler istenecektir.");

            Console.WriteLine("1. Ortalama bir adımınızın kaç santimetre olduğunu,");

            Console.WriteLine("2. Bir dakikada kaç adım koştuğunuzu,");

            Console.WriteLine("3. Koşu sürenizi girmeniz gerekmektedir.");

            Console.WriteLine("İstenilen bilgilerin doğru girişi tamamlandığı");

            Console.WriteLine("taktirde koşmuş olduğunuz süre içerisinde ne kadar mesafe katettiğinizi hesaplayabilirsiniz");
            Console.WriteLine("Eğer koşu ritminizi zamanla değitirmek isterseniz veri girişi yapmaya devam edebileceğinizi unutmayınız");

            Console.WriteLine("------------------------------------------------------------------------------");

        }



        /// <summary>
        /// Kullanıcının rakam içeren veri girişleri yapmasını sağlayan metot
        /// </summary>
        /// <param name="sorulacakSoru">Ekranda görünecek mesajı temsil eder</param>
        /// <returns>kullanıcının girdiği deger rakam/sayi ise geriye döndürür</returns>
        public static double VeriOku(string sorulacakSoru)
        {
            try
            {
                Console.WriteLine(sorulacakSoru);
                double sonuc = Convert.ToDouble(Console.ReadLine());
                return sonuc;
            }
            catch (Exception)
            {

                HataVer("Hatalı Giriş Denemesi, Lütfen Tekrar Deneyiniz!");
                return VeriOku(sorulacakSoru);
               
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static double AdimOlcusuAl()
        {
          double adimOlcusu= VeriOku("Ortalama Girdiğiniz Adım Olcusunu Yazınız");
            if (adimOlcusu<10 || adimOlcusu>1000)
            {
                HataVer("Girdiğiniz adım 10cm den büyük 1000cm küçük olmalıdır.");
                return AdimOlcusuAl();
            }
            return adimOlcusu;
        }


        static double BirDakikadaAtilanAdimSayisi()
        {
            return VeriOku("Dakikada Atılan Adım Sayısını Giriniz : ");
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="altLimit"></param>
        /// <param name="ustLimit"></param>
        /// <returns></returns>
        static double SaatBilgisiniAl(int altLimit,int ustLimit)
        {
            double saat = VeriOku("Kaç Saat Koşuyorsunuz Giriniz : ");
            if (saat<altLimit || saat>ustLimit)
            {
                HataVer($"Girdiğiniz Saat Bilgisi {altLimit} - {ustLimit} arasında olmalıdır");
                return SaatBilgisiniAl(altLimit, ustLimit);
            }
            return saat;
        }

        public static double DakikaBilgisiniAl()
        {
            const int altLimit = 0;
            const int ustLimit = 59;
            double saat = VeriOku("Kaç Dakika Kostunuz Giriniz : ");
            if (saat < altLimit || saat > ustLimit)
            {
                HataVer($"Girdiğiniz Dakika Bilgisi {altLimit} - {ustLimit} arasında olmalıdır");
                return BirDakikadaAtilanAdimSayisi();

            }
            return saat;
        }
        public static double KosulanMesafeyiHesapla(double adimOlcusu,double dkas,double kosulanSaat,double kosulanDakika)
        {
            double dakikadaGidilenMesafe = adimOlcusu * dkas;//cm cinsinde
            double toplamDakika = kosulanSaat * 60 + kosulanDakika;
            double toplamMesafe = toplamDakika * dakikadaGidilenMesafe;//cm cinsinden

            return toplamMesafe / 100;//m metre cinsinden mesafe bilgisini döndürdük
        }

       static void HataVer(string hataMesaji)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(hataMesaji);
            Console.ForegroundColor = ConsoleColor.White;
        }

    }
}
