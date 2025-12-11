using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_EAD_11._12
{
    using System;
    using System.Collections.Generic;
    using System.Linq;


    public class Materia
    {
        public string Nome { get; set; }
        public double Nota { get; set; }

        public Materia(string nome, double nota)
        {
            Nome = nome;
            Nota = nota;
        }
    }

    public class Avaliacao
    {
        public static string AvaliarMelhorMateria(List<Materia> listaMaterias)
        {
            if (listaMaterias == null || !listaMaterias.Any())
            {
                return "A lista de matérias está vazia.";
            }

            double notaMaxima = listaMaterias.Max(m => m.Nota);

            List<Materia> materiasMelhores = listaMaterias
                .Where(m => m.Nota == notaMaxima)
                .ToList();

            List<string> nomesMelhoresMaterias = materiasMelhores
                .Select(m => m.Nome)
                .ToList();

            if (materiasMelhores.Count == 1)
            {
                return $"\n A matéria com a melhor nota foi {nomesMelhoresMaterias.First()} com nota {notaMaxima}.";
            }
            else
            {
                string materiasEmpatadas = string.Join(", ", nomesMelhoresMaterias);
                return $"\n Houve um empate! As matérias com a melhor nota ({notaMaxima}) foram: {materiasEmpatadas}.";
            }
        }

        public static void Main(string[] args)
        {
            Console.WriteLine("--- Avaliador de Notas Escolares --- ");
            Console.WriteLine("Digite a nota para as disciplinas:");

            string[] nomesDisciplinas = { "Português", "Matemática", "Geografia", "História", "Física" };
            List<Materia> notasDoAluno = new List<Materia>();

            foreach (string disciplina in nomesDisciplinas)
            {
                double nota = 0.0;
                bool entradaValida = false;

                while (!entradaValida)
                {
                    Console.Write($"\nNota de {disciplina}: ");
                    string entrada = Console.ReadLine();

                    if (double.TryParse(entrada.Replace(',', '.'),
                                        System.Globalization.NumberStyles.Any,
                                        System.Globalization.CultureInfo.InvariantCulture,
                                        out nota))
                    {
                        if (nota >= 0 && nota <= 10)
                        {
                            notasDoAluno.Add(new Materia(disciplina, nota));
                            entradaValida = true;
                        }
                        else
                        {
                            Console.WriteLine("A nota deve estar entre 0 e 10. Tente novamente.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Entrada inválida.Tente outra nota.");
                    }
                }
            }


            Console.WriteLine("\n NOTAS REGISTRADAS COM SUCESSO:");
            string resultado = AvaliarMelhorMateria(notasDoAluno);

            Console.WriteLine("\n- RESULTADO DA AVALIAÇÃO -");
            Console.WriteLine(resultado);
        }
    }
}
