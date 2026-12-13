using System;

namespace Morse
{
    // 순수 C# 판정 로직 (UnityEngine 비의존 → 유닛 테스트 가능).
    // 초 단위 타임스탬프를 Press/Release/Tick으로 흘려 넣으면 단타/장타/글자 경계를 판정한다.
    public class MorseInputCapture
    {
        public float NoiseThreshold = 0.05f;    // 이보다 짧은 누름은 노이즈로 무시
        public float DotDashThreshold = 0.25f;  // 누른 길이 경계: 이하=단타(.), 초과=장타(-)
        public float LetterGapThreshold = 0.30f; // 뗀 길이가 이 이상이면 글자 종료
        public int MaxSignalLength = 6;          // 표의 가장 긴 부호(5) + 1 — 여기 닿으면 어떤 글자도 아니므로 즉시 확정(→ '?')

        public string CurrentSignal { get; private set; } = "";

        public event Action<string> OnLetterSignal; // 글자 하나가 확정된 dot/dash 시퀀스

        bool _pressed;
        double _pressStart;
        double _releaseTime = -1;
        bool _letterFlushed;

        public void Press(double now)
        {
            if (_pressed) return;
            _pressed = true;
            _pressStart = now;
            _releaseTime = -1; // 새 입력이 들어왔으므로 이전 간격 판정은 종료
        }

        public void Release(double now)
        {
            if (!_pressed) return;
            _pressed = false;

            double duration = now - _pressStart;
            if (duration >= NoiseThreshold)
                CurrentSignal += duration <= DotDashThreshold ? "." : "-";

            _releaseTime = now;
            _letterFlushed = false;

            // 끊지 않고 계속 치면 부호가 끝없이 길어져 모니터 줄을 넘는다 — 더 기다릴 필요 없이 바로 확정
            if (CurrentSignal.Length >= MaxSignalLength) Flush();
        }

        // 치던 부호를 버린다 (예비타전이 그 자리를 채웠을 때)
        public void Reset()
        {
            CurrentSignal = "";
            _pressed = false;
            _releaseTime = -1;
        }

        void Flush()
        {
            _letterFlushed = true;
            var signal = CurrentSignal;
            CurrentSignal = "";
            OnLetterSignal?.Invoke(signal);
        }

        // 키가 눌려있지 않은 동안 매 프레임 호출 — 시간 경과만으로 글자 경계를 판정한다.
        public void Tick(double now)
        {
            if (_pressed || _releaseTime < 0) return;

            double gap = now - _releaseTime;

            if (!_letterFlushed && gap >= LetterGapThreshold && CurrentSignal.Length > 0) Flush();
        }
    }
}
