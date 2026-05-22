using FlexiWallWPF.Commands;

namespace FlexiWallWPF.ViewModel
{
    public interface IFlexiWallApplicationActions
    {
        FlexiWallActionCommand ActionCmd { get; }
        
        void TogglePropertyPanelVisibility();
        void ToggleFullScreen();
        void ToggleAppMinimized();
        void ToggleHelp();
        void ToggleLogVisibility();
        void Exit();
    }
}
