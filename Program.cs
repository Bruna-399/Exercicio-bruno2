namespace estudocsharp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("CALCULAR PARCELAMENTO");
        Console.WriteLine("===================");

        Console.WriteLine("Digite o valor total da compra: ");
        double total = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite a quantidade de parcelas: ");
        int parcelas = int.Parse(Console.ReadLine());

        double valorParcela = total / parcelas;

        Console.WriteLine($"Sua compra de R$ {total} em {parcelas}x de R$ {valorParcela} foi concluída");
    }
}










