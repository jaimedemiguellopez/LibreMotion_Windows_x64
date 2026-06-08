using System;
using System.IO;
using UnityEngine;

public class ConfigReader
{
    public string Endpoint { get; private set; } = "";
    public string ApiKey { get; private set; } = "";
    public int FramesPerFile { get; private set; } = 150;
    public int FrameRate { get; private set; } = 72;
    public bool HandTracking { get; private set; } = true;
    public bool PrimaryButton { get; private set; } = true;
    public bool SecondaryButton { get; private set; } = true;
    public bool Grip { get; private set; } = true;
    public bool Trigger { get; private set; } = true;
    public bool Joystick { get; private set; } = true;

    public void ReadConfig()
    {
        string path = Path.Combine(Application.persistentDataPath, "initialConfig.json");

        if (!File.Exists(path))
        {
            Debug.LogWarning("ConfigReader: no se encontro initialConfig.json en " + path + ", usando valores por defecto");
            return;
        }

        string json = File.ReadAllText(path);
        var data = JsonUtility.FromJson<ConfigData>(json);

        if (!string.IsNullOrEmpty(data.Endpoint)) Endpoint = data.Endpoint;
        if (!string.IsNullOrEmpty(data.ApiKey)) ApiKey = data.ApiKey;
        if (data.FramesPerFile > 0) FramesPerFile = data.FramesPerFile;
        if (data.FrameRate > 0) FrameRate = data.FrameRate;
        HandTracking = data.HandTracking;
        PrimaryButton = data.PrimaryButton;
        SecondaryButton = data.SecondaryButton;
        Grip = data.Grip;
        Trigger = data.Trigger;
        Joystick = data.Joystick;

        Debug.Log("ConfigReader: configuracion cargada desde " + path);
        Debug.Log("ConfigReader: Endpoint=" + Endpoint + " | FramesPerFile=" + FramesPerFile + " | HandTracking=" + HandTracking);
    }

    public uint GetFeatureFlagsBitmask()
    {
        uint flags = 0;
        if (HandTracking) flags |= (1u << 0);
        if (PrimaryButton) flags |= (1u << 1);
        if (SecondaryButton) flags |= (1u << 2);
        if (Grip) flags |= (1u << 3);
        if (Trigger) flags |= (1u << 4);
        if (Joystick) flags |= (1u << 5);
        return flags;
    }

    [Serializable]
    private class ConfigData
    {
        public string Endpoint;
        public string ApiKey;
        public int FramesPerFile;
        public int FrameRate;
        public bool HandTracking;
        public bool PrimaryButton;
        public bool SecondaryButton;
        public bool Grip;
        public bool Trigger;
        public bool Joystick;
    }
}