class Guerreiro : Personagem
{
    public int DanoExtra { get; private set; }
    public int DanoFinal { get; private set; }
    public Guerreiro(string nome) : base(nome, 200)
    {

    }

    public override void AcaoEspecial(Personagem alvo)
    {
        ;
        if (Vida < 200)
        {
            DanoExtra = (200 - Vida) / 3;
            DanoFinal = DanoExtra + 20;
            Console.WriteLine($"{Nome} usou sua ação especial!! Realizando um ataque pesado!! causando parte de sua vida perdida no seu dano!!! o {alvo.Nome} sofrera {DanoExtra} a mais recebendo um total de {DanoFinal} de dano");
            alvo.ReceberDano(DanoFinal);
        }
        else
            Console.WriteLine($"Vida cheia");
    }

    public override void Atacar(Personagem alvo)
    {
        Console.WriteLine($"{Nome} atacou {alvo.Nome} causando 20 de dano");
        alvo.ReceberDano(20);
    }
}