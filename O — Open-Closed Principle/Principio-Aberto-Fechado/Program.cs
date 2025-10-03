// See https://aka.ms/new-console-template for more information
using System.Xml.Linq;

Console.WriteLine("==== EXECUÇÃO ERRADA ====");
var errado = new Desconto();
Console.WriteLine("Natal: " + errado.CalcularDesconto(100, "Natal") + "%");

//---------------------------------------------------------------------------------------------------------------

Console.WriteLine("\n==== EXECUÇÃO CORRETA ====");
var calculadora = new CalculadoraDeDesconto();

Console.WriteLine("Natal: " + calculadora.Calcular(100, new DescontoNatal()) + "%");
Console.WriteLine("Páscoa: " + calculadora.Calcular(100, new DescontoPascoa()) + "%");

//****************************************************************************************************************

//╭━━━╮  ╭━━━╮  ╭━━━╮  ╭━━━╮  ╭━━━╮  ╭━━━╮
//┃ E ┃  ┃ R ┃  ┃ R ┃  ┃ A ┃  ┃ D ┃  ┃ O ┃
//╰━━━╯  ╰━━━╯  ╰━━━╯  ╰━━━╯  ╰━━━╯  ╰━━━╯

// Sempre que surgir um novo tipo de desconto, como "DiaDasMães" ou "Páscoa", será necessário
//      alterar diretamente esta classe para incluir mais um else if.

// Isso gera acoplamento e aumenta o risco de erros no código existente, pois qualquer mudança na
//      lógica central pode quebrar funcionalidades já implementadas.

// Além disso, torna o código menos flexível e menos extensível, já que não podemos adicionar novos
//      comportamentos de forma isolada, sem tocar na classe Desconto

// Exemplo: Agora temos que acrescentar masi um desconto para Páscoa
class Desconto
{
    public double CalcularDesconto(double valor, string tipoDesconto)
    {
        if (tipoDesconto == "Nenhum")
        {
            return 0;
        }
        else if (tipoDesconto == "Natal")
        {
            return valor * 0.1; // 10% de desconto
        }
        else if (tipoDesconto == "BlackFriday")
        {
            return valor * 0.05; // 5% de desconto
        }
        else if (tipoDesconto == "Pascoa")
        {
            return valor * 0.15; // 15% de desconto
        }   
        else
        {
            throw new ArgumentException("Tipo de desconto inválido");
        }
    }
}


//╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮
//┃ C ┃ ┃ O ┃ ┃ R ┃ ┃ R ┃ ┃ E ┃ ┃ T ┃ ┃ O ┃
//╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯

// O - Princípio Aberto-Fechado

// Objetos ou entidades devem estar abertos para extensão, mas fechados para modificação, ou seja, quando
//      novos comportamentos e recursos precisam ser adicionados no software, devemos estender e não alterar o código fonte original.

// Interface para descontos
interface IDesconto
{
    double Calcular(double valor);
}

// Implementações específicas
class SemDesconto : IDesconto
{
    public double Calcular(double valor) => 0;
}

class DescontoNatal : IDesconto
{
    public double Calcular(double valor) => valor * 0.10;
}

class DescontoBlackFriday : IDesconto
{
    public double Calcular(double valor) => valor * 0.05;
}

class DescontoPascoa : IDesconto
{
    public double Calcular(double valor) => valor * 0.15;
}

// Contexto que aplica o desconto
class CalculadoraDeDesconto
{
    public double Calcular(double valor, IDesconto desconto)
    {
        return desconto.Calcular(valor);
    }
}
