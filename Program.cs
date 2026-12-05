int numero;

Console.WriteLine("--- Entrada Válida ---\n");

Console.Write("Digite um número entre 1 e 9 (ou 0 para cancelar)...: ");
numero = Convert.ToInt32(Console.ReadLine());

while (numero < 0 || numero > 9)
{
    Console.WriteLine("Número invalido!");
    Console.Write("Digite novamente: ");
    numero = Convert.ToInt32(Console.ReadLine());
}

if (numero > 0)
{
    Console.WriteLine($"Número escolhido: {numero}");
}
else
{
    Console.WriteLine("Voce cancelou a operação.");
}

Console.WriteLine("\nVolte sempre!");