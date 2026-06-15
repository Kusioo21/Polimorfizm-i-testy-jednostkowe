using System;

namespace Sortowanie
{
    public static class SortingAlgorithms
    {
        public static void BubbleSort(int[] tablica)
        {
            if (tablica == null || tablica.Length <= 1) return;
            for (int i = 0; i < tablica.Length - 1; i++)
            {
                for (int j = 0; j < tablica.Length - 1 - i; j++)
                {
                    if (tablica[j] > tablica[j + 1])
                    {
                        int temp = tablica[j];
                        tablica[j] = tablica[j + 1];
                        tablica[j + 1] = temp;
                    }
                }
            }
        }

        public static void BubbleSort(double[] tablica)
        {
            if (tablica == null || tablica.Length <= 1) return;
            for (int i = 0; i < tablica.Length - 1; i++)
            {
                for (int j = 0; j < tablica.Length - 1 - i; j++)
                {
                    if (tablica[j] > tablica[j + 1])
                    {
                        double temp = tablica[j];
                        tablica[j] = tablica[j + 1];
                        tablica[j + 1] = temp;
                    }
                }
            }
        }

        public static int[] InsertionSort(int[] tablica)
        {
            if (tablica == null) return null;
            int[] wynik = new int[tablica.Length];
            int ileWstawionych = 0;
            for (int i = 0; i < tablica.Length; i++)
            {
                int aktualny = tablica[i];
                int j = ileWstawionych - 1;
                while (j >= 0 && wynik[j] > aktualny)
                {
                    wynik[j + 1] = wynik[j];
                    j--;
                }
                wynik[j + 1] = aktualny;
                ileWstawionych++;
            }
            return wynik;
        }

        public static double[] InsertionSort(double[] tablica)
        {
            if (tablica == null) return null;
            double[] wynik = new double[tablica.Length];
            int ileWstawionych = 0;
            for (int i = 0; i < tablica.Length; i++)
            {
                double aktualny = tablica[i];
                int j = ileWstawionych - 1;
                while (j >= 0 && wynik[j] > aktualny)
                {
                    wynik[j + 1] = wynik[j];
                    j--;
                }
                wynik[j + 1] = aktualny;
                ileWstawionych++;
            }
            return wynik;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            double[] testowa = { 5.5, 3.1, 8.4, 1.2, 2.2 };
            Console.WriteLine("Tablica przed sortowaniem: " + string.Join(", ", testowa));

            SortingAlgorithms.BubbleSort(testowa);

            Console.WriteLine("Tablica po BubbleSort: " + string.Join(", ", testowa));
        }
    }
}