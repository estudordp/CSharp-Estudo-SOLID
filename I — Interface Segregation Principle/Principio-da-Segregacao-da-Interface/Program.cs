// See https://aka.ms/new-console-template for more information
using System.Xml.Linq;

Console.WriteLine("==== EXECUÇÃO CORRETA ====");
Console.WriteLine("----Programador2----\n");
Programador2 dev2 = new Programador2();
dev2.Trabalhar();
dev2.TirarFerias();

Console.WriteLine("\n----RH----\n");
RH rh = new RH();
rh.Trabalhar();
rh.TirarFerias();
rh.FazerPagamento();

//---------------------------------------------------------------------------------------------------------------

Console.WriteLine("\n\n==== EXECUÇÃO ERRADA ====");
Console.WriteLine("----Programador1----\n");
Programador dev = new Programador();
dev.Trabalhar();
dev.TirarFerias();
dev.FazerPagamento(); // Quebra o código

//****************************************************************************************************************

//╭━━━╮  ╭━━━╮  ╭━━━╮  ╭━━━╮  ╭━━━╮  ╭━━━╮
//┃ E ┃  ┃ R ┃  ┃ R ┃  ┃ A ┃  ┃ D ┃  ┃ O ┃
//╰━━━╯  ╰━━━╯  ╰━━━╯  ╰━━━╯  ╰━━━╯  ╰━━━╯

// O Programador é forçado a implementar um método que não faz sentido (FazerPagamento).
// Isso viola o Interface Segregation Principle, que diz: “Não force classes a depender de métodos que não usam”.
// Resultado: código instável e sujeito a exceções inesperadas.

// Interface grande e genérica
interface IFuncionario
{
    void Trabalhar();
    void TirarFerias();
    void FazerPagamento();
}

class Programador : IFuncionario
{
    public void Trabalhar()
    {
        Console.WriteLine("Programando código...");
    }

    public void TirarFerias()
    {
        Console.WriteLine("Tirando férias...");
    }

    // Problema: programador não precisa fazer pagamentos, mas é obrigado a implementar
    public void FazerPagamento()
    {
        throw new NotImplementedException("Programador não faz pagamentos!");
    }
}


//╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮
//┃ C ┃ ┃ O ┃ ┃ R ┃ ┃ R ┃ ┃ E ┃ ┃ T ┃ ┃ O ┃
//╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯

// I - Uma classe não deve ser forçada a implementar interfaces e métodos que não irão utilizar.

// Esse princípio basicamente diz que é melhor criar interfaces mais específicas ao invés de termos uma única interface genérica.

// Interfaces pequenas e específicas
interface ITrabalhador
{
    void Trabalhar();
}

interface IFerias
{
    void TirarFerias();
}

interface IPagamento
{
    void FazerPagamento();
}

// Implementações específicas
class Programador2 : ITrabalhador, IFerias
{
    public void Trabalhar()
    {
        Console.WriteLine("Programando código...");
    }

    public void TirarFerias()
    {
        Console.WriteLine("Tirando férias...");
    }
}

class RH : ITrabalhador, IFerias, IPagamento
{
    public void Trabalhar()
    {
        Console.WriteLine("Gerenciando equipe...");
    }

    public void TirarFerias()
    {
        Console.WriteLine("Tirando férias...");
    }

    public void FazerPagamento()
    {
        Console.WriteLine("Pagando funcionário...");
    }
}