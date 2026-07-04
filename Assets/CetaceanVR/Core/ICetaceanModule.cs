namespace CetaceanVR.Core
{
    public interface ICetaceanModule
    {
        void Initialize();
        void ResetModule();
        bool ValidateModule();
    }
}