using System;
using System.Collections.Generic;
using System.Linq;

namespace Morse
{
    // 공유 드래프트: 전원이 같은 카드 묶음을 보고, 차례 순서(하위 순위부터)대로 1장씩 가져가거나 패스한다.
    // 네트워크·UI와 무관한 순수 규칙 — 모든 클라이언트가 같은 이벤트 순서로 호출해 같은 결과를 얻는다.
    public class SharedDraft
    {
        readonly ItemDef[] _offer;
        readonly List<int> _queue;

        public SharedDraft(IReadOnlyList<ItemDef> offer, IEnumerable<int> order)
        {
            _offer = offer.ToArray();
            _queue = order.ToList();
        }

        public IReadOnlyList<ItemDef> Offer => _offer;
        public int PassChoice => _offer.Length;
        public bool Done => _queue.Count == 0;
        public int Current => _queue[0];
        public bool IsLastTurn => _queue.Count == 1;

        public bool IsTaken(int choice) => choice < _offer.Length && _offer[choice] == null;

        // 현재 차례의 선택을 확정하고 차례를 넘긴다. 차례가 아니거나 이미 가져간 카드면 false. 패스면 item = null.
        public bool TryPick(int actor, int choice, out ItemDef item)
        {
            item = null;
            if (Done || _queue[0] != actor || choice < 0 || choice > PassChoice || IsTaken(choice)) return false;
            if (choice < _offer.Length) { item = _offer[choice]; _offer[choice] = null; }
            _queue.RemoveAt(0);
            return true;
        }

        // 퇴장 등으로 순서에서 뺀다. 현재 차례였으면 true (다음 차례를 새로 시작해야 함).
        public bool Remove(int actor)
        {
            bool wasCurrent = !Done && _queue[0] == actor;
            _queue.Remove(actor);
            return wasCurrent;
        }

        // 시간 초과 자동 선택: 남은 카드 중 무작위, 손패가 가득이면 교체를 대신 정할 수 없으니 패스.
        public int AutoChoice(bool handFull, Func<int, int> randomBelow)
        {
            var left = Enumerable.Range(0, _offer.Length).Where(i => _offer[i] != null).ToList();
            return handFull || left.Count == 0 ? PassChoice : left[randomBelow(left.Count)];
        }
    }
}
