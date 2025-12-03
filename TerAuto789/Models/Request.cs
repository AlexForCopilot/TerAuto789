// Request.cs
namespace TerAuto789.Models
{
    public interface Request
    {
        bool IsRunning { get; }
        void Work(string terminal, int num);
    }
}