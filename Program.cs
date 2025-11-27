class Program
{

    private static void Main(string[] args)
    {
        var a = new Arqueiro("ana");
        var g = new Guerreiro("esquilo");
        var m = new Mago("bobo");

        g.AcaoEspecial(m);

        a.Atacar(g);
        g.Atacar(m);
        m.Atacar(a);

        a.AcaoEspecial(g);
        g.AcaoEspecial(m);
        m.AcaoEspecial(g);

        g.AcaoEspecial(a);
    }
}