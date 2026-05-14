using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorSample.Pages;

public class Work4Model : PageModel
{
    [BindProperty]
    public double Num1 { get; set; }

    [BindProperty]
    public double Num2 { get; set; }

    public bool DivisionByZero { get; set; } = false;

    public double Answer { get; set; }
    public bool ShowResult { get; set; } = false;

    public void OnPostAdd() 
    {
        Answer = Num1 + Num2;
        ShowResult = true;
    }
    public void OnPostSub()
    { 
        Answer = Num1 - Num2;
        ShowResult = true;
    }
    public void OnPostMul()
    {
        Answer = Num1 * Num2;
        ShowResult = true;
    }
    public void OnPostDiv()
    {
        if (Num2 != 0)
        {
            Answer = Num1 / Num2;
            ShowResult = true;
        }
        else
        {
            DivisionByZero = true;
        }
    }
}

