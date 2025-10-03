// See https://aka.ms/new-console-template for more information
using System.Xml.Linq;

Console.WriteLine("==== EXECUÇÃO CORRETA ====");
ContaBancariaNew contaNew = new ContaPoupancaNew();
contaNew.Sacar(20); // Agora não quebra, comportamento consistente com a base

//---------------------------------------------------------------------------------------------------------------

Console.WriteLine("\n==== EXECUÇÃO ERRADA ====");
ContaBancaria conta = new ContaPoupanca();
conta.Sacar(2000); // QUEBRA o código, não funciona como a classe base

//****************************************************************************************************************

//╭━━━╮  ╭━━━╮  ╭━━━╮  ╭━━━╮  ╭━━━╮  ╭━━━╮
//┃ E ┃  ┃ R ┃  ┃ R ┃  ┃ A ┃  ┃ D ┃  ┃ O ┃
//╰━━━╯  ╰━━━╯  ╰━━━╯  ╰━━━╯  ╰━━━╯  ╰━━━╯

// Se você tem uma classe base e cria uma classe filha, qualquer código que funcione com a base
//      deve funcionar também com a filha, sem precisar mudar nada.

// A ideia é garantir coerência e previsibilidade no comportamento das classes derivadas.

class ContaBancaria
{
    public virtual void Sacar(double valor)
    {
        Console.WriteLine($"Saque de {valor} realizado");
    }
}

class ContaPoupanca : ContaBancaria
{
    public override void Sacar(double valor)
    {
        // Problema: lança exceção se o valor for maior que 1000
        if (valor > 1000)
        {
            Console.WriteLine("Não pode sacar mais de 1000\n");
            throw new InvalidOperationException("Não pode sacar mais de 1000");
        }
        Console.WriteLine($"Saque de {valor} em Conta Poupança realizado");
    }
}


//╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮
//┃ C ┃ ┃ O ┃ ┃ R ┃ ┃ R ┃ ┃ E ┃ ┃ T ┃ ┃ O ┃
//╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯

// L - Princípio da substituição de Liskov

// Uma classe derivada deve ser substituível por sua classe base.

class ContaBancariaNew
{
    public virtual bool Sacar(double valor)
    {
        Console.WriteLine($"Saque de {valor} realizado");
        return true; // indica sucesso
    }
}

class ContaPoupancaNew : ContaBancariaNew
{
    private double limiteSaque = 1000;

    public override bool Sacar(double valor)
    {
        if (valor > limiteSaque)
        {
            Console.WriteLine($"Saque de {valor} não permitido. Limite: {limiteSaque}");
            return false; // não lança exceção, apenas retorna false
        }

        Console.WriteLine($"Saque de {valor} em Conta Poupança realizado");
        return true;
    }
}