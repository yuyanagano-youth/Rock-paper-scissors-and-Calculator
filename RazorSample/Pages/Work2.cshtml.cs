using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorSample.Pages;

public class Work2Model : PageModel
{  
    [BindProperty]
    public string UserName { get; set; }
    public string ThanksMessage { get; set; }
    public void OnPostSend() 
    {
        if (!string.IsNullOrWhiteSpace(UserName))
        {
            ThanksMessage = $"{UserName}さん、回答ありがとうございます。"
        ;
        }
        else
        {
            ThanksMessage = $"文字を入力してください。";
        }
    }


}
