namespace Ex1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Допустим, есть список.
            // Тогда мы можем его сортировать с помощью компараторов.
            List<Monster> monsters = new()
            {
                new Monster { Health = 100, Damage = 10 },
                new Monster { Health = 50, Damage = 30 },
                new Monster { Health = 200, Damage = 5 },
                new Monster { Health = 100, Damage = 5 }
            };
            
            // Вариант 1 (по Health в нашем случае).
            monsters.Sort();

            Console.WriteLine("Sorted by Health:");
            for (int i = 0; i < monsters.Count; i++)
            {
                Console.WriteLine($"Monster {i + 1}: Health = {monsters[i].Health}, Damage = {monsters[i].Damage}");
            }

            // Вариант 2 (по Damage в нашем случае).
            monsters.Sort(new DamageComparer());

            Console.WriteLine("\nSorted by Damage:");
            for (int i = 0; i < monsters.Count; i++)
            {
                Console.WriteLine($"Monster {i + 1}: Health = {monsters[i].Health}, Damage = {monsters[i].Damage}");
            }
        }
    }

    // Вариант 1.
    public class Monster : IComparable<Monster>
    {
        public int Health { get; set; }
        public int Damage { get; set; }

        public int CompareTo(Monster? other)
        {
            // Особый случай.
            if (other == null) return 1;

            // Сравнение по здоровью.
            if (Health > other.Health) return 1; // 1 - мы после другого объекта.
            if (Health < other.Health) return -1; // -1 мы перед другим объектом.
            return 0; // иначе равно.
        }
    }

    // Вариант 2.
    public class DamageComparer : IComparer<Monster>
    {
        public int Compare(Monster? x, Monster? y)
        {
            // Особые случаи.
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            // Сравнение по урону.
            if (x.Damage > y.Damage) return 1;
            if (x.Damage < y.Damage) return -1;
            return 0; // Иначе равно.
        }
    }

    /*
     * Договорённости по возврату:
     * -1 - первый объект меньше второго
     * 1 - первый объект больше второго
     * 0 - объекты равны
     * 
     * В нашем примере, мы сортируем по возрастанию, то есть от меньшего к большему.
     * 
     * Чтобы реализовать сортировку по убыванию, 
     * нужно просто поменять местами return 1 и return -1 в сравнении полей.
     */
}
