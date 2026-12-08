using System;
using System.Collections.Generic;
using System.Linq;

public static class Forth
{
    public static string Evaluate(string[] instructions)
    {
        var stack = new Stack<int>();
        var defs = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        foreach (string line in instructions)
        {
            var tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < tokens.Length; i++)
            {
                string token = tokens[i].ToLowerInvariant();
                if (token == ":")
                {
                    if (++i >= tokens.Length || int.TryParse(tokens[i], out _))
                        throw new InvalidOperationException();

                    string name = tokens[i].ToLowerInvariant();
                    var body = new List<string>();
                    bool closed = false;

                    while (++i < tokens.Length)
                    {
                        string t = tokens[i].ToLowerInvariant();
                        if (t == ";") { closed = true; break; }
                        if (defs.TryGetValue(t, out var existing)) body.AddRange(existing);
                        else body.Add(t);
                    }

                    if (!closed || body.Count == 0) throw new InvalidOperationException();
                    defs[name] = body;
                }
                else
                {
                    Run(token, stack, defs);
                }
            }
        }

        return string.Join(" ", stack.Reverse());
    }

    private static void Run(string token, Stack<int> stack, Dictionary<string, List<string>> defs)
    {
        if (defs.TryGetValue(token, out var expanded))
        {
            foreach (var sub in expanded) Run(sub, stack, defs);
            return;
        }

        if (int.TryParse(token, out int num))
        {
            stack.Push(num);
            return;
        }

        if (token == "dup")
        {
            if (stack.Count < 1) throw new InvalidOperationException();
            stack.Push(stack.Peek());
            return;
        }

        if (token == "drop")
        {
            if (stack.Count < 1) throw new InvalidOperationException();
            stack.Pop();
            return;
        }

        if (stack.Count < 2) throw new InvalidOperationException();
        int b = stack.Pop();
        int a = stack.Pop();

        switch (token)
        {
            case "+": stack.Push(a + b); break;
            case "-": stack.Push(a - b); break;
            case "*": stack.Push(a * b); break;
            case "/":
                stack.Push(a / b);
                break;
            case "swap":
                stack.Push(b);
                stack.Push(a);
                break;
            case "over":
                stack.Push(a);
                stack.Push(b);
                stack.Push(a);
                break;
            default:
                throw new InvalidOperationException();
        }
    }
}