using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorSample.Pages;

public class Work3Model : PageModel
{
    public string Message { get; set; }

    [BindProperty]
    public string Hand { get; set; }
    public string CpuHand { get; set; }
    public string Result { get; set; }

    public void OnGet()
    {
        Message = "じゃんけん";
    }
    public void OnPostSend() 
    {
        Message = "じゃんけん";

        string[] hands = { "グー", "チョキ", "パー" };
        CpuHand = hands[new Random().Next(3)];

        if (Hand == CpuHand)
        {
            Result = "引き分け（あいこ）です。";
        }
        else if ((Hand == "グー" && CpuHand == "チョキ") ||
                   (Hand == "チョキ" && CpuHand == "パー") ||
                   (Hand == "パー" && CpuHand == "グー"))
        {
            Result = "あなたの【勝ち】です！おめでとう！";
        }
        else
        {
            Result = "あなたの【負け】です。残念…。";
        }
    }
}

