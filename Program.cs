using DesafioPOO.Models;

// TODO: Realizar os testes com as classes Nokia e Iphone
Nokia n1 = new Nokia("123456", "3310", "123456789012345", 128);
Iphone ipho = new Iphone("654321", "12", "098765432109876", 256);

n1.Ligar();
n1.ReceberLigacao();
n1.InstalarAplicativo("WhatsApp");

ipho.Ligar();
ipho.ReceberLigacao();
ipho.InstalarAplicativo("Instagram");

Console.WriteLine("Pressione qualquer tecla para sair..."+ ipho.Numero);
Console.ReadKey();