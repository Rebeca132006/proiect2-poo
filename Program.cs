using System.Runtime.InteropServices;

namespace exercitiu2;
class Program
{
    static void Main(string[] args)
    {
        List<Carte>Carti= new List<Carte>();
        bool ruleaza=true;
        while(ruleaza)
        {
            Console.WriteLine("1.Adauga o carte noua:");
            Console.WriteLine("2.Afiseaza toate Cartile ");
            Console.WriteLine("3.Iesire");
            Console.WriteLine("Alege optiunea: ");
            string optiune=Console.ReadLine()!;
            if(optiune=="1")
            {
                Console.WriteLine("introdu numele autorului: ");
                string numAutor=Console.ReadLine()!;
                Console.WriteLine("introduceti nationalitatea auitorului: ");
                string natAutor=Console.ReadLine()!;
                Console.WriteLine("introdu titlul cartii: ");
                string titCarte=Console.ReadLine()!;
                Console.WriteLine("introdu anul aparitiei: ");
                int.TryParse(Console.ReadLine(),out int an );
                Autor a= new Autor(numAutor,natAutor);
                Carte c=new Carte(titCarte ,an,a);
                Carti.Add(c);
                Console.WriteLine("Carte adaugata cu scuces!\n");
            }
            else if(optiune=="2")
            {
                Console.WriteLine("Lista CARTILOR");
                foreach(Carte c in Carti)
                {
                    c.AfisareInformatii();
                }
            }
            else if(optiune=="3")
            {
                ruleaza=false;
            }

        }

    }

}
