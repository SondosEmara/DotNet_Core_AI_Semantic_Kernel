
using Microsoft.SemanticKernel;
using System.ComponentModel;

namespace SK_Dev_Native_Plugins.Plugins
{

    public class GetDateTime
    {
        //Best practise  do the function name "get_current_date_time"
        //Add Discription best practise
        [KernelFunction("get_current_date_time")]
        [Description("Get my current date and time with time zone")]
        [return: Description("date time formatted as dddd, MMMM dd, yyyy HH:mm:ss zzz")]
        public string GetCurrentDateTime()
        {
            Console.WriteLine("Enter!!!!!!!!!!!!!");
            return DateTime.Now.ToString("dddd, MMMM dd, yyyy HH:mm:ss zzz");
        }
    }
}
