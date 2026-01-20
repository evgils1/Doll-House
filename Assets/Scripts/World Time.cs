using System;
using UnityEngine;
namespace WorldTime
{


    public class WorldTime : MonoBehaviour
    {
        [SerializeField] private float dayLength;

    private TimeSpan currentTime;
        private float minuteLength => dayLength;
    }
}
