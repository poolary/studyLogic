using System;
using System.Diagnostics;

namespace oQueVocêQuerAcessar
{
    public class WhatDoYouWannaAcess 
    {
        public void Acess()
        {
            Console.WriteLine("Olá Deus-Rei Eduardo dos programas. Estava com saudade da sua companhia, o que você estaria a fim de visualizar? " +
            "{Música favorita atual} - {GitHub do Poolary}");
            string queroIsso = Console.ReadLine();
            string nomeDoQuerQuero = queroIsso.Trim().ToLower().Replace(" ", "");
            if (nomeDoQuerQuero.Contains("música") || nomeDoQuerQuero.Contains("musica"))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://www.youtube.com/watch?v=eNzjt4zYdVo&list=RDeNzjt4zYdVo&start_radio=1",
                    UseShellExecute = true
                }
                );
            }
            if (nomeDoQuerQuero.Contains("github") || nomeDoQuerQuero.Contains("poolary"))
            {
                Process.Start(
                new ProcessStartInfo {
                    FileName = "https://github.com/poolary",
                    UseShellExecute = true
                    }
                );
            }
        }
    }

    class Program 
    {
        static void Main() 
        {
            WhatDoYouWannaAcess what = new WhatDoYouWannaAcess();
            what.Acess();
        }
    }
}