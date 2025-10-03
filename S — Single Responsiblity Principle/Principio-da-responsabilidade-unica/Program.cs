// See https://aka.ms/new-console-template for more information
using System.Xml.Linq;

Console.WriteLine("==== EXECUÇÃO ERRADA ====");

var usuarioErrado = new User
{
    Name = "Rodrigo",
    Email = "rodrigo@email.com"
};

// A mesma classe faz duas coisas: enviar email e salvar usuário
usuarioErrado.EnviarEmail(usuarioErrado.Email);
usuarioErrado.SalvarUsuario();

//---------------------------------------------------------------------------------------------------------------
Console.WriteLine("\n==== EXECUÇÃO CORRETA ====");

var usuarioCorreto = new UserSRP("Rodrigo", "rodrigo@email.com");

// Agora cada responsabilidade está em sua própria classe
var emailService = new EmailService();
emailService.EnviarEmail(usuarioCorreto.Email);

var repo = new UserRepository();
repo.SalvarUsuario(usuarioCorreto.Name);

//****************************************************************************************************************

//╭━━━╮  ╭━━━╮  ╭━━━╮  ╭━━━╮  ╭━━━╮  ╭━━━╮
//┃ E ┃  ┃ R ┃  ┃ R ┃  ┃ A ┃  ┃ D ┃  ┃ O ┃
//╰━━━╯  ╰━━━╯  ╰━━━╯  ╰━━━╯  ╰━━━╯  ╰━━━╯
// A classe User abaixo viola o Princípio da Responsabilidade Única, pois ela possui duas responsabilidades:
// Enviar e-mail e lidar com a persistência dos dados (SalvarUsuario).

class User
{
    public string Name { get; set; }
    public string Email { get; set; }
    
    public void EnviarEmail(string newEmail)
    {
        Console.WriteLine($"Email enviado para {newEmail}");
    }

    public void SalvarUsuario()
    {
        Console.WriteLine($"Usuário {Name} salvo no banco de dados.");
    }
}


//╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮ ╭━━━╮
//┃ C ┃ ┃ O ┃ ┃ R ┃ ┃ R ┃ ┃ E ┃ ┃ T ┃ ┃ O ┃
//╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯ ╰━━━╯

/* S - Princípio da Responsabilidade Única — Uma classe deve ter um, e somente um, motivo para mudar.

    Esse princípio declara que uma classe deve ser especializada em um único assunto e possuir apenas
        uma responsabilidade dentro do software, ou seja, a classe deve ter uma única tarefa ou ação para executar.

    Para aderir ao SRP, podemos separar essas responsabilidades em classes distintas:
*/

class UserSRP
{
    public UserSRP(string name, string email)
    {
        Name = name;
        Email = email;
    }
    
    public string Name { get; set; }
    public string Email { get; set; }    
}

class EmailService
{
    public void EnviarEmail(string newEmail)
    {
        Console.WriteLine($"Email enviado para {newEmail}");
    }
}

class UserRepository
{
    public void SalvarUsuario(string user)
    {
        Console.WriteLine($"Usuário {user} salvo no banco de dados.");
    }
}