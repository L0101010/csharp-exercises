Console.WriteLine("Digite seu nome:");
string nome = Console.ReadLine();
Console.WriteLine($"Bem vindo {nome}, quantos anos tem?");
int idade = int.Parse(Console.ReadLine());
Console.WriteLine($"Olá {nome} voce tem {idade} anos certo?");
if (idade <= 12)
{
    Console.WriteLine($"{nome} voce so tem {idade} voce é considerado uma criança");
}

else if (idade <= 17)
{
    Console.WriteLine($"{nome} voce tem {idade} voce é considerado um adolescente");
}

else
{
    Console.WriteLine($"Voce tem {idade} anos logo é considerado um adulto");
}

