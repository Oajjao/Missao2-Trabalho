# Relatório — Missão 2: Variáveis, Tipos e IDEs

## Parte D — Erros que ensinam

### Erro 1 — Atribuir string a int

**Trecho com erro:**
```csharp
int idade = "20";
```

**Mensagem do compilador:**
```
error CS0029: Não é possível converter implicitamente o tipo 'string' para 'int'
```

**O que entendi:**
O compilador não consegue colocar um texto dentro de uma variável que só aceita número inteiro. São tipos diferentes e C# não faz essa conversão sozinho.

**Como corrigi:**
```csharp
int idade = int.Parse(Console.ReadLine());
```
Usei `int.Parse()` para converter a string lida do console em número inteiro.

---

### Erro 2 — Atribuir número a bool

**Trecho com erro:**
```csharp
bool ativo = 1;
```

**Mensagem do compilador:**
```
error CS0029: Não é possível converter implicitamente o tipo 'int' para 'bool'
```

**O que entendi:**
Em C#, `bool` só aceita `true` ou `false`. Diferente de linguagens como C, o número 1 não equivale a `true` automaticamente.

**Como corrigi:**
```csharp
bool ativo = bool.Parse(Console.ReadLine());
```

---

### Erro 3 — Atribuir string a char

**Trecho com erro:**
```csharp
char inicialDoNome = "A";
```

**Mensagem do compilador:**
```
error CS0029: Não é possível converter implicitamente o tipo 'string' para 'char'
```

**O que entendi:**
`char` representa um único caractere e usa aspas simples (`'A'`). Aspas duplas (`"A"`) criam uma `string`, mesmo que tenha só uma letra. São tipos diferentes.

**Como corrigi:**
```csharp
char inicialDoNome = char.Parse(Console.ReadLine());
```

---

## Parte D — Experiência com IDEs

**Editor utilizado:** VS Code com a extensão C# Dev Kit

**C# Dev Kit no VS Code:**
Sim, instalei e funcionou. O IntelliSense apareceu com sugestões automáticas enquanto digitava, o que ajudou bastante a lembrar os nomes dos métodos como `Console.ReadLine()` e `int.Parse()`.

**Erros sublinhados antes de rodar:**
Sim, o VS Code sublinhava os erros em vermelho antes mesmo de eu tentar compilar. Isso foi útil porque consegui ver o problema direto na linha errada sem precisar rodar o programa.

**Rodar pelo terminal:**
Usei o terminal integrado do VS Code com `dotnet run`. Funcionou sem problemas.

**Sistema operacional:** Linux  
**Versão do .NET SDK:** 10.0
