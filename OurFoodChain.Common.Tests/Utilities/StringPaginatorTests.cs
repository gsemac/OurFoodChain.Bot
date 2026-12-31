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

    }

}