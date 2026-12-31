using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OurFoodChain.Common.Utilities {

    public class StringPaginator :
        IEnumerable<string> {

        // Public members

        public const int DefaultMaxPageLength = 2048;

        public int MaxPageLength { get; set; } = DefaultMaxPageLength;
        public int? FirstPageMaxLength { get; set; }

        public StringPaginator(string input) :
            this(input, DefaultMaxPageLength) {
        }
        public StringPaginator(string input, int maxPageLength) {

            this.inputText = string.IsNullOrEmpty(input) ? "" : input.Trim();
            this.MaxPageLength = maxPageLength;

        }

        public IEnumerator<string> GetEnumerator() {
            return GetPages().GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator() {
            return GetPages().GetEnumerator();
        }

        // Private members

        private readonly string inputText;

        private IEnumerable<string> GetPages() {

            List<string> pages = new List<string>();
            string ellipsis = "...";

            for (int i = 0; i < inputText.Length;) {

                StringBuilder sb = new StringBuilder();

                // Skip whitespace.

                while (i < inputText.Length && char.IsWhiteSpace(inputText[i]))
                    ++i;

                // Read words until we don't have any more room for them.

                int maxPageLength = Math.Max(0, pages.Count == 0 ? FirstPageMaxLength ?? MaxPageLength : MaxPageLength);

                if (pages.Count() > 0)
                    maxPageLength -= ellipsis.Length + 1; // leading "... "

                if (inputText.Length - i > maxPageLength)
                    maxPageLength -= ellipsis.Length + 1; // trailing " ..."

                int nextSubstringLength = Math.Min(inputText.Length - i, maxPageLength);

                if (nextSubstringLength > 0 && i + nextSubstringLength < inputText.Length) {

                    while (nextSubstringLength > 0 && !char.IsWhiteSpace(inputText[i + nextSubstringLength]))
                        --nextSubstringLength;

                    // No word boundary fits. Split the word without cutting a surrogate pair.
                    if (nextSubstringLength == 0) {

                        nextSubstringLength = maxPageLength;

                        if (char.IsHighSurrogate(inputText[i + nextSubstringLength - 1]))
                            --nextSubstringLength;

                    }

                }

                if (nextSubstringLength > 0) {

                    // If there was a page before this, add a leading ellipsis.

                    if (pages.Count > 0)
                        sb.Append(ellipsis + " ");

                    sb.Append(inputText.Substring(i, nextSubstringLength));

                    i += nextSubstringLength;

                    // If there are pages after this, add a trailing ellipsis.

                    if (i < inputText.Length)
                        sb.Append(" " + ellipsis);

                    pages.Add(sb.ToString());

                }
                else
                    // No room for text after reserving space for the ellipses.
                    break;

            }

            if (pages.Count <= 0)
                pages.Add("");

            return pages;

        }

    }

}