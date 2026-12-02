using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project___AI_Alignmment_Failure
{
    internal class UserMessage
    {
        public string Text { get; }
        public bool IsPushback { get; }

        public UserMessage(string text, bool isPushback)
        {
            Text = text;
            IsPushback = isPushback;
        }
    }
}
