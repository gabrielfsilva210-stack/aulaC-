using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;
using System.IO;
using Newtonsoft.Json;

namespace ConsoleApp1

    //Model
     public class LeituraSensor

{
    public string Categoria { get; set; }
    public string NomeSensor { get; set; }
    public double Valor { get; set; }
    public bool AcimaDoLimite { get; set; }
    public DateTime DataHora { get; set; }



    public class Program
    {
        static List<LeituraSensor> historicoLeituras = new List<LeituraSensor>();
        static void Main(string[] args)
            
        {
            {

                {
                    int opcao = -1;
                    do

                        Clear();

                    ForegroundColor = ConsoleColor.Cyan;
                    WriteLine("=========================================");
                    WriteLine("     SISTEMA DE MONITORAMENTO MECATRONICO - C#");
                    WriteLine("=========================================");
                    ResetColor();
                    WriteLine("1 - Realizar leitura: Temperatura (3 sensores)");
                    WriteLine("2 - Realizar leitura: Pressão (3 sensores)");
                    WriteLine("3 - Realizar leitura Vibração (3 sensores)");
                    WriteLine("4 - Salvar as leituras");
                    WriteLine("0 - Sair");
                    WriteLine("Escolha uma opção:");
                    if (!int.TryParse(ReadLine(), out opcao))
                        
                        opcao = -1;

                    switch (opcao)
                        case 1:
                        ProcessarCategoria("Temperatura", "°C", limite: 80.0);
                        break;
                    case 2:
                        ProcessarCategoria("Pressão", "Bar", limite: 6.0);
                    default:
                        break;
                    case 3:
                        Processarcategoria("Vibração", "mm/s", limite: 15.0);
                        break;

                    case 4:
                        SalvarEmJason();
                        break;

                    case 0:
                        WriteLine("\nEncerrando o sistema...");
                        break;
                    default:
                        ForegroundColor = ConsoleColor.Yellow;
                        WriteLine("\nOpção inválida! Precione qualquer tecla para tentar novamente");
                        ResetColor();
                        ReadKey();
                        break;

                    




                       



                    while (opcao != 0);


                        static void Processarcategoria(string categoria, string unidade, double limite);

                } 

            }



        }



    }


}   }

