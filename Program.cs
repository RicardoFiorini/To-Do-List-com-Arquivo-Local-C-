using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// Autor do Projeto: Ricardo Fiorini Cuato

namespace ToDoListApp
{
    class Program
    {
        // A lista de tarefas que será mantida em memória durante a execução.
        private static List<Tarefa> tarefas = new List<Tarefa>();
        // O nome do arquivo onde as tarefas são salvas.
        private const string NomeArquivo = "tarefas.txt";

        static void Main(string[] args)
        {
            Console.WriteLine("=====================================");
            Console.WriteLine("     To-Do List com Arquivo C#       ");
            Console.WriteLine("=====================================");
            Console.WriteLine("Autor: Ricardo Fiorini Cuato\n");

            CarregarTarefas();

            bool sair = false;
            while (!sair)
            {
                Console.WriteLine("Escolha uma opção:");
                Console.WriteLine("1. Listar todas as tarefas");
                Console.WriteLine("2. Adicionar nova tarefa");
                Console.WriteLine("3. Marcar tarefa como concluída");
                Console.WriteLine("4. Remover tarefa");
                Console.WriteLine("5. Salvar e Sair");
                Console.Write("Opção: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        ListarTarefas();
                        break;
                    case "2":
                        AdicionarTarefa();
                        break;
                    case "3":
                        MarcarComoConcluida();
                        break;
                    case "4":
                        RemoverTarefa();
                        break;
                    case "5":
                        SalvarTarefas();
                        sair = true;
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.\n");
                        break;
                }
            }

            Console.WriteLine("\nObrigado por usar a To-Do List!");
        }

        // Carrega as tarefas do arquivo .txt no início do programa.
        private static void CarregarTarefas()
        {
            if (!File.Exists(NomeArquivo))
            {
                Console.WriteLine("Arquivo de tarefas não encontrado. Um novo será criado ao salvar.\n");
                return;
            }

            try
            {
                var linhas = File.ReadAllLines(NomeArquivo);
                foreach (var linha in linhas)
                {
                    // Formato: Concluida,Descricao (ex: "true,Lavar a louça")
                    var partes = linha.Split(new[] { ',' }, 2);
                    if (partes.Length == 2 && bool.TryParse(partes[0], out bool concluida))
                    {
                        tarefas.Add(new Tarefa(partes[1], concluida));
                    }
                }
                 Console.WriteLine("Tarefas carregadas com sucesso!\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar o arquivo de tarefas: {ex.Message}");
            }
        }
        
        // Salva a lista de tarefas atual no arquivo .txt.
        private static void SalvarTarefas()
        {
            try
            {
                var linhasParaSalvar = tarefas.Select(t => $"{t.Concluida},{t.Descricao}");
                File.WriteAllLines(NomeArquivo, linhasParaSalvar);
                Console.WriteLine("Tarefas salvas com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao salvar as tarefas: {ex.Message}");
            }
        }

        private static void ListarTarefas()
        {
            Console.WriteLine("\n--- Sua Lista de Tarefas ---");
            if (tarefas.Count == 0)
            {
                Console.WriteLine("Nenhuma tarefa na lista.");
            }
            else
            {
                for (int i = 0; i < tarefas.Count; i++)
                {
                    var tarefa = tarefas[i];
                    string status = tarefa.Concluida ? "[X]" : "[ ]";
                    Console.WriteLine($"{i + 1}. {status} {tarefa.Descricao}");
                }
            }
            Console.WriteLine("----------------------------\n");
        }

        private static void AdicionarTarefa()
        {
            Console.Write("\nDigite a descrição da nova tarefa: ");
            string descricao = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(descricao))
            {
                tarefas.Add(new Tarefa(descricao));
                Console.WriteLine("Tarefa adicionada com sucesso!\n");
            }
            else
            {
                Console.WriteLine("A descrição não pode ser vazia.\n");
            }
        }

        private static void MarcarComoConcluida()
        {
            ListarTarefas();
            Console.Write("Digite o número da tarefa para marcar como concluída: ");
            if (int.TryParse(Console.ReadLine(), out int numero) && numero > 0 && numero <= tarefas.Count)
            {
                tarefas[numero - 1].Concluida = true;
                Console.WriteLine("Tarefa marcada como concluída!\n");
            }
            else
            {
                Console.WriteLine("Número inválido.\n");
            }
        }

        private static void RemoverTarefa()
        {
            ListarTarefas();
            Console.Write("Digite o número da tarefa para remover: ");
            if (int.TryParse(Console.ReadLine(), out int numero) && numero > 0 && numero <= tarefas.Count)
            {
                tarefas.RemoveAt(numero - 1);
                Console.WriteLine("Tarefa removida com sucesso!\n");
            }
            else
            {
                Console.WriteLine("Número inválido.\n");
            }
        }
    }
}