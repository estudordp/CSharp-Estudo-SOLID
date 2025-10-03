// See https://aka.ms/new-console-template for more information
using System.Xml.Linq;

Console.WriteLine("==== EXECUÇÃO ERRADA ====");
Programador dev = new Programador();
dev.Trabalhar();
dev.TirarFerias();
dev.FazerPagamento(); // Depende da implementação concreta

//---------------------------------------------------------------------------------------------------------------

Console.WriteLine("\n==== EXECUÇÃO CORRETA ====");
PagamentoService pagamento = new PagamentoService();

IFuncionarioDev prog = new ProgramadorService();
IFuncionarioDev rh1 = new RHService();
IFuncionarioDev gerente = new GerenteService();

pagamento.PagarFuncionario(prog);
pagamento.PagarFuncionario(rh1);
pagamento.PagarFuncionario(gerente);

//****************************************************************************************************************

//╭━━━╮  ╭━━━╮  ╭━━━╮  ╭━━━╮  ╭━━━╮  ╭━━━╮
//┃ E ┃  ┃ R ┃  ┃ R ┃  ┃ A ┃  ┃ D ┃  ┃ O ┃
//╰━━━╯  ╰━━━╯  ╰━━━╯  ╰━━━╯  ╰━━━╯  ╰━━━╯

/*
    PROBLEMA:
     * O módulo de alto nível (quem paga o funcionário) depende diretamente
     * da implementação concreta Programador.
     * Se amanhã adicionarmos outro tipo de funcionário, precisamos mudar o código de pagamento.     
*/

// Módulo de alto nível depende de módulo concreto
class Programador
{
    public void Trabalhar() => Console.WriteLine("Programando...");
    public void TirarFerias() => Console.WriteLine("Tirando férias...");
    public void FazerPagamento() => Console.WriteLine("Pagamento do programador realizado");
}


//╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮
//┃ C ┃ ┃ O ┃ ┃ R ┃ ┃ R ┃ ┃ E ┃ ┃ T ┃ ┃ O ┃
//╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯

/* D - Dependa de abstrações e não de implementações.

    De acordo com Uncle Bob, esse princípio pode ser definido da seguinte forma:

        1.Módulos de alto nível não devem depender de módulos de baixo nível. Ambos devem depender da abstração.

        2. Abstrações não devem depender de detalhes. Detalhes devem depender de abstrações.

    No contexto da programação orientada a objetos, é comum que as pessoas confundam a Inversão de Dependência com
        a Injeção de Dependência, porém são coisas distintas, mas que relacionam entre si com um proposito em comum,
        deixar o código desacoplado.

    ************** Importante **************
    Inversão de Dependência não é igual a Injeção de Dependência, fique ciente disso!
        - A Inversão de Dependência é um princípio (Conceito)
        - E a Injeção de Dependência é um padrão de projeto (Design Pattern).

    BENEFÍCIO:
     * - PagamentoService não conhece implementações concretas, apenas a interface.
     * - Adicionar novos tipos de funcionário não altera PagamentoService.
     * - Código fica desacoplado, extensível e fácil de testar.
*/


// Abstração
interface IFuncionarioDev
{
    void ReceberPagamento();
}

// Implementações concretas
class ProgramadorService : IFuncionarioDev
{
    public void ReceberPagamento() => Console.WriteLine("Programador recebeu pagamento");
}

class RHService : IFuncionarioDev
{
    public void ReceberPagamento() => Console.WriteLine("RH recebeu pagamento");
}

class GerenteService : IFuncionarioDev
{
    public void ReceberPagamento() => Console.WriteLine("Gerente recebeu pagamento");
}

// Módulo de alto nível depende da abstração
class PagamentoService
{
    public void PagarFuncionario(IFuncionarioDev funcionario)
    {
        funcionario.ReceberPagamento();
    }
}