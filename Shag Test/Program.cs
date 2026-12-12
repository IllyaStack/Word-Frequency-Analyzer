using System;
using static System.Console;
using System.Collections.Generic;
using System.IO;
using System.Linq;

interface IWord
{
    string Get_Word();    
    int Get_Word_Count { get; }
}

class WordFrequence : IWord
{
    private string word;
    private int count;

    public WordFrequence(string word)
    {
        this.word = word;
        this.count = 0;
    }
    public string Get_Word()
    {
        return word;
    }
    public int Get_Word_Count
    {
        get { return count; }
    }
    public static WordFrequence operator ++(WordFrequence fw)
    {
        fw.count++;
        return fw;
    }
    public override string ToString()
    {
        return $"{word}:{count}";
    }
}

class DictionaryFrequence
{
    private Dictionary<string, int> Dic;
    public DictionaryFrequence(){ Dic = new Dictionary<string, int>();}

    public void ReadFromFile(string filename)
    {
        string txt = File.ReadAllText(filename);
        char[] del = { (char)DelimiterChars.Space, (char)DelimiterChars.Point, (char)DelimiterChars.Pkoma, (char)DelimiterChars.NewLine };
        string[] words = txt.Split(del, StringSplitOptions.RemoveEmptyEntries);

        foreach (var word in words)
        {
            string lWord = word.ToLower();
            if (Dic.ContainsKey(lWord))
                Dic[lWord]++;
            else
                Dic[lWord] = 1;
        }
    }

    public void SaveResultsToFile(string file_name)
    {
        using (StreamWriter writer = new StreamWriter(file_name))
        {
            writer.WriteLine($"Global count of word`s: {Dic.Sum(x => x.Value)}");
            foreach (var vok in Dic)
                writer.WriteLine($"\t{vok.Key}: {vok.Value}");
        }
    }

    public int this[string word]
    {
        get{ return Dic.ContainsKey(word) ? Dic[word] : 0;}
    }
    public void Print()
    {
        Action<string, int> printAction = (word, count) => WriteLine($"\t{word}: {count}");
        foreach (var vok in Dic)
            printAction(vok.Key, vok.Value);
    }
    public WordFrequence[] ToWordFrequence()
    {
        return Dic.Select(vok => {
            WordFrequence fw = new WordFrequence(vok.Key);
            for (int i = 0; i < vok.Value; i++) ++fw;
            return fw;
        }).ToArray();
    }

    public override string ToString(){return string.Join("\n", Dic.Select(vok => $"{vok.Key}: {vok.Value}"));}
}

enum DelimiterChars
{
    Space = ' ',
    Point = '.',
    Pkoma = ';',
    NewLine = '\n'
}

class ProcessDictionary
{
    public void SortAlphabet(WordFrequence[] FW)
    {
        Array.Sort(FW, (a, b) => string.Compare(a.Get_Word(), b.Get_Word(), StringComparison.Ordinal));
    }

    public WordFrequence[] SortFrequence(DictionaryFrequence df)
    {
        WordFrequence[] FW = df.ToWordFrequence();
        Array.Sort(FW, (a, b) => b.Get_Word_Count.CompareTo(a.Get_Word_Count));
        return FW;
    }

    public WordFrequence[] SortAlphabetLINQ(WordFrequence[] FW)
    {
        return FW.OrderByDescending(w => w.Get_Word()).ToArray();
    }
}
class Program
{
    static void Main(string[] args)
    {
        string infile = "input.txt";
        if (!File.Exists(infile)){
            WriteLine($"file '{infile}' not exist or not in a visible directory!");  return;
        }

        DictionaryFrequence df = new DictionaryFrequence();
        df.ReadFromFile(infile);
        WriteLine("Word frequency: ");
        df.Print();
        df.SaveResultsToFile("output.txt");
        ProcessDictionary pd = new ProcessDictionary();
        WordFrequence[] wordFreqs = df.ToWordFrequence();
        //Sorting
        pd.SortAlphabet(wordFreqs);
        WriteLine("\n----------------------\n\nSorted alphabetically: ");
        foreach (var wf in wordFreqs)
            WriteLine(wf);
        WordFrequence[] sortedByFreq = pd.SortFrequence(df);
        WriteLine("\nSorted by frequency: ");
        foreach (var wf in sortedByFreq)
            WriteLine(wf);
        WordFrequence[] sortedByAlphabetDesc = pd.SortAlphabetLINQ(wordFreqs);
        WriteLine("\nSorted alphabetically (decrease): ");
        foreach (var wf in sortedByAlphabetDesc)
            WriteLine(wf);
    }
}
//made by Sobotovych Illya.