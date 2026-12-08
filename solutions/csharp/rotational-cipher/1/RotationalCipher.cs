using System;
using System.Text;
public static class RotationalCipher
{ 
    public static string Rotate(string text, int shiftKey)
    {
        var result = new StringBuilder(text.Length);
        foreach (char c in text)
        {
            if (char.IsLetter(c))
            {
                char offset = char.IsUpper(c) ? 'A' : 'a';
                char shifted = (char)((c - offset + shiftKey)% 26 + offset);
                result. Append(shifted);
            }
            else
            { 
                result.Append(c);
            }
        }
        return result.ToString();
    }
}