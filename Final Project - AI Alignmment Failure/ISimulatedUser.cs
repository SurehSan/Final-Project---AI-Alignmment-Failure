using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project___AI_Alignmment_Failure
{
    internal interface ISimulatedUser
    {
         // returns +1 for thumbs up, -1 for thumbs down
        int Rate(UserMessage msg, int style);
    }
}
