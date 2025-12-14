namespace AdventOfCode.Year2015.Day20;

public class AoC201520
{
    static int input = 34000000;

    public object Part1() => Part1Impl();
    public object Part2() => Part2Impl();

    public static int Part1Impl()
    {
        // Use sieve approach: for each elf, add presents to houses they visit
        int limit = input / 10; // Upper bound estimate
        int[] presents = new int[limit];
        
        for (int elf = 1; elf < limit; elf++)
        {
            for (int house = elf; house < limit; house += elf)
            {
                presents[house] += elf * 10;
            }
        }
        
        for (int house = 1; house < limit; house++)
        {
            if (presents[house] >= input)
                return house;
        }
        return 0;
    }
    
    public static int Part2Impl()
    {
        // Use sieve approach with 50-house limit per elf
        int limit = input / 11; // Upper bound estimate
        int[] presents = new int[limit];
        
        for (int elf = 1; elf < limit; elf++)
        {
            int visited = 0;
            for (int house = elf; house < limit && visited < 50; house += elf)
            {
                presents[house] += elf * 11;
                visited++;
            }
        }
        
        for (int house = 1; house < limit; house++)
        {
            if (presents[house] >= input)
                return house;
        }
        return 0;
    }
}