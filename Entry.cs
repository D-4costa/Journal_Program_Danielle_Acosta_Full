using System;

public class Entry
{
    public string Prompt { get; set; }
    public string Response { get; set; }
    public string Mood { get; set; }
    public DateTime Date { get; set; }

    public Entry(string prompt, string response, string mood)
    {
        Prompt = prompt;
        Response = response;
        Mood = mood;
        Date = DateTime.Now;
    }

    public override string ToString()
    {
        return $"[{Date}] (Mood: {Mood})\nPrompt: {Prompt}\nResponse: {Response}\n";
    }
}
