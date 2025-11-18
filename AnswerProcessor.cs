using System.Collections.Generic;

public class AnswerProcessor
{
    private Dictionary<string, string> answers = new Dictionary<string, string>();

    public void SaveAnswer(string question, string answer)
    {
        answers[question] = answer;
    }

    public string GetReport()
    {
        string report = "Ваши ответы:\n\n";

        foreach (var pair in answers)
        {
            report += $"{pair.Key}: {pair.Value}\n";
        }

        return report;
    }
}