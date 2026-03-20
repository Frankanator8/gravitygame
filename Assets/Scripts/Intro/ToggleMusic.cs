using UnityEngine;

public class ToggleMusic : MonoBehaviour
{
    public void ToggleSound()
    {
        Settings.musicOn = !Settings.musicOn;
        Debug.Log("Sound toggled. Now soundOn = " + Settings.musicOn);
    }

    public void ToggleSFX()
    {
        Settings.sfxOn = !Settings.sfxOn;
        Debug.Log("SFX toggled. Now sfxOn = " + Settings.sfxOn);
    }
}
