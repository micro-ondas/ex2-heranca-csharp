class Arqueiro : Personagem
{
    public int Flechas { get; private set; }
    public Arqueiro(string nome) : base(nome, 150)
    {
        Flechas = 10;
    }

    public override void AcaoEspecial(Personagem alvo)
    {
        if (Flechas >= 2)
        {
            Console.WriteLine($"{Nome} usou sua ação especial!! acertando um tiro duplo! o {alvo.Nome} sofre dois ataques seguidos!! ");
            Atacar(alvo);
            Atacar(alvo);
        }
        else
            Console.WriteLine("Flechas insuficientes");
    }

    public override void Atacar(Personagem alvo)
    {
        if (Flechas >= 1)
        {
            Console.WriteLine($"{Nome} atirou em {alvo.Nome} causando 15 de dano");
            alvo.ReceberDano(15);
            Flechas -= 1;
        }
        else
            Console.WriteLine("Flechas esgotadas");
    }
}


