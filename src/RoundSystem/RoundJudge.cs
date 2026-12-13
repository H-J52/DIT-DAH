namespace Morse
{
    // 순수 판정 로직 (UnityEngine 비의존). 전문(target)과 현재까지 입력된 문자열(typed)을
    // 공백을 뺀 글자만 위치별 1:1 비교해 정타 수·오타 수를 산정한다.
    // 단어 구분 타이밍(스페이스)은 캐주얼 플레이 타깃 특성상 채점에서 제외 — "CO ME O N"도 "COME ON"과 동일 취급.
    public static class RoundJudge
    {
        static string Strip(string s) => s.Replace(" ", "");

        // false(기본) = 위치별 1:1 비교. true = LCS(순서를 지키는 최대 일치) — 글자가 쪼개지거나 끼어들어도 뒤쪽이 통째로 밀려 오타가 되지 않는다.
        public static bool UseLcs = false;

        public static int CountMatches(string target, string typed)
        {
            target = Strip(target);
            typed = Strip(typed);
            if (UseLcs)
            {
                var prev = new int[typed.Length + 1];
                foreach (var c in target)
                {
                    var cur = new int[typed.Length + 1];
                    for (int j = 0; j < typed.Length; j++)
                        cur[j + 1] = c == typed[j] ? prev[j] + 1 : System.Math.Max(prev[j + 1], cur[j]);
                    prev = cur;
                }
                return prev[typed.Length];
            }
            int n = System.Math.Min(target.Length, typed.Length);
            int matches = 0;
            for (int i = 0; i < n; i++)
                if (target[i] == typed[i]) matches++;
            return matches;
        }

        // 방금 친 마지막 글자가 정타인지 (실시간 오타 연출용 — 채점과 같은 규칙)
        public static bool LastCharMatched(string target, string typed)
        {
            typed = Strip(typed);
            if (typed.Length == 0) return false;
            if (!UseLcs) { target = Strip(target); return typed.Length <= target.Length && typed[typed.Length - 1] == target[typed.Length - 1]; }
            return CountMatches(target, typed) > CountMatches(target, typed.Substring(0, typed.Length - 1));
        }

        public static int CountTypos(string target, string typed)
        {
            int n = System.Math.Min(Strip(target).Length, Strip(typed).Length);
            return n - CountMatches(target, typed);
        }

        // 전문 길이(공백 제외, char_count) 10자당 허용 오타 1개, 정수 기준
        public static int AllowedTypos(int charCount) => charCount / 10;

        public static bool IsAccuracyPass(string target, string typed, int allowedTypos) =>
            CountTypos(target, typed) <= allowedTypos;

        // 표시 전용: 입력 타이밍과 무관하게 전문의 단어 길이대로 띄어쓰기를 넣는다 ("TARGETN" + "TARGET NOW" → "TARGET N").
        // 초보자가 어디까지 쳤는지 단어 단위로 보이게 하려는 것 — 채점은 위 함수들처럼 공백을 무시하므로 영향 없음.
        public static string SpaceLikeTarget(string target, string typed)
        {
            typed = Strip(typed);
            var sb = new System.Text.StringBuilder();
            int t = 0;
            foreach (var word in target.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
            {
                if (t >= typed.Length) break;
                if (sb.Length > 0) sb.Append(' ');
                int n = System.Math.Min(word.Length, typed.Length - t);
                sb.Append(typed, t, n);
                t += n;
            }
            if (t < typed.Length) sb.Append(typed, t, typed.Length - t); // 전문보다 길게 친 나머지는 그대로 붙임
            return sb.ToString();
        }

        // 공백을 뺀 i번째 글자가 단어의 끝인지 (마지막 단어는 전문 완료 소리가 따로 나서 제외)
        public static bool IsWordEnd(string target, int i)
        {
            int seen = 0;
            for (int k = 0; k < target.Length; k++)
                if (target[k] != ' ' && seen++ == i) return k + 1 < target.Length && target[k + 1] == ' ';
            return false;
        }

        public static bool IsComplete(string target, string typed) => Strip(typed).Length >= Strip(target).Length;
    }
}
