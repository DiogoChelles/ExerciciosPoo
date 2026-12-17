//* ********* Exercício 1 **********

// Pessoa p1 = new Pessoa();
// p1.Nome = "Ana";
// p1.Idade = 25;
// p1.Cidade = "São Paulo";

// Pessoa p2 = new Pessoa();
// p2.Nome = "Carlos";
// p2.Idade = 30;
// p2.Cidade = "Rio de Janeiro";

// p1.Apresentar();
// p2.Apresentar();

//* ********* Exercício 2 **********

// Calculadora calc = new Calculadora();
// Console.WriteLine(calc.Somar(10, 5));
// Console.WriteLine(calc.Subtrair(10, 5));
// Console.WriteLine(calc.Multiplicar(10, 5));
// Console.WriteLine(Calculadora.Dividir(10, 5));

// //* ********* Exercício 3 **********

// Console.WriteLine("--- Exercício 3 ---");
// Veiculo v = new Veiculo();
// v.Velocidade = 100;
// Console.WriteLine(v.Velocidade);
// v.Velocidade = 250;
// Console.WriteLine(v.Velocidade);
// v.Velocidade = -10;
// Console.WriteLine(v.Velocidade);
// v.Velocidade = 0;
// Console.WriteLine(v.Velocidade);
// v.Velocidade = 200;
// Console.WriteLine(v.Velocidade);

//* ******** Exercício 4 **********

// Funcionario f = new Funcionario();
// f.Nome = "Maria";
// f.Cargo = "Analista";
// f.DefinirSalarioInicial(3000);
// f.ConsultarSalario();
// f.AumentarSalario(10);
// f.ConsultarSalario();
// f.Salario = 5000;
// Explicação: a linha acima gera um erro de compilação, pois o set da propriedade "Salario" é privado.
// Só pode ser alterado dentro de "Funcionario", fora dela só é possível ler o valor.

//* ********* Exercício 5 **********

Livro l1 = new Livro();
Livro l2 = new Livro("Dom Casmurro");
Livro l3 = new Livro("Dom Casmurro", "Machado de Assis");
Livro l4 = new Livro("Dom Casmurro", "Machado de Assis", 256);
Console.WriteLine($"{l1.Titulo} | {l1.Autor} | {l1.NumeroPaginas}");
Console.WriteLine($"{l2.Titulo} | {l2.Autor} | {l2.NumeroPaginas}");
Console.WriteLine($"{l3.Titulo} | {l3.Autor} | {l3.NumeroPaginas}");
Console.WriteLine($"{l4.Titulo} | {l4.Autor} | {l4.NumeroPaginas}");

class Pessoa
{
    public string? Nome { get; set; }
    public int Idade { get; set; }
    public string? Cidade { get; set; }

    public void Apresentar()
    {
        Console.WriteLine($"Nome: {Nome}, Idade: {Idade}, Cidade: {Cidade}");
    }
}

class Calculadora
{
    public double Somar(double a, double b) => a + b;
    public double Subtrair(double a, double b) => a - b;
    public double Multiplicar(double a, double b) => a * b;
    public static double Dividir(double a, double b) => a / b;
}

class Veiculo
{
    private int _velocidade;

    public int Velocidade
    {
        get { return _velocidade; }
        set
        {
            if (value >= 0 && value <= 200)
                _velocidade = value;
        }
    }
}

class Funcionario
{
    public string? Nome { get; set; }
    public string? Cargo { get; set; }
    public decimal Salario { get; private set; }

    public void DefinirSalarioInicial(decimal salario)
    {
        Salario = salario;
    }

    public void AumentarSalario(decimal percentual)
    {
        Salario += Salario * percentual / 100;
    }

    public void ConsultarSalario()
    {
        Console.WriteLine($"Salário atual: {Salario:C}");
    }
}

class Livro
{
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int NumeroPaginas { get; set; }

    public Livro()
    {
        Titulo = "Sem título";
        Autor = "Desconhecido";
        NumeroPaginas = 0;
    }

    public Livro(string titulo)
    {
        Titulo = titulo;
    }

    public Livro(string titulo, string autor)
    {
        Titulo = titulo;
        Autor = autor;
    }

    public Livro(string titulo, string autor, int numeroPaginas)
    {
        Titulo = titulo;
        Autor = autor;
        NumeroPaginas = numeroPaginas;
    }
}
