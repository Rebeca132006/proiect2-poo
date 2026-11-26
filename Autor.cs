using System;
using System.Xml.Schema;

namespace exercitiu2;

public class Autor
{
    public string Nume {get;set;}
    public string Nationalitate{get;set;}
    public Autor(string nume,string nationalitate)
    {
        Nume=nume;
        Nationalitate=nationalitate;
    }

}
