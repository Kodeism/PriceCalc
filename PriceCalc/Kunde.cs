using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriceCalc
{
    public abstract class Kunde
    {
        public string Name { get; set; }
        public Kunde(string name)
        {
            Name = name;
        }
    }

    public class Student : Kunde
    {
        public Student(string name) : base(name)
        {
        }
    }
}
