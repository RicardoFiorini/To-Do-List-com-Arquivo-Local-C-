// Autor do Projeto: Ricardo Fiorini Cuato

namespace ToDoListApp
{
    // Esta classe representa uma única tarefa na nossa lista.
    public class Tarefa
    {
        public string Descricao { get; set; }
        public bool Concluida { get; set; }

        public Tarefa(string descricao, bool concluida = false)
        {
            Descricao = descricao;
            Concluida = concluida;
        }
    }
}