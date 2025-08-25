using System.Diagnostics.Contracts;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace MedidorTemperatura
{
    class Program
    {
        static void Main(string[] args)
        {
            //Para algoritimos existem 3 momentos: coleta, processamento e saída. 
            // Tentar enxergar como um processo
            //Ex.: Apresentação do programa, coleta de informações, verificação e apresentação.
            //Obs.: Void = função que não tem saída, não tem retorno para a entrada (resposta)
            //As classes foram divididas, pois caso haja algum problema fica mais facil de realizar a manutenção no mesmo.

            Medico medico = new Medico();
            Terminal terminal = new Terminal();
            Termometro termometro = new Termometro();


            terminal.ApresentarPrograma();
            double temp = termometro.MedirTemperatura();
            bool febre = medico.VerificarFebre(temp);
            terminal.ApresentarResposta(temp, febre);
        }
    }
}
