// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace MenMen.Background
{
    public static class MenMenEngineManager
    {
        private const string MUTEX_NAME = "Local\\MenMenEngineMutex";
        private const string STOP_EVENT_NAME = "Local\\MenMenEngineStopEvent";

        public static async Task StopIfRunningAsync(int timeout = 10000)
        {
            if (!Mutex.TryOpenExisting(MUTEX_NAME, out Mutex? existingMutex))
                return;

            using (existingMutex)
            {
                if (EventWaitHandle.TryOpenExisting(STOP_EVENT_NAME, out EventWaitHandle? eventWaitHandle))
                {
                    eventWaitHandle.Set();
                    eventWaitHandle.Dispose();
                }

                await Task.Run(() =>
                {
                    try
                    {
                        existingMutex.WaitOne();
                    }
                    catch (AbandonedMutexException)
                    {
                        return;
                    }
                });
            }
        }

        public static async Task<bool> MutexExists()
        {
            if (Mutex.TryOpenExisting(MUTEX_NAME, out Mutex? existingMutex))
            {
                existingMutex.Dispose();
                return true;
            }

            return false;
        }
    }
}
