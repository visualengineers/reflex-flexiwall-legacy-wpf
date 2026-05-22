using System.Windows;
using FlexiWallWPF.Util;

namespace FlexiWallWPF.Commands
{
    public class FlexiWallActionArguments
    {
        public Point Position { get; set; }

        public FlexiWallActionState State { get; set; }

        public FlexiWallActionType Type { get; set; }
    }
}
