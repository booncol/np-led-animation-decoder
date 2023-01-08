using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace NpLedAnimationDecoder
{
    public sealed class LedAnimationPlayer : IDisposable
    {
        private readonly object _thisLock = new object();
        private TimeSpan _baseCurrentTime;
        private DateTime _baseDateTime = DateTime.Now;
        private CancellationTokenSource _cts;
        private Task _task;
        private double _speed;

        public event EventHandler<LedAnimationFrameEventArgs> Frame;
        public event EventHandler Completed;

        public LedAnimationPlayer(LedAnimationDecoder decoder)
        {
            Decoder = decoder;
        }

        public LedAnimationDecoder Decoder
        {
            get;
        }

        public TimeSpan CurrentTime
        {
            get;
            private set;
        }

        public AnimationState State
        {
            get;
            private set;
        }

        public bool IsStarted => State != AnimationState.Stopped;

        public bool IsPaused => State == AnimationState.Paused;

        public bool IsLooped
        {
            get;
            private set;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SeekTo(TimeSpan time)
        {
            if (Decoder == null)
            {
                return false;
            }

            lock (_thisLock)
            {
                Decoder.SeekTo(time, IsLooped);

                _baseDateTime = DateTime.Now;
                _baseCurrentTime = time;
                CurrentTime = time;
            }

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SeekTo(int frameNumber)
        {
            if (Decoder == null)
            {
                return false;
            }

            var time = TimeSpan.FromMilliseconds(frameNumber * 1000.0 / Decoder.FrameRate);

            lock (_thisLock)
            {
                Decoder.SeekTo(frameNumber, IsLooped);

                _baseDateTime = DateTime.Now;
                _baseCurrentTime = time;
                CurrentTime = time;
            }

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Play(double speed = 1.0)
        {
            return Play(CurrentTime, false, speed);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Play(bool looped = false, double speed = 1.0)
        {
            return Play(CurrentTime, looped);
        }

        public bool Play(TimeSpan time, bool looped = false, double speed = 1.0)
        {
            if (Decoder == null)
            {
                return false;
            }

            lock (_thisLock)
            {
                if (State != AnimationState.Stopped)
                {
                    return false;
                }

                Decoder.SeekTo(time, looped);

                State = AnimationState.Playing;
                IsLooped = looped;
                _baseDateTime = DateTime.Now;
                _baseCurrentTime = CurrentTime;
                _speed = speed;

                _cts = new CancellationTokenSource();
                _task = new Task(PlayerTask, _cts.Token, TaskCreationOptions.DenyChildAttach | TaskCreationOptions.LongRunning);
                _task.Start();
            }

            return true;
        }

        public bool Play(int frameNumber, bool looped = false, double speed = 1.0)
        {
            if (Decoder == null)
            {
                return false;
            }

            lock (_thisLock)
            {
                if (State != AnimationState.Stopped)
                {
                    return false;
                }

                Decoder.SeekTo(frameNumber, looped);

                State = AnimationState.Playing;
                IsLooped = looped;
                _baseDateTime = DateTime.Now;
                _baseCurrentTime = CurrentTime;
                _speed = speed;

                _cts = new CancellationTokenSource();
                _task = new Task(PlayerTask, _cts.Token, TaskCreationOptions.DenyChildAttach | TaskCreationOptions.LongRunning);
                _task.Start();
            }

            return true;
        }

        public bool Resume()
        {
            if (Decoder == null)
            {
                return false;
            }

            lock (_thisLock)
            {
                if (State != AnimationState.Paused)
                {
                    return false;
                }

                _baseDateTime = DateTime.Now;
                _baseCurrentTime = CurrentTime;
                State = AnimationState.Playing;
            }

            return true;
        }

        public bool Pause()
        {
            if (Decoder == null)
            {
                return false;
            }

            lock (_thisLock)
            {
                if (State != AnimationState.Playing)
                {
                    return false;
                }

                State = AnimationState.Paused;
            }

            return true;
        }

        public bool Stop()
        {
            if (Decoder == null)
            {
                return false;
            }

            lock (_thisLock)
            {
                if (State == AnimationState.Stopped)
                {
                    return false;
                }

                try
                {
                    _cts.Cancel();
                    _task.Wait();
                    _task = null;
                    _cts.Dispose();
                    _cts = null;
                }
                catch
                {
                    /* */
                }

                CurrentTime = TimeSpan.Zero;
                State = AnimationState.Stopped;
            }

            return true;
        }

        private void PlayerTask()
        {
            try
            {
                do
                {
                    try
                    {
                        if (State != AnimationState.Playing)
                        {
                            _cts.Token.WaitHandle.WaitOne(4);
                            continue;
                        }

                        ILedFrame frame = Decoder.ReadFrame();
                        if (frame == null)
                        {
                            if (IsLooped)
                            {
                                Decoder.SeekTo(0);
                                frame = Decoder.ReadFrame();
                                if (frame == null)
                                {
                                    Task.Run(() => Completed?.Invoke(this, EventArgs.Empty));
                                    break;
                                }

                                _baseDateTime = DateTime.Now;
                                _baseCurrentTime = CurrentTime = TimeSpan.Zero;
                            }
                            else
                            {
                                Task.Run(() => Completed?.Invoke(this, EventArgs.Empty));
                                break;
                            }
                        }

                        UpdateCurrentTime();
                        while (frame.Time > CurrentTime && !_cts.Token.WaitHandle.WaitOne((int)Math.Max((frame.Time - CurrentTime).TotalMilliseconds, 1)))
                        {
                            UpdateCurrentTime();
                        }

                        _cts.Token.ThrowIfCancellationRequested();
                        Frame?.Invoke(this, new LedAnimationFrameEventArgs(frame));
                    }
                    catch (TaskCanceledException)
                    {
                        if (_cts.IsCancellationRequested)
                        {
                            throw;
                        }
                    }
                    catch
                    {
                        /* */
                    }
                }
                while (!_cts.IsCancellationRequested);

            }
            catch (TaskCanceledException)
            {
                /* */
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void UpdateCurrentTime()
        {
            CurrentTime = TimeSpan.FromMilliseconds(_baseCurrentTime.TotalMilliseconds + (DateTime.Now - _baseDateTime).TotalMilliseconds * _speed);
        }

        #region IDisposable

        ~LedAnimationPlayer()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            if (!disposing)
            {
                return;
            }

            Stop();
        }

        #endregion
    }

    public class LedAnimationFrameEventArgs : EventArgs
    {
        public LedAnimationFrameEventArgs(ILedFrame frame)
        {
            Frame = frame;
        }

        public ILedFrame Frame
        {
            get;
        }
    }
}
