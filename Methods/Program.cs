using System.ComponentModel.Design;
using System.Net.Mail;
using System.Net.Mime;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;

namespace Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task1
            //Console.Write("Qiymet:");
            //double.TryParse(Console.ReadLine(), out var price);

            //Console.Write("Endirim faizi:");
            //double.TryParse(Console.ReadLine(), out var discountPercent);

            //double discountAmount = price * discountPercent / 100;
            //double finalPrice = price - discountAmount;

            //Console.WriteLine($"Endirim meblegi : {discountAmount}");
            //Console.WriteLine($"Odenilecek mebleg: {finalPrice}");
            #endregion

            #region Task2
            //Console.Write("Maas:");
            //double.TryParse(Console.ReadLine(), out var maas);

            //Console.Write("Elave is saati:");
            //double.TryParse(Console.ReadLine(), out var saat);

            //double derece = maas / 160;
            //double elaveodenis = saat * derece * 1.5;
            //double yekunmaas = maas + elaveodenis;

            //Console.WriteLine($" \n Saatliq derece : {derece} \n Elave odenis: {elaveodenis} \n Yekun maas: {yekunmaas}");
            #endregion

            #region Task3 
            //Console.Write("Temperatur C:");
            //double.TryParse(Console.ReadLine(), out var c);

            //double f = c * 9/5 + 32;
            //Console.WriteLine($"Fahrenheit :{f}");

            //if (c % 2 == 0)
            //{
            //    Console.WriteLine("Tam hisse : cut ");
            //}
            //else
            //{
            //    Console.WriteLine("Tam hisse : tam ");
            //}
            #endregion

            #region Task4

            //Console.Write("Il:");
            //int.TryParse(Console.ReadLine(), out var il);

            //if ((il % 4 == 0 && il % 100 != 0) || (il % 400 == 0))
            //{
            //    Console.WriteLine($"{il} uzun ildir");
            //}
            //else
            //{
            //    Console.WriteLine($"{il} uzun il deyil");
            //}
            #endregion
            #region Task5
            //Console.Write("Birinci eded:");
            //int.TryParse(Console.ReadLine(), out var reqem1);
            //Console.Write("Ikinci eded:");
            //int.TryParse(Console.ReadLine(), out var reqem2);
            //Console.Write("Ucuncu eded");
            //int.TryParse(Console.ReadLine(), out var reqem3);

            //if ( reqem1 >  reqem2 && reqem1 >reqem3)
            //{
            //    Console.WriteLine($"En boyuk eded{reqem1}");

            //}
            //else if( reqem2  > reqem1 && reqem2 > reqem3)
            //{
            //    Console.WriteLine($"En boyuk eded {reqem2}");
            //}

            //else 
            //{
            //    Console.WriteLine($"En boyuk eded {reqem3}");

            //}
            #endregion

            #region Task6

            //Console.Write("1 ci teref:");
            //int.TryParse(Console.ReadLine(), out var a);
            //Console.Write("2 ci teref:");
            //int.TryParse(Console.ReadLine(), out var b);
            //Console.Write("3 cu teref:");
            //int.TryParse(Console.ReadLine(), out var c);

            //if (a + b > c && a + c > b && b + c > a) 
            //{
            //    if (a == b && b == c)
            //    {
            //        Console.WriteLine("Beraberterefli ucbucaq");
            //    }
            //    else if (a == b || a == c || b == c)
            //    {
            //        Console.WriteLine("Ikiberaberterefli ucbucaq");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Muxtelif terefli ucbucaq");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Bu tereflerle ucbucaq yaratmaq olmayacaq");

            //}
            #endregion
            #region Task7
            //Console.Write("0-100 arasi bal daxil edin: ");
            //int.TryParse(Console.ReadLine(), out var reqem);

            //if (reqem >= 0 && reqem < 100)
            //{
            //    if (reqem >= 90)
            //    {
            //        Console.WriteLine("Qiymet : A");
            //    }
            //    else if (reqem >= 75 && reqem <= 89)
            //    {
            //        Console.WriteLine("Qiymet : B");
            //    }
            //    else if (reqem >= 60 && reqem <= 74)
            //    {
            //        Console.WriteLine("Qiymet : C");
            //    }
            //    else if (reqem >= 45 && reqem <= 59)
            //    {
            //        Console.WriteLine("Qiymet : D");
            //    }
            //    else if (reqem < 45)
            //    {
            //        Console.WriteLine("Qiymet : F");
            //    }

            //}
            //else
            //{
            //    Console.WriteLine("Bali duzgun daxil edin");
            //}
            #endregion

            #region Task8
            //Console.Write("Birinci reqemi daxil edin:");
            //double a = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Ikinci reqemi daxil edin:");
            //double b = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Emeliyyati daxil edin :");
            //char op = Convert.ToChar(Console.ReadLine());

            //double result = 0;
            //switch (op)
            //{
            //    case '+':
            //        result = a + b;
            //        Console.WriteLine($"Netice : {result}");
            //        break;

            //    case '-':
            //        result = a - b;
            //        Console.WriteLine($"Netice : {result}");
            //        break;

            //    case '*':
            //        result = a * b;
            //        Console.WriteLine($"Netice : {result}");
            //        break;

            //    case '/':
            //        if (b == 0)
            //        {
            //            Console.WriteLine("0 ola bilmez");
            //        }
            //        else
            //        {
            //            result = a / b;
            //            Console.WriteLine($"Netice - {result}");

            //        }
            //        break;
            //    default:
            //        Console.WriteLine("Yanlis emeliyyat");
            //        break;
            #endregion
            #region Task9
            //Console.Write("1-7 arasi reqem daxil edin: ");
            //int reqem = Convert.ToInt32(Console.ReadLine());

            //switch (reqem)
            //{
            //    case 1:
            //        Console.WriteLine("Ponedelnik");
            //        break;
            //    case 2:
            //        Console.WriteLine("Vtornik");
            //        break;
            //    case 3:
            //        Console.WriteLine("Sreda");
            //        break;
            //    case 4:
            //        Console.WriteLine("Cetverg");
            //        break;
            //    case 5:
            //        Console.WriteLine("Patnica");
            //        break;
            //    case 6:
            //        Console.WriteLine("Subbota");
            //        break;
            //    case 7:
            //        Console.WriteLine("Voskresenye");
            //        break;
            //    default:
            //        Console.WriteLine("Duzgun reqem daxil edin");
            //        break;
            //}
            #endregion
            #region Task10
            //Console.Write("Ay daxil edin 1-12 : ");
            //int ay = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Il daxil edin: ");
            //int il = Convert.ToInt32(Console.ReadLine());

            //switch (ay)
            //{
            //    case 1:
            //        Console.WriteLine("31 gun");
            //        break;
            //    case 2:
            //        if ((il % 4 == 0 && il % 100 != 0) || (il % 400 == 0))
            //        {
            //            Console.WriteLine($"Bu ayin 29 gunu var");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Bu ayin 28 gunu var");
            //        }
            //        break;
            //    case 3:
            //        Console.WriteLine("Bu ayin 31 gunu var");
            //        break;
            //    case 4:
            //        Console.WriteLine("Bu ayin 30 gunu var");
            //        break;
            //    case 5:
            //        Console.WriteLine("Bu ayin 31 gunu var");
            //        break;
            //    case 6:
            //        Console.WriteLine("Bu ayin 30 gunu var");
            //        break;
            //    case 7:
            //        Console.WriteLine("Bu ayin 31 gunu var");
            //        break;
            //    case 8:
            //        Console.WriteLine("Bu ayin 31 gunu var");
            //        break;
            //    case 9:
            //        Console.WriteLine("Bu ayin 30 gunu var");
            //        break;
            //    case 10:
            //        Console.WriteLine("Bu ayin 31 gunu var");
            //        break;
            //    case 11:
            //        Console.WriteLine("Bu ayin 30 gunu var");
            //        break;
            //    case 12:
            //        Console.WriteLine("Bu ayin 31 gunu var");
            //        break;
            //    default:
            //        Console.WriteLine("Duzgun deyil");
            //        break;
            #endregion

            #region Task11
            //Console.Write("Tam musbet eded daxil edin : ");
            //int eded = Convert.ToInt32(Console.ReadLine());

            //long faktorial = 1;

            //for (int i = 1; i <= eded; i++)
            //{
            //    faktorial *= i;
            //}
            //Console.WriteLine($"Faktorial :{faktorial} ");
            #endregion
            #region Task12
            //Console.Write("Tam eded daxil edin:");
            //int eded = Convert.ToInt32(Console.ReadLine());

            //int i = 2;
            //while (i < eded)
            //{
            //    if (eded % i == 0)
            //    {
            //        Console.WriteLine("Sade eded deyil");
            //        return;
            //    }
            //    i++;
            //}
            //if (eded > 1)
            //{
            //    Console.WriteLine("Sade ededdir");
            //}
            //else
            //{
            //    Console.WriteLine("Sade eded deyil");
            //}


            #endregion

            #region Task13
            //Console.Write("Musbet tam eded daxil edin : ");
            //int eded = Convert.ToInt32(Console.ReadLine());

            //int cem = 0;
            //int say = 0;

            //do
            //{
            //    cem += eded % 10;
            //    say++;
            //    eded /= 10;
            //}
            //while (eded > 0);
            //Console.WriteLine($"Reqemlerin cemi : {cem}");
            //Console.WriteLine($"Reqemlerin sayi: {say}");
            #endregion
            #region Task14
            //Console.Write("N :");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int a = 0;
            //int b = 1;


            //for (int i = 1; i<= n; i++)
            //{
            //    Console.WriteLine(a + "");
            //    int c = a + b;
            //    a = b;
            //    b = c;


            //}
            #endregion
            #region Task15

            //Console.Write("N : ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //for (int i = 1; i <= n; i++)
            //{
            //    for (int j = 1; j <= i; j++) 
            //    {
            //        Console.Write(j + " ");
            //    }

            //    Console.WriteLine();

            //}
            #endregion
            #region Task16
            //Console.Write("Massiv olcusu: ");
            //int n = Convert.ToInt32(Console.ReadLine());
            //int[] massiv = new int[n];

            //for (int i = 0; i < n; i++)
            //{
            //    Console.WriteLine($"{i + 1 } ci Elementi daxil edin :");
            //    massiv[i] = Convert.ToInt32(Console.ReadLine());
            //}
            //int enBoyuk = massiv[0];
            //int ikinciBoyuk = massiv[1];

            //for (int i = 1; i < n; i++)
            //{
            //    if (massiv[i] > enBoyuk)
            //    {
            //        ikinciBoyuk = enBoyuk;
            //        enBoyuk = massiv[i];
            //    }
            //    else if (massiv[i] > ikinciBoyuk && massiv[i] != enBoyuk)
            //    {
            //        ikinciBoyuk = massiv[i];

            //    }
            //}
            //Console.WriteLine($"Ikinci en boyuk element : {ikinciBoyuk}");
            #endregion
            #region Task17
            //Console.Write("Massivin olcusunu daxil edin :");
            //int n = Convert.ToInt32(Console.ReadLine());
            //int[] massiv = new int [n];

            //for (int i = 0; i < n; i++)
            //{
            //    Console.WriteLine("Element: ");
            //    massiv[i] = Convert.ToInt32(Console.ReadLine());
            //}
            //bool artandir = true;
            //for (int i = 0;i < n - 1; i++)
            //{
            //    if (massiv[i]> massiv[i+1])
            //    {
            //        artandir = false;
            //        break;
            //    }
            //}
            //if (artandir)
            //{
            //    Console.WriteLine("Massiv artan sirada duzulub");
            //}
            //else
            //{
            //    Console.WriteLine("Massiv artan sirada duzulmeyib");
            //}
            #endregion
            #region Task18
            //Console.Write("Massiv daxil edin: ");
            //int n = Convert.ToInt16(Console.ReadLine());

            //int[] massiv = new int[n];

            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write($"{i + 1} elementi daxil edin: ");
            //    massiv[i] = Convert.ToInt16(Console.ReadLine());
            //}
            //int say = 0;
            //int cem = 0;

            //for (int i = 0; i < n; i++)
            //{
            //    if (massiv [i] % 2 == 0)
            //    {
            //        say++;
            //        cem += massiv[i];
            //    }

            //}
            //Console.WriteLine($"Cut ededlerin sayi: {say}");
            //Console.WriteLine($"Cut ededlerin cemi: {cem}");
            #endregion

            #region Task19
            //Console.Write("Massiv daxil edin :");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] massiv = new int[n];

            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write($"{i + 1} ci elementi daxil edin: ");
            //    massiv[i] = Convert.ToInt32(Console.ReadLine());
            //}
            //int cem = 0;
            //Console.Write("Indeksler:");
            //for (int i = 0; i < n; i++)
            //{
            //    if (massiv[i]< 0)
            //    {
            //        cem += massiv[i];
            //        Console.Write(i + " ");
            //    }
            //}
            //Console.WriteLine();
            //Console.WriteLine($"Menfi ededlerin cemi : {cem}");
            #endregion
            #region Task20
            //Console.Write("Soz :");
            //string soz = Console.ReadLine();

            //bool palindrom = true;
            //for (int i = 0; i < soz.Length / 2; i++)
            //{
            //    if (soz[i] != soz[soz.Length - 1 - i])
            //    {
            //        palindrom = false;
            //        break;
            //    }
            //}
            //if (palindrom)
            //{
            //    Console.WriteLine($" {soz} palindromdur");

            //}
            //else
            //{
            //    Console.WriteLine($"{soz} palindrom deyil");
            //}
            #endregion
            #region Task21
            //Console.Write("Soz ve ya cumle daxil edin:");
            //string soz = Console.ReadLine()!.ToLower();

            //int say = 0;

            //for (int i = 0; i < soz.Length; i++) 
            //{
            //    if (soz[i] == 'a' || soz[i] == 'e' || soz[i] == 'i' || soz[i] == 'o' || soz[i] == 'u') 
            //    {
            //        say++;
            //    }


            //}
            //Console.WriteLine($"Saitlerin sayi: {say}");
            #endregion
            #region Task22
            //Console.Write("Metn daxil et :");
            //string metn = Console.ReadLine();

            //int say = 0;

            //Console.Write("Indeks:");
            //for (int i = 0; i < metn.Length; i++)
            //{
            //    if (char.IsUpper(metn[i]))

            //    {
            //        say++;
            //        Console.Write(i + " ");
            //    }
            //}
            //Console.WriteLine();
            //Console.WriteLine($"Boyuk herflerin sayi: {say}");
            #endregion
            #region Task23
            //static bool IsEven(int number)
            //{
            //    if (number % 2 == 0)
            //    {
            //        return true;
            //    }
            //    else
            //    {
            //        return false;
            //    }


            //}
            //int a = 5;
            //int b = 6;

            //if (IsEven(a))
            //{
            //    Console.WriteLine(a + "-cutdur");
            //}
            //else
            //{
            //    Console.WriteLine(a + "-tekdir");

            //}
            //if (IsEven(b))
            //{
            //    Console.WriteLine(b + "-cutdur");
            //}
            //else
            //{
            //    Console.WriteLine(b + "-tekdir ");
            //}
            #endregion
            #region Task24
            //static int FindMax(int[]massiv)
            //{
            //    int max = massiv[0];

            //    for (int i = 1; < massiv.Length; i++)
            //    {
            //        if (massiv[i] > max)
            //        {
            //            max = massiv[i];
            //        }
            //    }
            //    return max;
            //}
            //int[] massiv1 = { 3, 9, 2, 7, };
            //int[] massiv2 = { 5, 12, 4, 8, 1 };

            //Console.WriteLine("En boyuk element: " + FindMax(massiv1));
            //Console.WriteLine("En boyuk element :" + FindMax(massiv2));
            #endregion
            #region Task25
            static bool IsPalindrome(string soz)
            {
                for (int i = 0; i < soz.Length / 2 ; i++)
                {
                    if (soz[i] != soz[soz.Length - 1 - i]) 
                    return false;
                }
                return true;
            }
            string soz1 = "yay";
            string soz2 = "may";
             if (IsPalindrome(soz1))
            {
                Console.WriteLine(soz1 + " --palindromdur");
            }
            else
            {
                Console.WriteLine(soz1 + " --palindrom deyil");
            }
             if (IsPalindrome(soz2))
            { 
                Console.WriteLine(soz2 + " --palindromdur");

            }
            else
            {
                Console.WriteLine(soz2 + " --palindrom deyil");
            }
            #endregion
        }
    }
    
}
































