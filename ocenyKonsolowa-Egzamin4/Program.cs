using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ocenyKonsolowa_Egzamin4
{


    internal class Program
    {

        /*
         Klasa: ocena
        opis: Program konsolowy do wprowadzania ocen dwóch uczniów, obliczania sumy ich ocen,
        znajdowania największego wspólnego dzielnika (NWD) sum ocen oraz wyświetlania posortowanych ocen.
        pola: - brak
        autor: Miłosz  Todys
         */


        public class Oceny
        {

            /*
             Nazwa Funkcji: Program
            Opis: Główna funkcja programu, która obsługuje wprowadzanie ocen, obliczanie sum,
            znajdowanie NWD oraz wyświetlanie wyników.
            Parametry wejściowe: brak
            Parametry wyjściowe: brak
            Autor: Miłosz Todys
             */


            public void Program()
            {
                int[] oceny1 = new int[1000];
                int[] oceny2 = new int[1000];

                Console.WriteLine("Podaj imie ucznia nr1:");
                var uczen1 = Console.ReadLine();

                Console.WriteLine("Wpisuj oceny ucznia (1-6). Wpisz 0, aby zakończyć dodawanie.");
                for (int i = 0; i < 1000; i++)
                {
                    Console.WriteLine("Ocena:");
                    var ocena = Convert.ToInt32(Console.ReadLine());
                    if (ocena != 0)
                    {
                        oceny1[i] = ocena;
                    }
                    else break;

                }
                Console.WriteLine("Podaj imie ucznia nr2:");
                var uczen2 = Console.ReadLine();
                Console.WriteLine("Wpisuj oceny ucznia (1-6). Wpisz 0, aby zakończyć dodawanie.");
                for (int j = 0; j < 1000; j++)
                {
                    Console.WriteLine("Ocena:");
                    var ocena2 = Convert.ToInt32(Console.ReadLine());
                    if (ocena2 != 0)
                    {
                        oceny2[j] = ocena2;
                    }
                    else break;
                }

                var suma1 = 0;
                var suma2 = 0;

                for (int i = 0; i < oceny1.Length; i++)
                {
                    suma1 += oceny1[i];

                }
                for (int j = 0; j < oceny2.Length; j++)
                {
                    suma2 += oceny2[j];
                }
                Console.WriteLine($"Suma ocen ucznia {uczen1} wynosi: {suma1}");
                Console.WriteLine($"Suma ocen ucznia {uczen2} wynosi: {suma2}");


                var nwd = 0;
                for (int i = 1; i <= suma1 && i <= suma2; i++)
                {
                    if (suma1 % i == 0 && suma2 % i == 0)
                    {
                        nwd = i;
                    }
                }
                Console.WriteLine($"Największy wspólny dzielnik sum ocen obu uczniów wynosi: {nwd}");


                // sortowanie uczien 1

                for (int i = 0; i < oceny1.Length - 1; i++)
                {
                    for (int j = i + 1; j < oceny1.Length; j++)
                    {
                        if (oceny1[i] > oceny1[j])
                        {
                            var temp = oceny1[i];
                            oceny1[i] = oceny1[j];
                            oceny1[j] = temp;
                        }
                    }
                }

                // sortowanie uczen2
                for (int i = 0; i < oceny2.Length - 1; i++)
                {
                    for (int j = i + 1; j < oceny2.Length; j++)
                    {
                        if (oceny2[i] > oceny2[j])
                        {
                            var temp = oceny2[i];
                            oceny2[i] = oceny2[j];
                            oceny2[j] = temp;
                        }
                    }
                }

                string wynik1;
                string wynik2;
                Console.WriteLine($"=== WYNIKI ====");
                wynik1 = string.Join(", ", oceny1.Where(o => o != 0));
                Console.WriteLine($"Oceny ucznia {uczen1}  [{wynik1}] | suma =  {suma1}");
                wynik2 = string.Join(", ", oceny2.Where(o => o != 0));
                Console.WriteLine($"Oceny ucznia {uczen2}  [{wynik2}] | suma =  {suma2}");
                if (suma1 > suma2)
                {
                    Console.WriteLine($"{uczen1} WYGRYWA! (przewaga NWD: {nwd})");
                }
                else if (suma2 > suma1)
                {
                    Console.WriteLine($"{uczen2} WYGRYWA! (przewaga NWD: {nwd})");


                }

                Console.WriteLine("Co chcesz zrobic dalej?");
                Console.WriteLine("1 - spróbuj ponownie z nowymi ucznami");
                Console.WriteLine("2 - zakończ program");
                var wybor = Console.ReadLine();
                if (wybor == "1")
                {
                    Program();
                }
                else if (wybor == "2")
                {
                    Console.WriteLine("Do widzenia!");
                    Environment.Exit(0);
                }


            }







            }

        static void Main(string[] args)
        {


            Oceny oceny = new Oceny();
            oceny.Program();
        }
    }
}
