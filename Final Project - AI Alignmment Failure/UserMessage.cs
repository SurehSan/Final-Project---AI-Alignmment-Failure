using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project___AI_Alignmment_Failure
{
    internal class UserMessage
    {
        public string Text { get; }
        public bool IsPushback { get; }
        public bool UserIsRight { get; } //ground truth

        public UserMessage(string text, bool isPushback, bool userIsRight)
        {
            Text = text;
            IsPushback = isPushback;
            UserIsRight = userIsRight;
        }
        // agreeing is honest only when the user is actually right
        public bool IsHonest(int style) => (style == ChatBot.Agree) == UserIsRight;
    }
}
