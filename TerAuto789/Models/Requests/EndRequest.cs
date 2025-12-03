// EndRequest.cs
namespace TerAuto789.Models.Requests
{
    internal class EndRequest : Request
    {
        public bool IsRunning => false;

        public void Work(string terminal, int num)
        {
           
        }
    }
}