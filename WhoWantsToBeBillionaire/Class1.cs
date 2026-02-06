using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhoWantsToBeBillionaire
{
    public class Class1
    {
        public class Question
        {
            public string Text { get; set; }
            public string CorrectAnswer { get; set; }
            public List<string> Answers { get; set; } = new List<string>();
        }
    }
}
