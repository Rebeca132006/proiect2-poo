using System;

namespace exercitiu2;

public class Carte
{
    public string Nume{get;set;}
    public int AnAparitie{get;set;}
    public Autor AutorCarte{get;set;}
    public Carte(string nume,int anaparitie,Autor autorcarte)
    {
        Nume=nume;
        AnAparitie=anaparitie;
        AutorCarte=autorcarte;
    }
    public void AfisareInformatii()
    {
        Console.WriteLine($"Cartea: {Nume}, a aparut in anul {AnAparitie}, este scrisa de {AutorCarte}");
    }
}
