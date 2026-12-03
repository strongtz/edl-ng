namespace Qualcomm.EmergencyDownload.Transport;

public enum TransportBackend
{
    WindowsQud,
    Serial,
    LibUsb
}

public interface IQualcommTransport : IDisposable
{
    TransportBackend Backend { get; }

    int TimeoutMilliseconds { get; set; }

    int Read(byte[] buffer, int offset, int count);

    int Write(byte[] buffer, int offset, int count);

    void SendZeroLengthPacket();

    /// <summary>
    /// Consumes the zero-length packet a device sends after an IN transfer of
    /// <paramref name="transferLength"/> bytes that is a multiple of the endpoint's
    /// maximum packet size. Backends whose driver absorbs ZLPs do nothing.
    /// </summary>
    void ConsumeTrailingZeroLengthPacket(ulong transferLength)
    {
    }
}
