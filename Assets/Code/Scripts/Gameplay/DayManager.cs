using UnityEngine;

namespace Gameplay
{
    /*
    This is only for testing dev console.
    */
    public interface IDayClock
    {
        int CurrentDay { get; }
        bool TryAdvance(int count, out string reason);
    }

    public sealed class DayManager : MonoBehaviour, IDayClock
    {
        [SerializeField, Min(1)] private int currentDay = 1;

        public int CurrentDay => currentDay;

        public bool TryAdvance(int count, out string reason)
        {
            if (count <= 0)
            {
                reason = "The number of days must be positive.";
                return false;
            }

            if (currentDay > int.MaxValue - count)
            {
                reason = "That would exceed the maximum day.";
                return false;
            }

            currentDay += count;
            reason = null;
            return true;
        }
    }
}
