
using FixMath.NET;

namespace Hero
{
    public class HeroData
    {
        public int id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public bool isHide { get; set; }
        public bool isAlive { get; set; }
        
        public Fix64 jumpPower { get; set; }
        public Fix64 kickPower { get; set; }
    }
}