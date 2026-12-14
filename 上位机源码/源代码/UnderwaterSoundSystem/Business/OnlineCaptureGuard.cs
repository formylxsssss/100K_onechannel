using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LJS.Class;

namespace LJS.Business
{
    internal static class OnlineCaptureGuard
    {
        private const byte OnlineStartingMode = 0x01;
        private const byte OnlineRunningMode = 0x0B;

        internal static async Task<bool> EnsureStoppedAsync(Control owner, int version, Action<string> showStatus,
            CancellationToken cancellationToken = default)
        {
            var connection = DeviceConnectionManager.Instance;
            VerifyConnection(connection, version);
            byte[] state = connection.LastStatusFrame;
            if (state == null && !connection.HasLiveReceiver)
            {
                showStatus("等待设备上报采集状态…");
                for (int i = 0; i < 20 && state == null; i++)
                {
                    await Task.Delay(100, cancellationToken);
                    if (owner.IsDisposed) return false;
                    VerifyConnection(connection, version);
                    state = connection.LastStatusFrame;
                }
                if (state == null && !connection.HasLiveReceiver)
                    throw new IOException("未收到设备采集状态，请等待设备连接后重试。");
            }

            if (state?[2] == TimeHistoryTransfer.StorageActiveMode)
            {
                if (connection.HasLiveReceiver) connection.NotifyOnlineCaptureStopped();
                return true;
            }
            if (!connection.HasLiveReceiver && state?[2] != OnlineStartingMode && state?[2] != OnlineRunningMode)
                return true;

            if (MessageBox.Show(owner, "现在正在进行在线采集，要停止吗？", "停止在线采集",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                showStatus("已取消本次操作。");
                return false;
            }

            cancellationToken.ThrowIfCancellationRequested();
            VerifyConnection(connection, version);
            showStatus("正在停止在线采集，等待设备确认…");
            bool stopped = await connection.ConfirmOnlineStopAsync(version);
            if (owner.IsDisposed) return false;
            VerifyConnection(connection, version);
            if (!stopped)
            {
                showStatus("未收到在线采集停止确认，本次操作未执行。");
                return false;
            }
            connection.NotifyOnlineCaptureStopped();
            return true;
        }

        private static void VerifyConnection(DeviceConnectionManager connection, int version)
        {
            if (!connection.IsConnected)
                throw new IOException("设备尚未连接。");
            if (connection.ConnectionVersion != version)
                throw new IOException("设备连接已变化，请确认设备后重试。");
        }
    }
}
