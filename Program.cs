using atividade_EAD_28._11;

// Pessoa pessoa = new Pessoa();

// Console.WriteLine("entre com seu nome");
// pessoa.nome = Console.ReadLine();

// Console.WriteLine("entre com sua idade");
// pessoa.idade = int.Parse(Console.ReadLine());

// pessoa.ExibirDados();

// Conta conta = new Conta();

// conta.Deposito = 100;
 
// Console.WriteLine("entre com o  valor que deseja sacar");
// conta.Saque = double.Parse(Console.ReadLine());

// conta.ExibirSaldo();

//  Console.WriteLine("vavlor restante é : " + conta.Saldo);


// Calculadora calculadora= new Calculadora();

// Console.WriteLine("entre com o valor de a");
// int a = int.Parse(Console.ReadLine()); 

// Console.WriteLine("entre com o valor de b");
// int b = int.Parse(Console.ReadLine());

// Console.WriteLine("a soma desses valor é " + calculadora.Somar(a,b));
// Console.WriteLine("a subtração desses valores é " + calculadora.Subtrair(a,b)); 
// Console.WriteLine("a multiplicação desses valores é " + calculadora.Multiplicar(a,b));  
// Console.WriteLine("a divisão desses valores é " + calculadora.Dividir(a,b));    



// Produto produto= new Produto();

// Console.WriteLine("entre com o nome do item");
// string item = Console.ReadLine();

// Console.WriteLine("entre com o valor do item");
// double valor = double.Parse(Console.ReadLine());

// Console.WriteLine("entre com a quantidade do item");
// int quantidade = int.Parse(Console.ReadLine());

// produto.nome = item;
// produto.preco = valor;
// produto.quantidade = quantidade;

// Console.WriteLine("o valor total desse item é " + produto.CalcularTotal());
Aluno aluno = new Aluno();

Console.WriteLine("Informe o nome do aluno:");
string nome = Console.ReadLine();

Console.WriteLine("Entre com a primeira nota dele:");
double nota1 = double.Parse(Console.ReadLine());

Console.WriteLine("Entre com a segunda nota dele:");
double nota2 = double.Parse(Console.ReadLine());


aluno.Nome = nome;
aluno.Nota1 = nota1;
aluno.Nota2 = nota2;

Console.WriteLine($"O aluno {aluno.Nome} está:");
aluno.CalcularMedia();
