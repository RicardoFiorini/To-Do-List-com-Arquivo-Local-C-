# To-Do List de Console com Persistência Local em C#

Uma aplicação de linha de comando (CLI) para gerenciamento de tarefas, desenvolvida em C#. Este projeto demonstra conceitos fundamentais de Programação Orientada a Objetos, manipulação de coleções (Listas) e operações de entrada/saída de arquivos (I/O) para persistência de dados.

## 🚀 Funcionalidades

* **Adicionar Tarefas**: Permite ao usuário adicionar novas tarefas à sua lista.
* **Listar Tarefas**: Exibe todas as tarefas, mostrando seu status (concluída ou pendente).
* **Marcar como Concluída**: Permite ao usuário marcar uma tarefa existente como finalizada.
* **Remover Tarefas**: Exclui uma tarefa da lista.
* **Persistência de Dados**:
    * **Carregamento Automático**: Ao iniciar, o programa carrega as tarefas salvas do arquivo `tarefas.txt`.
    * **Salvamento Automático**: Ao sair do programa, a lista atual de tarefas é salva automaticamente no mesmo arquivo.

## 🛠️ Estrutura do Projeto

* **`Tarefa.cs`**: Uma classe que representa o modelo de uma tarefa, contendo as propriedades `Descricao` e `Concluida`.
* **`Program.cs`**: Contém a lógica principal da aplicação, incluindo o menu interativo e os métodos para manipular as tarefas e os arquivos.
* **`tarefas.txt`**: Arquivo de texto simples, gerado automaticamente, que armazena os dados no formato `Concluida,Descricao` (ex: `true,Apresentar projeto C#`).

## ⚙️ Como Executar

Você precisará ter o [.NET SDK](https://dotnet.microsoft.com/download) instalado em sua máquina.

1.  **Clone o repositório:**
    ```bash
    git clone [https://github.com/seu-usuario/seu-repositorio.git](https://github.com/seu-usuario/seu-repositorio.git)
    ```
2.  **Navegue até o diretório do projeto:**
    ```bash
    cd seu-repositorio
    ```
3.  **Execute o programa:**
    Use o comando `dotnet run` para compilar e iniciar a aplicação.
    ```bash
    dotnet run
    ```

## 🎮 Exemplo de Uso

```
Tarefas carregadas com sucesso!

Escolha uma opção:
1. Listar todas as tarefas
2. Adicionar nova tarefa
3. Marcar tarefa como concluída
4. Remover tarefa
5. Salvar e Sair
Opção: 2

Digite a descrição da nova tarefa: Criar README para o projeto
Tarefa adicionada com sucesso!

Escolha uma opção:
...
Opção: 5
Tarefas salvas com sucesso!
```

---
**Desenvolvido por Ricardo Fiorini Cuato**