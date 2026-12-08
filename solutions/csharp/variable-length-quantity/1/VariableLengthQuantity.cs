using System;
using System.Collections.Generic;

public static class VariableLengthQuantity
{
    public static uint[] Encode(uint[] numbers)
    {
        var result = new List<uint>();

        foreach (uint number in numbers)
        {
            var chunks = new List<uint>();
            uint value = number;

            
            chunks.Add(value & 0x7Fu);
            value >>= 7;

            
            while (value > 0)
            {
                chunks.Add((value & 0x7Fu) | 0x80u);
                value >>= 7;
            }

            
            chunks.Reverse();
            result.AddRange(chunks);
        }

        return result.ToArray();
    }

    public static uint[] Decode(uint[] bytes)
    {
        var result = new List<uint>();
        uint current = 0;
        bool inProgress = false;

        foreach (uint b in bytes)
        {
            
            if (current > 0x01FFFFFFu)
            {
                throw new InvalidOperationException("Переповнення 32-бітного числа.");
            }

            current = (current << 7) | (b & 0x7Fu);
            inProgress = true;

            
            if ((b & 0x80u) == 0)
            {
                result.Add(current);
                current = 0;
                inProgress = false;
            }
        }

        
        if (inProgress)
        {
            throw new InvalidOperationException("Незавершена послідовність байтів.");
        }

        return result.ToArray();
    }
}