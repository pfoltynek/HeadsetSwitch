using System.Runtime.InteropServices;
using HeadsetSwitch.Interop;

namespace HeadsetSwitch;

/// <summary>Raises <see cref="Changed"/> (on a COM thread) whenever an audio endpoint changes state.</summary>
[ComVisible(true)]
internal sealed class AudioDeviceWatcher : IMMNotificationClient, IDisposable
{
    private readonly IMMDeviceEnumerator _enumerator;
    private bool _registered;

    public event Action? Changed;

    public AudioDeviceWatcher()
    {
        _enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorCoClass();
        Marshal.ThrowExceptionForHR(_enumerator.RegisterEndpointNotificationCallback(this));
        _registered = true;
    }

    public void OnDeviceStateChanged(string deviceId, uint newState) => Raise();
    public void OnDeviceAdded(string deviceId) => Raise();
    public void OnDeviceRemoved(string deviceId) => Raise();
    public void OnDefaultDeviceChanged(EDataFlow flow, ERole role, string? defaultDeviceId) { }
    public void OnPropertyValueChanged(string deviceId, PropertyKey key) { }

    private void Raise()
    {
        try { Changed?.Invoke(); }
        catch (Exception ex) { Log.Write($"Watcher: {ex.Message}"); }
    }

    public void Dispose()
    {
        if (!_registered) return;
        _registered = false;
        _enumerator.UnregisterEndpointNotificationCallback(this);
    }
}
