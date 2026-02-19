using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatanTerv {
    public struct Jatekos {
        public string nev;
        public Dictionary<string, int> nyersanyagEsFelepitmeny;
    }

    internal class Program {
        static List<string> Beolvas(string fajl, bool elso) {
            StreamReader reader = new StreamReader(fajl);
            List<string> sorok = new List<string>();

            if (elso) {
                reader.ReadLine();

                while (!reader.EndOfStream) {
                    sorok.Add(reader.ReadLine());
                }
            } else {
                while (!reader.EndOfStream) {
                    sorok.Add(reader.ReadLine());
                }
            }
            reader.Close();

            return sorok;
        }

        static List<Jatekos> InitJatekos() {
            List<string> sorok = Beolvas("jatekosok.txt", true);
            List<Jatekos> jatekosok = new List<Jatekos>();


            foreach (string s in sorok) {
                string[] darabok = s.Split(';');

                string nev = darabok[0];
                Dictionary<string, int> ny = new Dictionary<string, int>();

                ny.Add("fa", int.Parse(darabok[1]));
                ny.Add("agyag", int.Parse(darabok[2]));
                ny.Add("birka", int.Parse(darabok[3]));
                ny.Add("vas", int.Parse(darabok[4]));
                ny.Add("buza", int.Parse(darabok[5]));
                ny.Add("ut", int.Parse(darabok[6]));
                ny.Add("telepules", int.Parse(darabok[7]));
                ny.Add("varos", int.Parse(darabok[8]));
                ny.Add("kartya", int.Parse(darabok[9]));

                Jatekos j = new Jatekos();
                j.nev = nev;
                j.nyersanyagEsFelepitmeny = ny;

                jatekosok.Add(j);
            }

            return jatekosok;
        }

        static Dictionary<string, Dictionary<string, int>> InitKoltsegek() {
            List<string> sorok = Beolvas("koltsegek.txt", true);
            Dictionary<string, Dictionary<string, int>> tipusok = new Dictionary<string, Dictionary<string, int>>();


            foreach (string s in sorok) {
                string[] darabok = s.Split(';');

                string tipus = darabok[0];
                Dictionary<string, int> ny = new Dictionary<string, int>();

                ny.Add("fa", int.Parse(darabok[1]));
                ny.Add("agyag", int.Parse(darabok[2]));
                ny.Add("birka", int.Parse(darabok[3]));
                ny.Add("vas", int.Parse(darabok[4]));
                ny.Add("buza", int.Parse(darabok[5]));


                tipusok.Add(tipus, ny);
            }

            return tipusok;
        }

        static string Iteralok(Dictionary<string, int> ny) {
            string nyf = "";
            foreach (var item in ny) {
                nyf += $"{item.Key}: {item.Value} ";
            }
            return nyf;
        }

        static Dictionary<string, int> InitLimitek() {
            List<string> sorok = Beolvas("limitek.txt", false);
            Dictionary<string, int> limitek = new Dictionary<string, int>();


            foreach (string s in sorok) {
                string[] darabok = s.Split(';');

                string nev = darabok[0];

                limitek.Add(nev, int.Parse(darabok[1]));
                
            }

            return limitek;
        }

        static bool LegtobbPont(List<Jatekos> jatekosok, Jatekos j, string keresett) {
            int maxvalue = 0;
            string maxjatekos = "";
            int egyformadb = 0;

            for (int i = 0; i < jatekosok.Count; i++) {
                if (jatekosok[i].nyersanyagEsFelepitmeny.ContainsKey(keresett)) {
                    int ertek = jatekosok[i].nyersanyagEsFelepitmeny[keresett];

                    if (ertek > maxvalue) {
                        maxvalue = ertek;
                        maxjatekos = jatekosok[i].nev;
                        egyformadb = 1;
                    } else if (ertek == maxvalue && ertek > 0) {
                        egyformadb++;
                    }
                }
            }

            if (egyformadb > 1) {
                return false;
            }

            return maxjatekos == j.nev && maxvalue > 0;
        }

        static int Pontok(Jatekos j, Dictionary<string, Dictionary<string, int>> tipusok, List<Jatekos> jatekosok) {
            int pontok = 0;

            pontok += j.nyersanyagEsFelepitmeny["telepules"];
            pontok += j.nyersanyagEsFelepitmeny["varos"] * 2;
            
            if (j.nyersanyagEsFelepitmeny["ut"] >= 5 && LegtobbPont(jatekosok, j, "ut")) {
               pontok += 2;
            }

            if (j.nyersanyagEsFelepitmeny["kartya"] >= 3 && LegtobbPont(jatekosok, j, "kartya")) {
               pontok += 2;
            }

            return pontok;
        }

        static void TipusokKiir(Dictionary<string, Dictionary<string, int>> tipusok) {
            foreach (var item in tipusok) {
                Console.WriteLine($"{item.Key}: {Iteralok(item.Value)}");
            }
        }

        static void JatekosokKiir(List<Jatekos> a) {
            foreach (Jatekos j in a) {
                Console.WriteLine($"{j.nev} -> {Iteralok(j.nyersanyagEsFelepitmeny)}");
            }
        }

        static void LimitekKiiras(Dictionary<string, int> limitek) {
            foreach (var item in limitek) {
                Console.WriteLine($"{item.Key} -> {item.Value}");
            }
        }

        static Jatekos Kisorsol(List<Jatekos> jatekosok, Dictionary<string, Dictionary<string, int>> tipusok) {
            Random r = new Random();
            List<string> ny = new List<string>();

            ny.Add("fa");
            ny.Add("agyag");
            ny.Add("birka");
            ny.Add("vas");
            ny.Add("buza");

            int nyersanyagI = r.Next(0, 6);
            int jatekosI = r.Next(0, jatekosok.Count);

            Jatekos j = jatekosok[jatekosI];

            j.nyersanyagEsFelepitmeny[ny[nyersanyagI]]++;

            return j;
        }

        static bool ElegPenz(Jatekos j, Dictionary<string, Dictionary<string, int>> tipusok, string keresett) {
            foreach (var koltseg in tipusok[keresett]) {
                string nyersanyag = koltseg.Key;
                int szuks = koltseg.Value;

                if (j.nyersanyagEsFelepitmeny[nyersanyag] < szuks) {
                    return false;
                }
            }

            return true;
        }

        static void Vasarlas(Jatekos j, Dictionary<string, Dictionary<string, int>> tipusok, Dictionary<string, int> limitek) {
            string[] prioritasok = new string[] { "varos", "telepules", "ut", "kartya" };
            
            foreach (string tipus in prioritasok) {
                if (ElegPenz(j, tipusok, tipus)) {
                    if (j.nyersanyagEsFelepitmeny[tipus] >= limitek[tipus]) {
                        continue;
                    }

                    foreach (var koltseg in tipusok[tipus]) {
                        string nyers = koltseg.Key;
                        int mennyiseg = koltseg.Value;
                        j.nyersanyagEsFelepitmeny[nyers] -= mennyiseg;
                    }

                    j.nyersanyagEsFelepitmeny[tipus]++;

                    Console.WriteLine($"{j.nev} Vásárolt egy {tipus}");
                }
            }
        }

        static bool IsWinner(List<Jatekos> jatekosok, Dictionary<string, Dictionary<string, int>> tipusok) {
            foreach (Jatekos j in jatekosok) {
                if (Pontok(j, tipusok, jatekosok) >= 10) {
                    return true;
                }
            }

            return false;
        }

        static void Szimulacio(List<Jatekos> jatekosok, Dictionary<string, Dictionary<string, int>> tipusok, Dictionary<string, int> limitek) {
            string winner = "";
            Random r = new Random();
            int kor = 1;

            while (winner == "") {
                Console.WriteLine($"{kor}. Kör");

                double esely = r.NextDouble();

                if (esely >= 0.5) {
                    Jatekos j = Kisorsol(jatekosok, tipusok);
                    Vasarlas(j, tipusok, limitek);


                    if (IsWinner(jatekosok, tipusok)) {
                        winner = j.nev;
                    }
                }

                kor++;
            }
        }

        static void Main(string[] args) {
            List<Jatekos> jatekosok = InitJatekos();
            Dictionary<string, Dictionary<string, int>> tipusok = InitKoltsegek();
            Dictionary<string, int> limitek = InitLimitek();

            Console.WriteLine("========= JÁTÉKOSOK =========");
            JatekosokKiir(jatekosok);

            Console.WriteLine("========= TÍPUSOK =========");
            TipusokKiir(tipusok);

            Console.WriteLine("========= LIMITEK =========");
            LimitekKiiras(limitek);

            Szimulacio(jatekosok, tipusok, limitek);
        }
    }
}
