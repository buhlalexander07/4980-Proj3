using System;
using System.Collections.Generic;
using UnityEngine;

public class TimerNotifier : IPublisher
{
    private GlobalTimer timer;
    private AnimalRecoveryTracker animalRecoveryTracker;
    private bool active;
    private List<EventInterval> activeEvents = new List<EventInterval>();
    private bool sentGameOver = false;

    void Start()
    {
        // Find the recovery tracker for the current day.
        animalRecoveryTracker = FindFirstObjectByType<AnimalRecoveryTracker>();

        if (TryGetComponent<GlobalTimer>(out timer) == false)
        {
            active = false;
        }
        else
        {
            SetActiveTimer(timer);
        }
    }

    void FixedUpdate()
    {
        if (active)
        {
            if (activeEvents != null)
            {
                for (int i = 0; i < activeEvents.Count; i++)
                {
                    if (Mathf.Abs(activeEvents[i].activationInterval - timer.GetElapsedTime()) <= Time.fixedDeltaTime)
                    {
                        NotifySubscribers(activeEvents[i].eventName);
                    }
                }
            }

            // End the day when the timer expires or all animals are recovered.
            bool allAnimalsRecovered = animalRecoveryTracker != null && animalRecoveryTracker.AreAllRecovered;

            if (!sentGameOver && (timer.IsGameOver() || allAnimalsRecovered))
            {
                sentGameOver = true;
                timer.StopTimer();

                Debug.Log(allAnimalsRecovered
                    ? "Sent game over: All animals recovered" 
                    : "Sent game over: Time expired");

                NotifySubscribers("gameover");
            }
        }
    }

    public void SetActiveTimer(GlobalTimer target)
    {
        timer = target;
        active = true;
    }

    private struct EventInterval
    {
        public String eventName;
        public float activationInterval;
    }

    public void addEventInterval(String name, float timeInterval)
    {
        activeEvents.Add(new EventInterval { eventName = name, activationInterval = timeInterval });
    }
}
