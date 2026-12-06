using System;
using System.Collections.Generic;

public static class ProteinTranslation
{
    private static readonly Dictionary<string, string> Codons = new()
    {
        ["AUG"] = "Methionine",
        ["UUU"] = "Phenylalanine", ["UUC"] = "Phenylalanine",
        ["UUA"] = "Leucine", ["UUG"] = "Leucine",
        ["UCU"] = "Serine", ["UCC"] = "Serine", ["UCA"] = "Serine", ["UCG"] = "Serine",
        ["UAU"] = "Tyrosine", ["UAC"] = "Tyrosine",
        ["UGU"] = "Cysteine", ["UGC"] = "Cysteine",
        ["UGG"] = "Tryptophan",
        ["UAA"] = "STOP", ["UAG"] = "STOP", ["UGA"] = "STOP"
    };

    public static string[] Proteins(string strand)
    {
        var result = new List<string>();

        for (int i = 0; i < strand.Length; i += 3)
        {
            if (i + 3 > strand.Length)
                throw new ArgumentException("Incomplete codon");

            string codon = strand.Substring(i, 3);

            if (!Codons.TryGetValue(codon, out string? protein))
                throw new ArgumentException($"Invalid codon: {codon}");

            if (protein == "STOP")
                break;

            result.Add(protein);
        }

        return result.ToArray();
    }
}