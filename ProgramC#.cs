using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;
namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String operador = "Gabriel";
            int sensor1 = 0;
            int sensor2 = 0;
            DateTime data = DateTime.Now; 

            WriteLine("======== CONTROLE DE SENSOR ========");
            WriteLine("Digite o nome do Operador:");
            operador = ReadLine();
            WriteLine("Digite a temperatura do sensor1");
            sensor1 = Convert.ToInt32( ReadLine());
            WriteLine("Digite a temperatura do sensor2:");
            sensor2 = Convert.ToInt32(ReadLine());
            WriteLine("======== RESULTADOS ========");
            WriteLine($" nome do Operador: {operador}");
            WriteLine($"Data / hora: {data.ToString()}");
            if (sensor1 > 4)

            {
                ForegroundColor = ConsoleColor.Red;
            WriteLine($"Por favor, verificar o sensor. Temperatura acima da média: {sensor1}°C");
            ResetColor();
            }else
            WriteLine($" Temperatura sensor1: {sensor1}°C");
            if (sensor2 > 4)
                ForegroundColor = ConsoleColor.Red;
            WriteLine($"Por favor verificar o sensor. Temperatura acima da média: {sensor2}°C");
                 
           ResetColor();
                     
            else
                WriteLine($"Temperatura sensor1: {sensor2}°C");
            {
                
            }
            ReadKey();
            
           

        }
    }
}
 



