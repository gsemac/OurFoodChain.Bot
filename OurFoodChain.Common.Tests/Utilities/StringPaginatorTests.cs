using Microsoft.VisualStudio.TestTools.UnitTesting;
using OurFoodChain.Common.Utilities;
using System.Linq;

namespace OurFoodChain.Common.Tests.Utilities {

    [TestClass]
    public class StringPaginatorTests {

        [TestMethod]
        public void TestSmallerFirstPage() {

            StringPaginator paginator = new StringPaginator("one two three four five six", 24) {
                FirstPageMaxLength = 11
            };

            CollectionAssert.AreEqual(new[] { "one two ...", "... three four five six" }, paginator.ToArray());

        }
        [TestMethod]
        public void TestDefaultPageLengthIncludesEllipses() {

            StringPaginator paginator = new StringPaginator("one two three four five six", 15);

            CollectionAssert.AreEqual(new[] { "one two ...", "... three ...", "... four ...", "... five six" }, paginator.ToArray());

        }
        [TestMethod]
        public void TestUnbrokenWordWithBothEllipses() {

            StringPaginator paginator = new StringPaginator("one 一二三四五六七八九十百 z", 16);

            CollectionAssert.AreEqual(new[] { "one ...", "... 一二三四五六七八 ...", "... 九十百 z" }, paginator.ToArray());

        }
        [TestMethod]
        public void TestUnbrokenWordKeepsSurrogatePairTogether() {

            StringPaginator paginator = new StringPaginator("abcde🐦abcd", 10);

            CollectionAssert.AreEqual(new[] { "abcde ...", "... 🐦abcd" }, paginator.ToArray());

        }

    }

}