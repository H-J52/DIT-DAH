using System.Collections.Generic;
using UnityEngine;

namespace Morse
{
    // 모스부호(dot/dash 문자열) <-> 문자 대응표. Data/CSV/모스부호_대응표.csv 에서 로드한다.
    public static class MorseCode
    {
        static readonly Dictionary<string, char> CodeToChar = new Dictionary<string, char>();

        public static void Load(TextAsset csv) => LoadFromText(csv.text);

        public static void LoadFromText(string csvText)
        {
            CodeToChar.Clear();
            foreach (var parts in CsvUtil.ParseLines(csvText)) // 헤더: char,code
            {
                if (parts.Length < 2) continue;
                var ch = parts[0];
                var code = parts[1];
                if (ch.Length == 0 || code.Length == 0) continue;
                CodeToChar[code] = ch[0];
            }
        }

        // 글자 → 부호 (표에 없으면 빈 문자열). 신호변조처럼 드물게만 써서 훑어 찾는다.
        public static string Encode(char ch)
        {
            foreach (var kv in CodeToChar) if (kv.Value == ch) return kv.Key;
            return "";
        }

        public static bool TryDecode(string code, out char ch) => CodeToChar.TryGetValue(code, out ch);
    }
}
