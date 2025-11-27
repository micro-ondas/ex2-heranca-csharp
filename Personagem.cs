abstract class Personagem
{
    public string Nome { get; }
    public int Vida { get; private set; }

    public Personagem(string nome, int vida)
    {
        Vida = vida;
        Nome = nome;
    }
    public void ReceberDano(int dano)
    {
        Vida -= dano;
        if (Vida < 0)
            Vida = 0;
    }
    public abstract void Atacar(Personagem alvo);
    public abstract void AcaoEspecial(Personagem alvo);
}