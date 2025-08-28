using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace methodOverriding
{
    class parent
    {
        public virtual void show()
        {
            Console.WriteLine("i am parent");
        }
    }
    class child : parent
    {
        public override void show()
        {
            base.show();
            Console.WriteLine("i am from child");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            child c = new child();
            c.show();
            parent p= new parent();
            p.show();
            parent pp= new child();
            pp.show();
        }
    }
}
