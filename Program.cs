int vidaDragao;
int dano;
int escolha;
int turno;

Console.WriteLine("Bem vindo ao - Magic Dragons.");
Console.WriteLine("Nesse jogo, voce tem que usar recursos para vencer um dragao, ataque e faça escolhas inteligentes para vencer o jogo.");
Console.WriteLine("\n-----------------------");
vidaDragao = 100;
Console.WriteLine("Um dragao apareceu!! voce tem 5 turnos para derrota-lo.");

for(turno = 1; turno <=5; turno++)
{
    Console.WriteLine($"Turno, {turno}, - Vida do dragão:  ,{vidaDragao}");
    Console.WriteLine("Escolha: 1-Espada, 2-Magia, 3-Curar");
    escolha = int.Parse(Console.ReadLine());

    if(escolha == 1)
    {
        dano = 20;
        vidaDragao = vidaDragao - dano;
        Console.WriteLine("Golpe certeiro! -20HP");
    }

    else if(escolha == 2)
    {
        dano = 35;
        vidaDragao = vidaDragao -dano;
        Console.WriteLine("Explosão mágica! -35HP");
    }

    else
    {
        Console.WriteLine("Voce se curou, mas o dragao riu de voce");
    }
    if(vidaDragao <=0)
    {
        Console.WriteLine("Voce venceu!!");
    }

}   

if (vidaDragao > 0)
{
    Console.WriteLine("GAME OVER!");
}