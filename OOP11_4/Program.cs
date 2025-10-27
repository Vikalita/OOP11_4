using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP11_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player("Alisa", 8, 90);
            player.TakeDamage(60);
            player.TakeDamage(30);
        }
    }
}
