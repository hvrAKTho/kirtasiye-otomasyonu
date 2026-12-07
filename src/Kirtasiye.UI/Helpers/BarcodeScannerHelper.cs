using System.Diagnostics;
using System.Text;

namespace Kirtasiye.UI.Helpers;

public sealed class BarcodeScannerHelper
{
    private readonly int _maxCharIntervalMs;
    private readonly int _minBarcodeLength;
    private readonly StringBuilder _buffer = new();
    private long _lastKeyTimestamp;

    public event Action<string>? BarcodeScanned;

    public BarcodeScannerHelper(int maxCharIntervalMs = 60, int minBarcodeLength = 4)
    {
        if (maxCharIntervalMs <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxCharIntervalMs), "Karakter aralığı 0'dan büyük olmalıdır.");
        }

        if (minBarcodeLength <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minBarcodeLength), "Minimum barkod uzunluğu 0'dan büyük olmalıdır.");
        }

        _maxCharIntervalMs = maxCharIntervalMs;
        _minBarcodeLength = minBarcodeLength;
    }

    public bool ProcessKeyPress(char keyChar, Control? activeControl)
    {
        if (activeControl is TextBoxBase && activeControl.Tag?.ToString() != "BarcodeInput")
        {
            ResetBuffer();
            return false;
        }

        var now = Stopwatch.GetTimestamp();
        if (_lastKeyTimestamp != 0)
        {
            var elapsedMs = Stopwatch.GetElapsedTime(_lastKeyTimestamp, now).TotalMilliseconds;
            if (elapsedMs > _maxCharIntervalMs)
            {
                _buffer.Clear();
            }
        }

        if (keyChar == '\r' || keyChar == '\n')
        {
            var scanned = _buffer.ToString().Trim();
            ResetBuffer();

            if (scanned.Length >= _minBarcodeLength)
            {
                BarcodeScanned?.Invoke(scanned);
                return true;
            }

            return false;
        }

        if (char.IsControl(keyChar))
        {
            return false;
        }

        _buffer.Append(keyChar);
        _lastKeyTimestamp = now;
        return false;
    }

    public void ResetBuffer()
    {
        _buffer.Clear();
        _lastKeyTimestamp = 0;
    }
}
