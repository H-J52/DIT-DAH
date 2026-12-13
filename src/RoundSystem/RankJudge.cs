using System.Collections.Generic;
using System.Linq;

namespace Morse
{
    public struct PlayerResult
    {
        public string Name;
        public bool Finished;   // false = DNF (제한시간 초과) — 순위엔 안 쓰고 결과 문구에만 쓴다
        public float FinishTime; // 완료 시각, DNF면 끊긴 시각(경과시간)
        public int Typos;
        public int Progress;     // 정타 수
    }

    // 순수 판정 로직: 순타 속도 = (정타 − 0.5×오타) ÷ 걸린 시간, 높을수록 위. 완료/DNF 구분 없이 이 점수 하나로 줄 세운다.
    // E 연타로 글자 수만 채우는 완료는 오타가 정타의 2배를 넘어 음수가 되어 꼴찌로 간다.
    public static class RankJudge
    {
        const float TypoWeight = 0.5f; // 오타 하나가 깎는 정타 수

        public static float Score(PlayerResult r) => (r.Progress - TypoWeight * r.Typos) / System.Math.Max(r.FinishTime, 0.1f);

        public static List<PlayerResult> Rank(IEnumerable<PlayerResult> results) =>
            results.OrderByDescending(Score).ToList();
    }
}
