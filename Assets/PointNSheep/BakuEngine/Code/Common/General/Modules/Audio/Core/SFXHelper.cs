using FMODUnity;
using UnityEngine;

namespace PointNSheep.BakuEngine.Audio.Core
{
    public class SFXHelper
    {
        public static void PlaySound(string path)
        {
            RuntimeManager.PlayOneShot(path);
        }
        public static void PlaySound(string path, Vector3 position)
        {
            RuntimeManager.PlayOneShot(path,position);
        }
    }
}