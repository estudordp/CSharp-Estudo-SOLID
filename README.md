# CSharp-Estudo-SOLID
Exemplos práticos de todos os princípios SOLID em C#, com demonstrações de código ERRADO e CORRETO.

# Princípios SOLID em C# - Exemplos Práticos

## Descrição
Este repositório demonstra os cinco **princípios SOLID** (Responsabilidade Única, Aberto/Fechado, Substituição de Liskov, Segregação de Interfaces e Inversão de Dependência) usando **aplicações de console em C#**. Cada princípio é implementado de duas formas:

- **ERRADO** – mostra código que **viola o princípio**.  
- **CORRETO** – mostra a implementação adequada seguindo o princípio.

Este projeto é ideal para aprender **boas práticas de programação orientada a objetos**, entendendo **desacoplamento, manutenibilidade e extensibilidade**.

---

## Visão Geral dos Princípios SOLID

1. **S – Princípio da Responsabilidade Única (SRP)**  
   Cada classe deve ter **apenas um motivo para mudar**.  
   - Errado: Uma classe cuida de dados, persistência e envio de e-mail.  
   - Correto: Separação em classes distintas para dados, repositório e serviço de e-mail.

2. **O – Princípio Aberto/Fechado (OCP)**  
   Entidades de software devem estar **abertas para extensão, mas fechadas para modificação**.  
   - Errado: Para adicionar novo comportamento é necessário alterar a classe existente.  
   - Correto: Uso de interfaces ou herança para adicionar novos comportamentos sem modificar código existente.

3. **L – Princípio da Substituição de Liskov (LSP)**  
   Subclasses devem ser **substituíveis por suas classes base**.  
   - Errado: Subclasse lança exceção, quebrando o comportamento da classe base.  
   - Correto: Subclasse respeita o contrato da classe base.

4. **I – Princípio da Segregação de Interfaces (ISP)**  
   Classes não devem ser obrigadas a implementar interfaces que **não utilizam**.  
   - Errado: Interface grande com métodos irrelevantes para algumas classes.  
   - Correto: Interfaces menores e específicas.

5. **D – Princípio da Inversão de Dependência (DIP)**  
   Módulos de alto nível devem **depender de abstrações, e não de implementações concretas**.  
   - Errado: Código de alto nível depende diretamente de uma classe concreta.  
   - Correto: Código depende de uma interface; classes concretas implementam a interface.

Errado: Interface grande com métodos irrelevantes para algumas classes.
Correto: Interfaces menores e específicas.
D – Princípio da Inversão de Dependência (DIP)
Módulos de alto nível devem depender de abstrações, e não de implementações concretas.

Errado: Código de alto nível depende diretamente de uma classe concreta.
Correto: Código depende de uma interface; classes concretas implementam a interface.