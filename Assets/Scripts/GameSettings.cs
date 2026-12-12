using System;
using UnityEngine;

public enum SettingType
{
    Music,
    Sound,
    Vibration
}

public static class GameSettings
{
    private const string MusicKey = "Settings_MusicOn";
    private const string SoundKey = "Settings_SoundOn";
    private const string VibrationKey = "Settings_VibrationOn";

    public static event Action Changed;

    public static bool MusicOn
    {
        get { return Read(MusicKey); }
    }

    public static bool SoundOn
    {
        get { return Read(SoundKey); }
    }

    public static bool VibrationOn
    {
        get { return Read(VibrationKey); }
    }

    public static bool Get(SettingType type)
    {
        return Read(KeyFor(type));
    }

    public static void Set(SettingType type, bool value)
    {
        PlayerPrefs.SetInt(KeyFor(type), value ? 1 : 0);
        PlayerPrefs.Save();

        if (Changed != null)
        {
            Changed();
        }
    }

    private static bool Read(string key)
    {
        return PlayerPrefs.GetInt(key, 1) == 1;
    }

    private static string KeyFor(SettingType type)
    {
        switch (type)
        {
            case SettingType.Music:
                return MusicKey;
            case SettingType.Sound:
                return SoundKey;
            default:
                return VibrationKey;
        }
    }
}