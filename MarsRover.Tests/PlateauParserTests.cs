using MarsRover.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarsRover.Tests
{
    public class PlateauParserTests
    {
        [Test]
        public void Parses_valid_plateau_input()
        {
            var parser = new PlateauParser();

            var result = parser.Parse("5 5");

            Assert.That(result.Width, Is.EqualTo(5));
            Assert.That(result.Height, Is.EqualTo(5));
        }

        [Test]
        public void Throws_error_on_invalid_format()
        {
            var parser = new PlateauParser();

            Assert.Throws<ArgumentException>(() => parser.Parse("5"));
        }

        [Test]
        public void Throws_error_on_empty_input()
        {
            var parser = new PlateauParser();

            Assert.Throws<ArgumentException>(() => parser.Parse(""));
        }
    }
}
