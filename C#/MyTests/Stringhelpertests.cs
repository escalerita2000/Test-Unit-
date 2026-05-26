using System;
using Xunit;
using StringHelperLib;

namespace StringHelperTests
{
    public class StringHelperTests
    {
        private readonly StringHelper _helper = new StringHelper();

        // ═══════════════════════════════════════════════════════════════
        // Truncate
        // ═══════════════════════════════════════════════════════════════

        [Fact]
        public void Truncate_TextShorterThanMaxLength_ReturnsOriginal()
        {
            var result = _helper.Truncate("Hola", 10);
            Assert.Equal("Hola", result);
        }

        [Fact]
        public void Truncate_TextEqualToMaxLength_ReturnsOriginal()
        {
            // Borde exacto: longitud == maxLength
            var result = _helper.Truncate("Hola", 4);
            Assert.Equal("Hola", result);
        }

        [Fact]
        public void Truncate_TextLongerThanMaxLength_ReturnsTruncatedWithDefaultSuffix()
        {
            var result = _helper.Truncate("Hola Mundo", 4);
            Assert.Equal("Hola...", result);
        }

        [Fact]
        public void Truncate_TextLongerThanMaxLength_ReturnsTruncatedWithCustomSuffix()
        {
            var result = _helper.Truncate("Hola Mundo", 4, " [más]");
            Assert.Equal("Hola [más]", result);
        }

        [Fact]
        public void Truncate_MaxLengthIsZero_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _helper.Truncate("Hola", 0));
        }

        [Fact]
        public void Truncate_MaxLengthIsNegative_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _helper.Truncate("Hola", -5));
        }

        // ═══════════════════════════════════════════════════════════════
        // ToSlug
        // ═══════════════════════════════════════════════════════════════

        [Fact]
        public void ToSlug_NormalText_ConvertsToSlug()
        {
            var result = _helper.ToSlug("Hola Mundo 2024");
            Assert.Equal("hola-mundo-2024", result);
        }

        [Fact]
        public void ToSlug_TextWithSpecialChars_RemovesSpecialChars()
        {
            // Ejemplo del enunciado
            var result = _helper.ToSlug("¡Hola Mundo! 2024");
            Assert.Equal("hola-mundo-2024", result);
        }

        [Fact]
        public void ToSlug_EmptyText_ReturnsEmptyString()
        {
            Assert.Equal(string.Empty, _helper.ToSlug(""));
        }

        [Fact]
        public void ToSlug_MultipleSpaces_CollapsedToSingleHyphen()
        {
            var result = _helper.ToSlug("foo   bar");
            Assert.Equal("foo-bar", result);
        }

        [Fact]
        public void ToSlug_OnlySpecialChars_ReturnsEmptyString()
        {
            Assert.Equal(string.Empty, _helper.ToSlug("!@#$%"));
        }

        // ═══════════════════════════════════════════════════════════════
        // CountWords
        // ═══════════════════════════════════════════════════════════════

        [Fact]
        public void CountWords_NormalText_ReturnsCorrectCount()
        {
            Assert.Equal(2, _helper.CountWords("Hola Mundo"));
        }

        [Fact]
        public void CountWords_MultipleSpacesBetweenWords_ReturnsCorrectCount()
        {
            Assert.Equal(3, _helper.CountWords("foo   bar   baz"));
        }

        [Fact]
        public void CountWords_EmptyString_ReturnsZero()
        {
            Assert.Equal(0, _helper.CountWords(""));
        }

        [Fact]
        public void CountWords_OnlySpaces_ReturnsZero()
        {
            Assert.Equal(0, _helper.CountWords("     "));
        }

        [Fact]
        public void CountWords_SingleWord_ReturnsOne()
        {
            Assert.Equal(1, _helper.CountWords("hola"));
        }
    }
}