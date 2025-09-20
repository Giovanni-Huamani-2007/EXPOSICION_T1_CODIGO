using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double n1, n2, n3, n4, n5, n6, n7;
            string t1, t2;
            Console.WriteLine("¿Desea saber los productos que hay en venta?");
            t1 = Console.ReadLine();
            if (t1 == "Si")
            {
                Console.WriteLine("GRACIAS POR SU INTERES EN NUESTRA TIENDA :)");
                Console.WriteLine("¿Que tipo de cliente eres?:");
                Console.WriteLine("1) CORPORATIVO"); //15%
                Console.WriteLine("2) FRECUENTE"); //10%
                Console.WriteLine("3) NUEVO"); //0%
                n1 = double.Parse(Console.ReadLine());
                switch (n1)
                {
                    case 1:
                        Console.WriteLine("¿Que productos desea comprar?: ");
                        Console.WriteLine("1) MONITOR_____S/1500");
                        Console.WriteLine("2) CELULAR_____S/2000");
                        Console.WriteLine("3) TELEVISOR___S/2500");
                        Console.WriteLine("4) LAPTOP______S/4000");
                        n2 = double.Parse(Console.ReadLine());
                        if (n2 == 1)
                        {
                            t2 = "MONITOR";
                            n3 = 1500;
                            n4 = 15;
                            n5 = 1275; //1500 * 0.85
                            n6 = 229.50; //1275 * 0.18
                            n7 = 1504.50; //1275 + n6
                            Console.WriteLine("RESUMEN: ");
                            Console.WriteLine("SU PRODUCTO: " + t2);
                            Console.WriteLine("PRECIO BASE: " + n3);
                            Console.WriteLine("Descuento aplicado: " + n4 + "%");
                            Console.WriteLine("PRECIO DE DESCUENTO: " + n5);
                            Console.WriteLine("IGV: " + n6);
                            Console.WriteLine("PRECIO FINAL: " + n7);
                        }
                        else
                            if (n2 == 2)
                        {
                            t2 = "CELULAR";
                            n3 = 2000;
                            n4 = 15;
                            n5 = 1700; //2000 * 0.85
                            n6 = 306; //1700 * 0.18
                            n7 = 2006; //1700 + n6
                            Console.WriteLine("RESUMEN: ");
                            Console.WriteLine("SU PRODUCTO: " + t2);
                            Console.WriteLine("PRECIO BASE: " + n3);
                            Console.WriteLine("Descuento aplicado: " + n4 + "%");
                            Console.WriteLine("PRECIO DE DESCUENTO: " + n5);
                            Console.WriteLine("IGV: " + n6);
                            Console.WriteLine("PRECIO FINAL: " + n7);
                        }
                        else
                        if (n2 == 3)
                        {
                            t2 = "TELEVISOR";
                            n3 = 2500;
                            n4 = 15;
                            n5 = 2127; //2500 * 0.85
                            n6 = 382.90; //2127 * 0.18
                            n7 = 2509.90; //2127 + 382.90
                            Console.WriteLine("RESUMEN: ");
                            Console.WriteLine("SU PRODUCTO: " + t2);
                            Console.WriteLine("PRECIO BASE: " + n3);
                            Console.WriteLine("Descuento aplicado: " + n4 + "%");
                            Console.WriteLine("PRECIO DE DESCUENTO: " + n5);
                            Console.WriteLine("IGV: " + n6);
                            Console.WriteLine("PRECIO FINAL: " + n7);
                        }
                        else
                        if (n2 == 4)
                        {
                            t2 = "LAPTOP";
                            n3 = 4000;
                            n4 = 15;
                            n5 = 3400; //3400 * 0.85
                            n6 = 612; //3400 * 0.18
                            n7 = 4012; //3400 + 612
                            Console.WriteLine("RESUMEN: ");
                            Console.WriteLine("SU PRODUCTO: " + t2);
                            Console.WriteLine("PRECIO BASE: " + n3);
                            Console.WriteLine("Descuento aplicado: " + n4 + "%");
                            Console.WriteLine("PRECIO DE DESCUENTO: " + n5);
                            Console.WriteLine("IGV: " + n6);
                            Console.WriteLine("PRECIO FINAL: " + n7);
                        }
                        else
                            Console.WriteLine("OPCION INVALIDA");
                        break;
                    case 2:
                        Console.WriteLine("¿Que productos desea comprar?: ");
                        Console.WriteLine("1) MONITOR_____S/1500");
                        Console.WriteLine("2) CELULAR_____S/2000");
                        Console.WriteLine("3) TELEVISOR___S/2500");
                        Console.WriteLine("4) LAPTOP______S/4000");
                        n2 = double.Parse(Console.ReadLine());
                        if (n2 == 1)
                        {
                            t2 = "MONITOR";
                            n3 = 1500;
                            n4 = 10;
                            n5 = 1350; //1500 * 0.90
                            n6 = 243; //1350 * 0.18
                            n7 = 1593; // 1350 + 243;
                            Console.WriteLine("RESUMEN: ");
                            Console.WriteLine("SU PRODUCTO: " + t2);
                            Console.WriteLine("PRECIO BASE: " + n3);
                            Console.WriteLine("Descuento aplicado: " + n4 + "%");
                            Console.WriteLine("PRECIO DE DESCUENTO: " + n5);
                            Console.WriteLine("IGV: " + n6);
                            Console.WriteLine("PRECIO FINAL: " + n7);
                        }
                            else
                        if (n2 == 2)
                        {
                            t2 = "CELULAR";
                            n3 = 2000;
                            n4 = 10;
                            n5 = 1800; //2000 * 0.90
                            n6 = 324; //1800 * 0.18
                            n7 = 2124; //1350 + 324
                            Console.WriteLine("RESUMEN: ");
                            Console.WriteLine("SU PRODUCTO: " + t2);
                            Console.WriteLine("PRECIO BASE: " + n3);
                            Console.WriteLine("Descuento aplicado: " + n4 + "%");
                            Console.WriteLine("PRECIO DE DESCUENTO: " + n5);
                            Console.WriteLine("IGV: " + n6);
                            Console.WriteLine("PRECIO FINAL: " + n7);
                        }
                        else
                        if (n2 == 3)
                        {
                            t2 = "TELEVISOR";
                            n3 = 2500;
                            n4 = 10;
                            n5 = 2250; //2500 * 0.90
                            n6 = 405; //2250 * 0.18
                            n7 = 2655; //2250 + 405
                            Console.WriteLine("RESUMEN: ");
                            Console.WriteLine("SU PRODUCTO: " + t2);
                            Console.WriteLine("PRECIO BASE: " + n3);
                            Console.WriteLine("Descuento aplicado: " + n4 + "%");
                            Console.WriteLine("PRECIO DE DESCUENTO: " + n5);
                            Console.WriteLine("IGV: " + n6);
                            Console.WriteLine("PRECIO FINAL: " + n7);
                        }
                        else
                        if (n2 == 4)
                        {
                            t2 = "LAPTOP";
                            n3 = 4000;
                            n4 = 10;
                            n5 = 3600; //4000 * 0.90
                            n6 = 648; //3600 * 0.18
                            n7 = 4248; //3600 + 648
                            Console.WriteLine("RESUMEN: ");
                            Console.WriteLine("SU PRODUCTO: " + t2);
                            Console.WriteLine("PRECIO BASE: " + n3);
                            Console.WriteLine("Descuento aplicado: " + n4 + "%");
                            Console.WriteLine("PRECIO DE DESCUENTO: " + n5);
                            Console.WriteLine("IGV: " + n6);
                            Console.WriteLine("PRECIO FINAL: " + n7);
                        }
                        else
                            Console.WriteLine("OPCION INVALIDA");
                        break;
                    case 3:
                        Console.WriteLine("¿Que productos desea comprar?: ");
                        Console.WriteLine("1) MONITOR_____S/1500");
                        Console.WriteLine("2) CELULAR_____S/2000");
                        Console.WriteLine("3) TELEVISOR___S/2500");
                        Console.WriteLine("4) LAPTOP______S/4000");
                        n2 = double.Parse(Console.ReadLine());
                        if (n2 == 1)
                        {
                            t2 = "MONITOR";
                            n3 = 1500;
                            n4 = 0;
                            n5 = 1500; // 1500 * 1
                            n6 = 270; //  1500 * 0.18
                            n7 = 1770; // 1500 + 270
                            Console.WriteLine("RESUMEN: ");
                            Console.WriteLine("SU PRODUCTO: " + t2);
                            Console.WriteLine("PRECIO BASE: " + n3);
                            Console.WriteLine("Descuento aplicado: " + n4 + "%");
                            Console.WriteLine("PRECIO DE DESCUENTO: " + n5);
                            Console.WriteLine("IGV: " + n6);
                            Console.WriteLine("PRECIO FINAL: " + n7);
                        }
                        else
                        if (n2 == 2)
                        {
                            t2 = "CELULAR";
                            n3 = 2000;
                            n4 = 0;
                            n5 = 2000; // 2000 * 1
                            n6 = 360; //  2000 * 0.18
                            n7 = 2360; // 2000 + 360
                            Console.WriteLine("RESUMEN: ");
                            Console.WriteLine("SU PRODUCTO: " + t2);
                            Console.WriteLine("PRECIO BASE: " + n3);
                            Console.WriteLine("Descuento aplicado: " + n4 + "%");
                            Console.WriteLine("PRECIO DE DESCUENTO: " + n5);
                            Console.WriteLine("IGV: " + n6);
                            Console.WriteLine("PRECIO FINAL: " + n7);
                        }
                        else
                        if (n2 == 3)
                        {
                            t2 = "TELEVISOR";
                            n3 = 2500;
                            n4 = 0;
                            n5 = 2500; //2500 * 1
                            n6 = 450; // 2500 * 0.18;
                            n7 = 2950; //2500 + 450
                            Console.WriteLine("RESUMEN: ");
                            Console.WriteLine("SU PRODUCTO: " + t2);
                            Console.WriteLine("PRECIO BASE: " + n3);
                            Console.WriteLine("Descuento aplicado: " + n4 + "%");
                            Console.WriteLine("PRECIO DE DESCUENTO: " + n5);
                            Console.WriteLine("IGV: " + n6);
                            Console.WriteLine("PRECIO FINAL: " + n7);
                        }
                        else
                        if (n2 == 4)
                        {
                            t2 = "LAPTOP";
                            n3 = 4000;
                            n4 = 0;
                            n5 = 4000; //4000 * 1
                            n6 = 720; //4000 * 0.18
                            n7 = 4720; //4000 + 720
                            Console.WriteLine("RESUMEN: ");
                            Console.WriteLine("SU PRODUCTO: " + t2);
                            Console.WriteLine("PRECIO BASE: " + n3);
                            Console.WriteLine("Descuento aplicado: " + n4 + "%");
                            Console.WriteLine("PRECIO DE DESCUENTO: " + n5);
                            Console.WriteLine("IGV: " + n6);
                            Console.WriteLine("PRECIO FINAL: " + n7);
                            
                        }
                        else
                            Console.WriteLine("OPCION INVALIDA");
                        break;
                    default:
                        Console.WriteLine("OPCION INVALIDA");
                        return;
                }
            }
            else
            {
                Console.WriteLine("Vuelva pronto :)");
            }
            Console.ReadKey();
        }
    }
}
