using MarsRover.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarsRover.Tests
{
    public class PositionParserTests
    {
        [Test]
        public void Parses_valid_position_string()
        {
            var parser = new PositionParser();

            var result = parser.Parse("1 2 N");

            Assert.That(result.X, Is.EqualTo(1));
            Assert.That(result.Y, Is.EqualTo(2));
            Assert.That(result.Facing, Is.EqualTo(Direction.N));
        }

        [Test]
        public void Throws_error_on_invalid_direction()
        {
            var parser = new PositionParser();

            Assert.Throws<ArgumentException>(() => parser.Parse("1 2 X"));
        }

        [Test]
        public void Throws_error_on_invalid_format()
        {
            var parser = new PositionParser();

            Assert.Throws<ArgumentException>(() => parser.Parse("1 2"));
        }
    }
}