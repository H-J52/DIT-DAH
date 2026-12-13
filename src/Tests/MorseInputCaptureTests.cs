using NUnit.Framework;

namespace Morse.Tests
{
    public class MorseInputCaptureTests
    {
        static MorseInputCapture NewCapture() => new MorseInputCapture
        {
            NoiseThreshold = 0.05f,
            DotDashThreshold = 0.25f,
            LetterGapThreshold = 0.30f
        };

        [Test]
        public void ShortThenLongPress_DecodesAsDotDash()
        {
            var cap = NewCapture();
            string captured = null;
            cap.OnLetterSignal += s => captured = s;

            double t = 0;
            cap.Press(t); t += 0.10; cap.Release(t); // 짧게 누름 -> dot
            t += 0.05;
            cap.Press(t); t += 0.40; cap.Release(t); // 길게 누름 -> dash
            t += 0.50; cap.Tick(t); // 글자 간격 경과 -> flush

            Assert.AreEqual(".-", captured);
        }

        [Test]
        public void OverlongSignal_FlushesWithoutWaitingForGap()
        {
            var cap = NewCapture();
            string captured = null;
            cap.OnLetterSignal += s => captured = s;

            double t = 0;
            for (int i = 0; i < 7; i++) { cap.Press(t); t += 0.10; cap.Release(t); t += 0.05; } // 끊지 않고 단타 7번

            Assert.AreEqual("......", captured); // 6번째에서 바로 확정
            Assert.AreEqual(".", cap.CurrentSignal); // 7번째는 새 글자
        }

        [Test]
        public void TooShortPress_IsIgnoredAsNoise()
        {
            var cap = NewCapture();
            double t = 0;
            cap.Press(t); t += 0.01; cap.Release(t); // 노이즈 임계값 미만

            Assert.AreEqual("", cap.CurrentSignal);
        }

        [Test]
        public void LongIdleGap_FlushesLetterExactlyOnce()
        {
            var cap = NewCapture();
            int letters = 0;
            string letter = null;
            cap.OnLetterSignal += s => { letter = s; letters++; };

            double t = 0;
            cap.Press(t); t += 0.10; cap.Release(t); // dot
            for (int i = 0; i < 5; i++) { t += 0.30; cap.Tick(t); } // 글자 간격을 한참 지나도록 반복 호출

            Assert.AreEqual(".", letter);
            Assert.AreEqual(1, letters);
        }

        [Test]
        public void MorseCode_DecodesKnownSignal_AndRejectsUnknown()
        {
            MorseCode.LoadFromText("char,code\nS,...\nO,---\n");

            Assert.IsTrue(MorseCode.TryDecode("...", out var ch));
            Assert.AreEqual('S', ch);
            Assert.IsFalse(MorseCode.TryDecode("....-", out _));
        }
    }
}
