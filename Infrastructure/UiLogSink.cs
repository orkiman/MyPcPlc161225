using System;
using Serilog.Core;
using Serilog.Events;
using MyPcPlc.Core.Interfaces;

namespace MyPcPlc.UI.Logging
{
    public class UiLogSink : ILogEventSink
    {
        private readonly IFormatProvider? _formatProvider;
        private readonly ILogViewerStore _logStore;

        public UiLogSink(IFormatProvider? formatProvider, ILogViewerStore logStore)
        {
            _formatProvider = formatProvider;
            _logStore = logStore;
        }

        public void Emit(LogEvent logEvent)
        {
            var message = logEvent.RenderMessage(_formatProvider);
            var timestamp = logEvent.Timestamp.ToString("HH:mm:ss.fff");
            _logStore.AddEntry($"[{timestamp}] [{logEvent.Level}] {message}");
        }
    }
}