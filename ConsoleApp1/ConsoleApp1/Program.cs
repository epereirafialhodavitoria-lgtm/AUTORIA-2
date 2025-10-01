
Console.WriteLine("Olá me informe a sua idade: ");
string entradaUsuario = Console.ReadLine();
int idade;
if (int.TryParse(entradaUsuario, out idade))

if (idade < 0)
{
    Console.WriteLine("Idade inválida. Por favor, digite um número não negativo");

}
else if (idade <= 12)
{
    Console.WriteLine("Categoria: Criança");

}
else if (idade <= 17)
{
    Console.WriteLine("Categoria: Adolescente");
}
else if (idade <= 59)
{
    Console.WriteLine("Categoria: Adulto");
}
else
{
    Console.WriteLine("Categoria : idoso");
}
else
{
    Console.WriteLine("Entrada inválida. Digite um número inteiro");
}