using NUnit.Framework;
using UnityEngine;

namespace Morse.Tests
{
    public class SharedDraftTests
    {
        static ItemDef Item(string id)
        {
            var item = ScriptableObject.CreateInstance<ItemDef>();
            item.Id = id;
            return item;
        }

        static SharedDraft Draft() => new SharedDraft(new[] { Item("A"), Item("B"), Item("C") }, new[] { 4, 3 });

        [Test]
        public void PicksInOrder_TakenCardRejected()
        {
            var d = Draft();
            Assert.IsFalse(d.TryPick(3, 0, out _), "차례가 아닌 사람");
            Assert.IsTrue(d.TryPick(4, 1, out var first));
            Assert.AreEqual("B", first.Id);
            Assert.IsFalse(d.TryPick(3, 1, out _), "이미 가져간 카드");
            Assert.IsTrue(d.TryPick(3, 2, out var second));
            Assert.AreEqual("C", second.Id);
            Assert.IsTrue(d.Done);
        }

        [Test]
        public void Pass_LeavesAllCardsForNext()
        {
            var d = Draft();
            Assert.IsTrue(d.TryPick(4, d.PassChoice, out var none));
            Assert.IsNull(none);
            Assert.IsFalse(d.IsTaken(0) || d.IsTaken(1) || d.IsTaken(2));
            Assert.AreEqual(3, d.Current);
        }

        [Test]
        public void RemoveCurrent_AdvancesTurn()
        {
            var d = Draft();
            Assert.IsTrue(d.Remove(4));
            Assert.AreEqual(3, d.Current);
            Assert.IsFalse(d.Remove(99));
        }

        [Test]
        public void AutoChoice_RemainingCardOrPassWhenFull()
        {
            var d = Draft();
            d.TryPick(4, 0, out _);
            Assert.AreEqual(1, d.AutoChoice(false, n => 0), "남은 카드(1,2) 중 첫 번째");
            Assert.AreEqual(d.PassChoice, d.AutoChoice(true, n => 0));
        }
    }
}
