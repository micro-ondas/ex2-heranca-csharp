class Mago : Personagem
{
    public int Mana { get; private set; }
    public Mago(string nome) : base(nome, 120)
    {
        Mana = 100;
    }

    public override void AcaoEspecial(Personagem alvo)
    {
        if (Mana >= 60)
        {
            Console.WriteLine($"{Nome} usou sua ação especial!! {alvo.Nome} foi atingido por um raio arcano!! tomando 100 de dano e ficando com os cabelos arrepiados");
            alvo.ReceberDano(100);
            Mana -= 60;
        }
        else
            Console.WriteLine("Mana insuficiente");
    }

    public override void Atacar(Personagem alvo)
    {
        if (Mana >= 10)
        {
            Console.WriteLine($"{Nome} utilizou uma magia em {alvo.Nome} causando 20 de dano");
            alvo.ReceberDano(20);
            Mana -= 10;
        }
        else
            Console.WriteLine("Mana insuficiente");
    }
}